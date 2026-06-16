using Graduation.Application.Common.Dtos;
using Graduation.Application.Common.Interfaces;
using Graduation.Application.Common.Interfaces.Services;
using Graduation.Domain.Nomenclatures;
using Microsoft.EntityFrameworkCore;

namespace Graduation.Infrastructure.Services;

public class NomenclatureService : INomenclatureService
{
    private readonly IApplicationDbContext _db;

    public NomenclatureService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<NomenclatureResponse>> GetAllAsync(NomenclatureType? type = null, int? parentId = null, CancellationToken ct = default)
    {
        var query = _db.Nomenclatures.AsNoTracking();
        if (type is not null)
            query = query.Where(x => x.Type == type);
        if (parentId is not null)
            query = query.Where(x => x.ParentNomenclatureId == parentId);
        var items = await query.ToListAsync(ct);
        return items.Select(MapToResponse).ToList();
    }

    public async Task<NomenclatureResponse?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var item = await _db.Nomenclatures
            .AsNoTracking()
            .Include(x => x.Children)
            .Include(x => x.Documents)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        return item == null ? null : MapToResponse(item);
    }

    public async Task<NomenclatureTreeResponse?> GetTreeAsync(int id, CancellationToken ct = default)
    {
        var all = await _db.Nomenclatures.AsNoTracking().ToListAsync(ct);
        var root = all.FirstOrDefault(x => x.Id == id);
        if (root == null) return null;
        return BuildTree(root, all);
    }

    public async Task<NomenclatureResponse> CreateAsync(CreateNomenclatureRequest request, CancellationToken ct = default)
    {
        var item = new Nomenclature
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            SerialNumber = request.SerialNumber,
            Type = request.Type,
            ParentNomenclatureId = request.ParentNomenclatureId,
            CurrentOperatingHours = request.CurrentOperatingHours,
            ServiceLifeHours = request.ServiceLifeHours,
            CommissionedOn = request.CommissionedOn,
            ClientId = request.ClientId,
            SiteId = request.SiteId,
        };
        _db.Nomenclatures.Add(item);
        await _db.SaveChangesAsync(ct);
        return MapToResponse(item);
    }

    public async Task<NomenclatureResponse?> UpdateAsync(int id, CreateNomenclatureRequest request, CancellationToken ct = default)
    {
        var item = await _db.Nomenclatures.FindAsync(new object[] { id }, ct);
        if (item == null) return null;

        item.Name = request.Name;
        item.Description = request.Description;
        item.Price = request.Price;
        item.SerialNumber = request.SerialNumber;
        item.Type = request.Type;
        item.ParentNomenclatureId = request.ParentNomenclatureId;
        item.CurrentOperatingHours = request.CurrentOperatingHours;
        item.ServiceLifeHours = request.ServiceLifeHours;
        item.CommissionedOn = request.CommissionedOn;
        item.ClientId = request.ClientId;
        item.SiteId = request.SiteId;

        await _db.SaveChangesAsync(ct);
        return MapToResponse(item);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var item = await _db.Nomenclatures.FindAsync(new object[] { id }, ct);
        if (item == null) return false;
        _db.Nomenclatures.Remove(item);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    private static NomenclatureResponse MapToResponse(Nomenclature n)
    {
        return new NomenclatureResponse
        {
            Id = n.Id,
            Name = n.Name,
            Description = n.Description,
            Price = n.Price,
            SerialNumber = n.SerialNumber,
            Type = n.Type,
            ParentNomenclatureId = n.ParentNomenclatureId,
            CurrentOperatingHours = n.CurrentOperatingHours,
            ServiceLifeHours = n.ServiceLifeHours,
            CommissionedOn = n.CommissionedOn,
            ClientId = n.ClientId,
            SiteId = n.SiteId,
            Children = n.Children?.Select(c => new NomenclatureBriefResponse
            {
                Id = c.Id,
                Name = c.Name,
                Type = c.Type,
                SerialNumber = c.SerialNumber,
                Price = c.Price,
            }).ToList() ?? new List<NomenclatureBriefResponse>(),
            Documents = n.Documents?.Select(d => new NomenclatureDocumentResponse
            {
                Id = d.Id,
                NomenclatureId = d.NomenclatureId,
                FileName = d.FileName,
                FilePath = d.FilePath,
                Description = d.Description,
            }).ToList() ?? new List<NomenclatureDocumentResponse>(),
        };
    }

    private static NomenclatureTreeResponse BuildTree(Nomenclature root, List<Nomenclature> all)
    {
        var children = all.Where(x => x.ParentNomenclatureId == root.Id)
            .Select(c => BuildTree(c, all)).ToList();
        return new NomenclatureTreeResponse
        {
            Id = root.Id,
            Name = root.Name,
            Type = root.Type,
            SerialNumber = root.SerialNumber,
            Price = root.Price,
            Children = children,
        };
    }
}
