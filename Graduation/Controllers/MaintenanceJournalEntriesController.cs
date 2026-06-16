using Graduation.Application.Common.Constants;
using Graduation.Application.Common.Dtos;
using Graduation.Application.Common.Interfaces.Services;
using Graduation.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Graduation.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class MaintenanceJournalEntriesController(IJournalEntryService journalEntryService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<MaintenanceJournalEntryResponse>>>> GetAll(
        [FromQuery] int? nomenclatureId, CancellationToken ct)
    {
        var result = await journalEntryService.GetAllAsync(nomenclatureId, ct);
        return Ok(ApiResponse<List<MaintenanceJournalEntryResponse>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<MaintenanceJournalEntryResponse>>> GetById(int id, CancellationToken ct)
    {
        var result = await journalEntryService.GetByIdAsync(id, ct);
        return result == null
            ? NotFound(ApiResponse<MaintenanceJournalEntryResponse>.Failure("Journal entry not found"))
            : Ok(ApiResponse<MaintenanceJournalEntryResponse>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<MaintenanceJournalEntryResponse>>> Create(
        [FromBody] CreateJournalEntryRequest request, CancellationToken ct)
    {
        var result = await journalEntryService.CreateAsync(request, ct);
        return Ok(ApiResponse<MaintenanceJournalEntryResponse>.Ok(result));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<MaintenanceJournalEntryResponse>>> Update(
        int id, [FromBody] CreateJournalEntryRequest request, CancellationToken ct)
    {
        var result = await journalEntryService.UpdateAsync(id, request, ct);
        return result == null
            ? NotFound(ApiResponse<MaintenanceJournalEntryResponse>.Failure("Journal entry not found"))
            : Ok(ApiResponse<MaintenanceJournalEntryResponse>.Ok(result));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id, CancellationToken ct)
    {
        var success = await journalEntryService.DeleteAsync(id, ct);
        return success
            ? Ok(ApiResponse.Ok(message: "Journal entry deleted successfully"))
            : NotFound(ApiResponse.Failure("Journal entry not found"));
    }
}
