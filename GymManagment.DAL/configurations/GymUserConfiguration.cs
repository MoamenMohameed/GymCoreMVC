using GymManagmaent.PL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DAL.configurations
{
    internal class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name)
                    .HasColumnType("varchar")
                    .HasMaxLength(50);

            builder.Property(x => x.Email)
                    .HasColumnType("varchar")
                    .HasMaxLength(100);

            builder.HasIndex(x => x.Email)
                    .IsUnique();
            builder.HasIndex(x => x.Phone)
                     .IsUnique();

            builder.ToTable(x =>
            {
                x.HasCheckConstraint("EmailCheck", "Email like '_%@_%_._%'");
                x.HasCheckConstraint("PhoneCheck", "Phone like '010%' or Phone like '011%' Phone like '012%'");
            });

            builder.OwnsOne(x => x.Address,  address =>
            {
                address.Property(x => x.Street)
                        .HasColumnName("Street")
                        .HasColumnType("varchar")
                        .HasMaxLength(30);

                address.Property(x => x.City)
                        .HasColumnName("City")
                        .HasColumnType("varchar")
                        .HasMaxLength(30);
            });
        }
    }
}
