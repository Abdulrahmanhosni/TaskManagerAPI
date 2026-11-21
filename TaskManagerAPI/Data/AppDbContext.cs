using Microsoft.EntityFrameworkCore;
using TaskManagerAPI.Models;


namespace TaskManagerAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>options) : base(options)
        {

        }
       
        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(user => user.Email)
                    .HasMaxLength(256);

                entity.HasIndex(user => user.Email)
                    .IsUnique();
            });
        }
    }
}
