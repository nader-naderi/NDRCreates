using Microsoft.EntityFrameworkCore;
using NDRCreates.Data;
using NDRCreates.Models.Entities;

namespace NDRCreates.Repositories
{
    public interface IBlogPostRepository
    {
        Task<IEnumerable<BlogPost>> GetAllAsync(int page, int pageSize, string search);
        Task<BlogPost> GetByIdAsync(int id);
        Task<BlogPost> AddAsync(BlogPost blogPost);
        Task<BlogPost> UpdateAsync(BlogPost blogPost);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }


    public class BlogPostRepository : IBlogPostRepository
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the BlogPostRepository with the database context.
        /// </summary>
        /// <param name="context">The application's database context.</param>
        public BlogPostRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves a paginated and searchable list of blog posts.
        /// </summary>
        public async Task<IEnumerable<BlogPost>> GetAllAsync(int page, int pageSize, string search)
        {
            var posts = _context.BlogPosts.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                posts = posts.Where(x => x.Title.ToLower().Contains(search.ToLower()) ||
                                         x.Content.ToLower().Contains(search.ToLower()));
            }

            return await posts.OrderByDescending(p => p.PublishedDate)
                              .Skip((page - 1) * pageSize)
                              .Take(pageSize)
                              .ToListAsync();
        }

        /// <summary>
        /// Retrieves a single blog post by its ID, including related Author and Category data.
        /// </summary>
        public async Task<BlogPost> GetByIdAsync(int id)
        {
            return await _context.BlogPosts
                                 .Include(b => b.Author)
                                 .Include(b => b.Category)
                                 .FirstOrDefaultAsync(m => m.Id == id);
        }

        /// <summary>
        /// Adds a new blog post to the database.
        /// </summary>
        public async Task<BlogPost> AddAsync(BlogPost blogPost)
        {
            await _context.BlogPosts.AddAsync(blogPost);
            await _context.SaveChangesAsync();
            return blogPost;
        }

        /// <summary>
        /// Updates an existing blog post in the database.
        /// </summary>
        public async Task<BlogPost> UpdateAsync(BlogPost blogPost)
        {
            _context.Entry(blogPost).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return blogPost;
        }

        /// <summary>
        /// Deletes a blog post by its ID.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            var blogPost = await _context.BlogPosts.FindAsync(id);
            if (blogPost == null)
            {
                return false;
            }
            _context.BlogPosts.Remove(blogPost);
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Checks if a blog post with a given ID exists.
        /// </summary>
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.BlogPosts.AnyAsync(e => e.Id == id);
        }
    }

}
