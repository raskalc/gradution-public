using Graduation.Application.Common.Constants;
using Graduation.Domain.Clients;
using Graduation.Domain.Journal;
using Graduation.Domain.Maintenance;
using Graduation.Domain.Nomenclatures;
using Graduation.Domain.Parts;
using Graduation.Domain.Repairs;
using Graduation.Domain.Sales;
using Graduation.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Graduation.Infrastructure.Persistence.Seeding;

/// <summary>
/// Наполняет БД реалистичными тестовыми данными для разработки и демонстрации.
/// Запускается только если клиенты ещё не созданы (идемпотентен).
/// </summary>
public static class TestDataSeeder
{
    private const string ClientUserEmail = "client@graduation.local";
    private const string ClientUserPassword = "Client123!";

    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var db = serviceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        if (await db.Clients.AnyAsync()) return;

        // ── Clients ──────────────────────────────────────────────────────────
        var uralKaryer = new Client
        {
            Name = "ООО \"Уральский карьер\"",
            ContactPerson = "Иванов Дмитрий Сергеевич",
            Phone = "+7 (343) 271-54-10",
            Email = "ivanov@uralkaryer.ru",
            Notes = "Основной клиент. Два карьера на Урале.",
        };
        var sibirskie = new Client
        {
            Name = "АО \"Сибирские разработки\"",
            ContactPerson = "Петрова Анна Николаевна",
            Phone = "+7 (391) 245-88-32",
            Email = "petrova@sibrnd.ru",
        };
        db.Clients.AddRange(uralKaryer, sibirskie);
        await db.SaveChangesAsync();

        // ── Sites ─────────────────────────────────────────────────────────────
        var siteKork = new Site { Name = "Коркинский угольный разрез", Region = "Челябинская область", City = "Коркино", Address = "г. Коркино, промзона №1", ClientId = uralKaryer.Id };
        var siteVolch = new Site { Name = "Волчанский разрез", Region = "Свердловская область", City = "Волчанск", ClientId = uralKaryer.Id };
        var siteNazar = new Site { Name = "Назаровский разрез", Region = "Красноярский край", City = "Назарово", Address = "Назаровский р-н, разрез №3", ClientId = sibirskie.Id };
        db.Sites.AddRange(siteKork, siteVolch, siteNazar);
        await db.SaveChangesAsync();

        // ── Nomenclature — machines ───────────────────────────────────────────
        var m1 = new Nomenclature
        {
            Name = "СБШ-250МНА-32 №001",
            SerialNumber = "SBSh-001-2019",
            Type = NomenclatureType.Machine,
            Description = "Станок буровой шарошечный, введён в эксплуатацию 2019 г.",
            CurrentOperatingHours = 3250,
            ServiceLifeHours = 20000,
            CommissionedOn = new DateOnly(2019, 4, 15),
            ClientId = uralKaryer.Id,
            SiteId = siteKork.Id,
            Price = 45_000_000,
        };
        var m2 = new Nomenclature
        {
            Name = "СБШ-250МНА-32 №002",
            SerialNumber = "SBSh-002-2017",
            Type = NomenclatureType.Machine,
            Description = "Станок буровой шарошечный, введён в эксплуатацию 2017 г.",
            CurrentOperatingHours = 5800,
            ServiceLifeHours = 20000,
            CommissionedOn = new DateOnly(2017, 9, 1),
            ClientId = uralKaryer.Id,
            SiteId = siteVolch.Id,
            Price = 43_500_000,
        };
        var m3 = new Nomenclature
        {
            Name = "СБШ-250МНА-32 №003",
            SerialNumber = "SBSh-003-2022",
            Type = NomenclatureType.Machine,
            Description = "Новый станок, введён в эксплуатацию 2022 г.",
            CurrentOperatingHours = 1100,
            ServiceLifeHours = 20000,
            CommissionedOn = new DateOnly(2022, 6, 20),
            ClientId = sibirskie.Id,
            SiteId = siteNazar.Id,
            Price = 47_200_000,
        };
        db.Nomenclatures.AddRange(m1, m2, m3);
        await db.SaveChangesAsync();

