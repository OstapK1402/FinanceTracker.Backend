using Microsoft.EntityFrameworkCore;
using Task_11.BLL.Entities;
using Task_11.DAL.Database.EntityConfiguration;

namespace Task_11.DAL.Database
{
    public class BankDb : DbContext
    {
        public BankDb(DbContextOptions<BankDb> options) : base(options)
        {
            Database.EnsureCreated();
        }

        public DbSet<FinancialOperation> FinancialOperations { get; set; }
        public DbSet<TransactionsType> TransactionsTypes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder); 
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new FinancialOperationConfiguration());
            modelBuilder.ApplyConfiguration(new TransactionsTypeConfiguration());
        }
    }
}
