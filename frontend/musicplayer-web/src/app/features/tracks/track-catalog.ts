import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { DurationPipe } from '../../core/api/duration.pipe';
import { PagedResult, Track } from '../../core/api/models';
import { TrackService } from '../../core/api/playlist.service';
import { problemMessage } from '../../core/api/problem';

@Component({
  selector: 'app-track-catalog',
  imports: [ReactiveFormsModule, DurationPipe],
  templateUrl: './track-catalog.html'
})
export class TrackCatalogComponent implements OnInit {
  private readonly tracks = inject(TrackService);
  private readonly fb = inject(FormBuilder);

  protected readonly page = signal<PagedResult<Track> | null>(null);
  protected readonly loading = signal(true);
  protected readonly error = signal<string | null>(null);

  protected readonly form = this.fb.nonNullable.group({ term: [''] });

  ngOnInit(): void {
    this.load(1);
  }

  protected search(): void {
    this.load(1);
  }

  protected load(page: number): void {
    this.loading.set(true);
    this.error.set(null);

    this.tracks.search(this.form.getRawValue().term, page).subscribe({
      next: result => {
        this.page.set(result);
        this.loading.set(false);
      },
      error: (err: unknown) => {
        this.loading.set(false);
        this.error.set(problemMessage(err, 'Could not load the catalog.'));
      }
    });
  }
}