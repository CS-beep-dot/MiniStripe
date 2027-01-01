using Microsoft.EntityFrameworkCore;
using MiniStripe.Domain;

namespace MiniStripe.Data
{
    public class MiniStripeDbContext(DbContextOptions<MiniStripeDbContext> options) : DbContext(options)
    {

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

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

            modelBuilder.Entity<Account>().HasData(
                    new Account { Id = 1, Balance = 0, Currency = Currency.GEL, OwnerName = "OutsideGEL", Type = AccountType.Outside },
                    new Account { Id = 2, Balance = 0, Currency = Currency.USD, OwnerName = "OutsideUSD", Type = AccountType.Outside }
                );
        }


        public DbSet<Account> Accounts { get; set; }
        public DbSet<Entry> Entries { get; set; }
        public DbSet<LedgerTransaction> LedgerTransactions { get; set; }
    }
}
