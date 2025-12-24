using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        
        [HttpGet]
        [Produces("application/json")]
        public async Task<ActionResult<ApiResponse<List<UserDTO>>>> GetUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            var response = new ApiResponse<List<UserDTO>>
            {
                Success = true,
                Message = "пользователи получены",
                Data = users
            };
            return Ok(response);
        }

        /// <summary>
        /// получить пользователя по id
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<UserDTO>>> GetUser(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound(new ApiResponse<UserDTO>
                {
                    Success = false,
                    Message = "пользователь не найден"
                });
            }

            return Ok(new ApiResponse<UserDTO>
            {
                Success = true,
                Message = "пользователь найден",
                Data = user
            });
        }

        /// <summary>
        /// создать нового пользователя
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<UserDTO>>> CreateUser([FromBody] CreateUserDTO userDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new ApiResponse<UserDTO>
                {
                    Success = false,
                    Message = "неверные данные",
                    Errors = errors
                });
            }

            var user = await _userService.CreateUserAsync(userDto);
            return CreatedAtAction(nameof(GetUser), new { id = user.Id },
                new ApiResponse<UserDTO>
                {
                    Success = true,
                    Message = "пользователь создан",
                    Data = user
                });
        }

        /// <summary>
        /// обновить пользователя
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<UserDTO>>> UpdateUser(int id, [FromBody] UpdateUserDTO userDto)
        {
            var user = await _userService.UpdateUserAsync(id, userDto);
            if (user == null)
            {
                return NotFound(new ApiResponse<UserDTO>
                {
                    Success = false,
                    Message = "пользователь не найден"
                });
            }

            return Ok(new ApiResponse<UserDTO>
            {
                Success = true,
                Message = "пользователь обновлен",
                Data = user
            });
        }

        /// <summary>
        /// удалить пользователя
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse>> DeleteUser(int id)
        {
            var result = await _userService.DeleteUserAsync(id);
            if (!result)
            {
                return NotFound(new ApiResponse
                {
                    Success = false,
                    Message = "пользователь не найден"
                });
            }

            return Ok(new ApiResponse
            {
                Success = true,
                Message = "пользователь удален"
            });
        }
    }
}