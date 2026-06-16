using Graduation.Domain.Nomenclatures;

namespace Graduation.Application.Common.Dtos;

public class NomenclatureResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? Price { get; set; }
    public string? SerialNumber { get; set; }
    public NomenclatureType Type { get; set; }
    public int? ParentNomenclatureId { get; set; }
    public int? CurrentOperatingHours { get; set; }
    public int? ServiceLifeHours { get; set; }
    public DateOnly? CommissionedOn { get; set; }
    public int? ClientId { get; set; }
    public int? SiteId { get; set; }
    public List<NomenclatureBriefResponse> Children { get; set; } = new();
    public List<NomenclatureDocumentResponse> Documents { get; set; } = new();
}

public class NomenclatureBriefResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public NomenclatureType Type { get; set; }
    public string? SerialNumber { get; set; }
    public decimal? Price { get; set; }
}

public class NomenclatureDocumentResponse
{
    public int Id { get; set; }
    public int NomenclatureId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class NomenclatureTreeResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public NomenclatureType Type { get; set; }
    public string? SerialNumber { get; set; }
    public decimal? Price { get; set; }
    public List<NomenclatureTreeResponse> Children { get; set; } = new();
}

public class CreateNomenclatureRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? Price { get; set; }
    public string? SerialNumber { get; set; }
    public NomenclatureType Type { get; set; }
    public int? ParentNomenclatureId { get; set; }
    public int? CurrentOperatingHours { get; set; }
    public int? ServiceLifeHours { get; set; }
    public DateOnly? CommissionedOn { get; set; }
    public int? ClientId { get; set; }
    public int? SiteId { get; set; }
}
