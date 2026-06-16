using Graduation.Domain.Maintenance;

namespace Graduation.Application.Common.Dtos;

public class MaintenanceKindResponse
{
    public int Id { get; set; }
    public MaintenanceKindCode Code { get; set; }
    public string Name { get; set; } = string.Empty;
    public int IntervalHours { get; set; }
    public double EstimatedLaborHours { get; set; }
    public int RequiredCrewSize { get; set; }
}

public class CreateMaintenanceKindRequest
{
    public MaintenanceKindCode Code { get; set; }
    public string Name { get; set; } = string.Empty;
    public int IntervalHours { get; set; }
    public double EstimatedLaborHours { get; set; }
    public int RequiredCrewSize { get; set; }
}

public class ScheduledMaintenanceResponse
{
    public int Id { get; set; }
    public int NomenclatureId { get; set; }
    public int MaintenanceKindId { get; set; }
    public int ScheduledAtOperatingHours { get; set; }
    public DateTimeOffset ScheduledDate { get; set; }
    public MaintenanceStatus Status { get; set; }
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public int? OperatingHoursAtStart { get; set; }
    public string? Notes { get; set; }
}

public class CreateScheduledMaintenanceRequest
{
    public int NomenclatureId { get; set; }
    public int MaintenanceKindId { get; set; }
    public int ScheduledAtOperatingHours { get; set; }
    public DateTimeOffset ScheduledDate { get; set; }
    public string? Notes { get; set; }
}
