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
public class SitesController(ISiteService siteService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<SiteResponse>>>> GetAll([FromQuery] int? clientId, CancellationToken ct)
    {
        var result = await siteService.GetAllAsync(clientId, ct);
        return Ok(ApiResponse<List<SiteResponse>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<SiteResponse>>> GetById(int id, CancellationToken ct)
    {
        var result = await siteService.GetByIdAsync(id, ct);
        return result == null
            ? NotFound(ApiResponse<SiteResponse>.Failure("Site not found"))
            : Ok(ApiResponse<SiteResponse>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<SiteResponse>>> Create([FromBody] CreateSiteRequest request, CancellationToken ct)
    {
        var result = await siteService.CreateAsync(request, ct);
        return Ok(ApiResponse<SiteResponse>.Ok(result));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<SiteResponse>>> Update(int id, [FromBody] CreateSiteRequest request, CancellationToken ct)
    {
        var result = await siteService.UpdateAsync(id, request, ct);
        return result == null
            ? NotFound(ApiResponse<SiteResponse>.Failure("Site not found"))
            : Ok(ApiResponse<SiteResponse>.Ok(result));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id, CancellationToken ct)
    {
        var success = await siteService.DeleteAsync(id, ct);
        return success
            ? Ok(ApiResponse.Ok(message: "Site deleted successfully"))
            : NotFound(ApiResponse.Failure("Site not found"));
    }
}
