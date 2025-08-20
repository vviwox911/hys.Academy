using HYS.Core.Models;

namespace HYS.Service.Services
{
    public interface IUsersService
    {
        Task<int> CreateNewUser(User user);
        Task<int> DeleteUser(int id);
        Task<List<User>> GetAllUsers();
        Task<User?> GetUserById(int id);
        int NumberOfUsers();
    }
}