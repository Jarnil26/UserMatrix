using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.DTOs;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<User>> GetUsers()
        {
            return Ok(_userService.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<User> GetUser(Guid id)
        {
            var user = _userService.GetById(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPost]
        public ActionResult<User> CreateUser(UserCreateDto userDto)
        {
            var user = new User
            {
                Name = userDto.Name,
                Email = userDto.Email,
                Role = userDto.Role
            };

            var createdUser = _userService.Create(user);
            return CreatedAtAction(nameof(GetUser), new { id = createdUser.Id }, createdUser);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateUser(Guid id, UserUpdateDto userDto)
        {
            var user = _userService.GetById(id);
            if (user == null) return NotFound();

            if (!string.IsNullOrEmpty(userDto.Name)) user.Name = userDto.Name;
            if (!string.IsNullOrEmpty(userDto.Email)) user.Email = userDto.Email;
            if (!string.IsNullOrEmpty(userDto.Role)) user.Role = userDto.Role;

            var updatedUser = _userService.Update(id, user);
            if (updatedUser == null) return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUser(Guid id)
        {
            if (!_userService.Delete(id)) return NotFound();
            return NoContent();
        }
    }
}
