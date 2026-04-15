using Microsoft.EntityFrameworkCore;
using QuickNotes.Models.Entities;

namespace QuickNotes.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Note> Notes => Set<Note>();
    public DbSet<NoteHistory> NoteHistories => Set<NoteHistory>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Note>(e =>
        {
            e.Property(n => n.Category).HasConversion<int>();
            e.Property(n => n.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            e.Property(n => n.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
            e.HasIndex(n => n.Category);
            e.HasIndex(n => n.ReminderDate);
            e.HasQueryFilter(n => !n.IsDeleted);
        });

        builder.Entity<NoteHistory>(e =>
        {
            e.Property(h => h.Action).HasConversion<int>();
            e.Property(h => h.ActionDate).HasDefaultValueSql("GETUTCDATE()");
            e.HasOne(h => h.Note)
                .WithMany(n => n.History)
                .HasForeignKey(h => h.NoteId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasQueryFilter(h => !h.Note.IsDeleted);
        });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<Note>())
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
