using BookStore.Api.Repositories.Interfaces;
using BookStore.Api.Services.Interfaces;
using System.Net;
using System.Text;

namespace BookStore.Api.Services
{
    public class ReportsService : IReportsService
    {
        private readonly IBookXmlRepository _bookXmlRepository;

        public ReportsService(IBookXmlRepository bookXmlRepository)
        {
            _bookXmlRepository = bookXmlRepository;
        }
        public async Task<string> GenerateBooksHtmlReportAsync()
        {
            var books = (await _bookXmlRepository.GetAllAsync())
                .OrderBy(book => book.Title, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var html = new StringBuilder();

            html.AppendLine("""
            <!DOCTYPE html>
            <html lang="en">
            <head>
                <meta charset="UTF-8">
                <meta name="viewport" content="width=device-width, initial-scale=1.0">
                <title>Books Report</title>
                <style>
                    body {
                        font-family: Arial, sans-serif;
                        margin: 40px;
                    }

                    table {
                        border-collapse: collapse;
                        width: 100%;
                        max-width: 900px;
                    }

                    th, td {
                        border: 1px solid #333;
                        padding: 14px 18px;
                        text-align: left;
                        vertical-align: top;
                    }

                    th {
                        font-weight: bold;
                    }
                </style>
            </head>
            <body>
                <table>
                    <thead>
                        <tr>
                            <th>title</th>
                            <th>author</th>
                            <th>category</th>
                            <th>Year</th>
                            <th>price</th>
                        </tr>
                    </thead>
                    <tbody>
            """);

            foreach (var book in books)
            {
                var title = WebUtility.HtmlEncode(book.Title);
                var authors = WebUtility.HtmlEncode(string.Join(", ", book.Authors));
                var category = WebUtility.HtmlEncode(book.Category);
                var year = book.Year.ToString();
                var price = book.Price.ToString("0.00");

                html.AppendLine($"""
                <tr>
                    <td>{title}</td>
                    <td>{authors}</td>
                    <td>{category}</td>
                    <td>{year}</td>
                    <td>{price}</td>
                </tr>
                """);
            }

            html.AppendLine("""
                    </tbody>
                </table>
            </body>
            </html>
            """);

            return html.ToString();
        }
    }
}
