using Graduation.Application.Common.Dtos;
using Graduation.Application.Common.Interfaces;
using Graduation.Application.Common.Interfaces.Services;
using Graduation.Domain.Maintenance;
using Graduation.Domain.Nomenclatures;
using Graduation.Domain.Repairs;
using Microsoft.EntityFrameworkCore;

namespace Graduation.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly IApplicationDbContext _db;

    public DashboardService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<DashboardSummaryResponse> GetSummaryAsync(CancellationToken ct = default)
    {
        var totalMachines = await _db.Nomenclatures
            .CountAsync(n => n.Type == NomenclatureType.Machine, ct);
        var activeMaintenance = await _db.ScheduledMaintenances
            .CountAsync(m => m.Status == MaintenanceStatus.InProgress, ct);
        var openRepairs = await _db.UnplannedRepairs
            .CountAsync(r => r.Status != RepairStatus.Completed, ct);
        var totalSales = await _db.Sales.CountAsync(ct);

        return new DashboardSummaryResponse
        {
            TotalMachines = totalMachines,
            ActiveMaintenance = activeMaintenance,
            OpenRepairs = openRepairs,
            TotalSales = totalSales,
        };
    }

    public async Task<List<OperatingHoursResponse>> GetOperatingHoursAsync(CancellationToken ct = default)
    {
        var data = await _db.Nomenclatures.AsNoTracking()
            .Where(n => n.Type == NomenclatureType.Machine && n.CurrentOperatingHours != null)
            .Select(n => new OperatingHoursResponse
            {
                Name = n.Name,
                SerialNumber = n.SerialNumber,
                CurrentOperatingHours = n.CurrentOperatingHours,
                ServiceLifeHours = n.ServiceLifeHours,
            })
            .ToListAsync(ct);
        return data;
    }

    public async Task<List<BreakdownFrequencyResponse>> GetBreakdownFrequencyAsync(CancellationToken ct = default)
    {
        var data = await _db.UnplannedRepairs.AsNoTracking()
            .GroupBy(r => r.Category)
            .Select(g => new BreakdownFrequencyResponse
            {
                Category = g.Key.ToString(),
                Count = g.Count(),
            })
            .OrderByDescending(x => x.Count)
            .ToListAsync(ct);
        return data;
    }

    public async Task<List<MaintenanceTimelineResponse>> GetMaintenanceTimelineAsync(int months = 6, CancellationToken ct = default)
    {
        var since = DateTimeOffset.UtcNow.AddMonths(-months);
        // SQLite не поддерживает сравнение DateTimeOffset в LINQ — фильтруем в памяти.
        var all = await _db.ScheduledMaintenances.AsNoTracking()
            .Where(m => m.CompletedAt != null)
            .ToListAsync(ct);

        var data = all
            .Where(m => m.CompletedAt!.Value >= since)
            .GroupBy(m => new { m.CompletedAt!.Value.Year, m.CompletedAt!.Value.Month })
            .Select(g => new MaintenanceTimelineResponse
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                Count = g.Count(),
            })
            .OrderBy(x => x.Year).ThenBy(x => x.Month)
            .ToList();
        return data;
    }
}

public class AlertService : IAlertService
{
    private readonly IApplicationDbContext _db;

    public AlertService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<AlertResponse>> GetAlertsAsync(CancellationToken ct = default)
    {
        var machines = await _db.Nomenclatures.AsNoTracking()
            .Where(n => n.Type == NomenclatureType.Machine && n.CurrentOperatingHours != null)
            .ToListAsync(ct);
        var kinds = await _db.MaintenanceKinds.AsNoTracking()
            .Where(k => k.IntervalHours > 0)
            .ToListAsync(ct);

        var alerts = new List<AlertResponse>();

        foreach (var machine in machines)
        {
            foreach (var kind in kinds)
            {
                var hours = machine.CurrentOperatingHours!.Value;
                var nextDue = ((hours / kind.IntervalHours) + 1) * kind.IntervalHours;
                var remaining = nextDue - hours;
                var threshold = Math.Max(kind.IntervalHours * 0.1, 50);

                if (remaining <= threshold)
                {
                    alerts.Add(new AlertResponse
                    {
                        NomenclatureId = machine.Id,
                        Name = machine.Name,
                        SerialNumber = machine.SerialNumber,
                        MaintenanceKindName = kind.Name,
                        CurrentOperatingHours = hours,
                        NextDueAtHours = nextDue,
                        HoursRemaining = remaining,
                    });
                }
            }
        }

        return alerts.OrderBy(a => a.HoursRemaining).ToList();
    }
}