        // ── Nomenclature — assemblies & consumables (children of m1) ─────────
        var asmHead = new Nomenclature
        {
            Name = "Буровая головка Ø250",
            Type = NomenclatureType.Assembly,
            ParentNomenclatureId = m1.Id,
            Price = 320_000,
            ServiceLifeHours = 5000,
            CurrentOperatingHours = 3250,
        };
        var asmPump = new Nomenclature
        {
            Name = "Насос гидравлический НШ-100А",
            Type = NomenclatureType.Assembly,
            ParentNomenclatureId = m1.Id,
            Price = 185_000,
            ServiceLifeHours = 8000,
            CurrentOperatingHours = 3250,
        };
        var partBit = new Nomenclature
        {
            Name = "Долото буровое шарошечное Ø250",
            SerialNumber = null,
            Type = NomenclatureType.Consumable,
            Price = 28_500,
        };
        var partOil = new Nomenclature
        {
            Name = "Масло гидравлическое ГМ-46 (20 л)",
            Type = NomenclatureType.Consumable,
            Price = 4_200,
        };
        var partFilter = new Nomenclature
        {
            Name = "Фильтр гидравлический ФГМ-32",
            Type = NomenclatureType.Consumable,
            Price = 3_800,
        };
        db.Nomenclatures.AddRange(asmHead, asmPump, partBit, partOil, partFilter);
        await db.SaveChangesAsync();

        // ── Maintenance kinds (loaded by MaintenanceKindSeeder already) ───────
        var kindTo1 = await db.MaintenanceKinds.FirstAsync(k => k.Code == MaintenanceKindCode.TO1);
        var kindTo2 = await db.MaintenanceKinds.FirstAsync(k => k.Code == MaintenanceKindCode.TO2);
        var kindTo3 = await db.MaintenanceKinds.FirstAsync(k => k.Code == MaintenanceKindCode.TO3);

        // ── Scheduled maintenances ────────────────────────────────────────────
        var sm1Completed = new ScheduledMaintenance
        {
            NomenclatureId = m1.Id,
            MaintenanceKindId = kindTo1.Id,
            ScheduledAtOperatingHours = 3000,
            ScheduledDate = DateTimeOffset.UtcNow.AddMonths(-3),
            Status = MaintenanceStatus.Completed,
            StartedAt = DateTimeOffset.UtcNow.AddMonths(-3),
            CompletedAt = DateTimeOffset.UtcNow.AddMonths(-3).AddHours(9),
            OperatingHoursAtStart = 3001,
            Notes = "ТО-1 выполнено по графику.",
        };
        var sm1Planned = new ScheduledMaintenance
        {
            NomenclatureId = m1.Id,
            MaintenanceKindId = kindTo2.Id,
            ScheduledAtOperatingHours = 3500,
            ScheduledDate = DateTimeOffset.UtcNow.AddMonths(1),
            Status = MaintenanceStatus.Planned,
        };
        var sm2Completed = new ScheduledMaintenance
        {
            NomenclatureId = m2.Id,
            MaintenanceKindId = kindTo2.Id,
            ScheduledAtOperatingHours = 5500,
            ScheduledDate = DateTimeOffset.UtcNow.AddMonths(-2),
            Status = MaintenanceStatus.Completed,
            StartedAt = DateTimeOffset.UtcNow.AddMonths(-2),
            CompletedAt = DateTimeOffset.UtcNow.AddMonths(-2).AddHours(13),
            OperatingHoursAtStart = 5502,
            Notes = "ТО-2. Заменены фильтры и масло.",
        };
        var sm2Planned = new ScheduledMaintenance
        {
            NomenclatureId = m2.Id,
            MaintenanceKindId = kindTo3.Id,
            ScheduledAtOperatingHours = 6000,
            ScheduledDate = DateTimeOffset.UtcNow.AddMonths(2),
            Status = MaintenanceStatus.Planned,
        };
        var sm3Completed = new ScheduledMaintenance
        {
            NomenclatureId = m3.Id,
            MaintenanceKindId = kindTo1.Id,
            ScheduledAtOperatingHours = 1000,
            ScheduledDate = DateTimeOffset.UtcNow.AddMonths(-1),
            Status = MaintenanceStatus.Completed,
            StartedAt = DateTimeOffset.UtcNow.AddMonths(-1),
            CompletedAt = DateTimeOffset.UtcNow.AddMonths(-1).AddHours(8),
            OperatingHoursAtStart = 1003,
        };
        var sm3Planned = new ScheduledMaintenance
        {
            NomenclatureId = m3.Id,
            MaintenanceKindId = kindTo1.Id,
            ScheduledAtOperatingHours = 1250,
            ScheduledDate = DateTimeOffset.UtcNow.AddMonths(1),
            Status = MaintenanceStatus.Planned,
        };
        db.ScheduledMaintenances.AddRange(sm1Completed, sm1Planned, sm2Completed, sm2Planned, sm3Completed, sm3Planned);
        await db.SaveChangesAsync();

