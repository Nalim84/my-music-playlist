import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { PlaylistSummary } from '../../core/api/models';
import { PlaylistService } from '../../core/api/playlist.service';
import { problemMessage } from '../../core/api/problem';

@Component({
  selector: 'app-playlist-list',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './playlist-list.html'
})
export class PlaylistListComponent implements OnInit {
  private readonly playlists = inject(PlaylistService);
  private readonly fb = inject(FormBuilder);

  protected readonly items = signal<PlaylistSummary[]>([]);
  protected readonly loading = signal(true);
  protected readonly creating = signal(false);
  protected readonly showForm = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    description: ['']
  });

  ngOnInit(): void {
    this.load();
  }

  protected load(): void {
    this.loading.set(true);
    this.playlists.list().subscribe({
      next: items => {
        this.items.set(items);
        this.loading.set(false);
      },
      error: (err: unknown) => {
        this.error.set(problemMessage(err, 'Could not load your playlists.'));
        this.loading.set(false);
      }
    });
  }

  protected toggleForm(): void {
    this.showForm.update(open => !open);
    this.form.reset();
    this.error.set(null);
  }

  protected create(): void {
    if (this.form.invalid || this.creating()) {
      this.form.markAllAsTouched();
      return;
    }

    const { name, description } = this.form.getRawValue();
    this.creating.set(true);
    this.error.set(null);

    this.playlists.create(name, description || null).subscribe({
      next: created => {
        this.items.update(current => [created, ...current]);
        this.creating.set(false);
        this.showForm.set(false);
        this.form.reset();
      },
      error: (err: unknown) => {
        this.creating.set(false);
        this.error.set(problemMessage(err, 'Could not create the playlist.'));
      }
    });
  }

  protected remove(playlist: PlaylistSummary, event: MouseEvent): void {
    event.stopPropagation();
    event.preventDefault();

    if (!confirm(`Delete the playlist "${playlist.name}"?`)) {
      return;
    }

    this.playlists.remove(playlist.id).subscribe({
      next: () => this.items.update(current => current.filter(p => p.id !== playlist.id)),
      error: (err: unknown) => this.error.set(problemMessage(err, 'Could not delete the playlist.'))
    });
  }
}