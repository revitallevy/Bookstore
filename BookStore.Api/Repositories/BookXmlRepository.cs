using BookStore.Api.Exceptions;
using BookStore.Api.Models.Configuration;
using BookStore.Api.Models.Domain;
using BookStore.Api.Repositories.Interfaces;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.Xml.Linq;

namespace BookStore.Api.Repositories
{
    public class BookXmlRepository : IBookXmlRepository
    {
        private static readonly SemaphoreSlim _semaphore = new(1, 1);
        private readonly string _filePath;

        public BookXmlRepository(IOptions<XmlStorageOptions> options, IWebHostEnvironment environment)
        {
            var configuredPath = options.Value.FilePath;

            if (string.IsNullOrWhiteSpace(configuredPath))
            {
                throw new InvalidOperationException("XmlStorage:FilePath is not configured.");
            }

            _filePath = Path.IsPathRooted(configuredPath)
                ? configuredPath
                : Path.Combine(environment.ContentRootPath, configuredPath);
        }
        public async Task AddAsync(Book book)
        {
            ArgumentNullException.ThrowIfNull(book);

            await _semaphore.WaitAsync();

            try
            {
                var document = LoadDocument();
                var root = document.Root;

                if (root is null || root.Name != "bookstore")
                {
                    throw new InvalidOperationException("Invalid XML format. Root element 'bookstore' was not found.");
                }

                var existingBookElement = root.Elements("book")
                    .FirstOrDefault(x =>
                        string.Equals(
                            (string?)x.Element("isbn"),
                            book.Isbn,
                            StringComparison.OrdinalIgnoreCase));

                if (existingBookElement is not null)
                {
                    throw new DuplicateIsbnException(book.Isbn);
                }

                root.Add(MapBookToElement(book));

                document.Save(_filePath);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task DeleteAsync(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
            {
                throw new InvalidBookDataException("ISBN is required.");
            }

            var normalizedIsbn = isbn.Trim();

            await _semaphore.WaitAsync();

            try
            {
                var document = LoadDocument();
                var root = document.Root;

                if (root is null || root.Name != "bookstore")
                {
                    throw new InvalidOperationException("Invalid XML format. Root element 'bookstore' was not found.");
                }

                var existingBookElement = root.Elements("book")
                    .FirstOrDefault(x =>
                        string.Equals(
                            (string?)x.Element("isbn"),
                            normalizedIsbn,
                            StringComparison.OrdinalIgnoreCase));

                if (existingBookElement is null)
                {
                    throw new BookNotFoundException(normalizedIsbn);
                }

                existingBookElement.Remove();

                document.Save(_filePath);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public Task<List<Book>> GetAllAsync()
        {
            var document = LoadDocument();
            var books = document.Root?
                .Elements("book")
                .Select(MapBook)
                .ToList() ?? new List<Book>();

            return Task.FromResult(books);
        }

        public Task<Book?> GetByIsbnAsync(string isbn)
        {
            var normalizedIsbn = isbn.Trim();

            var document = LoadDocument();

            var bookElement = document.Root?
                .Elements("book")
                .FirstOrDefault(x =>
                    string.Equals(
                        (string?)x.Element("isbn"),
                        normalizedIsbn,
                        StringComparison.OrdinalIgnoreCase));

            var book = bookElement is null ? null : MapBook(bookElement);

            return Task.FromResult(book);
        }

        public async Task UpdateAsync(Book book)
        {
            ArgumentNullException.ThrowIfNull(book);

            await _semaphore.WaitAsync();

            try
            {
                var document = LoadDocument();
                var root = document.Root;

                if (root is null || root.Name != "bookstore")
                {
                    throw new InvalidOperationException("Invalid XML format. Root element 'bookstore' was not found.");
                }

                var existingBookElement = root.Elements("book")
                    .FirstOrDefault(x =>
                        string.Equals(
                            (string?)x.Element("isbn"),
                            book.Isbn,
                            StringComparison.OrdinalIgnoreCase));

                if (existingBookElement is null)
                {
                    throw new BookNotFoundException(book.Isbn);
                }

                existingBookElement.ReplaceWith(MapBookToElement(book));

                document.Save(_filePath);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        private XDocument LoadDocument()
        {
            if (!File.Exists(_filePath))
            {
                var newDocument = new XDocument(new XElement("bookstore"));
                newDocument.Save(_filePath);
                return newDocument;
            }

            var content = File.ReadAllText(_filePath);

            if (string.IsNullOrWhiteSpace(content))
            {
                var newDocument = new XDocument(new XElement("bookstore"));
                newDocument.Save(_filePath);
                return newDocument;
            }

            var document = XDocument.Load(_filePath);

            if (document.Root is null || document.Root.Name != "bookstore")
            {
                throw new InvalidOperationException("Invalid XML format. Root element 'bookstore' was not found.");
            }

            return document;
        }

        private static XElement MapBookToElement(Book book)
        {
            var bookElement = new XElement("book",
                new XAttribute("category", book.Category),
                new XElement("isbn", book.Isbn),
                new XElement("title",
                    new XAttribute("lang", string.IsNullOrWhiteSpace(book.Language) ? "en" : book.Language),
                    book.Title),
                book.Authors.Select(author => new XElement("author", author)),
                new XElement("year", book.Year),
                new XElement("price", book.Price.ToString(CultureInfo.InvariantCulture))
            );

            if (!string.IsNullOrWhiteSpace(book.Cover))
            {
                bookElement.Add(new XAttribute("cover", book.Cover));
            }

            return bookElement;
        }

        private static Book MapBook(XElement bookElement)
        {
            return new Book
            {
                Isbn = (string?)bookElement.Element("isbn") ?? string.Empty,
                Title = (string?)bookElement.Element("title") ?? string.Empty,
                Language = (string?)bookElement.Element("title")?.Attribute("lang") ?? "en",
                Category = (string?)bookElement.Attribute("category") ?? string.Empty,
                Cover = (string?)bookElement.Attribute("cover"),
                Authors = bookElement.Elements("author")
                    .Select(author => author.Value)
                    .ToList(),
                Year = ParseInt(bookElement.Element("year")?.Value),
                Price = ParseDecimal(bookElement.Element("price")?.Value)
            };
        }

        private static int ParseInt(string? value)
        {
            return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result)
                ? result
                : 0;
        }

        private static decimal ParseDecimal(string? value)
        {
            return decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var result)
                ? result
                : 0m;
        }
    }
}
