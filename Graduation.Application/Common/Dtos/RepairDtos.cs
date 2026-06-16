using Graduation.Domain.Repairs;

namespace Graduation.Application.Common.Dtos;

public class UnplannedRepairResponse
{
    public int Id { get; set; }
    public int NomenclatureId { get; set; }
    public int? AffectedNomenclatureId { get; set; }
    public DateTimeOffset ReportedAt { get; set; }
    public string? ReportedByUserId { get; set; }
    public string FailureDescription { get; set; } = string.Empty;
    public FailureCategory Category { get; set; }
    public FailureSeverity Severity { get; set; }
    public int OperatingHoursAtFailure { get; set; }
    public RepairStatus Status { get; set; }
    public DateTimeOffset? DiagnosedAt { get; set; }
    public DateTimeOffset? RepairStartedAt { get; set; }
    public DateTimeOffset? RepairCompletedAt { get; set; }
    public double? DowntimeHours { get; set; }
    public string? ResolutionNotes { get; set; }
    public bool IsClientRequest { get; set; }
    public int? RequestedByClientId { get; set; }
}

public class CreateUnplannedRepairRequest
{
    public int NomenclatureId { get; set; }
    public int? AffectedNomenclatureId { get; set; }
    public DateTimeOffset ReportedAt { get; set; }
    public string? ReportedByUserId { get; set; }
    public string FailureDescription { get; set; } = string.Empty;
    public FailureCategory Category { get; set; }
    public FailureSeverity Severity { get; set; }
    public int OperatingHoursAtFailure { get; set; }
    public bool IsClientRequest { get; set; }
    public int? RequestedByClientId { get; set; }
}
