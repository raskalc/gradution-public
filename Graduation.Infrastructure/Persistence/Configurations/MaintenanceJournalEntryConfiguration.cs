using Graduation.Domain.Journal;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Graduation.Infrastructure.Persistence.Configurations;

public class MaintenanceJournalEntryConfiguration : IEntityTypeConfiguration<MaintenanceJournalEntry>
{
    public void Configure(EntityTypeBuilder<MaintenanceJournalEntry> builder)
    {
        builder.HasIndex(x => new { x.NomenclatureId, x.EntryNumber }).IsUnique();
    }
}
