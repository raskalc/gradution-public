using System.Text.Json.Serialization;
using Graduation.Domain.Common;
using Graduation.Domain.Nomenclatures;

namespace Graduation.Domain.Repairs;

public class UnplannedRepair : BaseEntity
{
    public int NomenclatureId { get; set; }
    [JsonIgnore] public Nomenclature? Nomenclature { get; set; }

    public int? AffectedNomenclatureId { get; set; }
    [JsonIgnore] public Nomenclature? AffectedNomenclature { get; set; }

    public DateTimeOffset ReportedAt { get; set; }

    public string? ReportedByUserId { get; set; }

    public required string FailureDescription { get; set; }

    public FailureCategory Category { get; set; }
    public FailureSeverity Severity { get; set; }

    public int OperatingHoursAtFailure { get; set; }

    public RepairStatus Status { get; set; } = RepairStatus.Reported;

    public DateTimeOffset? DiagnosedAt { get; set; }
    public DateTimeOffset? RepairStartedAt { get; set; }
    public DateTimeOffset? RepairCompletedAt { get; set; }

    public double? DowntimeHours { get; set; }

    public string? ResolutionNotes { get; set; }

    public bool IsClientRequest { get; set; }
    public int? RequestedByClientId { get; set; }
}
