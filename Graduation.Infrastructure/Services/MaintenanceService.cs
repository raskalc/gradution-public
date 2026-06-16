using Graduation.Application.Common.Dtos;
using Graduation.Application.Common.Interfaces;
using Graduation.Application.Common.Interfaces.Services;
using Graduation.Domain.Maintenance;
using Microsoft.EntityFrameworkCore;

namespace Graduation.Infrastructure.Services;

public class MaintenanceKindService : IMaintenanceKindService
{
    private readonly IApplicationDbContext _db;

    public MaintenanceKindService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<MaintenanceKindResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await _db.MaintenanceKinds.AsNoTracking().ToListAsync(ct);
        return items.Select(MapToResponse).ToList();
    }

    public async Task<MaintenanceKindResponse?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var item = await _db.MaintenanceKinds.FindAsync(new object[] { id }, ct);
        return item == null ? null : MapToResponse(item);
    }

    public async Task<MaintenanceKindResponse> CreateAsync(CreateMaintenanceKindRequest request, CancellationToken ct = default)
    {
        var item = new MaintenanceKind
        {
            Code = request.Code,
            Name = request.Name,
            IntervalHours = request.IntervalHours,
            EstimatedLaborHours = request.EstimatedLaborHours,
            RequiredCrewSize = request.RequiredCrewSize,
        };
        _db.MaintenanceKinds.Add(item);
        await _db.SaveChangesAsync(ct);
        return MapToResponse(item);
    }

    public async Task<MaintenanceKindResponse?> UpdateAsync(int id, CreateMaintenanceKindRequest request, CancellationToken ct = default)
    {
        var item = await _db.MaintenanceKinds.FindAsync(new object[] { id }, ct);
        if (item == null) return null;

        item.Code = request.Code;
        item.Name = request.Name;
        item.IntervalHours = request.IntervalHours;
        item.EstimatedLaborHours = request.EstimatedLaborHours;
        item.RequiredCrewSize = request.RequiredCrewSize;

        await _db.SaveChangesAsync(ct);
        return MapToResponse(item);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var item = await _db.MaintenanceKinds.FindAsync(new object[] { id }, ct);
        if (item == null) return false;
        _db.MaintenanceKinds.Remove(item);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    private static MaintenanceKindResponse MapToResponse(MaintenanceKind k)
    {
        return new MaintenanceKindResponse
        {
            Id = k.Id,
            Code = k.Code,
            Name = k.Name,
            IntervalHours = k.IntervalHours,
            EstimatedLaborHours = k.EstimatedLaborHours,
            RequiredCrewSize = k.RequiredCrewSize,
        };
    }
}

public class ScheduledMaintenanceService : IScheduledMaintenanceService
{
    private readonly IApplicationDbContext _db;

    public ScheduledMaintenanceService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<ScheduledMaintenanceResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await _db.ScheduledMaintenances.AsNoTracking().ToListAsync(ct);
        return items.Select(MapToResponse).ToList();
    }

    public async Task<ScheduledMaintenanceResponse?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var item = await _db.ScheduledMaintenances.FindAsync(new object[] { id }, ct);
        return item == null ? null : MapToResponse(item);
    }

    public async Task<ScheduledMaintenanceResponse> CreateAsync(CreateScheduledMaintenanceRequest request, CancellationToken ct = default)
    {
        var item = new ScheduledMaintenance
        {
            NomenclatureId = request.NomenclatureId,
            MaintenanceKindId = request.MaintenanceKindId,
            ScheduledAtOperatingHours = request.ScheduledAtOperatingHours,
            ScheduledDate = request.ScheduledDate,
            Notes = request.Notes,
        };
        _db.ScheduledMaintenances.Add(item);
        await _db.SaveChangesAsync(ct);
        return MapToResponse(item);
    }

    public async Task<ScheduledMaintenanceResponse?> UpdateAsync(int id, CreateScheduledMaintenanceRequest request, CancellationToken ct = default)
    {
        var item = await _db.ScheduledMaintenances.FindAsync(new object[] { id }, ct);
        if (item == null) return null;

        item.NomenclatureId = request.NomenclatureId;
        item.MaintenanceKindId = request.MaintenanceKindId;
        item.ScheduledAtOperatingHours = request.ScheduledAtOperatingHours;
        item.ScheduledDate = request.ScheduledDate;
        item.Notes = request.Notes;

        await _db.SaveChangesAsync(ct);
        return MapToResponse(item);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var item = await _db.ScheduledMaintenances.FindAsync(new object[] { id }, ct);
        if (item == null) return false;
        _db.ScheduledMaintenances.Remove(item);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    private static ScheduledMaintenanceResponse MapToResponse(ScheduledMaintenance m)
    {
        return new ScheduledMaintenanceResponse
        {
            Id = m.Id,
            NomenclatureId = m.NomenclatureId,
            MaintenanceKindId = m.MaintenanceKindId,
            ScheduledAtOperatingHours = m.ScheduledAtOperatingHours,
            ScheduledDate = m.ScheduledDate,
            Status = m.Status,
            StartedAt = m.StartedAt,
            CompletedAt = m.CompletedAt,
            OperatingHoursAtStart = m.OperatingHoursAtStart,
            Notes = m.Notes,
        };
    }
}
