using Graduation.Domain.Maintenance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Graduation.Infrastructure.Persistence.Configurations;

public class MaintenanceKindConfiguration : IEntityTypeConfiguration<MaintenanceKind>
{
    public void Configure(EntityTypeBuilder<MaintenanceKind> builder)
    {
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();

        // Сид-данные взяты из регламента СБШ-250МНА-32 (трудоёмкость в человеко-часах).
        builder.HasData(
            new MaintenanceKind
            {
                Id = 1,
                Code = MaintenanceKindCode.ShiftDaily,
                Name = "Ежесменное обслуживание (ЕО)",
                IntervalHours = 0,
                EstimatedLaborHours = 0,
                RequiredCrewSize = 1,
            },
            new MaintenanceKind
            {
                Id = 2,
                Code = MaintenanceKindCode.TO1,
                Name = "ТО-1",
                IntervalHours = 250,
                EstimatedLaborHours = 4,
                RequiredCrewSize = 2,
            },
            new MaintenanceKind
            {
                Id = 3,
                Code = MaintenanceKindCode.TO2,
                Name = "ТО-2",
                IntervalHours = 500,
                EstimatedLaborHours = 6,
                RequiredCrewSize = 2,
            },
            new MaintenanceKind
            {
                Id = 4,
                Code = MaintenanceKindCode.TO3,
                Name = "ТО-3",
                IntervalHours = 2000,
                EstimatedLaborHours = 8,
                RequiredCrewSize = 2,
            },
            new MaintenanceKind
            {
                Id = 5,
                Code = MaintenanceKindCode.TR1,
                Name = "ТР-1",
                IntervalHours = 2500,
                EstimatedLaborHours = 32,
                RequiredCrewSize = 3,
            },
            new MaintenanceKind
            {
                Id = 6,
                Code = MaintenanceKindCode.TR2,
                Name = "ТР-2",
                IntervalHours = 5000,
                EstimatedLaborHours = 292,
                RequiredCrewSize = 4,
            },
            new MaintenanceKind
            {
                Id = 7,
                Code = MaintenanceKindCode.TR3,
                Name = "ТР-3",
                IntervalHours = 10000,
                EstimatedLaborHours = 288,
                RequiredCrewSize = 4,
            },
            new MaintenanceKind
            {
                Id = 8,
                Code = MaintenanceKindCode.CapitalRepair,
                Name = "Капитальный ремонт (КР)",
                IntervalHours = 20000,
                EstimatedLaborHours = 0,
                RequiredCrewSize = 0,
            }
        );
    }
}
