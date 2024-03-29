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
            modelBuilder.Entity<HealthRoutineEntity>()
                .HasOne(u => u.UserEntity)
                .WithOne(hr => hr.HealthRoutine)
                .HasForeignKey<HealthRoutineEntity>(u => u.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ExerciseEntity>()
                .HasOne(exercise => exercise.HealthRoutineEntity)
                .WithMany(healthRoutine => healthRoutine.ExercisesEntities)
                .HasForeignKey(exercise => exercise.HealthRoutineId);

        }
    }
}
