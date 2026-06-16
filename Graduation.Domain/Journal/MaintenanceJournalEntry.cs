using System.Text.Json.Serialization;
using Graduation.Domain.Common;
using Graduation.Domain.Maintenance;
using Graduation.Domain.Nomenclatures;
using Graduation.Domain.Repairs;

namespace Graduation.Domain.Journal;

public class MaintenanceJournalEntry : BaseEntity
{
    public int NomenclatureId { get; set; }
    [JsonIgnore] public Nomenclature? Nomenclature { get; set; }

    public int EntryNumber { get; set; }

    public DateTimeOffset EntryDateTime { get; set; }

    public required string WorkDescription { get; set; }

    public int? OperatingHoursAtEntry { get; set; }

    public bool ClearedForOperation { get; set; }

    public string? ClearanceNotes { get; set; }

    public string? PerformedByUserId { get; set; }

    public int? ScheduledMaintenanceId { get; set; }
    [JsonIgnore] public ScheduledMaintenance? ScheduledMaintenance { get; set; }

    public int? UnplannedRepairId { get; set; }
    [JsonIgnore] public UnplannedRepair? UnplannedRepair { get; set; }
}
