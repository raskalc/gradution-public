using Graduation.Application.Common.Dtos;

namespace Graduation.Application.Common.Interfaces.Services;

public interface IUnplannedRepairService
{
    Task<List<UnplannedRepairResponse>> GetAllAsync(CancellationToken ct = default);
    Task<UnplannedRepairResponse?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<UnplannedRepairResponse> CreateAsync(CreateUnplannedRepairRequest request, CancellationToken ct = default);
    Task<UnplannedRepairResponse?> UpdateAsync(int id, CreateUnplannedRepairRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}

public interface IJournalEntryService
{
    Task<List<MaintenanceJournalEntryResponse>> GetAllAsync(int? nomenclatureId = null, CancellationToken ct = default);
    Task<MaintenanceJournalEntryResponse?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<MaintenanceJournalEntryResponse> CreateAsync(CreateJournalEntryRequest request, CancellationToken ct = default);
    Task<MaintenanceJournalEntryResponse?> UpdateAsync(int id, CreateJournalEntryRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}

public interface IPartReplacementService
{
    Task<List<PartReplacementResponse>> GetAllAsync(int? scheduledMaintenanceId = null, int? unplannedRepairId = null, CancellationToken ct = default);
    Task<PartReplacementResponse?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<PartReplacementResponse> CreateAsync(CreatePartReplacementRequest request, CancellationToken ct = default);
    Task<PartReplacementResponse?> UpdateAsync(int id, CreatePartReplacementRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
