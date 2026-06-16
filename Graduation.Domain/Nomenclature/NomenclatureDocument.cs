using System.Text.Json.Serialization;
using Graduation.Domain.Common;

namespace Graduation.Domain.Nomenclatures;

public class NomenclatureDocument : BaseEntity
{
    public int NomenclatureId { get; set; }
    [JsonIgnore] public Nomenclature? Nomenclature { get; set; }
    public required string FileName { get; set; }
    public required string FilePath { get; set; }
    public string? Description { get; set; }
}
