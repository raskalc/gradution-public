namespace Graduation.Domain.Repairs;

public enum RepairStatus
{
    /// <summary>Поломка зафиксирована.</summary>
    Reported = 1,

    /// <summary>Проведена диагностика.</summary>
    Diagnosed = 2,

    /// <summary>Ремонт выполняется.</summary>
    InProgress = 3,

    /// <summary>Ремонт завершён, станок введён в эксплуатацию.</summary>
    Completed = 4,

    /// <summary>Ремонт отложен (например, нет запчастей).</summary>
    Deferred = 5,
}
