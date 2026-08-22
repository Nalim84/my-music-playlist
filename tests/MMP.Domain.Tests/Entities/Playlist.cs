namespace MMP.Domain.Entities;

public class Playlist
{
    private readonly List<PlaylistItem> _items = [];

    public Playlist(Guid ownerId, string name)
    {
        OwnerId = ownerId;
        Name = name;
    }

    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid OwnerId { get; private set; }
    public string Name { get; private set; }


    public IReadOnlyCollection<PlaylistItem> Items => _items.AsReadOnly();
}