namespace Graduation.Application.Common.Dtos;

public class MaintenanceJournalEntryResponse
{
    public int Id { get; set; }
    public int NomenclatureId { get; set; }
    public int EntryNumber { get; set; }
    public DateTimeOffset EntryDateTime { get; set; }
    public string WorkDescription { get; set; } = string.Empty;
    public int? OperatingHoursAtEntry { get; set; }
    public bool ClearedForOperation { get; set; }
    public string? ClearanceNotes { get; set; }
    public string? PerformedByUserId { get; set; }
    public int? ScheduledMaintenanceId { get; set; }
    public int? UnplannedRepairId { get; set; }
}

public class CreateJournalEntryRequest
{
    public int NomenclatureId { get; set; }
    public DateTimeOffset EntryDateTime { get; set; }
    public string WorkDescription { get; set; } = string.Empty;
    public int? OperatingHoursAtEntry { get; set; }
    public bool ClearedForOperation { get; set; }
    public string? ClearanceNotes { get; set; }
    public string? PerformedByUserId { get; set; }
    public int? ScheduledMaintenanceId { get; set; }
    public int? UnplannedRepairId { get; set; }
}

public class PartReplacementResponse
{
    public int Id { get; set; }
    public int NomenclatureId { get; set; }
    public decimal Quantity { get; set; }
    public DateTimeOffset ReplacedAt { get; set; }
    public int? ScheduledMaintenanceId { get; set; }
    public int? UnplannedRepairId { get; set; }
}

public class CreatePartReplacementRequest
{
    public int NomenclatureId { get; set; }
    public decimal Quantity { get; set; }
    public DateTimeOffset ReplacedAt { get; set; }
    public int? ScheduledMaintenanceId { get; set; }
    public int? UnplannedRepairId { get; set; }
}
