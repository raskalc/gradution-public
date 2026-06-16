using Graduation.Application.Common.Dtos;

namespace Graduation.Application.Common.Interfaces.Services;

public interface ISaleService
{
    Task<List<SaleResponse>> GetAllAsync(int? clientId = null, CancellationToken ct = default);
    Task<SaleResponse?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<SaleResponse> CreateAsync(CreateSaleRequest request, CancellationToken ct = default);
    Task<SaleResponse?> UpdateStatusAsync(int id, UpdateSaleStatusRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
