using HYS.Core.Abstractions;
using HYS.Core.Models;
using HYS.Data.Entity;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;



namespace HYS.Data.Repositories
{
    public class UsersRepository : IUsersRepository
    {
        private readonly MeetingDbContext _meetingDbContext;
        public UsersRepository(MeetingDbContext context)
        {
            _meetingDbContext = context;
        }
        public async Task<List<User>> GetUsers()
        {
            var userEntities = await _meetingDbContext.Users
                .AsNoTracking()
                .ToListAsync();

            var users = userEntities
                .Select(u => User.Create(u.Id, u.Name).User)
                .ToList();

            return users;
        }

        public async Task<int> CreateUser(User user)
        {
            var userEntity = new UserEntity
            {
                Id = user.Id,
                Name = user.Name
            };
            await _meetingDbContext.Users.AddAsync(userEntity);
            await _meetingDbContext.SaveChangesAsync();

            return userEntity.Id;
        }

        public async Task<int> DeleteUser(int id)
        {
            var user = await _meetingDbContext.Users.FindAsync(id);
            _meetingDbContext.Users.Remove(user);
            await _meetingDbContext.SaveChangesAsync();

            return id;
        }

        public async Task<User?> GetUserById(int id)
        {
            var entity = await _meetingDbContext.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (entity == null)
                return null;

            var (user,error) = User.Create(entity.Id, entity.Name);
            if(!string.IsNullOrEmpty(error))
                throw new InvalidOperationException($"Invalid user in database: {error}");

            return user;

        }

    }
}
