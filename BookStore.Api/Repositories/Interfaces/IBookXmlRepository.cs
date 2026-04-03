using BookStore.Api.Models.Domain;

namespace BookStore.Api.Repositories.Interfaces
{
    public interface IBookXmlRepository
    {
        Task<List<Book>> GetAllAsync();
        Task<Book?> GetByIsbnAsync(string isbn);
        Task AddAsync(Book book);
        Task UpdateAsync(Book book);
        Task DeleteAsync(string isbn);
    }
}
