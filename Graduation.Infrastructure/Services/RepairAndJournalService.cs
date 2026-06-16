using Graduation.Application.Common.Dtos;
using Graduation.Application.Common.Interfaces;
using Graduation.Application.Common.Interfaces.Services;
using Graduation.Domain.Journal;
using Graduation.Domain.Parts;
using Graduation.Domain.Repairs;
using Microsoft.EntityFrameworkCore;

namespace Graduation.Infrastructure.Services;

public class UnplannedRepairService : IUnplannedRepairService
{
    private readonly IApplicationDbContext _db;

    public UnplannedRepairService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<UnplannedRepairResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await _db.UnplannedRepairs.AsNoTracking().ToListAsync(ct);
        return items.Select(MapToResponse).ToList();
    }

    public async Task<UnplannedRepairResponse?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var item = await _db.UnplannedRepairs.FindAsync(new object[] { id }, ct);
        return item == null ? null : MapToResponse(item);
    }

    public async Task<UnplannedRepairResponse> CreateAsync(CreateUnplannedRepairRequest request, CancellationToken ct = default)
    {
        var item = new UnplannedRepair
        {
            NomenclatureId = request.NomenclatureId,
            AffectedNomenclatureId = request.AffectedNomenclatureId,
            ReportedAt = request.ReportedAt,
            ReportedByUserId = request.ReportedByUserId,
            FailureDescription = request.FailureDescription,
            Category = request.Category,
            Severity = request.Severity,
            OperatingHoursAtFailure = request.OperatingHoursAtFailure,
            IsClientRequest = request.IsClientRequest,
            RequestedByClientId = request.RequestedByClientId,
        };
        _db.UnplannedRepairs.Add(item);
        await _db.SaveChangesAsync(ct);
        return MapToResponse(item);
    }

    public async Task<UnplannedRepairResponse?> UpdateAsync(int id, CreateUnplannedRepairRequest request, CancellationToken ct = default)
    {
        var item = await _db.UnplannedRepairs.FindAsync(new object[] { id }, ct);
        if (item == null) return null;

        item.NomenclatureId = request.NomenclatureId;
        item.AffectedNomenclatureId = request.AffectedNomenclatureId;
        item.ReportedAt = request.ReportedAt;
        item.ReportedByUserId = request.ReportedByUserId;
        item.FailureDescription = request.FailureDescription;
        item.Category = request.Category;
        item.Severity = request.Severity;
        item.OperatingHoursAtFailure = request.OperatingHoursAtFailure;
        item.IsClientRequest = request.IsClientRequest;
        item.RequestedByClientId = request.RequestedByClientId;

        await _db.SaveChangesAsync(ct);
        return MapToResponse(item);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var item = await _db.UnplannedRepairs.FindAsync(new object[] { id }, ct);
        if (item == null) return false;
        _db.UnplannedRepairs.Remove(item);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    private static UnplannedRepairResponse MapToResponse(UnplannedRepair r)
    {
        return new UnplannedRepairResponse
        {
            Id = r.Id,
            NomenclatureId = r.NomenclatureId,
            AffectedNomenclatureId = r.AffectedNomenclatureId,
            ReportedAt = r.ReportedAt,
            ReportedByUserId = r.ReportedByUserId,
            FailureDescription = r.FailureDescription,
            Category = r.Category,
            Severity = r.Severity,
            OperatingHoursAtFailure = r.OperatingHoursAtFailure,
            Status = r.Status,
            DiagnosedAt = r.DiagnosedAt,
            RepairStartedAt = r.RepairStartedAt,
            RepairCompletedAt = r.RepairCompletedAt,
            DowntimeHours = r.DowntimeHours,
            ResolutionNotes = r.ResolutionNotes,
            IsClientRequest = r.IsClientRequest,
            RequestedByClientId = r.RequestedByClientId,
        };
    }
}

public class JournalEntryService : IJournalEntryService
{
    private readonly IApplicationDbContext _db;

    public JournalEntryService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<MaintenanceJournalEntryResponse>> GetAllAsync(int? nomenclatureId = null, CancellationToken ct = default)
    {
        var query = _db.MaintenanceJournalEntries.AsNoTracking();
        if (nomenclatureId is not null)
            query = query.Where(x => x.NomenclatureId == nomenclatureId);
        var items = await query.OrderBy(x => x.EntryNumber).ToListAsync(ct);
        return items.Select(MapToResponse).ToList();
    }

