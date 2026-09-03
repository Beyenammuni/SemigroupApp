using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SemigroupApp.Domain.Models;

namespace SemigroupApp.Infrastructure.Data.Configurations;

public class CalculationConfiguration
    : IEntityTypeConfiguration<Calculation>
{
    public void Configure(EntityTypeBuilder<Calculation> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.GeneratorsJson)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("GETDATE()");

        builder.HasOne(x => x.User)
            .WithMany(x => x.Calculations)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}