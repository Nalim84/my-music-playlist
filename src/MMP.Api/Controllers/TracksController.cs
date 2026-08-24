using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MMP.Application.Abstractions.Messaging;
using MMP.Application.Common;
using MMP.Application.Tracks;
using MMP.Application.Tracks.Handlers;
using MMP.Application.Tracks.Operations;

namespace MMP.Api.Controllers
{
    [ApiController]
    [Route("api/tracks")]
    [AllowAnonymous]
    public sealed class TracksController(IQueryHandler<SearchTracksQuery, PagedResult<TrackDto>> searchTracks) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<TrackDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<TrackDto>>> Search([FromQuery] string? search, [FromQuery] int page = 1, 
            [FromQuery] int pageSize = SearchTracksHandler.DefaultPageSize, CancellationToken ct = default) =>
            Ok(await searchTracks.Handle(new SearchTracksQuery(search, page, pageSize), ct));
    }
}
