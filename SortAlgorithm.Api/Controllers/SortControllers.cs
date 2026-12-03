using Microsoft.AspNetCore.Mvc;
using SortAlgorithm.Core.Common;
using SortAlgorithm.Core.Models;
using SortAlgorithm.Core.Services;

namespace SortAlgorithm.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SortController : ControllerBase
{
    private readonly SortingService _sortingService;

    public SortController(SortingService sortingService)
    {
        _sortingService = sortingService;
    }

    // GET api/sort/algorithms
    [HttpGet("algorithms")]
    public ActionResult<IEnumerable<string>> GetAlgorithms()
    {
        return Ok(Enum.GetNames<SortingAlgorithmType>());
    }

    // POST api/sort
    [HttpPost]
    public ActionResult<SortResponse> Sort([FromBody] SortRequest request)
    {
        if (request.Numbers.Length == 0)
        {
            return BadRequest(new { error = "Numbers must contain at least one value." });
        }

        try
        {
            var result = _sortingService.Sort(request.Numbers, request.Algorithm);
            return Ok(SortResponse.From(result));
        }
        catch (NotSupportedException ex)
        {
            return StatusCode(StatusCodes.Status501NotImplemented, new { error = ex.Message });
        }
    }
}