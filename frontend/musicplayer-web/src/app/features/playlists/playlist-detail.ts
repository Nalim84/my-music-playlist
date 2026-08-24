import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { DurationPipe } from '../../core/api/duration.pipe';
import { PlaylistDetail, Recommendation, Track } from '../../core/api/models';
import { PlaylistService, TrackService } from '../../core/api/playlist.service';
import { problemMessage } from '../../core/api/problem';

@Component({
  selector: 'app-playlist-detail',
  imports: [ReactiveFormsModule, RouterLink, DurationPipe],
  templateUrl: './playlist-detail.html'
})
export class PlaylistDetailComponent implements OnInit {
  private readonly playlists = inject(PlaylistService);
  private readonly tracks = inject(TrackService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly fb = inject(FormBuilder);

  private playlistId = '';

  protected readonly playlist = signal<PlaylistDetail | null>(null);
  protected readonly recommendations = signal<Recommendation[]>([]);
  protected readonly searchResults = signal<Track[]>([]);
  protected readonly loading = signal(true);
  protected readonly editing = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly presentTrackIds = computed(
    () => new Set(this.playlist()?.tracks.map(t => t.trackId) ?? [])
  );

  protected readonly editForm = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    description: ['']
  });

  protected readonly searchForm = this.fb.nonNullable.group({ term: [''] });

  ngOnInit(): void {
    this.playlistId = this.route.snapshot.paramMap.get('id') ?? '';
    this.load();
  }

  private load(): void {
    this.loading.set(true);
    this.playlists.getById(this.playlistId).subscribe({
      next: detail => {
        this.playlist.set(detail);
        this.editForm.patchValue({ name: detail.name, description: detail.description ?? '' });
        this.loading.set(false);
        this.loadRecommendations();
      },
      error: (err: unknown) => {
        this.loading.set(false);
        this.error.set(problemMessage(err, 'Playlist not found.'));
      }
    });
  }

  private loadRecommendations(): void {
    this.playlists.recommendations(this.playlistId).subscribe({
      next: items => this.recommendations.set(items),
      error: () => this.recommendations.set([])
    });
  }

  protected toggleEdit(): void {
    this.editing.update(open => !open);
    const current = this.playlist();
    if (current) {
      this.editForm.patchValue({ name: current.name, description: current.description ?? '' });
    }
  }

  protected saveEdit(): void {
    if (this.editForm.invalid) {
      this.editForm.markAllAsTouched();
      return;
    }

    const { name, description } = this.editForm.getRawValue();
    this.playlists.update(this.playlistId, name, description || null).subscribe({
      next: summary => {
        this.playlist.update(current =>
          current ? { ...current, name: summary.name, description: summary.description } : current
        );
        this.editing.set(false);
      },
      error: (err: unknown) => this.error.set(problemMessage(err, 'Could not save the playlist.'))
    });
  }

  protected search(): void {
    const term = this.searchForm.getRawValue().term;
    this.tracks.search(term, 1, 12).subscribe({
      next: page => this.searchResults.set(page.items),
      error: (err: unknown) => this.error.set(problemMessage(err, 'Catalog search failed.'))
    });
  }

  protected addTrack(track: Track): void {
    this.error.set(null);
    this.playlists.addTrack(this.playlistId, track.id).subscribe({
      next: () => this.load(),
      error: (err: unknown) => this.error.set(problemMessage(err, 'Could not add the track.'))
    });
  }

  protected removeTrack(trackId: string): void {
    this.error.set(null);
    this.playlists.removeTrack(this.playlistId, trackId).subscribe({
      next: () => this.load(),
      error: (err: unknown) => this.error.set(problemMessage(err, 'Could not remove the track.'))
    });
  }

  protected deletePlaylist(): void {
    const current = this.playlist();
    if (!current || !confirm(`Delete the playlist "${current.name}"?`)) {
      return;
    }

    this.playlists.remove(this.playlistId).subscribe({
      next: () => void this.router.navigate(['/playlists']),
      error: (err: unknown) => this.error.set(problemMessage(err, 'Could not delete the playlist.'))
    });
  }
}