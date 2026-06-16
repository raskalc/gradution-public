using Graduation.Application.Common.Dtos;
using Graduation.Application.Common.Interfaces;
using Graduation.Application.Common.Interfaces.Services;
using Graduation.Domain.Nomenclatures;
using Graduation.Domain.Repairs;
using Microsoft.EntityFrameworkCore;

namespace Graduation.Infrastructure.Services;

public class ReportService : IReportService
{
    private readonly IApplicationDbContext _db;

    public ReportService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<ReportNomenclatureHistoryResponse?> GetNomenclatureHistoryAsync(int nomenclatureId, DateTimeOffset? from, DateTimeOffset? to, CancellationToken ct = default)
    {
        var item = await _db.Nomenclatures.AsNoTracking()
            .FirstOrDefaultAsync(n => n.Id == nomenclatureId, ct);
        if (item == null) return null;

        // SQLite не поддерживает сравнение DateTimeOffset в LINQ — фильтруем в памяти.
        var scheduledAll = await _db.ScheduledMaintenances.AsNoTracking()
            .Where(s => s.NomenclatureId == nomenclatureId)
            .ToListAsync(ct);
        var scheduled = scheduledAll
            .Where(s => from == null || s.ScheduledDate >= from)
            .Where(s => to == null || s.ScheduledDate <= to)
            .ToList();

        var repairsAll = await _db.UnplannedRepairs.AsNoTracking()
            .Where(r => r.NomenclatureId == nomenclatureId)
            .ToListAsync(ct);
        var repairs = repairsAll
            .Where(r => from == null || r.ReportedAt >= from)
            .Where(r => to == null || r.ReportedAt <= to)
            .ToList();

        var journalAll = await _db.MaintenanceJournalEntries.AsNoTracking()
            .Where(j => j.NomenclatureId == nomenclatureId)
            .ToListAsync(ct);
        var journal = journalAll
            .Where(j => from == null || j.EntryDateTime >= from)
            .Where(j => to == null || j.EntryDateTime <= to)
            .OrderBy(j => j.EntryDateTime)
            .ToList();

        return new ReportNomenclatureHistoryResponse
        {
            Nomenclature = new NomenclatureBriefResponse
            {
                Id = item.Id,
                Name = item.Name,
                Type = item.Type,
                SerialNumber = item.SerialNumber,
                Price = item.Price,
            },
            ScheduledMaintenances = scheduled.Select(s => new ScheduledMaintenanceResponse
            {
                Id = s.Id,
                NomenclatureId = s.NomenclatureId,
                MaintenanceKindId = s.MaintenanceKindId,
                ScheduledAtOperatingHours = s.ScheduledAtOperatingHours,
                ScheduledDate = s.ScheduledDate,
                Status = s.Status,
                Notes = s.Notes,
            }).ToList(),
            UnplannedRepairs = repairs.Select(r => new UnplannedRepairResponse
            {
                Id = r.Id,
                NomenclatureId = r.NomenclatureId,
                FailureDescription = r.FailureDescription,
                Category = r.Category,
                Severity = r.Severity,
                ReportedAt = r.ReportedAt,
                Status = r.Status,
            }).ToList(),
            JournalEntries = journal.Select(j => new MaintenanceJournalEntryResponse
            {
                Id = j.Id,
                NomenclatureId = j.NomenclatureId,
                EntryNumber = j.EntryNumber,
                EntryDateTime = j.EntryDateTime,
                WorkDescription = j.WorkDescription,
                OperatingHoursAtEntry = j.OperatingHoursAtEntry,
            }).ToList(),
        };
    }

