using Graduation.Application.Common.Dtos;
using Graduation.Application.Common.Interfaces;
using Graduation.Application.Common.Interfaces.Services;
using Graduation.Domain.Clients;
using Microsoft.EntityFrameworkCore;

namespace Graduation.Infrastructure.Services;

public class ClientService : IClientService
{
    private readonly IApplicationDbContext _db;

    public ClientService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<ClientResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var clients = await _db.Clients.AsNoTracking().ToListAsync(ct);
        return clients.Select(MapToResponse).ToList();
    }

    public async Task<ClientResponse?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var client = await _db.Clients.FindAsync(new object[] { id }, ct);
        return client == null ? null : MapToResponse(client);
    }

    public async Task<ClientResponse> CreateAsync(CreateClientRequest request, CancellationToken ct = default)
    {
        var client = new Client
        {
            Name = request.Name,
            ContactPerson = request.ContactPerson,
            Phone = request.Phone,
            Email = request.Email,
            Notes = request.Notes,
        };
        _db.Clients.Add(client);
        await _db.SaveChangesAsync(ct);
        return MapToResponse(client);
    }

    public async Task<ClientResponse?> UpdateAsync(int id, CreateClientRequest request, CancellationToken ct = default)
    {
        var client = await _db.Clients.FindAsync(new object[] { id }, ct);
        if (client == null) return null;

        client.Name = request.Name;
        client.ContactPerson = request.ContactPerson;
        client.Phone = request.Phone;
        client.Email = request.Email;
        client.Notes = request.Notes;

        await _db.SaveChangesAsync(ct);
        return MapToResponse(client);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var client = await _db.Clients.FindAsync(new object[] { id }, ct);
        if (client == null) return false;
        _db.Clients.Remove(client);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    private static ClientResponse MapToResponse(Client c)
    {
        return new ClientResponse
        {
            Id = c.Id,
            Name = c.Name,
            ContactPerson = c.ContactPerson,
            Phone = c.Phone,
            Email = c.Email,
            Notes = c.Notes,
        };
    }
}

public class SiteService : ISiteService
{
    private readonly IApplicationDbContext _db;

    public SiteService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<SiteResponse>> GetAllAsync(int? clientId = null, CancellationToken ct = default)
    {
        var query = _db.Sites.AsNoTracking();
        if (clientId is not null)
            query = query.Where(x => x.ClientId == clientId);
        var sites = await query.ToListAsync(ct);
        return sites.Select(MapToResponse).ToList();
    }

    public async Task<SiteResponse?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var site = await _db.Sites.FindAsync(new object[] { id }, ct);
        return site == null ? null : MapToResponse(site);
    }

    public async Task<SiteResponse> CreateAsync(CreateSiteRequest request, CancellationToken ct = default)
    {
        var site = new Site
        {
            Name = request.Name,
            Region = request.Region,
            City = request.City,
            Address = request.Address,
            ClientId = request.ClientId,
        };
        _db.Sites.Add(site);
        await _db.SaveChangesAsync(ct);
        return MapToResponse(site);
    }

    public async Task<SiteResponse?> UpdateAsync(int id, CreateSiteRequest request, CancellationToken ct = default)
    {
        var site = await _db.Sites.FindAsync(new object[] { id }, ct);
        if (site == null) return null;

        site.Name = request.Name;
        site.Region = request.Region;
        site.City = request.City;
        site.Address = request.Address;
        site.ClientId = request.ClientId;

        await _db.SaveChangesAsync(ct);
        return MapToResponse(site);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var site = await _db.Sites.FindAsync(new object[] { id }, ct);
        if (site == null) return false;
        _db.Sites.Remove(site);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    private static SiteResponse MapToResponse(Site s)
    {
        return new SiteResponse
        {
            Id = s.Id,
            Name = s.Name,
            Region = s.Region,
            City = s.City,
            Address = s.Address,
            ClientId = s.ClientId,
        };
    }
}
