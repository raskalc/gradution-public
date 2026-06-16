using Graduation.Domain.Clients;
using Graduation.Domain.Journal;
using Graduation.Domain.Maintenance;
using Graduation.Domain.Nomenclatures;
using Graduation.Domain.Parts;
using Graduation.Domain.Repairs;
using Graduation.Domain.Sales;
using Microsoft.EntityFrameworkCore;

namespace Graduation.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Client> Clients { get; }
    DbSet<Site> Sites { get; }

    DbSet<Nomenclature> Nomenclatures { get; }
    DbSet<NomenclatureDocument> NomenclatureDocuments { get; }

    DbSet<MaintenanceKind> MaintenanceKinds { get; }
    DbSet<ScheduledMaintenance> ScheduledMaintenances { get; }

    DbSet<UnplannedRepair> UnplannedRepairs { get; }

    DbSet<PartReplacement> PartReplacements { get; }

    DbSet<MaintenanceJournalEntry> MaintenanceJournalEntries { get; }

    DbSet<Sale> Sales { get; }
    DbSet<SaleItem> SaleItems { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
