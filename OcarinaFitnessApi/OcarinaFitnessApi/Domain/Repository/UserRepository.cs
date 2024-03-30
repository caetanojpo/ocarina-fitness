using OcarinaFitnessApi.Domain.Model;

namespace OcarinaFitnessApi.Domain.Repository
{
    public interface UserRepository
    {
        Task<User?> FindUserById(string id);
        Task<User?> FindUserByEmail(string email);
        Task<User?> FindUserByUsername(string username);
        Task<IEnumerable<User>> FindAll();
        Task<bool> SaveUser(User user);
        Task<bool> UpdateUser(User user);
        Task RemoveUser(User user);

        Task<bool> Login(string username, string password);
    }
}