    public async Task<MaintenanceJournalEntryResponse?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var item = await _db.MaintenanceJournalEntries.FindAsync(new object[] { id }, ct);
        return item == null ? null : MapToResponse(item);
    }

    public async Task<MaintenanceJournalEntryResponse> CreateAsync(CreateJournalEntryRequest request, CancellationToken ct = default)
    {
        var nextEntryNumber = await _db.MaintenanceJournalEntries
            .Where(x => x.NomenclatureId == request.NomenclatureId)
            .Select(x => (int?)x.EntryNumber)
            .MaxAsync(ct) ?? 0;

        var item = new MaintenanceJournalEntry
        {
            NomenclatureId = request.NomenclatureId,
            EntryNumber = nextEntryNumber + 1,
            EntryDateTime = request.EntryDateTime,
            WorkDescription = request.WorkDescription,
            OperatingHoursAtEntry = request.OperatingHoursAtEntry,
            ClearedForOperation = request.ClearedForOperation,
            ClearanceNotes = request.ClearanceNotes,
            PerformedByUserId = request.PerformedByUserId,
            ScheduledMaintenanceId = request.ScheduledMaintenanceId,
            UnplannedRepairId = request.UnplannedRepairId,
        };
        _db.MaintenanceJournalEntries.Add(item);
        await _db.SaveChangesAsync(ct);
        return MapToResponse(item);
    }

    public async Task<MaintenanceJournalEntryResponse?> UpdateAsync(int id, CreateJournalEntryRequest request, CancellationToken ct = default)
    {
        var item = await _db.MaintenanceJournalEntries.FindAsync(new object[] { id }, ct);
        if (item == null) return null;

        item.NomenclatureId = request.NomenclatureId;
        item.EntryDateTime = request.EntryDateTime;
        item.WorkDescription = request.WorkDescription;
        item.OperatingHoursAtEntry = request.OperatingHoursAtEntry;
        item.ClearedForOperation = request.ClearedForOperation;
        item.ClearanceNotes = request.ClearanceNotes;
        item.PerformedByUserId = request.PerformedByUserId;
        item.ScheduledMaintenanceId = request.ScheduledMaintenanceId;
        item.UnplannedRepairId = request.UnplannedRepairId;

        await _db.SaveChangesAsync(ct);
        return MapToResponse(item);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var item = await _db.MaintenanceJournalEntries.FindAsync(new object[] { id }, ct);
        if (item == null) return false;
        _db.MaintenanceJournalEntries.Remove(item);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    private static MaintenanceJournalEntryResponse MapToResponse(MaintenanceJournalEntry j)
    {
        return new MaintenanceJournalEntryResponse
        {
            Id = j.Id,
            NomenclatureId = j.NomenclatureId,
            EntryNumber = j.EntryNumber,
            EntryDateTime = j.EntryDateTime,
            WorkDescription = j.WorkDescription,
            OperatingHoursAtEntry = j.OperatingHoursAtEntry,
            ClearedForOperation = j.ClearedForOperation,
            ClearanceNotes = j.ClearanceNotes,
            PerformedByUserId = j.PerformedByUserId,
            ScheduledMaintenanceId = j.ScheduledMaintenanceId,
            UnplannedRepairId = j.UnplannedRepairId,
        };
    }
}

public class PartReplacementService : IPartReplacementService
{
    private readonly IApplicationDbContext _db;

    public PartReplacementService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<PartReplacementResponse>> GetAllAsync(int? scheduledMaintenanceId = null, int? unplannedRepairId = null, CancellationToken ct = default)
    {
        var query = _db.PartReplacements.AsNoTracking();
        if (scheduledMaintenanceId is not null)
            query = query.Where(x => x.ScheduledMaintenanceId == scheduledMaintenanceId);
        if (unplannedRepairId is not null)
            query = query.Where(x => x.UnplannedRepairId == unplannedRepairId);
        var items = await query.ToListAsync(ct);
        return items.Select(MapToResponse).ToList();
    }

    public async Task<PartReplacementResponse?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var item = await _db.PartReplacements.FindAsync(new object[] { id }, ct);
        return item == null ? null : MapToResponse(item);
    }

    public async Task<PartReplacementResponse> CreateAsync(CreatePartReplacementRequest request, CancellationToken ct = default)
    {
        var item = new PartReplacement
        {
            NomenclatureId = request.NomenclatureId,
            Quantity = request.Quantity,
            ReplacedAt = request.ReplacedAt,
            ScheduledMaintenanceId = request.ScheduledMaintenanceId,
            UnplannedRepairId = request.UnplannedRepairId,
        };
        _db.PartReplacements.Add(item);
        await _db.SaveChangesAsync(ct);
        return MapToResponse(item);
    }

    public async Task<PartReplacementResponse?> UpdateAsync(int id, CreatePartReplacementRequest request, CancellationToken ct = default)
    {
        var item = await _db.PartReplacements.FindAsync(new object[] { id }, ct);
        if (item == null) return null;

        item.NomenclatureId = request.NomenclatureId;
        item.Quantity = request.Quantity;
        item.ReplacedAt = request.ReplacedAt;
        item.ScheduledMaintenanceId = request.ScheduledMaintenanceId;
        item.UnplannedRepairId = request.UnplannedRepairId;

        await _db.SaveChangesAsync(ct);
        return MapToResponse(item);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var item = await _db.PartReplacements.FindAsync(new object[] { id }, ct);
        if (item == null) return false;
        _db.PartReplacements.Remove(item);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    private static PartReplacementResponse MapToResponse(PartReplacement p)
    {
        return new PartReplacementResponse
        {
            Id = p.Id,
            NomenclatureId = p.NomenclatureId,
            Quantity = p.Quantity,
            ReplacedAt = p.ReplacedAt,
            ScheduledMaintenanceId = p.ScheduledMaintenanceId,
            UnplannedRepairId = p.UnplannedRepairId,
        };
    }
}
