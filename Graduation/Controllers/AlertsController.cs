using Graduation.Application.Common.Dtos;
using Graduation.Application.Common.Interfaces.Services;
using Graduation.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Graduation.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class AlertsController(IAlertService alertService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<AlertResponse>>>> GetAlerts(CancellationToken ct)
    {
        var result = await alertService.GetAlertsAsync(ct);
        return Ok(ApiResponse<List<AlertResponse>>.Ok(result));
    }
}
