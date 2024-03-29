using AutoMapper;
using Microsoft.EntityFrameworkCore;
using OcarinaFitnessApi.Domain.Model;
using OcarinaFitnessApi.Domain.Repository;
using OcarinaFitnessApi.Infrastructure.Database.Entity;
using OcarinaFitnessApi.Infrastructure.Database.Persistence.Context;

namespace OcarinaFitnessApi.Infrastructure.Database.Persistence.Repository
{
    public class UserEntityRepository : UserRepository
    {

        private readonly PgContext _context;
        private readonly IMapper _mapper;


        public UserEntityRepository(PgContext pgContext, IMapper mapper)
        {
            _context = pgContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<User>> FindAll()
        {
            List<UserEntity> userEntities = await _context.UserEntities.ToListAsync();
            return _mapper.Map<List<User>>(userEntities);

        }


        public async Task<User?> FindUserById(Guid id)
        {
            UserEntity? userEntity = await _context.UserEntities.FirstOrDefaultAsync(user => user.Id == id);
            return _mapper.Map<User>(userEntity);
        }

        public async Task<User?> FindUserByEmail(string email)
        {
            UserEntity? userEntity = await _context.UserEntities.FirstOrDefaultAsync(user => user.Email == email);
            return _mapper.Map<User>(userEntity);
        }

        public async Task<User> SaveUser(User user)
        {
            UserEntity userEntity = _mapper.Map<UserEntity>(user);
            await _context.UserEntities.AddAsync(userEntity);
            await _context.SaveChangesAsync();
            return _mapper.Map<User>(userEntity);

        }

        public async Task UpdateUser(User user)
        {
            UserEntity entity = await _context.UserEntities.FirstOrDefaultAsync(u => u.Id == user.Id);
            _mapper.Map(user, entity);
            _mapper.Map<UserEntity>(user);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveUser(User user)
        {
            UserEntity userEntity = _mapper.Map<UserEntity>(user);
            _context.UserEntities.Remove(userEntity);
            await _context.SaveChangesAsync();
        }
    }
}
