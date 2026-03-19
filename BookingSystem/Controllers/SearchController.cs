namespace BookingSystem.Controllers
{
    using BookingSystem.Models;
    using BookingSystem.Models.Requests;
    using BookingSystem.Services.Search;
    using Microsoft.AspNetCore.Mvc;
    using System.Threading.Tasks;

    [ApiController]
    [Route("api/[controller]")]
    public class SearchController(ISearchService searchService) : ControllerBase
    {
        private readonly ISearchService _searchService = searchService;

        [HttpPost]
        public async Task<IActionResult> Search([FromBody] SearchReq req)
        {
            Result<SearchRes> res = await _searchService.SearchAsync(req);

            return Ok(res);
        }

        //This endpoint is left for testing the global exception handling.
        [HttpGet("error")]
        public IActionResult ThrowError()
        {
            throw new Exception("This is a test exception");
        }
    }
}
