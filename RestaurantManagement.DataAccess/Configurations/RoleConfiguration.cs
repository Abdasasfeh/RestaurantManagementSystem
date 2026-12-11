using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;


namespace RestaurantManagement.DataAccess.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.HasIndex(r => r.Name)
                   .IsUnique();

            builder.Property(r => r.Description)
                   .HasMaxLength(250);

            // Seed Data
            builder.HasData(
                new Role
                {
                    Id = 1,
                    Name = "Admin",
                    Description = "System Administrator"
                },
                new Role
                {
                    Id = 2,
                    Name = "Employee",
                    Description = "Restaurant Employee"
                },
                new Role
                {
                    Id = 3,
                    Name = "Customer",
                    Description = "Restaurant Customer"
                }
            );
        }
    }
}
