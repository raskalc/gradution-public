namespace Graduation.Application.Common.Constants;

public static class Roles
{
    public const string Administrator = nameof(Administrator);
    public const string ChiefTechnician = nameof(ChiefTechnician);
    public const string Client = nameof(Client);

    public static readonly string[] All =
    [
        Administrator,
        ChiefTechnician,
        Client,
    ];
}
