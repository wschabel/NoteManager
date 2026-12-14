using System.ComponentModel.DataAnnotations;

namespace NoteManager.ViewModels
{
    public class NoteViewModel
    {
        public int Id { get; set; }

        public IFormFile? Image {  get; set; }

        public string? ExistingImageFileName { get; set; }

        public bool RemoveImage { get; set; }

        [Required(ErrorMessage = "Please enter a title.")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter some content.")]
        [StringLength(5000)]
        public string Content { get; set; } = string.Empty;
    }
}