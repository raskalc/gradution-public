namespace Graduation.Domain.Maintenance;

/// <summary>
/// Виды планового обслуживания и ремонта по системе ППР для СБШ-250МНА-32.
/// </summary>
public enum MaintenanceKindCode
{
    /// <summary>Ежесменное обслуживание (ЕО).</summary>
    ShiftDaily = 1,

    /// <summary>ТО-1 — каждые 250 моточасов.</summary>
    TO1 = 2,

    /// <summary>ТО-2 — каждые 500 моточасов.</summary>
    TO2 = 3,

    /// <summary>ТО-3 — каждые 2000 моточасов.</summary>
    TO3 = 4,

    /// <summary>ТР-1 — каждые 2500 моточасов.</summary>
    TR1 = 5,

    /// <summary>ТР-2 — каждые 5000 моточасов.</summary>
    TR2 = 6,

    /// <summary>ТР-3 — каждые 10000 моточасов.</summary>
    TR3 = 7,

    /// <summary>Капитальный ремонт — на 20000 моточасов.</summary>
    CapitalRepair = 8,
}
