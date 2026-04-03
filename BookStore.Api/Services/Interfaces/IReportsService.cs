namespace BookStore.Api.Services.Interfaces
{
    public interface IReportsService
    {
        Task<string> GenerateBooksHtmlReportAsync();
    }
}
