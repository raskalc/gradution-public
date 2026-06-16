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
public class ScheduledMaintenancesController(IScheduledMaintenanceService scheduledMaintenanceService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<ScheduledMaintenanceResponse>>>> GetAll(CancellationToken ct)
    {
        var result = await scheduledMaintenanceService.GetAllAsync(ct);
        return Ok(ApiResponse<List<ScheduledMaintenanceResponse>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<ScheduledMaintenanceResponse>>> GetById(int id, CancellationToken ct)
    {
        var result = await scheduledMaintenanceService.GetByIdAsync(id, ct);
        return result == null
            ? NotFound(ApiResponse<ScheduledMaintenanceResponse>.Failure("Scheduled maintenance not found"))
            : Ok(ApiResponse<ScheduledMaintenanceResponse>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<ScheduledMaintenanceResponse>>> Create(
        [FromBody] CreateScheduledMaintenanceRequest request, CancellationToken ct)
    {
        var result = await scheduledMaintenanceService.CreateAsync(request, ct);
        return Ok(ApiResponse<ScheduledMaintenanceResponse>.Ok(result));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<ScheduledMaintenanceResponse>>> Update(
        int id, [FromBody] CreateScheduledMaintenanceRequest request, CancellationToken ct)
    {
        var result = await scheduledMaintenanceService.UpdateAsync(id, request, ct);
        return result == null
            ? NotFound(ApiResponse<ScheduledMaintenanceResponse>.Failure("Scheduled maintenance not found"))
            : Ok(ApiResponse<ScheduledMaintenanceResponse>.Ok(result));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id, CancellationToken ct)
    {
        var success = await scheduledMaintenanceService.DeleteAsync(id, ct);
        return success
            ? Ok(ApiResponse.Ok(message: "Scheduled maintenance deleted successfully"))
            : NotFound(ApiResponse.Failure("Scheduled maintenance not found"));
    }
}
