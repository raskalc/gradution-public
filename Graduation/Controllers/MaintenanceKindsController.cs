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
public class MaintenanceKindsController(IMaintenanceKindService maintenanceKindService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<MaintenanceKindResponse>>>> GetAll(CancellationToken ct)
    {
        var result = await maintenanceKindService.GetAllAsync(ct);
        return Ok(ApiResponse<List<MaintenanceKindResponse>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<MaintenanceKindResponse>>> GetById(int id, CancellationToken ct)
    {
        var result = await maintenanceKindService.GetByIdAsync(id, ct);
        return result == null
            ? NotFound(ApiResponse<MaintenanceKindResponse>.Failure("Maintenance kind not found"))
            : Ok(ApiResponse<MaintenanceKindResponse>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<MaintenanceKindResponse>>> Create(
        [FromBody] CreateMaintenanceKindRequest request, CancellationToken ct)
    {
        var result = await maintenanceKindService.CreateAsync(request, ct);
        return Ok(ApiResponse<MaintenanceKindResponse>.Ok(result));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<MaintenanceKindResponse>>> Update(
        int id, [FromBody] CreateMaintenanceKindRequest request, CancellationToken ct)
    {
        var result = await maintenanceKindService.UpdateAsync(id, request, ct);
        return result == null
            ? NotFound(ApiResponse<MaintenanceKindResponse>.Failure("Maintenance kind not found"))
            : Ok(ApiResponse<MaintenanceKindResponse>.Ok(result));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id, CancellationToken ct)
    {
        var success = await maintenanceKindService.DeleteAsync(id, ct);
        return success
            ? Ok(ApiResponse.Ok(message: "Maintenance kind deleted successfully"))
            : NotFound(ApiResponse.Failure("Maintenance kind not found"));
    }
}
