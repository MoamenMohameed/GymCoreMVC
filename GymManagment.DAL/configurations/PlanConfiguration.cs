using GymCore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymCore.DbContexts.configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Models.Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(b => b.Name)
                   .HasColumnType("varchar")
                   .HasMaxLength(50);

            builder.Property(b => b.Description)
                   .HasMaxLength(200);

            builder.Property(b => b.Price)
                   .HasPrecision(10, 2);

            builder.Property(b => b.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("DurationDays_Check", "DurationDays between 1 and 365");
            });

        }
    }
}
