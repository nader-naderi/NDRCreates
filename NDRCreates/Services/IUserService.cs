using NDRCreates.Models.Entities;
using NDRCreates.Repositories;

namespace NDRCreates.Services
{
    public interface IUserService
    {
        Task<IEnumerable<BasicUser>> GetAllUsersAsync();
    }


    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<BasicUser>> GetAllUsersAsync()
        {
            return await _userRepository.GetAllUsersAsync();
        }
    }
}
