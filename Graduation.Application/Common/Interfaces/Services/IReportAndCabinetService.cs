using Graduation.Application.Common.Dtos;

namespace Graduation.Application.Common.Interfaces.Services;

public interface IReportService
{
    Task<ReportNomenclatureHistoryResponse?> GetNomenclatureHistoryAsync(int nomenclatureId, DateTimeOffset? from, DateTimeOffset? to, CancellationToken ct = default);
    Task<List<ReportUpcomingMaintenanceResponse>> GetUpcomingMaintenanceAsync(CancellationToken ct = default);
    Task<ReportClientSummaryResponse?> GetClientSummaryAsync(int clientId, CancellationToken ct = default);
    Task<List<ReportPartsConsumptionResponse>> GetPartsConsumptionAsync(DateTimeOffset? from, DateTimeOffset? to, int? nomenclatureId, int? clientId = null, CancellationToken ct = default);
}

public interface ICabinetService
{
    Task<List<CabinetEquipmentResponse>> GetEquipmentAsync(int clientId, CancellationToken ct = default);
    Task<List<CabinetRequestResponse>> GetRequestsAsync(int clientId, CancellationToken ct = default);
    Task CreateRequestAsync(int clientId, CreateCabinetRequest request, CancellationToken ct = default);
}
