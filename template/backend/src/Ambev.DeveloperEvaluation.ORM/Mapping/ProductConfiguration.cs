using Ambev.DeveloperEvaluation.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ambev.DeveloperEvaluation.ORM.Mapping;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnType("uuid").HasDefaultValueSql("gen_random_uuid()");

        builder.Property(p => p.Title).IsRequired();
        builder.Property(p => p.Price).IsRequired();
        builder.Property(p => p.Description).IsRequired();
        builder.Property(p => p.Category).IsRequired();
        builder.Property(p => p.Image).IsRequired();

        builder.HasOne(r => r.Rating)
            .WithOne(r => r.Product)
            .HasForeignKey<Rating>(r => r.ProductId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}