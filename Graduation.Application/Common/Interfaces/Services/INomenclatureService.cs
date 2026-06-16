using Graduation.Application.Common.Dtos;
using Graduation.Domain.Nomenclatures;

namespace Graduation.Application.Common.Interfaces.Services;

public interface INomenclatureService
{
    Task<List<NomenclatureResponse>> GetAllAsync(NomenclatureType? type = null, int? parentId = null, CancellationToken ct = default);
    Task<NomenclatureResponse?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<NomenclatureTreeResponse?> GetTreeAsync(int id, CancellationToken ct = default);
    Task<NomenclatureResponse> CreateAsync(CreateNomenclatureRequest request, CancellationToken ct = default);
    Task<NomenclatureResponse?> UpdateAsync(int id, CreateNomenclatureRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