    public async Task<List<ReportUpcomingMaintenanceResponse>> GetUpcomingMaintenanceAsync(CancellationToken ct = default)
    {
        var machines = await _db.Nomenclatures.AsNoTracking()
            .Where(n => n.Type == NomenclatureType.Machine && n.CurrentOperatingHours != null)
            .ToListAsync(ct);
        var kinds = await _db.MaintenanceKinds.AsNoTracking()
            .Where(k => k.IntervalHours > 0)
            .ToListAsync(ct);

        var result = new List<ReportUpcomingMaintenanceResponse>();
        foreach (var machine in machines)
        {
            foreach (var kind in kinds)
            {
                var hours = machine.CurrentOperatingHours!.Value;
                var nextDue = ((hours / kind.IntervalHours) + 1) * kind.IntervalHours;
                var remaining = nextDue - hours;
                result.Add(new ReportUpcomingMaintenanceResponse
                {
                    NomenclatureId = machine.Id,
                    ClientId = machine.ClientId,
                    Name = machine.Name,
                    SerialNumber = machine.SerialNumber,
                    MaintenanceKindName = kind.Name,
                    CurrentOperatingHours = hours,
                    NextDueAtHours = nextDue,
                    HoursRemaining = remaining,
                });
            }
        }
        return result.OrderBy(x => x.HoursRemaining).ToList();
    }

    public async Task<ReportClientSummaryResponse?> GetClientSummaryAsync(int clientId, CancellationToken ct = default)
    {
        var client = await _db.Clients.AsNoTracking().FirstOrDefaultAsync(c => c.Id == clientId, ct);
        if (client == null) return null;

        var nomenclatures = await _db.Nomenclatures.AsNoTracking()
            .Where(n => n.ClientId == clientId)
            .ToListAsync(ct);

        var nIds = nomenclatures.Select(n => n.Id).ToList();

        var journalRows = await _db.MaintenanceJournalEntries.AsNoTracking()
            .Where(j => nIds.Contains(j.NomenclatureId))
            .ToListAsync(ct);
        var lastJournal = journalRows
            .GroupBy(j => j.NomenclatureId)
            .Select(g => g.OrderByDescending(j => j.EntryDateTime).First())
            .ToList();

        return new ReportClientSummaryResponse
        {
            Client = new ClientBriefResponse
            {
                Id = client.Id,
                Name = client.Name,
                ContactPerson = client.ContactPerson,
            },
            Equipment = nomenclatures.Select(n => new ClientEquipmentResponse
            {
                Id = n.Id,
                Name = n.Name,
                SerialNumber = n.SerialNumber,
                CurrentOperatingHours = n.CurrentOperatingHours,
                Type = n.Type.ToString(),
                LastWork = lastJournal.FirstOrDefault(j => j.NomenclatureId == n.Id) is { } e
                    ? new LastWorkResponse
                    {
                        EntryDateTime = e.EntryDateTime,
                        WorkDescription = e.WorkDescription,
                    }
                    : null,
            }).ToList(),
        };
    }

