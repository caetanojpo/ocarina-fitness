using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OcarinaFitnessApi.Domain.Model;
using OcarinaFitnessApi.Domain.Repository;
using OcarinaFitnessApi.Infrastructure.Database.Entity;
using OcarinaFitnessApi.Infrastructure.Database.Persistence.Context;

namespace OcarinaFitnessApi.Infrastructure.Database.Persistence.Repository
{
    public class UserEntityRepository : UserRepository
    {

        private readonly UserIdentityContext _context;
        private readonly UserManager<UserEntity> _userManager;
        private readonly IMapper _mapper;
        private readonly SignInManager<UserEntity> _signInManager;


        public UserEntityRepository(UserIdentityContext identityDbContext, UserManager<UserEntity> userManager, IMapper mapper, SignInManager<UserEntity> signInManager)
        {
            _context = identityDbContext;
            _mapper = mapper;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<IEnumerable<User>> FindAll()
        {
            List<UserEntity> userEntities = await _signInManager.UserManager.Users.ToListAsync();
            return _mapper.Map<List<User>>(userEntities);

        }


        public async Task<User?> FindUserById(string id)
        {
            UserEntity? userEntity = await _signInManager.UserManager.Users.FirstOrDefaultAsync(u => u.Id == id); 
            return _mapper.Map<User>(userEntity);
        }

        public async Task<User?> FindUserByEmail(string email)
        {
            UserEntity? userEntity = await _signInManager.UserManager.Users.FirstOrDefaultAsync(u => u.Email == email);
            return _mapper.Map<User>(userEntity);
        }

        public async Task<bool> SaveUser(User user)
        {
            UserEntity userEntity = _mapper.Map<UserEntity>(user);
            IdentityResult result = await _userManager.CreateAsync(userEntity, user.Password);
            
            return result.Succeeded;

        }

        public async Task<bool> UpdateUser(User user)
        {
            UserEntity entity = await _userManager.FindByIdAsync(user.Id);
            _mapper.Map(user, entity);
            var result = await _userManager.UpdateAsync(entity);

            return result.Succeeded;
            //UserEntity entity = await _userManager.FindByIdAsync(user.Id);
            //_mapper.Map(user, entity);
            //_mapper.Map<UserEntity>(user);
            //await _userManager.UpdateAsync(entity);
        }

        public async Task RemoveUser(User user)
        {
            UserEntity userEntity = _mapper.Map<UserEntity>(user);
            _userManager.DeleteAsync(userEntity);
             await _context.SaveChangesAsync();
        }

        public async Task<bool> Login(string username, string password)
        {
            SignInResult result = await _signInManager.PasswordSignInAsync(username, password, false, false);
            
            return result.Succeeded;
            
        }

        public async Task<User> FindUserByUsername(string username)
        {
            UserEntity userEntity = await _signInManager.UserManager.Users.FirstOrDefaultAsync(u => u.NormalizedUserName == username.ToUpper());
            return _mapper.Map<User>(userEntity);
        }
    }
}
