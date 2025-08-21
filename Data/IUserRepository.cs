// Data/IUserRepository.cs
using System.Threading.Tasks;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
    Task<User?> GetByEmailAsync(string email);
    Task<int> CreateAsync(string username, string email);
}
