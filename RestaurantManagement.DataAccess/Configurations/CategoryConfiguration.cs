
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantManagement.Core.Entities;

namespace RestaurantManagement.DataAccess.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c => c.Description)
                   .HasMaxLength(250);

            builder.Property(c => c.IsActive)
                   .HasDefaultValue(true);

            builder.HasMany(c => c.MenuItems)
                   .WithOne(m => m.Category)
                   .HasForeignKey(m => m.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Seed Data
            builder.HasData(
                new Category
                {
                    Id = 1,
                    Name = "Main Dishes",
                    Description = "Main restaurant meals",
                    IsActive = true
                },
                new Category
                {
                    Id = 2,
                    Name = "Drinks",
                    Description = "Cold and hot drinks",
                    IsActive = true
                },
                new Category
                {
                    Id = 3,
                    Name = "Desserts",
                    Description = "Desserts and sweets",
                    IsActive = true
                }
            );
        }
    }
}
