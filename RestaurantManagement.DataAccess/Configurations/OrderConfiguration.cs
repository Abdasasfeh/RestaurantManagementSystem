using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantManagement.Core.Entities;
namespace RestaurantManagement.DataAccess.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.OrderDate)
                   .IsRequired()
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(o => o.Status)
                   .IsRequired()
                   .HasMaxLength(30)
                   .HasDefaultValue("Pending");

            builder.Property(o => o.TotalAmount)
                   .HasPrecision(18, 2)
                   .HasDefaultValue(0);

            builder.ToTable(t =>
                t.HasCheckConstraint(
                    "CK_Orders_TotalAmount",
                    "[TotalAmount] >= 0"));

            builder.HasOne(o => o.Customer)
                   .WithMany(c => c.Orders)
                   .HasForeignKey(o => o.CustomerId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(o => o.RestaurantTable)
                   .WithMany(t => t.Orders)
                   .HasForeignKey(o => o.RestaurantTableId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(o => o.OrderItems)
                   .WithOne(oi => oi.Order)
                   .HasForeignKey(oi => oi.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(o => o.Payments)
                   .WithOne(p => p.Order)
                   .HasForeignKey(p => p.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(o => o.OrderDate);
        }
    }
}
