using AlertManagementAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AlertManagementAPI.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Alert> Alerts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Alert>(entity =>
            {
                entity.HasKey(alert => alert.Id);

                entity.Property(alert => alert.Message)
                      .IsRequired()
                      .HasMaxLength(1000);

                entity.Property(alert => alert.Area)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(alert => alert.Status)
                      .IsRequired()
                      .HasConversion<string>();

                entity.Property(alert => alert.CreatedAt)
                      .IsRequired();

                entity.HasIndex(alert => new { alert.Area, alert.Status })
                      .IsUnique()
                      .HasFilter("\"Status\" = 'Published'");
            });
        }
    }
}