    public async Task<List<ReportPartsConsumptionResponse>> GetPartsConsumptionAsync(DateTimeOffset? from, DateTimeOffset? to, int? nomenclatureId, int? clientId = null, CancellationToken ct = default)
    {
        // SQLite не поддерживает сравнение DateTimeOffset в LINQ — фильтруем в памяти.
        var allReplacements = await _db.PartReplacements.AsNoTracking().ToListAsync(ct);
        var replacements = allReplacements
            .Where(p => from == null || p.ReplacedAt >= from)
            .Where(p => to == null || p.ReplacedAt <= to)
            .AsEnumerable();

        // Filter by specific machine
        if (nomenclatureId is not null)
        {
            var smIds = await _db.ScheduledMaintenances.AsNoTracking()
                .Where(s => s.NomenclatureId == nomenclatureId).Select(s => s.Id).ToListAsync(ct);
            var urIds = await _db.UnplannedRepairs.AsNoTracking()
                .Where(r => r.NomenclatureId == nomenclatureId).Select(r => r.Id).ToListAsync(ct);
            replacements = replacements.Where(p =>
                (p.ScheduledMaintenanceId != null && smIds.Contains(p.ScheduledMaintenanceId.Value)) ||
                (p.UnplannedRepairId != null && urIds.Contains(p.UnplannedRepairId.Value)));
        }
        else if (clientId is not null)
        {
            var clientNomIds = await _db.Nomenclatures.AsNoTracking()
                .Where(n => n.ClientId == clientId).Select(n => n.Id).ToListAsync(ct);
            var smIds = await _db.ScheduledMaintenances.AsNoTracking()
                .Where(s => clientNomIds.Contains(s.NomenclatureId)).Select(s => s.Id).ToListAsync(ct);
            var urIds = await _db.UnplannedRepairs.AsNoTracking()
                .Where(r => clientNomIds.Contains(r.NomenclatureId)).Select(r => r.Id).ToListAsync(ct);
            replacements = replacements.Where(p =>
                (p.ScheduledMaintenanceId != null && smIds.Contains(p.ScheduledMaintenanceId.Value)) ||
                (p.UnplannedRepairId != null && urIds.Contains(p.UnplannedRepairId.Value)));
        }

        var replacementsList = replacements.ToList();
        var partIds = replacementsList.Select(r => r.NomenclatureId).Distinct().ToList();
        var parts = await _db.Nomenclatures.AsNoTracking()
            .Where(n => partIds.Contains(n.Id))
            .ToDictionaryAsync(n => n.Id, ct);

        var grouped = replacementsList
            .GroupBy(r => r.NomenclatureId)
            .Select(g => new ReportPartsConsumptionResponse
            {
                PartName = parts.GetValueOrDefault(g.Key)?.Name ?? $"ID {g.Key}",
                TotalQuantity = g.Sum(r => r.Quantity),
                ReplacementCount = g.Count(),
            })
            .OrderByDescending(x => x.TotalQuantity)
            .ToList();

        return grouped;
    }
}

public class CabinetService : ICabinetService
{
    private readonly IApplicationDbContext _db;

    public CabinetService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<CabinetEquipmentResponse>> GetEquipmentAsync(int clientId, CancellationToken ct = default)
    {
        // Get sites belonging to this client
        var clientSiteIds = await _db.Sites.AsNoTracking()
            .Where(s => s.ClientId == clientId)
            .Select(s => s.Id)
            .ToListAsync(ct);

        var items = await _db.Nomenclatures.AsNoTracking()
            .Where(n => n.ClientId == clientId || (n.SiteId != null && clientSiteIds.Contains(n.SiteId.Value)))
            .Select(n => new CabinetEquipmentResponse
            {
                Id = n.Id,
                Name = n.Name,
                Type = n.Type.ToString(),
                SerialNumber = n.SerialNumber,
                CurrentOperatingHours = n.CurrentOperatingHours,
                ServiceLifeHours = n.ServiceLifeHours,
            })
            .ToListAsync(ct);
        return items;
    }

    public async Task<List<CabinetRequestResponse>> GetRequestsAsync(int clientId, CancellationToken ct = default)
    {
        var rows = await _db.UnplannedRepairs.AsNoTracking()
            .Where(r => r.RequestedByClientId == clientId)
            .ToListAsync(ct);

        return rows.Select(r => new CabinetRequestResponse
        {
            Id = r.Id,
            ReportedAt = r.ReportedAt,
            FailureDescription = r.FailureDescription,
            Status = r.Status.ToString(),
        }).ToList();
    }

    public async Task CreateRequestAsync(int clientId, CreateCabinetRequest request, CancellationToken ct = default)
    {
        var item = new UnplannedRepair
        {
            NomenclatureId = request.NomenclatureId,
            FailureDescription = request.Description,
            Category = (Domain.Repairs.FailureCategory)request.Category,
            Severity = (Domain.Repairs.FailureSeverity)request.Severity,
            OperatingHoursAtFailure = request.OperatingHoursAtFailure,
            ReportedAt = DateTimeOffset.UtcNow,
            IsClientRequest = true,
            RequestedByClientId = clientId,
            Status = Domain.Repairs.RepairStatus.Reported,
        };
        _db.UnplannedRepairs.Add(item);
        await _db.SaveChangesAsync(ct);
    }
}
