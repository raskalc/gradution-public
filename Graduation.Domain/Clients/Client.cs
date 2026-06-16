using Graduation.Domain.Common;

namespace Graduation.Domain.Clients;

/// <summary>
/// Предприятие-заказчик (горнодобывающее предприятие, карьер и т.п.),
/// владеющее буровыми станками и заказывающее сервисное обслуживание.
/// </summary>
public class Client : BaseEntity
{
    public required string Name { get; set; }
    public string? ContactPerson { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Notes { get; set; }

    public ICollection<Site> Sites { get; set; } = new List<Site>();
}
