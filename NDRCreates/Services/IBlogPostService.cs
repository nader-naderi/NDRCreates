using NDRCreates.Models.Entities;
using NDRCreates.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NDRCreates.Services
{
    /// <summary>
    /// Defines the contract for the Blog Post service layer.
    /// This abstracts the business logic from the controller.
    /// </summary>
    public interface IBlogPostService
    {
        Task<IEnumerable<BlogPost>> GetPaginatedPostsAsync(int page, int pageSize, string search);
        Task<BlogPost> GetPostDetailsAsync(int id);
        Task<BlogPost> CreatePostAsync(BlogPost blogPost);
        Task<bool> UpdatePostAsync(BlogPost blogPost);
        Task<bool> DeletePostAsync(int id);
        Task<bool> PostExistsAsync(int id);
    }

    public class BlogPostService : IBlogPostService
    {
        private readonly IBlogPostRepository _blogPostRepository;

        public BlogPostService(IBlogPostRepository blogPostRepository)
        {
            _blogPostRepository = blogPostRepository;
        }

        public async Task<IEnumerable<BlogPost>> GetPaginatedPostsAsync(int page, int pageSize, string search)
        {
            return await _blogPostRepository.GetAllAsync(page, pageSize, search);
        }

        public async Task<BlogPost> GetPostDetailsAsync(int id)
        {
            return await _blogPostRepository.GetByIdAsync(id);
        }

        public async Task<BlogPost> CreatePostAsync(BlogPost blogPost)
        {
            return await _blogPostRepository.AddAsync(blogPost);
        }

        public async Task<bool> UpdatePostAsync(BlogPost blogPost)
        {
            var updatedPost = await _blogPostRepository.UpdateAsync(blogPost);
            return updatedPost != null;
        }

        public async Task<bool> DeletePostAsync(int id)
        {
            return await _blogPostRepository.DeleteAsync(id);
        }

        public async Task<bool> PostExistsAsync(int id)
        {
            return await _blogPostRepository.ExistsAsync(id);
        }
    }   
}
