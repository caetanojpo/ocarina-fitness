using OcarinaFitnessApi.Domain.Model;

namespace OcarinaFitnessApi.Domain.Repository
{
    public interface UserRepository
    {
        Task<User?> FindUserById(Guid id);
        Task<User?> FindUserByEmail(string email);
        Task<IEnumerable<User>> FindAll();
        Task<User> SaveUser(User user);
        Task UpdateUser(User user);
        Task RemoveUser(User user);
    }
}