        // ── Unplanned repairs ─────────────────────────────────────────────────
        var rep1 = new UnplannedRepair
        {
            NomenclatureId = m1.Id,
            FailureDescription = "Утечка гидравлической жидкости в системе подачи долота. Разрыв шланга высокого давления.",
            Category = FailureCategory.Hydraulic,
            Severity = FailureSeverity.Major,
            OperatingHoursAtFailure = 3180,
            ReportedAt = DateTimeOffset.UtcNow.AddDays(-45),
            DiagnosedAt = DateTimeOffset.UtcNow.AddDays(-45).AddHours(2),
            RepairStartedAt = DateTimeOffset.UtcNow.AddDays(-44),
            RepairCompletedAt = DateTimeOffset.UtcNow.AddDays(-43),
            Status = RepairStatus.Completed,
            DowntimeHours = 28,
            ResolutionNotes = "Заменён шланг ВД DN20, прокачана система. Станок допущен к работе.",
        };
        var rep2 = new UnplannedRepair
        {
            NomenclatureId = m2.Id,
            FailureDescription = "Вибрация и посторонний шум в приводе вращения бурового става. Подозрение на износ подшипников.",
            Category = FailureCategory.Mechanical,
            Severity = FailureSeverity.Major,
            OperatingHoursAtFailure = 5760,
            ReportedAt = DateTimeOffset.UtcNow.AddDays(-10),
            DiagnosedAt = DateTimeOffset.UtcNow.AddDays(-9),
            RepairStartedAt = DateTimeOffset.UtcNow.AddDays(-8),
            Status = RepairStatus.InProgress,
            DowntimeHours = null,
        };
        var rep3Client = new UnplannedRepair
        {
            NomenclatureId = m1.Id,
            FailureDescription = "Не работает кондиционер в кабине оператора.",
            Category = FailureCategory.Electrical,
            Severity = FailureSeverity.Minor,
            OperatingHoursAtFailure = 3245,
            ReportedAt = DateTimeOffset.UtcNow.AddDays(-5),
            Status = RepairStatus.Reported,
            IsClientRequest = true,
            RequestedByClientId = uralKaryer.Id,
        };
        db.UnplannedRepairs.AddRange(rep1, rep2, rep3Client);
        await db.SaveChangesAsync();

