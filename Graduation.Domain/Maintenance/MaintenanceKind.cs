using Graduation.Domain.Common;

namespace Graduation.Domain.Maintenance;

/// <summary>
/// Справочник видов планового обслуживания: периодичность, плановая длительность, состав бригады.
/// </summary>
public class MaintenanceKind : BaseEntity
{
    public MaintenanceKindCode Code { get; set; }
    public required string Name { get; set; }

    /// <summary>Периодичность в моточасах. 0 — ежесменное.</summary>
    public int IntervalHours { get; set; }

    /// <summary>Плановая трудоёмкость работ в человеко-часах (как указано в регламенте).</summary>
    public double EstimatedLaborHours { get; set; }

    /// <summary>Численность бригады.</summary>
    public int RequiredCrewSize { get; set; }
}
