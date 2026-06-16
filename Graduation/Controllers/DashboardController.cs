using Graduation.Application.Common.Dtos;
using Graduation.Application.Common.Interfaces.Services;
using Graduation.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Graduation.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class DashboardController(IDashboardService dashboardService) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<ActionResult<ApiResponse<DashboardSummaryResponse>>> GetSummary(CancellationToken ct)
    {
        var result = await dashboardService.GetSummaryAsync(ct);
        return Ok(ApiResponse<DashboardSummaryResponse>.Ok(result));
    }

    [HttpGet("operating-hours")]
    public async Task<ActionResult<ApiResponse<List<OperatingHoursResponse>>>> GetOperatingHours(CancellationToken ct)
    {
        var result = await dashboardService.GetOperatingHoursAsync(ct);
        return Ok(ApiResponse<List<OperatingHoursResponse>>.Ok(result));
    }

    [HttpGet("breakdown-frequency")]
    public async Task<ActionResult<ApiResponse<List<BreakdownFrequencyResponse>>>> GetBreakdownFrequency(CancellationToken ct)
    {
        var result = await dashboardService.GetBreakdownFrequencyAsync(ct);
        return Ok(ApiResponse<List<BreakdownFrequencyResponse>>.Ok(result));
    }

    [HttpGet("maintenance-timeline")]
    public async Task<ActionResult<ApiResponse<List<MaintenanceTimelineResponse>>>> GetMaintenanceTimeline(
        [FromQuery] int months = 6, CancellationToken ct = default)
    {
        var result = await dashboardService.GetMaintenanceTimelineAsync(months, ct);
        return Ok(ApiResponse<List<MaintenanceTimelineResponse>>.Ok(result));
    }
}
