namespace BookStore.Api.Models.DTOs
{
    public class BookResponse
    {
        public string Isbn { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Language { get; set; } = "en";
        public string Category { get; set; } = string.Empty;
        public string? Cover { get; set; }
        public List<string> Authors { get; set; } = new();
        public int Year { get; set; }
        public decimal Price { get; set; }
    }
}
