using System.Text.Json.Serialization;
using Graduation.Domain.Common;
using Graduation.Domain.Maintenance;
using Graduation.Domain.Nomenclatures;
using Graduation.Domain.Repairs;

namespace Graduation.Domain.Parts;

public class PartReplacement : BaseEntity
{
    public int NomenclatureId { get; set; }
    [JsonIgnore] public Nomenclature? Nomenclature { get; set; }

    public decimal Quantity { get; set; }
    public DateTimeOffset ReplacedAt { get; set; }

    public int? ScheduledMaintenanceId { get; set; }
    [JsonIgnore] public ScheduledMaintenance? ScheduledMaintenance { get; set; }

    public int? UnplannedRepairId { get; set; }
    [JsonIgnore] public UnplannedRepair? UnplannedRepair { get; set; }
}
