using System.Text.Json.Serialization;
using Graduation.Domain.Common;

namespace Graduation.Domain.Clients;

/// <summary>
/// Объект/площадка клиента (карьер, месторождение), на которой эксплуатируются станки.
/// Территориальная привязка: Регион → Город → Объект.
/// </summary>
public class Site : BaseEntity
{
    public required string Name { get; set; }
    public required string Region { get; set; }
    public required string City { get; set; }
    public string? Address { get; set; }

    public int ClientId { get; set; }
    [JsonIgnore] public Client? Client { get; set; }
}
