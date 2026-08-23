using FluentAssertions;
using MMP.Application.Abstractions.Persistence;
using MMP.Application.Common.Exceptions;
using MMP.Domain.Entities;
using MMP.Domain.Exceptions;
using NSubstitute;

namespace MMP.Application.Tests.Playlist
{
    public class PlaylistTrackHandlersTests
    {
        private readonly IPlaylistRepository _playlists = Substitute.For<IPlaylistRepository>();
        private readonly ITrackRepository _tracks = Substitute.For<ITrackRepository>();
        private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();

        private readonly Guid _ownerId = Guid.NewGuid();
        private readonly Guid _strangerId = Guid.NewGuid();
        private readonly Guid _trackId = Guid.NewGuid();

        [Fact]
        public async Task Create_PersistsPlaylistOwnedByRequester()
        {
            var handler = new CreatePlaylistHandler(_playlists, _unitOfWork);

            var result = await handler.Handle(new CreatePlaylistCommand(_ownerId, "Rock Nacional", "classicos"));

            result.Name.Should().Be("Rock Nacional");
            result.Description.Should().Be("classicos");
            result.TrackCount.Should().Be(0);
            await _playlists.Received(1).AddAsync(
                Arg.Is<Playlist>(p => p.OwnerId == _ownerId && p.Name == "Rock Nacional"),
                Arg.Any<CancellationToken>());
            await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task List_ReturnsOnlySummariesOfTheRequestingOwner()
        {
            var mine = new Playlist(_ownerId, "Rock Nacional");
            mine.AddTrack(Guid.NewGuid());
            _playlists.ListByOwnerAsync(_ownerId, Arg.Any<CancellationToken>())
                      .Returns([mine]);
            var handler = new ListPlaylistsHandler(_playlists);

            var result = await handler.Handle(new ListPlaylistsQuery(_ownerId));

            result.Should().ContainSingle();
            result[0].Name.Should().Be("Rock Nacional");
            result[0].TrackCount.Should().Be(1);
        }

        [Fact]
        public async Task GetById_WhenOwned_ReturnsDetailWithTrackMetadata()
        {
            var track = new Track("Garota de Ipanema", "Tom Jobim", "Bossa Nova", 180, 1964);
            var playlist = new Playlist(_ownerId, "Bossa");
            playlist.AddTrack(track.Id);
            _playlists.GetByIdAsync(playlist.Id, Arg.Any<CancellationToken>()).Returns(playlist);
            _tracks.GetByIdsAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>()).Returns([track]);
            var handler = new GetPlaylistByIdHandler(_playlists, _tracks);

            var result = await handler.Handle(new GetPlaylistByIdQuery(playlist.Id, _ownerId));

            result.Tracks.Should().ContainSingle();
            result.Tracks[0].Title.Should().Be("Garota de Ipanema");
            result.Tracks[0].Position.Should().Be(1);
            result.TotalDurationSeconds.Should().Be(180);
        }

        [Fact]
        public async Task GetById_WhenRequesterIsNotTheOwner_ThrowsNotFoundToAvoidLeakingExistence()
        {
            var playlist = new Playlist(_ownerId, "Bossa");
            _playlists.GetByIdAsync(playlist.Id, Arg.Any<CancellationToken>()).Returns(playlist);
            var handler = new GetPlaylistByIdHandler(_playlists, _tracks);

            var act = () => handler.Handle(new GetPlaylistByIdQuery(playlist.Id, _strangerId));

            await act.Should().ThrowAsync<NotFoundException>();
        }

        [Fact]
        public async Task GetById_WhenMissing_ThrowsNotFound()
        {
            _playlists.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Playlist?)null);
            var handler = new GetPlaylistByIdHandler(_playlists, _tracks);

            var act = () => handler.Handle(new GetPlaylistByIdQuery(Guid.NewGuid(), _ownerId));

