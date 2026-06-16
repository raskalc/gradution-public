namespace Graduation.Application.Common.Dtos;

public class ReportNomenclatureHistoryResponse
{
    public NomenclatureBriefResponse Nomenclature { get; set; } = new();
    public List<ScheduledMaintenanceResponse> ScheduledMaintenances { get; set; } = new();
    public List<UnplannedRepairResponse> UnplannedRepairs { get; set; } = new();
    public List<MaintenanceJournalEntryResponse> JournalEntries { get; set; } = new();
}

public class ReportUpcomingMaintenanceResponse
{
    public int NomenclatureId { get; set; }
    public int? ClientId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? SerialNumber { get; set; }
    public string MaintenanceKindName { get; set; } = string.Empty;
    public int CurrentOperatingHours { get; set; }
    public int NextDueAtHours { get; set; }
    public int HoursRemaining { get; set; }
}

public class ReportClientSummaryResponse
{
    public ClientBriefResponse Client { get; set; } = new();
    public List<ClientEquipmentResponse> Equipment { get; set; } = new();
}

public class ClientBriefResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
}

public class ClientEquipmentResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? SerialNumber { get; set; }
    public int? CurrentOperatingHours { get; set; }
    public string Type { get; set; } = string.Empty;
    public LastWorkResponse? LastWork { get; set; }
}

public class LastWorkResponse
{
    public DateTimeOffset EntryDateTime { get; set; }
    public string WorkDescription { get; set; } = string.Empty;
}

public class ReportPartsConsumptionResponse
{
    public string PartName { get; set; } = string.Empty;
    public decimal TotalQuantity { get; set; }
    public int ReplacementCount { get; set; }
}
