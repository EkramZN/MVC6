using GYM.Models;
using Microsoft.EntityFrameworkCore;

namespace GYM.Data
{
    public class GymDbContext : DbContext
    {
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {
        }

        public DbSet<Plan> Plans { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<MemberSubscription> MemberSubscriptions { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<TrainingSession> TrainingSessions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Plan>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Member>()
                .HasIndex(m => m.Email)
                .IsUnique();

            modelBuilder.Entity<Member>()
                .HasIndex(m => m.Phone)
                .IsUnique();

            modelBuilder.Entity<Trainer>()
                .HasIndex(t => t.Email)
                .IsUnique();

            modelBuilder.Entity<Trainer>()
                .HasIndex(t => t.Phone)
                .IsUnique();
        }
    }
}
