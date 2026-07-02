using Microsoft.EntityFrameworkCore;
using NDRCreates.Data;
using NDRCreates.Models.Entities;

namespace NDRCreates.Repositories
{
    public interface IUserRepository
    {
        Task<IEnumerable<BasicUser>> GetAllUsersAsync();
    }


    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the UserRepository.
        /// </summary>
        /// <param name="context">The application's database context.</param>
        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves all users from the database.
        /// </summary>
        public async Task<IEnumerable<BasicUser>> GetAllUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }
    }

}
