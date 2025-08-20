
using HYS.Core.Abstractions;
using HYS.Core.Models;
using Microsoft.VisualBasic;
using System.ComponentModel;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;

namespace HYS.Service.Services
{
    public class UsersService : IUsersService
    {
        private readonly IUsersRepository _userRepository;
        public UsersService(IUsersRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<List<User>> GetAllUsers()
        {
            return await _userRepository.GetUsers();
        }
        public async Task<int> CreateNewUser(User user)
        {
            return await _userRepository.CreateUser(user);
        }
        public async Task<int> DeleteUser(int id)
        {
            return await _userRepository.DeleteUser(id);
        }
        public int NumberOfUsers()
        {
            return _userRepository.GetUsers().Result.Count;
        }
        public async Task<User?> GetUserById(int id)
        {
            return await _userRepository.GetUserById(id);
        }
    }
}
