using System.Text.Json.Serialization;
using Graduation.Domain.Common;
using Graduation.Domain.Nomenclatures;

namespace Graduation.Domain.Sales;

public class SaleItem : BaseEntity
{
    public int SaleId { get; set; }
    [JsonIgnore] public Sale? Sale { get; set; }

    public int NomenclatureId { get; set; }
    [JsonIgnore] public Nomenclature? Nomenclature { get; set; }

    public string? SerialNumber { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsReplacement { get; set; }
}
