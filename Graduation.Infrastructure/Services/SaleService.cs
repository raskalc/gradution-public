using Graduation.Application.Common.Dtos;
using Graduation.Application.Common.Interfaces;
using Graduation.Application.Common.Interfaces.Services;
using Graduation.Domain.Sales;
using Microsoft.EntityFrameworkCore;

namespace Graduation.Infrastructure.Services;

public class SaleService : ISaleService
{
    private readonly IApplicationDbContext _db;

    public SaleService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<SaleResponse>> GetAllAsync(int? clientId = null, CancellationToken ct = default)
    {
        var query = _db.Sales.Include(s => s.Items).AsNoTracking();
        if (clientId is not null)
            query = query.Where(x => x.ClientId == clientId);
        var list = await query.ToListAsync(ct);
        return list.OrderByDescending(x => x.SaleDate).Select(MapToResponse).ToList();
    }

    public async Task<SaleResponse?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var item = await _db.Sales.Include(s => s.Items)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        return item == null ? null : MapToResponse(item);
    }

    public async Task<SaleResponse> CreateAsync(CreateSaleRequest request, CancellationToken ct = default)
    {
        var client = await _db.Clients.FindAsync(new object[] { request.ClientId }, ct);
        if (client == null) throw new ArgumentException("Client not found");

        var siteId = request.SiteId is > 0 ? request.SiteId : null;

        var sale = new Sale
        {
            ClientId = request.ClientId,
            SiteId = siteId,
            SaleDate = request.SaleDate,
            Notes = request.Notes,
        };

        foreach (var li in request.Items)
        {
            sale.Items.Add(new SaleItem
            {
                NomenclatureId = li.NomenclatureId,
                SerialNumber = li.SerialNumber,
                Quantity = li.Quantity,
                UnitPrice = li.UnitPrice,
                IsReplacement = li.IsReplacement,
            });
        }

        _db.Sales.Add(sale);
        await _db.SaveChangesAsync(ct);
        return MapToResponse(sale);
    }

    public async Task<SaleResponse?> UpdateStatusAsync(int id, UpdateSaleStatusRequest request, CancellationToken ct = default)
    {
        var item = await _db.Sales.Include(s => s.Items).FirstOrDefaultAsync(x => x.Id == id, ct);
        if (item == null) return null;
        item.Status = request.Status;
        await _db.SaveChangesAsync(ct);
        return MapToResponse(item);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var item = await _db.Sales.Include(s => s.Items).FirstOrDefaultAsync(x => x.Id == id, ct);
        if (item == null) return false;
        _db.Sales.Remove(item);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    private static SaleResponse MapToResponse(Sale s)
    {
        return new SaleResponse
        {
            Id = s.Id,
            ClientId = s.ClientId,
            SiteId = s.SiteId,
            SaleDate = s.SaleDate,
            Status = s.Status,
            Notes = s.Notes,
            Items = s.Items.Select(i => new SaleItemResponse
            {
                Id = i.Id,
                SaleId = i.SaleId,
                NomenclatureId = i.NomenclatureId,
                SerialNumber = i.SerialNumber,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                IsReplacement = i.IsReplacement,
            }).ToList(),
        };
    }
}
