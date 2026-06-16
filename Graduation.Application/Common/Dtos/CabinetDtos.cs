namespace Graduation.Application.Common.Dtos;

public class CabinetEquipmentResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string? SerialNumber { get; set; }
    public int? CurrentOperatingHours { get; set; }
    public int? ServiceLifeHours { get; set; }
}

public class CabinetRequestResponse
{
    public int Id { get; set; }
    public DateTimeOffset ReportedAt { get; set; }
    public string FailureDescription { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

public class CreateCabinetRequest
{
    public int NomenclatureId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Category { get; set; }
    public int Severity { get; set; }
    public int OperatingHoursAtFailure { get; set; }
}
