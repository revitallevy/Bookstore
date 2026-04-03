using System.ComponentModel.DataAnnotations;

namespace BookStore.Api.Models.DTOs
{
    public class CreateBookRequest
    {
        [Required]
        public string Isbn { get; set; } = string.Empty;

        [Required]
        public string Title { get; set; } = string.Empty;
        public string Language { get; set; } = "en";

        [Required]
        public string Category { get; set; } = string.Empty;
        public string? Cover { get; set; }
        public List<string> Authors { get; set; } = new();
        public int Year { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }
    }
}
