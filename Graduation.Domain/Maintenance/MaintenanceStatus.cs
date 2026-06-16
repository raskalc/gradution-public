namespace Graduation.Domain.Maintenance;

public enum MaintenanceStatus
{
    /// <summary>Запланировано.</summary>
    Planned = 1,

    /// <summary>Выполняется.</summary>
    InProgress = 2,

    /// <summary>Завершено.</summary>
    Completed = 3,

    /// <summary>Отменено или перенесено.</summary>
    Cancelled = 4,
}
