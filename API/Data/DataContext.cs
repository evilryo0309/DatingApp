using API.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<AppUser>? Users { get; set; }
        public DbSet<Message> Messages => Set<Message>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<AppUser>().HasIndex(u => u.UserName).IsUnique();
            builder.Entity<Message>().HasOne(m => m.Sender).WithMany().OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Message>().HasOne(m => m.Recipient).WithMany().OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Message>().Property(m => m.SentAt)
                .HasConversion(sent => sent, stored => DateTime.SpecifyKind(stored, DateTimeKind.Utc));
        }
    }
}