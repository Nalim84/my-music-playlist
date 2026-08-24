# User Story

## Context

MusicPlayer is the **library management** slice of a music streaming service.
The track catalog is curated by the platform; what the user builds and maintains
are their own playlists.

> This exercise implements library and playlist management. Audio playback
> itself is out of scope.

## Main story

> **As** a registered listener,
> **I want** to build and maintain my playlists from the catalog,
> **so that** I have collections organised by taste and occasion — and discover
> new tracks that fit what I already listen to.

### Acceptance criteria

| # | Criterion |
|---|---|
| 1 | I can create an account and sign in with e-mail and password |
| 2 | I can browse and search the catalog **without being authenticated** |
| 3 | I can only see and modify **my own** playlists |
| 4 | I can create, rename and delete playlists |
| 5 | I can add and remove tracks from a playlist |
| 6 | The same track cannot be added twice to the same playlist |
| 7 | I get track suggestions based on the playlist's current content |
| 8 | Every suggestion comes with the **reason** it was made |

## Domain model

```mermaid
classDiagram
    class User {
        +Guid Id
        +string Email
        +string DisplayName
    }

    class Playlist {
        +Guid Id
        +Guid OwnerId
        +string Name
        +AddTrack(trackId)
        +RemoveTrack(trackId)
    }

    class PlaylistItem {
        +Guid TrackId
        +int Position
    }

    class Track {
        +Guid Id
        +string Title
        +string Artist
        +string Genre
    }

    User "1" --> "0..*" Playlist
    Playlist "1" *-- "0..100" PlaylistItem
    PlaylistItem "0..*" --> "1" Track
```

`Playlist` is the **aggregate root**. Its items are created and destroyed with
it, and no code outside the entity can touch the collection: `_items` is private
and `PlaylistItem`'s constructor is `internal`.

`Track` is a **separate aggregate**. `PlaylistItem` links to it by `TrackId`, not
by object reference — otherwise one aggregate could mutate the other. Deleting a
playlist never touches the catalog.

### Why `PlaylistItem` instead of `List<Track>`

Ask *"what is the position of Everlong?"* — the question has no answer:

| Playlist | Position | Track |
|---|---|---|
| Rock Classics | 1 | Everlong |
| Rock Classics | 2 | Mr. Brightside |
| Workout Mix | 1 | Mr. Brightside |
| Workout Mix | 2 | Everlong |

`Position` belongs to the **link**, not to the track. A `List<Track>` has
nowhere to store it.

## Business rules

These rules live in the domain layer and are covered by unit tests that use no
database and no mocks.

### Playlist

| Rule | Where it is enforced |
|---|---|
| Name required, 1–100 characters, trimmed | `Playlist.NormalizeName` |
| Maximum of 100 tracks per playlist | `Playlist.AddTrack` |
| A track cannot be duplicated | `Playlist.AddTrack` + composite key on `PlaylistItems` |
| Positions always contiguous from 1 | `Playlist.RemoveTrack` (renumbers on removal) |
| Collection never mutated from outside the entity | private `_items`, exposed as `IReadOnlyList` |
| Only the owner reads or modifies it | `PlaylistAccess.EnsureOwnedBy` |

### Track (catalog)

Title, artist and genre are required; duration must be positive; release year
must be 1877 or later (the invention of the phonograph — anything earlier is
invalid data).

The catalog is **read-only** in this scope: it is populated by seed and exposes
no write operations.

### User

A valid, normalized e-mail (lowercase, trimmed), unique across the system. The
password never travels nor is stored in plain text — the domain only ever
receives the hash.

### Recommendation

A weighted, deterministic and explainable heuristic:

| Criterion | Points |
|---|---|
| Genre already present in the playlist | **+3** |
| Artist already present in the playlist | **+2** |
| Release year within ±3 of the playlist average | **+1** |

Tracks already in the playlist are excluded. Tracks scoring zero are not
suggested. Ties are broken by title, guaranteeing a stable output across runs.

**Why a rule and not a statistical model:** the goal is to demonstrate business
logic that is isolated and testable. The heuristic is reproducible, explainable
to the end user, and testable without infrastructure. The `TrackRecommender`
signature takes the catalog as a parameter, so swapping the strategy later
affects no other layer.

## Out of scope

Conscious decisions, not omissions:

- Audio playback and streaming
- Refresh tokens, password recovery, e-mail confirmation
- Public playlists and sharing between users
- Catalog CRUD (tracks are seeded)
- Manual reordering of tracks within a playlist