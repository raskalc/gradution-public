using Graduation.Application.Common.Dtos;

namespace Graduation.Application.Common.Interfaces.Services;

public interface IClientService
{
    Task<List<ClientResponse>> GetAllAsync(CancellationToken ct = default);
    Task<ClientResponse?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ClientResponse> CreateAsync(CreateClientRequest request, CancellationToken ct = default);
    Task<ClientResponse?> UpdateAsync(int id, CreateClientRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}

public interface ISiteService
{
    Task<List<SiteResponse>> GetAllAsync(int? clientId = null, CancellationToken ct = default);
    Task<SiteResponse?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<SiteResponse> CreateAsync(CreateSiteRequest request, CancellationToken ct = default);
    Task<SiteResponse?> UpdateAsync(int id, CreateSiteRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
