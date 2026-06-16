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
public class PartReplacementsController(IPartReplacementService partReplacementService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<PartReplacementResponse>>>> GetAll(
        [FromQuery] int? scheduledMaintenanceId,
        [FromQuery] int? unplannedRepairId,
        CancellationToken ct)
    {
        var result = await partReplacementService.GetAllAsync(scheduledMaintenanceId, unplannedRepairId, ct);
        return Ok(ApiResponse<List<PartReplacementResponse>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<PartReplacementResponse>>> GetById(int id, CancellationToken ct)
    {
        var result = await partReplacementService.GetByIdAsync(id, ct);
        return result == null
            ? NotFound(ApiResponse<PartReplacementResponse>.Failure("Part replacement not found"))
            : Ok(ApiResponse<PartReplacementResponse>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<PartReplacementResponse>>> Create(
        [FromBody] CreatePartReplacementRequest request, CancellationToken ct)
    {
        var result = await partReplacementService.CreateAsync(request, ct);
        return Ok(ApiResponse<PartReplacementResponse>.Ok(result));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<PartReplacementResponse>>> Update(
        int id, [FromBody] CreatePartReplacementRequest request, CancellationToken ct)
    {
        var result = await partReplacementService.UpdateAsync(id, request, ct);
        return result == null
            ? NotFound(ApiResponse<PartReplacementResponse>.Failure("Part replacement not found"))
            : Ok(ApiResponse<PartReplacementResponse>.Ok(result));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id, CancellationToken ct)
    {
        var success = await partReplacementService.DeleteAsync(id, ct);
        return success
            ? Ok(ApiResponse.Ok(message: "Part replacement deleted successfully"))
            : NotFound(ApiResponse.Failure("Part replacement not found"));
    }
}
