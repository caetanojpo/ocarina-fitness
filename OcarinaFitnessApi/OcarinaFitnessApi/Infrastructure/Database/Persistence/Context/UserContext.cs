using Microsoft.EntityFrameworkCore;
using OcarinaFitnessApi.Infrastructure.Database.Entity;

namespace OcarinaFitnessApi.Infrastructure.Database.Persistence.Context
{
    public class UserContext : DbContext
    {
        public UserContext(DbContextOptions<UserContext> opts)
            : base(opts)
        {

        }

        public DbSet<UserEntity> UserEntities { get; set; }
    }
}
