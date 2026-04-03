using BookStore.Api.Exceptions;
using BookStore.Api.Models.DTOs;
using System.Text.RegularExpressions;

namespace BookStore.Api.Validators
{
    public static class BookValidationHelper
    {
        private static readonly Regex LanguageCodeRegex = new(
        @"^[a-z]{2}(-[A-Z]{2})?$",
        RegexOptions.Compiled);
        public static void ValidateForCreate(CreateBookRequest request)
        {
            if (request is null)
            {
                throw new InvalidBookDataException("Request body is required.");
            }

            if (string.IsNullOrWhiteSpace(request.Isbn))
            {
                throw new InvalidBookDataException("ISBN is required.");
            }

            var isbn = request.Isbn.Trim();

            if (isbn.Length != 13 || !isbn.All(char.IsDigit))
            {
                throw new InvalidBookDataException("ISBN must be a 13-digit numeric value.");
            }

            if (string.IsNullOrWhiteSpace(request.Title))
            {
                throw new InvalidBookDataException("Title is required.");
            }

            if (string.IsNullOrWhiteSpace(request.Category))
            {
                throw new InvalidBookDataException("Category is required.");
            }

            if (request.Authors is null || request.Authors.Count == 0)
            {
                throw new InvalidBookDataException("At least one author is required.");
            }

            if (request.Authors.Any(string.IsNullOrWhiteSpace))
            {
                throw new InvalidBookDataException("Authors cannot contain empty values.");
            }

            var currentYear = DateTime.UtcNow.Year;

            if (request.Year < 1000 || request.Year > currentYear + 1)
            {
                throw new InvalidBookDataException($"Year must be between 1000 and {currentYear + 1}.");
            }

            if (request.Price <= 0)
            {
                throw new InvalidBookDataException("Price must be greater than 0.");
            }

            if (decimal.Round(request.Price, 2) != request.Price)
            {
                throw new InvalidBookDataException("Price can contain at most 2 decimal places.");
            }

            if (!string.IsNullOrWhiteSpace(request.Language))
            {
                var language = request.Language.Trim();

                if (!LanguageCodeRegex.IsMatch(language))
                {
                    throw new InvalidBookDataException("Language must be a valid code such as 'en' or 'en-US'.");
                }
            }

            if (!string.IsNullOrWhiteSpace(request.Cover) && request.Cover.Length > 50)
            {
                throw new InvalidBookDataException("Cover value is too long.");
            }
        }

        public static void ValidateForUpdate(UpdateBookRequest request)
        {
            if (request is null)
            {
                throw new InvalidBookDataException("Request body is required.");
            }

            if (string.IsNullOrWhiteSpace(request.Title))
            {
                throw new InvalidBookDataException("Title is required.");
            }

            if (string.IsNullOrWhiteSpace(request.Category))
            {
                throw new InvalidBookDataException("Category is required.");
            }

            if (request.Authors is null || request.Authors.Count == 0)
            {
                throw new InvalidBookDataException("At least one author is required.");
            }

            if (request.Authors.Any(string.IsNullOrWhiteSpace))
            {
                throw new InvalidBookDataException("Authors cannot contain empty values.");
            }

            var currentYear = DateTime.UtcNow.Year;

            if (request.Year < 1000 || request.Year > currentYear + 1)
            {
                throw new InvalidBookDataException($"Year must be between 1000 and {currentYear + 1}.");
            }

            if (request.Price <= 0)
            {
                throw new InvalidBookDataException("Price must be greater than 0.");
            }

            if (decimal.Round(request.Price, 2) != request.Price)
            {
                throw new InvalidBookDataException("Price can contain at most 2 decimal places.");
            }

            if (!string.IsNullOrWhiteSpace(request.Language))
            {
                var language = request.Language.Trim();

                if (!LanguageCodeRegex.IsMatch(language))
                {
                    throw new InvalidBookDataException("Language must be a valid code such as 'en' or 'en-US'.");
                }
            }

            if (!string.IsNullOrWhiteSpace(request.Cover) && request.Cover.Trim().Length > 50)
            {
                throw new InvalidBookDataException("Cover value is too long.");
            }
        }
    }
}
