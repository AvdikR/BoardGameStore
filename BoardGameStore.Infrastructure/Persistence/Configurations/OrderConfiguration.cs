using BoardGameStore.Domain.Customers;
using BoardGameStore.Domain.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoardGameStore.Infrastructure.Persistence.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(order => order.Id);
        builder.Property(order => order.Id).ValueGeneratedNever();
        builder.Property(order => order.CustomerId).IsRequired();
        builder.Property(order => order.CreatedAt).IsRequired();

        builder.Property(order => order.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.ComplexProperty(order => order.CustomerDetails, details =>
        {
            details.Property(value => value.FirstName)
                .HasColumnName("CustomerFirstName")
                .IsRequired()
                .HasMaxLength(200);

            details.Property(value => value.LastName)
                .HasColumnName("CustomerLastName")
                .IsRequired()
                .HasMaxLength(200);

            details.Property(value => value.Email)
                .HasColumnName("CustomerEmail")
                .IsRequired()
                .HasMaxLength(320);

            details.Property(value => value.Phone)
                .HasColumnName("CustomerPhone")
                .HasMaxLength(32);
        });

        builder.Ignore(order => order.TotalAmount);

        builder.HasOne<Customer>()
            .WithMany()
            .HasForeignKey(order => order.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(order => order.Items)
            .WithOne()
            .HasForeignKey("OrderId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(order => order.Items)
            .HasField("_items")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
