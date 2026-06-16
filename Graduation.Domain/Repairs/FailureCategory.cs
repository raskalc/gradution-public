namespace Graduation.Domain.Repairs;

/// <summary>
/// Категория поломки. В регламенте СБШ-250МНА-32 признаки неисправности
/// группируются по системам — здесь мы фиксируем тот же принцип.
/// </summary>
public enum FailureCategory
{
    /// <summary>Механическая (трансмиссия, рабочие органы, металлоконструкции).</summary>
    Mechanical = 1,

    /// <summary>Электрическая (двигатели, шкаф управления, кабели).</summary>
    Electrical = 2,

    /// <summary>Гидравлическая (насосы, гидрозамки, цилиндры, шланги).</summary>
    Hydraulic = 3,

    /// <summary>Пневматическая (компрессорная установка, пневмомагистрали).</summary>
    Pneumatic = 4,

    /// <summary>Программная / система управления.</summary>
    Software = 5,

    Other = 99,
}
