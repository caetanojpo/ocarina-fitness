using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OcarinaFitnessApi.Infrastructure.Database.Entity;

namespace OcarinaFitnessApi.Infrastructure.Database.Persistence.Context
{
    public class UserIdentityContext : IdentityDbContext<UserEntity>
    {
        public UserIdentityContext(DbContextOptions<UserIdentityContext> opts) :base(opts) { }

    }
}
