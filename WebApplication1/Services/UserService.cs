using AutoMapper;
using WebApplication1.DTOs;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
   
    public interface IUserService
    {
       
        Task<List<UserDTO>> GetAllUsersAsync();

        
        Task<UserDTO?> GetUserByIdAsync(int id);

       
        Task<UserDTO> CreateUserAsync(CreateUserDTO userDto);

        
        Task<UserDTO?> UpdateUserAsync(int id, UpdateUserDTO userDto);

       
        Task<bool> DeleteUserAsync(int id);
    }

    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<List<UserDTO>> GetAllUsersAsync()
        {
            var users = _userRepository.GetAll<User>().ToList();
            return _mapper.Map<List<UserDTO>>(users);
        }

        public async Task<UserDTO?> GetUserByIdAsync(int id)
        {
            var user = _userRepository.GetById<User>(id);
            if (user == null) return null;
            return _mapper.Map<UserDTO>(user);
        }

        public async Task<UserDTO> CreateUserAsync(CreateUserDTO userDto)
        {
            var user = _mapper.Map<User>(userDto);
            var created = _userRepository.Create(user);
            return _mapper.Map<UserDTO>(created);
        }

        public async Task<UserDTO?> UpdateUserAsync(int id, UpdateUserDTO userDto)
        {
            var user = _userRepository.GetById<User>(id);
            if (user == null) return null;

            _mapper.Map(userDto, user);
            var updated = _userRepository.Update(user);
            return _mapper.Map<UserDTO>(updated);
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = _userRepository.GetById<User>(id);
            if (user == null) return false;

            return _userRepository.Delete(user);
        }
    }
}