using HYS.API.Contracts;
using HYS.Service.Services;
using Microsoft.AspNetCore.Mvc;

namespace HYS.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUsersService _usersService;
        public UsersController(IUsersService usersService)
        {
            _usersService = usersService;
        }


        [HttpPost]
        public async Task<ActionResult<int>> CreateUser([FromBody] UsersRequest request)
        {
            var (user, error) = Core.Models.User.Create(
                _usersService.NumberOfUsers() + 1,
                request.Name);


            if (string.IsNullOrEmpty(request.Name))
            {
                return BadRequest(error);
            }
            var userId = await _usersService.CreateNewUser(user);
            return Ok(userId);
        }
        [HttpGet]
        public async Task<ActionResult<List<UsersResponse>>> GetUsers()
        {
            var users = await _usersService.GetAllUsers();

            var responce = users.Select(u => new UsersResponse(u.Id, u.Name));
            return Ok(responce);
        }
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteUser(int id)
        {
            return Ok(await _usersService.DeleteUser(id));
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult> GetUserById(int id)
        {
           var user = await _usersService.GetUserById(id);
            return Ok(user);
        }
}
}