        // ── Journal entries ───────────────────────────────────────────────────
        db.MaintenanceJournalEntries.AddRange(
            new MaintenanceJournalEntry
            {
                NomenclatureId = m1.Id,
                EntryNumber = 1,
                EntryDateTime = sm1Completed.CompletedAt!.Value,
                WorkDescription = "Выполнено ТО-1 (250 м/ч): замена масла в редукторе (5 л ТМ-4п), проверка крепёжных соединений, смазка шарниров, проверка давления в гидросистеме. Замечаний нет.",
                OperatingHoursAtEntry = 3001,
                ClearedForOperation = true,
                ScheduledMaintenanceId = sm1Completed.Id,
            },
            new MaintenanceJournalEntry
            {
                NomenclatureId = m1.Id,
                EntryNumber = 2,
                EntryDateTime = rep1.RepairCompletedAt!.Value,
                WorkDescription = "Устранена утечка ГЖ: демонтирован и заменён рукав высокого давления DN20 L=1200 мм. Система прокачана, давление в норме (180 бар). Станок допущен к работе.",
                OperatingHoursAtEntry = 3183,
                ClearedForOperation = true,
                UnplannedRepairId = rep1.Id,
            },
            new MaintenanceJournalEntry
            {
                NomenclatureId = m2.Id,
                EntryNumber = 1,
                EntryDateTime = sm2Completed.CompletedAt!.Value,
                WorkDescription = "Выполнено ТО-2 (500 м/ч): замена гидравлического масла (40 л ГМ-46), замена фильтра ФГМ-32 (2 шт.), замена долота шарошечного Ø250, регулировка натяжения гусениц, проверка системы управления. Станок в норме.",
                OperatingHoursAtEntry = 5502,
                ClearedForOperation = true,
                ScheduledMaintenanceId = sm2Completed.Id,
            },
            new MaintenanceJournalEntry
            {
                NomenclatureId = m3.Id,
                EntryNumber = 1,
                EntryDateTime = sm3Completed.CompletedAt!.Value,
                WorkDescription = "Выполнено ТО-1 (250 м/ч): смазка всех точек по карте смазки, проверка болтовых соединений, проверка тормозной системы, замена фильтра воздушного очистителя. Замечаний нет.",
                OperatingHoursAtEntry = 1003,
                ClearedForOperation = true,
                ScheduledMaintenanceId = sm3Completed.Id,
            }
        );
        await db.SaveChangesAsync();

        // ── Part replacements ─────────────────────────────────────────────────
        db.PartReplacements.AddRange(
            new PartReplacement
            {
                NomenclatureId = partBit.Id,
                Quantity = 1,
                ReplacedAt = sm1Completed.CompletedAt!.Value,
                ScheduledMaintenanceId = sm1Completed.Id,
            },
            new PartReplacement
            {
                NomenclatureId = partOil.Id,
                Quantity = 5,
                ReplacedAt = sm1Completed.CompletedAt!.Value,
                ScheduledMaintenanceId = sm1Completed.Id,
            },
            new PartReplacement
            {
                NomenclatureId = partBit.Id,
                Quantity = 1,
                ReplacedAt = sm2Completed.CompletedAt!.Value,
                ScheduledMaintenanceId = sm2Completed.Id,
            },
            new PartReplacement
            {
                NomenclatureId = partOil.Id,
                Quantity = 40,
                ReplacedAt = sm2Completed.CompletedAt!.Value,
                ScheduledMaintenanceId = sm2Completed.Id,
            },
            new PartReplacement
            {
                NomenclatureId = partFilter.Id,
                Quantity = 2,
                ReplacedAt = sm2Completed.CompletedAt!.Value,
                ScheduledMaintenanceId = sm2Completed.Id,
            },
            new PartReplacement
            {
                NomenclatureId = partFilter.Id,
                Quantity = 1,
                ReplacedAt = rep1.RepairCompletedAt!.Value,
                UnplannedRepairId = rep1.Id,
            }
        );
        await db.SaveChangesAsync();

        // ── Sale ──────────────────────────────────────────────────────────────
        var sale = new Sale
        {
            ClientId = uralKaryer.Id,
            SiteId = siteKork.Id,
            SaleDate = DateTimeOffset.UtcNow.AddDays(-20),
            Status = SaleStatus.Confirmed,
            Notes = "Поставка расходников для ТО-2 станка №001.",
            Items =
            [
                new SaleItem { NomenclatureId = partBit.Id, Quantity = 2, UnitPrice = 28_500, IsReplacement = false },
                new SaleItem { NomenclatureId = partFilter.Id, Quantity = 4, UnitPrice = 3_800, IsReplacement = false },
                new SaleItem { NomenclatureId = partOil.Id, Quantity = 40, UnitPrice = 4_200, IsReplacement = false },
            ],
        };
        db.Sales.Add(sale);
        await db.SaveChangesAsync();

        // ── Client user ───────────────────────────────────────────────────────
        if (await userManager.FindByEmailAsync(ClientUserEmail) is null)
        {
            var clientUser = new ApplicationUser
            {
                UserName = ClientUserEmail,
                Email = ClientUserEmail,
                EmailConfirmed = true,
                ClientId = uralKaryer.Id,
            };
            var result = await userManager.CreateAsync(clientUser, ClientUserPassword);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(clientUser, Roles.Client);
        }
    }
}
