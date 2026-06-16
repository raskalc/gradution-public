namespace Graduation.Application.Common.Dtos;

public class DashboardSummaryResponse
{
    public int TotalMachines { get; set; }
    public int ActiveMaintenance { get; set; }
    public int OpenRepairs { get; set; }
    public int TotalSales { get; set; }
}

public class OperatingHoursResponse
{
    public string Name { get; set; } = string.Empty;
    public string? SerialNumber { get; set; }
    public int? CurrentOperatingHours { get; set; }
    public int? ServiceLifeHours { get; set; }
}

public class BreakdownFrequencyResponse
{
    public string Category { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class MaintenanceTimelineResponse
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int Count { get; set; }
}

public class AlertResponse
{
    public int NomenclatureId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? SerialNumber { get; set; }
    public string MaintenanceKindName { get; set; } = string.Empty;
    public int CurrentOperatingHours { get; set; }
    public int NextDueAtHours { get; set; }
    public int HoursRemaining { get; set; }
}
