using System.ComponentModel.DataAnnotations;

namespace NDRCreates.Models.ViewModels
{
    public class CreateBlogPostViewModel
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Content is required.")]
        public string Content { get; set; }

        [Required(ErrorMessage = "Author is required.")]
        public string UserId { get; set; }

        [Required(ErrorMessage = "Category is required.")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Thumbnail image is required.")]
        public IFormFile ThumbnailImage { get; set; }
    }
}
