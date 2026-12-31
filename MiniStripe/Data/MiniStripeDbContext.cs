using Microsoft.EntityFrameworkCore;
using MiniStripe.Domain;

namespace MiniStripe.Data
{
    public class MiniStripeDbContext(DbContextOptions<MiniStripeDbContext> options) : DbContext(options)
    {
        
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Entry> Entries { get; set; }
        public DbSet<LedgerTransaction> LedgerTransactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Entry>(entity =>
            {
                entity.HasOne(e => e.Account)
                .WithMany()
                .HasForeignKey(b => b.AccountId)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.LedgerTransaction)
                .WithMany()
                .HasForeignKey(b => b.LedgerTransactionId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
