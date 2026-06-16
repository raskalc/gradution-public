using Graduation.Application.Common.Dtos;
using Graduation.Application.Common.Interfaces.Services;
using Graduation.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Graduation.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ReportsController(IReportService reportService) : ControllerBase
{
    [HttpGet("nomenclature-history")]
    public async Task<ActionResult<ApiResponse<ReportNomenclatureHistoryResponse>>> NomenclatureHistory(
        [FromQuery] int nomenclatureId,
        [FromQuery] DateTimeOffset? from,
        [FromQuery] DateTimeOffset? to,
        CancellationToken ct)
    {
        var result = await reportService.GetNomenclatureHistoryAsync(nomenclatureId, from, to, ct);
        return result == null
            ? NotFound(ApiResponse<ReportNomenclatureHistoryResponse>.Failure("Nomenclature not found"))
            : Ok(ApiResponse<ReportNomenclatureHistoryResponse>.Ok(result));
    }

    [HttpGet("upcoming-maintenance")]
    public async Task<ActionResult<ApiResponse<List<ReportUpcomingMaintenanceResponse>>>> UpcomingMaintenance(CancellationToken ct)
    {
        var result = await reportService.GetUpcomingMaintenanceAsync(ct);
        return Ok(ApiResponse<List<ReportUpcomingMaintenanceResponse>>.Ok(result));
    }

    [HttpGet("client-summary")]
    public async Task<ActionResult<ApiResponse<ReportClientSummaryResponse>>> ClientSummary([FromQuery] int clientId, CancellationToken ct)
    {
        var result = await reportService.GetClientSummaryAsync(clientId, ct);
        return result == null
            ? NotFound(ApiResponse<ReportClientSummaryResponse>.Failure("Client not found"))
            : Ok(ApiResponse<ReportClientSummaryResponse>.Ok(result));
    }

    [HttpGet("parts-consumption")]
    public async Task<ActionResult<ApiResponse<List<ReportPartsConsumptionResponse>>>> PartsConsumption(
        [FromQuery] DateTimeOffset? from,
        [FromQuery] DateTimeOffset? to,
        [FromQuery] int? nomenclatureId,
        [FromQuery] int? clientId,
        CancellationToken ct)
    {
        var result = await reportService.GetPartsConsumptionAsync(from, to, nomenclatureId, clientId, ct);
        return Ok(ApiResponse<List<ReportPartsConsumptionResponse>>.Ok(result));
    }
}
