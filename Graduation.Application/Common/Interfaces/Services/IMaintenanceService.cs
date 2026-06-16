using Graduation.Application.Common.Dtos;

namespace Graduation.Application.Common.Interfaces.Services;

public interface IMaintenanceKindService
{
    Task<List<MaintenanceKindResponse>> GetAllAsync(CancellationToken ct = default);
    Task<MaintenanceKindResponse?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<MaintenanceKindResponse> CreateAsync(CreateMaintenanceKindRequest request, CancellationToken ct = default);
    Task<MaintenanceKindResponse?> UpdateAsync(int id, CreateMaintenanceKindRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}

public interface IScheduledMaintenanceService
{
    Task<List<ScheduledMaintenanceResponse>> GetAllAsync(CancellationToken ct = default);
    Task<ScheduledMaintenanceResponse?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ScheduledMaintenanceResponse> CreateAsync(CreateScheduledMaintenanceRequest request, CancellationToken ct = default);
    Task<ScheduledMaintenanceResponse?> UpdateAsync(int id, CreateScheduledMaintenanceRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
