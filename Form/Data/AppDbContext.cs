using Form.Models;
using Microsoft.EntityFrameworkCore;

namespace Form.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Activity> Activities => Set<Activity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Email);
                entity.Property(e => e.Email).HasMaxLength(255);
                entity.Property(e => e.FirstName).HasMaxLength(100);
                entity.Property(e => e.LastName).HasMaxLength(100);
                entity.Property(e => e.RequestedService).HasMaxLength(100);

                entity.Property(e => e.EmailConfirmationToken).HasMaxLength(200);
            });

            modelBuilder.Entity<Activity>(entity =>
            {
                entity.HasKey(a => a.Id);

                entity.Property(a => a.UserEmail)
                      .HasMaxLength(255)
                      .IsRequired();

                entity.Property(a => a.Details)
                      .HasMaxLength(500);

                entity.Property(a => a.ActionAt);

                entity.HasIndex(a => a.UserEmail);

                entity.HasOne(a => a.User)
                      .WithMany(u => u.Activities)
                      .HasForeignKey(a => a.UserEmail)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