            await act.Should().ThrowAsync<NotFoundException>();
        }

        [Fact]
        public async Task Update_WhenOwned_RenamesAndSaves()
        {
            var playlist = new Playlist(_ownerId, "Bossa");
            _playlists.GetByIdAsync(playlist.Id, Arg.Any<CancellationToken>()).Returns(playlist);
            var handler = new UpdatePlaylistHandler(_playlists, _unitOfWork);

            var result = await handler.Handle(new UpdatePlaylistCommand(playlist.Id, _ownerId, "MPB", "novo"));

            result.Name.Should().Be("MPB");
            playlist.Name.Should().Be("MPB");
            playlist.Description.Should().Be("novo");
            await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Update_WhenRequesterIsNotTheOwner_ThrowsAndDoesNotSave()
        {
            var playlist = new Playlist(_ownerId, "Bossa");
            _playlists.GetByIdAsync(playlist.Id, Arg.Any<CancellationToken>()).Returns(playlist);
            var handler = new UpdatePlaylistHandler(_playlists, _unitOfWork);

            var act = () => handler.Handle(new UpdatePlaylistCommand(playlist.Id, _strangerId, "Hack", null));

            await act.Should().ThrowAsync<NotFoundException>();
            playlist.Name.Should().Be("Bossa");
            await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Delete_WhenOwned_RemovesAndSaves()
        {
            var playlist = new Playlist(_ownerId, "Bossa");
            _playlists.GetByIdAsync(playlist.Id, Arg.Any<CancellationToken>()).Returns(playlist);
            var handler = new DeletePlaylistHandler(_playlists, _unitOfWork);

            await handler.Handle(new DeletePlaylistCommand(playlist.Id, _ownerId));

            _playlists.Received(1).Remove(playlist);
            await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Delete_WhenRequesterIsNotTheOwner_ThrowsAndRemovesNothing()
        {
            var playlist = new Playlist(_ownerId, "Bossa");
            _playlists.GetByIdAsync(playlist.Id, Arg.Any<CancellationToken>()).Returns(playlist);
            var handler = new DeletePlaylistHandler(_playlists, _unitOfWork);

            var act = () => handler.Handle(new DeletePlaylistCommand(playlist.Id, _strangerId));

            await act.Should().ThrowAsync<NotFoundException>();
            _playlists.DidNotReceive().Remove(Arg.Any<Playlist>());
        }

        [Fact]
        public async Task AddTrack_WhenTrackExistsInCatalog_AddsAndSaves()
        {
            var playlist = new Playlist(_ownerId, "Bossa");
            _playlists.GetByIdAsync(playlist.Id, Arg.Any<CancellationToken>()).Returns(playlist);
            _tracks.ExistsAsync(_trackId, Arg.Any<CancellationToken>()).Returns(true);

            await AddHandler.Handle(new AddTrackToPlaylistCommand(playlist.Id, _ownerId, _trackId));

            playlist.Items.Should().ContainSingle().Which.TrackId.Should().Be(_trackId);
            await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task AddTrack_WhenTrackIsNotInCatalog_ThrowsNotFoundAndSavesNothing()
        {
            var playlist = new Playlist(_ownerId, "Bossa");
            _playlists.GetByIdAsync(playlist.Id, Arg.Any<CancellationToken>()).Returns(playlist);
            _tracks.ExistsAsync(_trackId, Arg.Any<CancellationToken>()).Returns(false);

            var act = () => AddHandler.Handle(new AddTrackToPlaylistCommand(playlist.Id, _ownerId, _trackId));

            await act.Should().ThrowAsync<NotFoundException>();
            playlist.Items.Should().BeEmpty();
            await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task AddTrack_WhenAlreadyPresent_PropagatesDomainInvariant()
        {
            var playlist = new Playlist(_ownerId, "Bossa");
            playlist.AddTrack(_trackId);
            _playlists.GetByIdAsync(playlist.Id, Arg.Any<CancellationToken>()).Returns(playlist);
            _tracks.ExistsAsync(_trackId, Arg.Any<CancellationToken>()).Returns(true);

            var act = () => AddHandler.Handle(new AddTrackToPlaylistCommand(playlist.Id, _ownerId, _trackId));

            await act.Should().ThrowAsync<DuplicateTrackException>();
        }

    }
