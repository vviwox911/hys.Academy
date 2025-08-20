using HYS.Core.Models;

namespace HYS.Core.Abstractions
{
    public interface IUsersRepository
    {
        Task<int> CreateUser(User user);
        Task<int> DeleteUser(int id);
        Task<User?> GetUserById(int id);
        Task<List<User>> GetUsers();

    }
}
