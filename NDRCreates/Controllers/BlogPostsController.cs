using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NDRCreates.Models.Entities;
using NDRCreates.Models.ViewModels;
using NDRCreates.Services;
using NDRCreates.Services.FileUploadService;
using Microsoft.AspNetCore.Identity; // Added for UserManager

namespace NDRCreates.Controllers
{
    /// <summary>
    /// Controller for managing blog posts, handling CRUD operations and data retrieval.
    /// This controller now uses the Service Layer Pattern for a cleaner separation of concerns.
    /// </summary>
    public class BlogPostsController : Controller
    {
        private readonly IBlogPostService _blogPostService;
        private readonly IUserService _userService;
        private readonly ICategoryService _categoryService;
        private readonly IFileUploadService _fileUploadService;
        private readonly UserManager<BasicUser> _userManager; // Added for accessing user information

        /// <summary>
        /// Initializes a new instance of the BlogPostsController.
        /// </summary>
        public BlogPostsController(
            IBlogPostService blogPostService,
            IUserService userService,
            ICategoryService categoryService,
            IFileUploadService fileUploadService,
            UserManager<BasicUser> userManager) // Added UserManager here
        {
            _blogPostService = blogPostService;
            _userService = userService;
            _categoryService = categoryService;
            _fileUploadService = fileUploadService;
            _userManager = userManager;
        }

        // GET: BlogPosts
        /// <summary>
        /// Displays a paginated list of blog posts. Supports filtering by a search query.
        /// </summary>
        public async Task<IActionResult> Index(int page = 1, string search = "")
        {
            const int pageSize = 3;
            var posts = await _blogPostService.GetPaginatedPostsAsync(page, pageSize, search);
            return View(posts);
        }

        // GET: BlogPosts/Details/5
        /// <summary>
        /// Displays the details of a specific blog post, including its related Author and Category.
        /// </summary>
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var blogPost = await _blogPostService.GetPostDetailsAsync(id.Value);

            if (blogPost == null)
            {
                return NotFound();
            }

            return View(blogPost);
        }

        // GET: BlogPosts/Create
        /// <summary>
        /// Displays the form for creating a new blog post.
        /// </summary>
        public async Task<IActionResult> Create()
        {
            ViewData["UserId"] = new SelectList(await _userService.GetAllUsersAsync(), "Id", "UserName");
            ViewData["CategoryId"] = new SelectList(await _categoryService.GetAllCategoriesAsync(), "Id", "Name");
            return View();
        }

        // POST: BlogPosts/Create
        /// <summary>
        /// Handles the form submission for creating a new blog post.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateBlogPostViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Get the currently logged-in user.
                var currentUser = await _userManager.GetUserAsync(User);
                if (currentUser == null)
                {
                    ModelState.AddModelError("", "You must be logged in to create a blog post.");
                    return View(model);
                }

                // Upload the thumbnail image using your new service and get the file path.
                var thumbnailPath = await _fileUploadService.SaveFileAsync(model.ThumbnailImage, "thumbnails");

                // Map the data from the ViewModel to the data model.
                var blogPost = new BlogPost
                {
                    Title = model.Title,
                    Content = model.Content,
                    // CORRECT: Assign the UserId from the logged-in user, not the model.
                    UserId = currentUser.Id,
                    CategoryId = model.CategoryId,
                    PublishedDate = DateTime.Now,
                    ThumbnailPath = thumbnailPath,
                    Comments = [],
                    Likes = [],
                    Tags = [],
                };

                await _blogPostService.CreatePostAsync(blogPost);
                return RedirectToAction(nameof(Index));
            }

            // Repopulate ViewData for the dropdowns.
            ViewData["UserId"] = new SelectList(await _userService.GetAllUsersAsync(), "Id", "UserName", model.UserId);
            ViewData["CategoryId"] = new SelectList(await _categoryService.GetAllCategoriesAsync(), "Id", "Name", model.CategoryId);
            return View(model);
        }

        // GET: BlogPosts/Edit/5
        /// <summary>
        /// Displays the form for editing an existing blog post.
        /// </summary>
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var blogPost = await _blogPostService.GetPostDetailsAsync(id.Value);
            if (blogPost == null)
            {
                return NotFound();
            }

            ViewData["UserId"] = new SelectList(await _userService.GetAllUsersAsync(), "Id", "UserName", blogPost.UserId);
            ViewData["CategoryId"] = new SelectList(await _categoryService.GetAllCategoriesAsync(), "Id", "Name", blogPost.CategoryId);
            return View(blogPost);
        }

        // POST: BlogPosts/Edit/5
        /// <summary>
        /// Handles the form submission for updating an existing blog post.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Content,UserId,PublishedDate,CategoryId")] BlogPost blogPost)
        {
            if (id != blogPost.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _blogPostService.UpdatePostAsync(blogPost);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _blogPostService.PostExistsAsync(blogPost.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["UserId"] = new SelectList(await _userService.GetAllUsersAsync(), "Id", "UserName", blogPost.UserId);
            ViewData["CategoryId"] = new SelectList(await _categoryService.GetAllCategoriesAsync(), "Id", "Name", blogPost.CategoryId);
            return View(blogPost);
        }

        // GET: BlogPosts/Delete/5
        /// <summary>
        /// Displays the confirmation page for deleting a blog post.
        /// </summary>
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var blogPost = await _blogPostService.GetPostDetailsAsync(id.Value);

            if (blogPost == null)
            {
                return NotFound();
            }

            return View(blogPost);
        }

        // POST: BlogPosts/Delete/5
        /// <summary>
        /// Confirms and executes the deletion of a blog post.
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var isDeleted = await _blogPostService.DeletePostAsync(id);
            if (!isDeleted)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
