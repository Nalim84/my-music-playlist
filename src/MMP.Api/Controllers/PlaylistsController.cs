using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MMP.Api.Common;
using MMP.Api.Contracts;
using MMP.Application.Abstractions.Messaging;
using MMP.Application.Playlists;
using MMP.Application.Tracks;
using MMP.Application.Tracks.Operations;

namespace MMP.Api.Controllers
{
    [ApiController]
    [Route("api/playlists")]
    [Authorize]
    public sealed class PlaylistsController(
        ICommandHandler<CreatePlaylistCommand, PlaylistSummaryDto> createPlaylist,
        ICommandHandler<UpdatePlaylistCommand, PlaylistSummaryDto> updatePlaylist,
        ICommandHandler<DeletePlaylistCommand> deletePlaylist,
        ICommandHandler<AddTrackToPlaylistCommand> addTrack,
        ICommandHandler<RemoveTrackFromPlaylistCommand> removeTrack,
        IQueryHandler<ListPlaylistsQuery, IReadOnlyList<PlaylistSummaryDto>> listPlaylists,
        IQueryHandler<GetPlaylistByIdQuery, PlaylistDetailDto> getPlaylist,
        IQueryHandler<GetRecommendationsQuery, IReadOnlyList<RecommendationDto>> getRecommendations) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<PlaylistSummaryDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<PlaylistSummaryDto>>> List(CancellationToken ct) =>
            Ok(await listPlaylists.Handle(new ListPlaylistsQuery(User.GetUserId()), ct));

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(PlaylistDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PlaylistDetailDto>> GetById(Guid id, CancellationToken ct) =>
            Ok(await getPlaylist.Handle(new GetPlaylistByIdQuery(id, User.GetUserId()), ct));

        [HttpPost]
        [ProducesResponseType(typeof(PlaylistSummaryDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PlaylistSummaryDto>> Create(CreatePlaylistRequest request, CancellationToken ct)
        {
            var created = await createPlaylist.Handle(
                new CreatePlaylistCommand(User.GetUserId(), request.Name, request.Description), ct);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(PlaylistSummaryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PlaylistSummaryDto>> Update(
            Guid id, UpdatePlaylistRequest request, CancellationToken ct) =>
            Ok(await updatePlaylist.Handle(
                new UpdatePlaylistCommand(id, User.GetUserId(), request.Name, request.Description), ct));

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            await deletePlaylist.Handle(new DeletePlaylistCommand(id, User.GetUserId()), ct);
            return NoContent();
        }

        [HttpPost("{id:guid}/tracks")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> AddTrack(Guid id, AddTrackRequest request, CancellationToken ct)
        {
            await addTrack.Handle(new AddTrackToPlaylistCommand(id, User.GetUserId(), request.TrackId), ct);
            return NoContent();
        }

        [HttpDelete("{id:guid}/tracks/{trackId:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RemoveTrack(Guid id, Guid trackId, CancellationToken ct)
        {
            await removeTrack.Handle(new RemoveTrackFromPlaylistCommand(id, User.GetUserId(), trackId), ct);
            return NoContent();
        }

        [HttpGet("{id:guid}/recommendations")]
        [ProducesResponseType(typeof(IReadOnlyList<RecommendationDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IReadOnlyList<RecommendationDto>>> Recommendations(
            Guid id, [FromQuery] int limit = 10, CancellationToken ct = default) =>
            Ok(await getRecommendations.Handle(new GetRecommendationsQuery(id, User.GetUserId(), limit), ct));
    }

}
