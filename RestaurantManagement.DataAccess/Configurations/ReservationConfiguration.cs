using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantManagement.Core.Entities;

namespace RestaurantManagement.DataAccess.Configurations
{
    public class ReservationConfiguration
        : IEntityTypeConfiguration<Reservation>
    {
        public void Configure(EntityTypeBuilder<Reservation> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.ReservationDate)
                   .IsRequired();

            builder.Property(r => r.NumberOfGuests)
                   .IsRequired();

            builder.ToTable(t =>
                t.HasCheckConstraint(
                    "CK_Reservations_NumberOfGuests",
                    "[NumberOfGuests] > 0"));

            builder.Property(r => r.Status)
                   .IsRequired()
                   .HasMaxLength(30)
                   .HasDefaultValue("Pending");

            builder.HasOne(r => r.Customer)
                   .WithMany(c => c.Reservations)
                   .HasForeignKey(r => r.CustomerId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.RestaurantTable)
                   .WithMany(t => t.Reservations)
                   .HasForeignKey(r => r.RestaurantTableId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(r => r.ReservationDate);
        }
    }
}
