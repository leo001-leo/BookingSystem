namespace BookingSystem.Services.Search
{
    using BookingSystem.Models;
    using BookingSystem.Models.Requests;

    public interface ISearchService
    {
        Task<Result<SearchRes>> SearchAsync(SearchReq req);
    }
}
