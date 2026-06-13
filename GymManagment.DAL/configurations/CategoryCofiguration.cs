using GymManagmaent.DAL.Models;
using GymManagmaent.PL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DAL.configurations
{
    internal class CategoryCofiguration: IEntityTypeConfiguration<Category>
    {
        public new void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(x => x.CategoryName)
                    .HasColumnType("varchar")
                    .HasMaxLength(20);

            builder.Property(x=>x.CreatedAt)
                    .HasDefaultValueSql("getdate()");
             
            builder.HasData(
                new Category { Id = 1, CategoryName = "Cardio" },
                new Category { Id = 2, CategoryName = "Strength" },
                new Category { Id = 3, CategoryName = "Flexibility" },
                new Category { Id = 4, CategoryName = "Balance" }
            );
        }
    }
}
