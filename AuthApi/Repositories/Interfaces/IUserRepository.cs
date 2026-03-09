using AuthApi.Models;

namespace AuthApi.Repositories.Interfaces;

public interface IUserRepository
{
    Task<User> GetByEmail(string email);
    Task Add(User user);
}