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
public class ClientsController(IClientService clientService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<ClientResponse>>>> GetAll(CancellationToken ct)
    {
        var result = await clientService.GetAllAsync(ct);
        return Ok(ApiResponse<List<ClientResponse>>.Ok(result));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<ClientResponse>>> GetById(int id, CancellationToken ct)
    {
        var result = await clientService.GetByIdAsync(id, ct);
        return result == null
            ? NotFound(ApiResponse<ClientResponse>.Failure("Client not found"))
            : Ok(ApiResponse<ClientResponse>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<ClientResponse>>> Create([FromBody] CreateClientRequest request, CancellationToken ct)
    {
        var result = await clientService.CreateAsync(request, ct);
        return Ok(ApiResponse<ClientResponse>.Ok(result));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<ClientResponse>>> Update(int id, [FromBody] CreateClientRequest request, CancellationToken ct)
    {
        var result = await clientService.UpdateAsync(id, request, ct);
        return result == null
            ? NotFound(ApiResponse<ClientResponse>.Failure("Client not found"))
            : Ok(ApiResponse<ClientResponse>.Ok(result));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = $"{Roles.Administrator},{Roles.ChiefTechnician}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id, CancellationToken ct)
    {
        var success = await clientService.DeleteAsync(id, ct);
        return success
            ? Ok(ApiResponse.Ok(message: "Client deleted successfully"))
            : NotFound(ApiResponse.Failure("Client not found"));
    }
}
