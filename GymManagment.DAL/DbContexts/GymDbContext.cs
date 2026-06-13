using GymCore.Models;
using Microsoft.EntityFrameworkCore;

namespace GymCore.DbContexts
{
    public class GymDbContext : DbContext
    {
        public GymDbContext(DbContextOptions<GymDbContext> options):base(options)
        {
            
        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("server=.; database=GymDb; trusted_connection=true; trustservercertificate=true;");
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration<Plan>(new configurations.PlanConfiguration());
        }
      

        public DbSet<Models.Plan> Plans { get; set; }
    }
}
