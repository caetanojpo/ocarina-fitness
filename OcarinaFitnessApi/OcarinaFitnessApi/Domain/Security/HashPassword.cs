namespace OcarinaFitnessApi.Domain.Security
{
    public interface HashPassword
    {
        Task<string> Encode(string password);
    }
}
