using Graduation.Domain.Maintenance;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Graduation.Infrastructure.Persistence.Seeding;

/// <summary>
/// Заполняет справочник видов ТО и ремонта по регламенту СБШ-250МНА-32.
/// </summary>
public static class MaintenanceKindSeeder
{
    private static readonly MaintenanceKind[] Kinds =
    [
        new()
        {
            Code = MaintenanceKindCode.ShiftDaily,
            Name = "Ежесменное обслуживание (ЕО)",
            IntervalHours = 0,
            EstimatedLaborHours = 2,
            RequiredCrewSize = 1,
        },
        new()
        {
            Code = MaintenanceKindCode.TO1,
            Name = "Техническое обслуживание ТО-1",
            IntervalHours = 250,
            EstimatedLaborHours = 8,
            RequiredCrewSize = 2,
        },
        new()
        {
            Code = MaintenanceKindCode.TO2,
            Name = "Техническое обслуживание ТО-2",
            IntervalHours = 500,
            EstimatedLaborHours = 12,
            RequiredCrewSize = 2,
        },
        new()
        {
            Code = MaintenanceKindCode.TO3,
            Name = "Техническое обслуживание ТО-3",
            IntervalHours = 2000,
            EstimatedLaborHours = 16,
            RequiredCrewSize = 2,
        },
        new()
        {
            Code = MaintenanceKindCode.TR1,
            Name = "Текущий ремонт ТР-1",
            IntervalHours = 2500,
            EstimatedLaborHours = 32,
            RequiredCrewSize = 3,
        },
        new()
        {
            Code = MaintenanceKindCode.TR2,
            Name = "Текущий ремонт ТР-2",
            IntervalHours = 5000,
            EstimatedLaborHours = 292,
            RequiredCrewSize = 4,
        },
        new()
        {
            Code = MaintenanceKindCode.TR3,
            Name = "Текущий ремонт ТР-3",
            IntervalHours = 10000,
            EstimatedLaborHours = 288,
            RequiredCrewSize = 4,
        },
        new()
        {
            Code = MaintenanceKindCode.CapitalRepair,
            Name = "Капитальный ремонт (КР)",
            IntervalHours = 20000,
            EstimatedLaborHours = 0,
            RequiredCrewSize = 0,
        },
    ];

    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var db = serviceProvider.GetRequiredService<ApplicationDbContext>();

        foreach (var kind in Kinds)
        {
            var exists = await db.MaintenanceKinds.AnyAsync(k => k.Code == kind.Code);
            if (!exists)
            {
                db.MaintenanceKinds.Add(new MaintenanceKind
                {
                    Code = kind.Code,
                    Name = kind.Name,
                    IntervalHours = kind.IntervalHours,
                    EstimatedLaborHours = kind.EstimatedLaborHours,
                    RequiredCrewSize = kind.RequiredCrewSize,
                });
            }
        }

        await db.SaveChangesAsync();
    }
}
