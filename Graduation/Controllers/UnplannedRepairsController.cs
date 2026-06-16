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
public class UnplannedRepairsController(IUnplannedRepairService unplannedRepairService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<UnplannedRepairResponse>>>> GetAll(CancellationToken ct)
    {
        var result = await unplannedRepairService.GetAllAsync(ct);
        return Ok(ApiResponse<List<UnplannedRepairResponse>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<UnplannedRepairResponse>>> GetById(int id, CancellationToken ct)
    {
        var result = await unplannedRepairService.GetByIdAsync(id, ct);
        return result == null
            ? NotFound(ApiResponse<UnplannedRepairResponse>.Failure("Unplanned repair not found"))
            : Ok(ApiResponse<UnplannedRepairResponse>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<UnplannedRepairResponse>>> Create(
        [FromBody] CreateUnplannedRepairRequest request, CancellationToken ct)
    {
        var result = await unplannedRepairService.CreateAsync(request, ct);
        return Ok(ApiResponse<UnplannedRepairResponse>.Ok(result));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<UnplannedRepairResponse>>> Update(
        int id, [FromBody] CreateUnplannedRepairRequest request, CancellationToken ct)
    {
        var result = await unplannedRepairService.UpdateAsync(id, request, ct);
        return result == null
            ? NotFound(ApiResponse<UnplannedRepairResponse>.Failure("Unplanned repair not found"))
            : Ok(ApiResponse<UnplannedRepairResponse>.Ok(result));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id, CancellationToken ct)
    {
        var success = await unplannedRepairService.DeleteAsync(id, ct);
        return success
            ? Ok(ApiResponse.Ok(message: "Unplanned repair deleted successfully"))
            : NotFound(ApiResponse.Failure("Unplanned repair not found"));
    }
}
