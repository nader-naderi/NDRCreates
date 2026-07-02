using System.ComponentModel.DataAnnotations;

namespace NDRCreates.Models.ViewModels
{
    public class UploadPackageViewModel
    {
        public string Title { get; set; }
        public string Description { get; set; }

        // Unity Package File .unitypackage or .zip
        public ICollection<IFormFile> PackageFiles { get; set; }

        // Package Thumbnail .png etc
        public ICollection<IFormFile> ThumbnailFiles { get; set; }

        public string Version { get; set; } = "1.0.0";
    }

    public class EditPackageViewModel
    {
        // The Id is a hidden field in the form, used to identify the record being edited.
        public int Id { get; set; }

        // Title is required and has a maximum length.
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
        public string Title { get; set; }

        // Description is required and has a maximum length.
        [Required(ErrorMessage = "Description is required.")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; }

        // This property is used for uploading a new thumbnail image.
        // It's not required for a successful edit, as the user might not want to change the thumbnail.
        [Display(Name = "Thumbnail Image")]
        public IFormFile ThumbnailFile { get; set; }

        // This property is used for re-uploading the main Unity package file.
        // It's optional for a successful edit.
        [Display(Name = "Package File")]
        public IFormFile PackageFile { get; set; }
    }
}
