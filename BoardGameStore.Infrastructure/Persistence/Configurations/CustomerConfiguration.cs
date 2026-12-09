using BoardGameStore.Domain.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoardGameStore.Infrastructure.Persistence.Configurations;

public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(customer => customer.Id);
        builder.Property(customer => customer.Id).ValueGeneratedNever();
        builder.Ignore(customer => customer.FirstName);
        builder.Ignore(customer => customer.LastName);
        builder.Ignore(customer => customer.Email);
        builder.Ignore(customer => customer.Phone);

        builder.ComplexProperty(customer => customer.Details, details =>
        {
            details.Property(value => value.FirstName)
                .HasColumnName("FirstName")
                .IsRequired()
                .HasMaxLength(200);

            details.Property(value => value.LastName)
                .HasColumnName("LastName")
                .IsRequired()
                .HasMaxLength(200);

            details.Property(value => value.Email)
                .HasColumnName("Email")
                .IsRequired()
                .HasMaxLength(320);

            details.Property(value => value.Phone)
                .HasColumnName("Phone")
                .HasMaxLength(32);
        });
    }
}
