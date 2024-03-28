using OcarinaFitnessApi.Domain.Model;

namespace OcarinaFitnessApi.Domain.Repository
{
    public interface UserRepository
    {
        Task<User?> FindUserById(Guid id);
        Task<User?> FindUserByEmail(string email);
        Task<IEnumerable<User>> FindAll();
        Task SaveUser(User user);
        Task UpdateUser();
        Task RemoveUser(User user);
    }
}
