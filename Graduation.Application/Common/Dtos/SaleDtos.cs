using Graduation.Domain.Sales;

namespace Graduation.Application.Common.Dtos;

public class SaleResponse
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public int? SiteId { get; set; }
    public DateTimeOffset SaleDate { get; set; }
    public SaleStatus Status { get; set; }
    public string? Notes { get; set; }
    public List<SaleItemResponse> Items { get; set; } = new();
}

public class SaleItemResponse
{
    public int Id { get; set; }
    public int SaleId { get; set; }
    public int NomenclatureId { get; set; }
    public string? SerialNumber { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsReplacement { get; set; }
}

public class CreateSaleRequest
{
    public int ClientId { get; set; }
    public int? SiteId { get; set; }
    public DateTimeOffset SaleDate { get; set; }
    public string? Notes { get; set; }
    public List<CreateSaleItemRequest> Items { get; set; } = new();
}

public class CreateSaleItemRequest
{
    public int NomenclatureId { get; set; }
    public string? SerialNumber { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsReplacement { get; set; }
}

public class UpdateSaleStatusRequest
{
    public SaleStatus Status { get; set; }
}
