using MMP.Domain.Exceptions;

namespace MMP.Domain.Entities;

public class Playlist
{
    public const int MaxNameLength = 100;
    public const int MaxTracks = 100;

    private readonly List<PlaylistItem> _items = [];

    private Playlist() { } 

    public Playlist(Guid ownerId, string name, string? description = null)
    {
        Id = Guid.NewGuid();
        OwnerId = ownerId;
        Name = NormalizeName(name);
        Description = description?.Trim();
        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public Guid Id { get; private set; }
    public Guid OwnerId { get; private set; }
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    public IReadOnlyList<PlaylistItem> Items => _items.OrderBy(i => i.Position).ToList();

    public void AddTrack(Guid trackId)
    {
        if (_items.Any(i => i.TrackId == trackId))
            throw new DuplicateTrackException(Id, trackId);

        if (_items.Count >= MaxTracks)
            throw new PlaylistCapacityExceededException(Id, MaxTracks);

        _items.Add(new PlaylistItem(trackId, _items.Count + 1));
        Touch();
    }

    public void RemoveTrack(Guid trackId)
    {
        var item = _items.SingleOrDefault(i => i.TrackId == trackId)
                   ?? throw new TrackNotInPlaylistException(Id, trackId);

        _items.Remove(item);
        RenumberPositions();
        Touch();
    }

    public void Rename(string name)
    {
        Name = NormalizeName(name);
        Touch();
    }

    public void ChangeDescription(string? description)
    {
        Description = description?.Trim();
        Touch();
    }

    private void RenumberPositions()
    {
        var position = 1;
        foreach (var item in _items.OrderBy(i => i.Position))
            item.MoveTo(position++);
    }

    private void Touch() => UpdatedAtUtc = DateTime.UtcNow;

    private static string NormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidPlaylistNameException("Playlist name is required.");

        var trimmed = name.Trim();

        return trimmed.Length > MaxNameLength
            ? throw new InvalidPlaylistNameException(
                $"Playlist name must be at most {MaxNameLength} characters.")
            : trimmed;
    }
}