using EventPass.Application.Catalogue;
using Microsoft.AspNetCore.Mvc;

namespace EventPass.Api.Features.Catalogue;

[ApiController]
[Route("api/catalogue")]
public sealed class CatalogueController(CatalogueService catalogueService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<CatalogueActivityDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<CatalogueActivityDto>>> Get(
        CancellationToken cancellationToken)
    {
        var activities = await catalogueService.GetActivitiesAsync(cancellationToken);
        return Ok(activities);
    }
}
