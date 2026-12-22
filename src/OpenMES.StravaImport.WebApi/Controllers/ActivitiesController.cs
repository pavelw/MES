using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpenMES.StravaImport.Core.Models;
using OpenMES.StravaImport.Infrastructure.Data;

namespace OpenMES.StravaImport.WebApi.Controllers;

[ApiController]
[Route("api/strava/activities")]
public sealed class ActivitiesController(StravaImportDbContext dbContext) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<StravaActivity>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<StravaActivity>>> GetAll(CancellationToken cancellationToken)
    {
        var activities = await dbContext.Activities
            .AsNoTracking()
            .OrderByDescending(activity => activity.StartDateUtc)
            .ToListAsync(cancellationToken);

        return Ok(activities);
    }
}
