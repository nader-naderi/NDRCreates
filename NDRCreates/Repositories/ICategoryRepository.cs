using Microsoft.EntityFrameworkCore;
using NDRCreates.Data;
using NDRCreates.Models.Entities;

namespace NDRCreates.Repositories
{
    public interface ICategoryRepository
    {
        /// <summary>
        /// Retrieves all categories.
        /// </summary>
        Task<IEnumerable<Category>> GetAllCategoriesAsync();
    }

    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the CategoryRepository.
        /// </summary>
        /// <param name="context">The application's database context.</param>
        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves all categories from the database.
        /// </summary>
        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await _context.Categories.ToListAsync();
        }
    }
}
