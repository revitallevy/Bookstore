using BookStore.Api.Models.DTOs;

namespace BookStore.Api.Services.Interfaces
{
    public interface IBooksService
    {
        Task<IReadOnlyList<BookResponse>> GetAllAsync();
        Task<BookResponse> GetByIsbnAsync(string isbn);
        Task<BookResponse> CreateAsync(CreateBookRequest request);
        Task<BookResponse> UpdateAsync(string isbn, UpdateBookRequest request);
        Task DeleteAsync(string isbn);
    }
}
