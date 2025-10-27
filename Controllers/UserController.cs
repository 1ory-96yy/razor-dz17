using AutoMapper;
using WebApplication12.Models;
using WebApplication12.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication12.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IMapper _mapper;

        public UserController(IMapper mapper)
        {
            _mapper = mapper;
        }

        [HttpGet("level1")]
        public ActionResult<UserDto> GetUser()
        {
            var user = new User { Id = 1, Name = "Anna", Email = "anna@example.com" };
            var userDto = _mapper.Map<UserDto>(user);
            return Ok(userDto);
        }

        [HttpGet("level2")]
        public ActionResult<IEnumerable<UserDto>> GetUsers()
        {
            var users = new List<User>
            {
                new User { Name = "Oleh", Age = 25, Address = new Address { City = "Kyiv", Street = "Main 1" } },
                new User { Name = "Ira", Age = 28, Address = new Address { City = "Lviv", Street = "Green 3" } }
            };
            var userDtos = _mapper.Map<List<UserDto>>(users);
            return Ok(userDtos);
        }

        [HttpGet("level3")]
        public ActionResult<IEnumerable<UserDto>> GetUsersWithRoles()
        {
            var users = new List<User>
            {
                new User
                {
                    Name = "Oleh",
                    Roles = new List<Role>
                    {
                        new Role { Name = "Admin" },
                        new Role { Name = "Guest" },
                        new Role { Name = "Editor" }
                    }
                }
            };
            var userDtos = _mapper.Map<List<UserDto>>(users);
            return Ok(userDtos);
        }
    }
}