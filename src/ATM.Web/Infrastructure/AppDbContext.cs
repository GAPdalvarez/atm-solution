using ATM.Web.Domain;
using Microsoft.EntityFrameworkCore;

namespace ATM.Web.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.Property(a => a.Number).HasMaxLength(20).IsRequired();
            entity.Property(a => a.DisplayName).HasMaxLength(100).IsRequired();
            entity.Property(a => a.Balance).HasPrecision(18, 2);
            entity.Property(a => a.RowVersion).IsConcurrencyToken();
            entity.HasIndex(a => a.Number).IsUnique();
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.Property(t => t.Amount).HasPrecision(18, 2);
            entity.Property(t => t.BalanceAfter).HasPrecision(18, 2);
            entity.HasIndex(t => t.AccountId);
        });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<Account>())
        {
            if (entry.State is EntityState.Added or EntityState.Modified)
                entry.Entity.RowVersion = Guid.NewGuid().ToByteArray();
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
