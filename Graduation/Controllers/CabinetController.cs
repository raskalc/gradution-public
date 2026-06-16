using System.Security.Claims;
using Graduation.Application.Common.Constants;
using Graduation.Application.Common.Dtos;
using Graduation.Application.Common.Interfaces.Services;
using Graduation.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Graduation.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.Client)]
[Route("api/[controller]")]
public class CabinetController(ICabinetService cabinetService) : ControllerBase
{
    [HttpGet("equipment")]
    public async Task<ActionResult<ApiResponse<List<CabinetEquipmentResponse>>>> GetMyEquipment(CancellationToken ct)
    {
        var clientId = GetClientId();
        if (clientId is null) return Forbid();

        var result = await cabinetService.GetEquipmentAsync(clientId.Value, ct);
        return Ok(ApiResponse<List<CabinetEquipmentResponse>>.Ok(result));
    }

    [HttpGet("requests")]
    public async Task<ActionResult<ApiResponse<List<CabinetRequestResponse>>>> GetMyRequests(CancellationToken ct)
    {
        var clientId = GetClientId();
        if (clientId is null) return Forbid();

        var result = await cabinetService.GetRequestsAsync(clientId.Value, ct);
        return Ok(ApiResponse<List<CabinetRequestResponse>>.Ok(result));
    }

    [HttpPost("requests")]
    public async Task<ActionResult<ApiResponse<object>>> CreateRequest(
        [FromBody] CreateCabinetRequest request, CancellationToken ct)
    {
        var clientId = GetClientId();
        if (clientId is null) return Forbid();

        await cabinetService.CreateRequestAsync(clientId.Value, request, ct);
        return Ok(ApiResponse.Ok(message: "Request created successfully"));
    }

    private int? GetClientId()
    {
        var raw = User.FindFirstValue("ClientId");
        return raw is not null && int.TryParse(raw, out var id) ? id : null;
    }
}
