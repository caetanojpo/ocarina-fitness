using Microsoft.EntityFrameworkCore;
using OcarinaFitnessApi.Domain.Model;
using OcarinaFitnessApi.Infrastructure.Database.Entity;

namespace OcarinaFitnessApi.Infrastructure.Database.Persistence.Context
{
    public class PgContext : DbContext
    {
        public PgContext(DbContextOptions<PgContext> options)
            : base(options)
        {
        }

        public DbSet<UserEntity> UserEntities { get; set; }
        public DbSet<HealthRoutineEntity> HealthRoutineEntities { get; set; }
        public DbSet<ExerciseEntity> ExerciseEntities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<UserEntity>()
                       .HasMany(u => u.HealthData) // One-to-many relationship
                       .WithOne(h => h.User)
                       .HasForeignKey(h => h.UserId);

            modelBuilder.Entity<HealthRoutineEntity>()
                .HasMany(h => h.Exercises) // One-to-many relationship
                .WithOne(e => e.HealthRoutine)
                .HasForeignKey(e => e.HealthRoutineId);



        }
    }
}
