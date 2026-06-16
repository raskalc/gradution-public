using System.Text.Json.Serialization;
using Graduation.Domain.Clients;
using Graduation.Domain.Common;

namespace Graduation.Domain.Nomenclatures;

public class Nomenclature : BaseEntity
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public decimal? Price { get; set; }
    public string? SerialNumber { get; set; }
    public NomenclatureType Type { get; set; }

    public int? ParentNomenclatureId { get; set; }
    [JsonIgnore] public Nomenclature? ParentNomenclature { get; set; }
    public ICollection<Nomenclature> Children { get; set; } = new List<Nomenclature>();

    public int? CurrentOperatingHours { get; set; }
    public int? ServiceLifeHours { get; set; }
    public DateOnly? CommissionedOn { get; set; }

    public int? ClientId { get; set; }
    [JsonIgnore] public Client? Client { get; set; }

    public int? SiteId { get; set; }
    [JsonIgnore] public Site? Site { get; set; }

    public ICollection<NomenclatureDocument> Documents { get; set; } = new List<NomenclatureDocument>();
}
