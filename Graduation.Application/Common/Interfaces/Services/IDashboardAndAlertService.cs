using Graduation.Application.Common.Dtos;

namespace Graduation.Application.Common.Interfaces.Services;

public interface IDashboardService
{
    Task<DashboardSummaryResponse> GetSummaryAsync(CancellationToken ct = default);
    Task<List<OperatingHoursResponse>> GetOperatingHoursAsync(CancellationToken ct = default);
    Task<List<BreakdownFrequencyResponse>> GetBreakdownFrequencyAsync(CancellationToken ct = default);
    Task<List<MaintenanceTimelineResponse>> GetMaintenanceTimelineAsync(int months = 6, CancellationToken ct = default);
}

public interface IAlertService
{
    Task<List<AlertResponse>> GetAlertsAsync(CancellationToken ct = default);
}
