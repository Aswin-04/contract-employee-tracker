using DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Data
{
    public class CETDbContext : DbContext
    {
        public CETDbContext(DbContextOptions<CETDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var user = modelBuilder.Entity<User>();
            var employee = modelBuilder.Entity<Employee>();

            user.Property(u => u.FirstName)
            .IsRequired()
            .HasMaxLength(50);

            user.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(50);

            user.HasIndex(u => u.Email)
            .IsUnique();

            user.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(50);

            user.Property(u => u.Password)
            .IsRequired()
            .HasMaxLength(50);

            employee.Property(e => e.FullName)
            .IsRequired()
            .HasMaxLength(50);

            employee.Property(e => e.Address)
            .IsRequired()
            .HasMaxLength(200);

            employee.Property(e => e.Phone)
            .IsRequired()
            .HasMaxLength(13);

            employee.Property(e => e.Company)
            .IsRequired()
            .HasMaxLength(50);

            employee.Property(e => e.JoinDate)
            .IsRequired();

            employee.Property(e => e.Experience)
            .IsRequired()
            .HasPrecision(4, 2);

            employee.Property(e => e.CareerLevel)
            .IsRequired()
            .HasMaxLength(20);

            employee.Property(e => e.Skill)
            .IsRequired()
            .HasMaxLength(200);

            employee.Property(e => e.OffShoreStartDate)
            .IsRequired();

            employee.Property(e => e.OffShoreEndDate)
            .IsRequired();
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Employee> Employees { get; set; }
    }
}
