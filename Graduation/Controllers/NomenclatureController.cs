using Graduation.Application.Common.Constants;
using Graduation.Application.Common.Dtos;
using Graduation.Application.Common.Interfaces.Services;
using Graduation.Domain.Common;
using Graduation.Domain.Nomenclatures;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Graduation.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class NomenclatureController(INomenclatureService nomenclatureService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<NomenclatureResponse>>>> GetAll(
        [FromQuery] NomenclatureType? type,
        [FromQuery] int? parentId,
        CancellationToken ct)
    {
        var result = await nomenclatureService.GetAllAsync(type, parentId, ct);
        return Ok(ApiResponse<List<NomenclatureResponse>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<NomenclatureResponse>>> GetById(int id, CancellationToken ct)
    {
        var result = await nomenclatureService.GetByIdAsync(id, ct);
        return result == null
            ? NotFound(ApiResponse<NomenclatureResponse>.Failure("Nomenclature not found"))
            : Ok(ApiResponse<NomenclatureResponse>.Ok(result));
    }

    [HttpGet("{id:int}/tree")]
    public async Task<ActionResult<ApiResponse<NomenclatureTreeResponse>>> GetTree(int id, CancellationToken ct)
    {
        var result = await nomenclatureService.GetTreeAsync(id, ct);
        return result == null
            ? NotFound(ApiResponse<NomenclatureTreeResponse>.Failure("Nomenclature not found"))
            : Ok(ApiResponse<NomenclatureTreeResponse>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<NomenclatureResponse>>> Create(
        [FromBody] CreateNomenclatureRequest request, CancellationToken ct)
    {
        var result = await nomenclatureService.CreateAsync(request, ct);
        return Ok(ApiResponse<NomenclatureResponse>.Ok(result));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<NomenclatureResponse>>> Update(
        int id, [FromBody] CreateNomenclatureRequest request, CancellationToken ct)
    {
        var result = await nomenclatureService.UpdateAsync(id, request, ct);
        return result == null
            ? NotFound(ApiResponse<NomenclatureResponse>.Failure("Nomenclature not found"))
            : Ok(ApiResponse<NomenclatureResponse>.Ok(result));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id, CancellationToken ct)
    {
        var success = await nomenclatureService.DeleteAsync(id, ct);
        return success
            ? Ok(ApiResponse.Ok(message: "Nomenclature deleted successfully"))
            : NotFound(ApiResponse.Failure("Nomenclature not found"));
    }
}
