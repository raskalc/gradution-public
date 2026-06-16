using System.Text.Json.Serialization;
using Graduation.Domain.Common;
using Graduation.Domain.Nomenclatures;

namespace Graduation.Domain.Maintenance;

public class ScheduledMaintenance : BaseEntity
{
    public int NomenclatureId { get; set; }
    [JsonIgnore] public Nomenclature? Nomenclature { get; set; }

    public int MaintenanceKindId { get; set; }
    [JsonIgnore] public MaintenanceKind? MaintenanceKind { get; set; }

    public int ScheduledAtOperatingHours { get; set; }

    public DateTimeOffset ScheduledDate { get; set; }

    public MaintenanceStatus Status { get; set; } = MaintenanceStatus.Planned;

    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }

    public int? OperatingHoursAtStart { get; set; }

    public string? Notes { get; set; }
}
