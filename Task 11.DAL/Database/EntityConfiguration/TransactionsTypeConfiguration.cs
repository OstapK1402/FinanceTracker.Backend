using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Task_11.BLL.Entities;

namespace Task_11.DAL.Database.EntityConfiguration
{
    public class TransactionsTypeConfiguration : IEntityTypeConfiguration<TransactionsType>
    {
        public void Configure(EntityTypeBuilder<TransactionsType> builder)
        {
            builder.ToTable("TransactionsType");

            builder.HasKey(t => t.Id);
            
            builder.Property(f => f.Id)
                   .ValueGeneratedOnAdd();

            builder.Property(t => t.Name)
                .IsRequired();
        }
    }
}
