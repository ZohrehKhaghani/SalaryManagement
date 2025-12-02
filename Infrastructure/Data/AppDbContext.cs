using Microsoft.EntityFrameworkCore;
using Core.Entities;

namespace Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstName).HasMaxLength(100).IsRequired();
                entity.Property(e => e.LastName).HasMaxLength(100).IsRequired();

                entity.HasMany(e => e.Compensations)
                .WithOne(c => c.Employee)
                .HasForeignKey(c => c.EmployeeId);

                entity.ToTable("Employee");

            });

            modelBuilder.Entity<Compensation>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.ToTable("Compensation");
            });

            base.OnModelCreating(modelBuilder);
        }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Compensation> Compensations { get; set; }
    }
}
