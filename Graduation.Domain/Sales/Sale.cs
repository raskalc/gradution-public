using System.Text.Json.Serialization;
using Graduation.Domain.Clients;
using Graduation.Domain.Common;

namespace Graduation.Domain.Sales;

public class Sale : BaseEntity
{
    public int ClientId { get; set; }
    [JsonIgnore] public Client? Client { get; set; }

    public int? SiteId { get; set; }
    [JsonIgnore] public Site? Site { get; set; }

    public DateTimeOffset SaleDate { get; set; }
    public SaleStatus Status { get; set; } = SaleStatus.Draft;
    public string? Notes { get; set; }

    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
}
