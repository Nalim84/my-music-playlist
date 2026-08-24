namespace MMP.Domain.Entities;

public class PlaylistItem
{
    private PlaylistItem() { }

    internal PlaylistItem(Guid trackId, int position)
    {
        TrackId = trackId;
        Position = position;
        AddedAtUtc = DateTime.UtcNow;
    }

    public Guid PlaylistId { get; private set; }
    public Guid TrackId { get; private set; }
    public int Position { get; private set; }
    public DateTime AddedAtUtc { get; private set; }

    internal void MoveTo(int position) => Position = position;
}