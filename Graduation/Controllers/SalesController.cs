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
public class SalesController(ISaleService saleService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<SaleResponse>>>> GetAll(
        [FromQuery] int? clientId, CancellationToken ct)
    {
        var result = await saleService.GetAllAsync(clientId, ct);
        return Ok(ApiResponse<List<SaleResponse>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<SaleResponse>>> GetById(int id, CancellationToken ct)
    {
        var result = await saleService.GetByIdAsync(id, ct);
        return result == null
            ? NotFound(ApiResponse<SaleResponse>.Failure("Sale not found"))
            : Ok(ApiResponse<SaleResponse>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<SaleResponse>>> Create(
        [FromBody] CreateSaleRequest request, CancellationToken ct)
    {
        var result = await saleService.CreateAsync(request, ct);
        return Ok(ApiResponse<SaleResponse>.Ok(result));
    }

    [HttpPut("{id:int}/status")]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<SaleResponse>>> UpdateStatus(
        int id, [FromBody] UpdateSaleStatusRequest request, CancellationToken ct)
    {
        var result = await saleService.UpdateStatusAsync(id, request, ct);
        return result == null
            ? NotFound(ApiResponse<SaleResponse>.Failure("Sale not found"))
            : Ok(ApiResponse<SaleResponse>.Ok(result));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Administrator)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id, CancellationToken ct)
    {
        var success = await saleService.DeleteAsync(id, ct);
        return success
            ? Ok(ApiResponse.Ok(message: "Sale deleted successfully"))
            : NotFound(ApiResponse.Failure("Sale not found"));
    }
}
