using BookStore.Api.Exceptions;
using BookStore.Api.Models.Domain;
using BookStore.Api.Models.DTOs;
using BookStore.Api.Repositories.Interfaces;
using BookStore.Api.Services.Interfaces;
using BookStore.Api.Validators;

namespace BookStore.Api.Services
{
    public class BooksService : IBooksService
    {
        private readonly IBookXmlRepository _bookXmlRepository;

        public BooksService(IBookXmlRepository bookXmlRepository)
        {
            _bookXmlRepository = bookXmlRepository;
        }
        public async Task<BookResponse> CreateAsync(CreateBookRequest request)
        {
            BookValidationHelper.ValidateForCreate(request);

            var isbn = request.Isbn.Trim();

            var existingBook = await _bookXmlRepository.GetByIsbnAsync(request.Isbn);

            if (existingBook is not null)
            {
                throw new DuplicateIsbnException(request.Isbn);
            }

            var book = new Book
            {
                Isbn = isbn,
                Title = request.Title.Trim(),
                Category = request.Category.Trim(),
                Authors = request.Authors
               .Where(a => !string.IsNullOrWhiteSpace(a))
               .Select(a => a.Trim())
               .ToList(),
                Year = request.Year,
                Price = request.Price,
                Language = string.IsNullOrWhiteSpace(request.Language) ? "en" : request.Language.Trim(),
                Cover = string.IsNullOrWhiteSpace(request.Cover) ? null : request.Cover.Trim()
            };

            await _bookXmlRepository.AddAsync(book);

            return MapToResponse(book);
        }

        public async Task DeleteAsync(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
            {
                throw new InvalidBookDataException("ISBN is required.");
            }

            var normalizedIsbn = isbn.Trim();

            var existingBook = await _bookXmlRepository.GetByIsbnAsync(normalizedIsbn);

            if (existingBook is null)
            {
                throw new BookNotFoundException(normalizedIsbn);
            }

            await _bookXmlRepository.DeleteAsync(normalizedIsbn);
        }

        public async Task<IReadOnlyList<BookResponse>> GetAllAsync()
        {
            var books = await _bookXmlRepository.GetAllAsync();

            return books
                .Select(MapToResponse)
                .ToList();
        }

        public async Task<BookResponse> GetByIsbnAsync(string isbn)
        {
            var book = await _bookXmlRepository.GetByIsbnAsync(isbn);

            if (book is null)
            {
                throw new BookNotFoundException(isbn);
            }

            return MapToResponse(book);
        }

        public async Task<BookResponse> UpdateAsync(string isbn, UpdateBookRequest request)
        {
            if (string.IsNullOrWhiteSpace(isbn))
            {
                throw new InvalidBookDataException("ISBN is required.");
            }

            BookValidationHelper.ValidateForUpdate(request);

            var normalizedIsbn = isbn.Trim();

            var existingBook = await _bookXmlRepository.GetByIsbnAsync(normalizedIsbn);

            if (existingBook is null)
            {
                throw new BookNotFoundException(normalizedIsbn);
            }

            var updatedBook = new Book
            {
                Isbn = normalizedIsbn,
                Title = request.Title.Trim(),
                Category = request.Category.Trim(),
                Authors = request.Authors
                    .Where(a => !string.IsNullOrWhiteSpace(a))
                    .Select(a => a.Trim())
                    .ToList(),
                Year = request.Year,
                Price = request.Price,
                Language = string.IsNullOrWhiteSpace(request.Language) ? "en" : request.Language.Trim(),
                Cover = string.IsNullOrWhiteSpace(request.Cover) ? null : request.Cover.Trim()
            };

            await _bookXmlRepository.UpdateAsync(updatedBook);

            return MapToResponse(updatedBook);
        }

        private static BookResponse MapToResponse(Book book)
        {
            return new BookResponse
            {
                Isbn = book.Isbn,
                Title = book.Title,
                Language = book.Language,
                Category = book.Category,
                Cover = book.Cover,
                Authors = book.Authors.ToList(),
                Year = book.Year,
                Price = book.Price
            };
        }
    }
}
