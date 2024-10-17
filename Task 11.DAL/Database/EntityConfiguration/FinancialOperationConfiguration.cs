using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Task_11.BLL.Entities;

namespace Task_11.DAL.Database.EntityConfiguration
{
    public class FinancialOperationConfiguration : IEntityTypeConfiguration<FinancialOperation>
    {
        public void Configure(EntityTypeBuilder<FinancialOperation> builder)
        {
            builder.ToTable("FinancialOperation");

            builder.HasKey(e => e.Id);

            builder.Property(f => f.Id)
                   .ValueGeneratedOnAdd();

            builder.Property(e => e.Amount)
                .IsRequired();

            builder.Property(e => e.OperationDate)
                .IsRequired();

            builder.Property(e => e.TransactionsTypeId)
                .IsRequired();

            builder.HasOne(e => e.TransactionsType)
                    .WithMany(e => e.FinancialOperations)
                    .HasForeignKey(e => e.TransactionsTypeId);

            builder.Property(e => e.Description)
                .HasMaxLength(300);
        }
    }
}
