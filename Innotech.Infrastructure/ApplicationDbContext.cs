using Innotech.Domain;
using Microsoft.EntityFrameworkCore;

namespace Innotech.Infrastructure;

public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Atm> Atms { get; set; }

        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Atm>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Address)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.InstallationDate)
                    .IsRequired();
            });

            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.OperationDate)
                    .IsRequired();

                entity.Property(e => e.Amount)
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();

                entity.Property(e => e.Type)
                    .IsRequired();

                entity.HasOne(e => e.Atm)
                    .WithMany(a => a.Transactions)
                    .HasForeignKey(e => e.AtmId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            var atm1Id = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var atm2Id = Guid.Parse("22222222-2222-2222-2222-222222222222");
            var atm3Id = Guid.Parse("33333333-3333-3333-3333-333333333333");
            var atm4Id = Guid.Parse("44444444-4444-4444-4444-444444444444");
            var atm5Id = Guid.Parse("55555555-5555-5555-5555-555555555555");

            var atms = new[]
            {
                new Atm { Id = atm1Id, Address = "ул. Ленина, 45, Москва", InstallationDate = DateTime.SpecifyKind(new DateTime(2020, 3, 15), DateTimeKind.Utc) },
                new Atm { Id = atm2Id, Address = "пр. Невский, 88, Санкт-Петербург", InstallationDate = DateTime.SpecifyKind(new DateTime(2021, 6, 20), DateTimeKind.Utc) },
                new Atm { Id = atm3Id, Address = "ул. Баумана, 12, Казань", InstallationDate = DateTime.SpecifyKind(new DateTime(2019, 11, 5), DateTimeKind.Utc) },
                new Atm { Id = atm4Id, Address = "пр. Мира, 156, Москва", InstallationDate = DateTime.SpecifyKind(new DateTime(2022, 1, 10), DateTimeKind.Utc) },
                new Atm { Id = atm5Id, Address = "ул. Красная, 33, Краснодар", InstallationDate = DateTime.SpecifyKind(new DateTime(2020, 8, 25), DateTimeKind.Utc) }
            };

            modelBuilder.Entity<Atm>().HasData(atms);

            var transactions = GenerateFixedTransactions(
                [atm1Id, atm2Id, atm3Id, atm4Id, atm5Id]
            );

            modelBuilder.Entity<Transaction>().HasData(transactions);
        }

        private static List<Transaction> GenerateFixedTransactions(Guid[] atmIds)
        {
            var transactions = new List<Transaction>();
            var baseDate = DateTime.SpecifyKind(new DateTime(2024, 1, 1), DateTimeKind.Utc);
            var guidCounter = 1;

            var amounts = new[] { 1000m, 2000m, 3000m, 5000m, 10000m, 15000m, 20000m, 25000m, 30000m, 50000m };
            var types = new[] { TransactionType.Withdrawal, TransactionType.Deposit };

            foreach (var atmId in atmIds)
            {
                for (int i = 0; i < 50; i++)
                {
                    var transactionGuid = Guid.Parse($"00000000-0000-0000-{guidCounter:D4}-{guidCounter:D12}");

                    transactions.Add(new Transaction
                    {
                        Id = transactionGuid,
                        AtmId = atmId,
                        OperationDate = baseDate.AddDays(i * 7).AddHours(i % 24),
                        Type = types[i % 2],
                        Amount = amounts[i % amounts.Length]
                    });

                    guidCounter++;
                }
            }

            return transactions;
        }
    }