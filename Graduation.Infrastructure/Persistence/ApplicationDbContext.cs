using Graduation.Application.Common.Interfaces;
using Graduation.Domain.Clients;
using Graduation.Domain.Journal;
using Graduation.Domain.Maintenance;
using Graduation.Domain.Nomenclatures;
using Graduation.Domain.Parts;
using Graduation.Domain.Repairs;
using Graduation.Domain.Sales;
using Graduation.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Graduation.Infrastructure.Persistence;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Site> Sites => Set<Site>();

    public DbSet<Nomenclature> Nomenclatures => Set<Nomenclature>();
    public DbSet<NomenclatureDocument> NomenclatureDocuments => Set<NomenclatureDocument>();

    public DbSet<MaintenanceKind> MaintenanceKinds => Set<MaintenanceKind>();
    public DbSet<ScheduledMaintenance> ScheduledMaintenances => Set<ScheduledMaintenance>();

    public DbSet<UnplannedRepair> UnplannedRepairs => Set<UnplannedRepair>();

    public DbSet<PartReplacement> PartReplacements => Set<PartReplacement>();

    public DbSet<MaintenanceJournalEntry> MaintenanceJournalEntries => Set<MaintenanceJournalEntry>();

    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
