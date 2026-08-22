namespace MMP.Domain.Entities;

public class PlaylistItem
{
    public Guid TrackId { get; private set; }
    public int Position { get; private set; }
}