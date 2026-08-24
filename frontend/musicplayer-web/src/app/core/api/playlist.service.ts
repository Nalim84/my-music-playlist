import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { PagedResult, PlaylistDetail, PlaylistSummary, Recommendation, Track } from './models';

@Injectable({ providedIn: 'root' })
export class PlaylistService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/playlists`;

  list(): Observable<PlaylistSummary[]> {
    return this.http.get<PlaylistSummary[]>(this.baseUrl);
  }

  getById(id: string): Observable<PlaylistDetail> {
    return this.http.get<PlaylistDetail>(`${this.baseUrl}/${id}`);
  }

  create(name: string, description: string | null): Observable<PlaylistSummary> {
    return this.http.post<PlaylistSummary>(this.baseUrl, { name, description });
  }

  update(id: string, name: string, description: string | null): Observable<PlaylistSummary> {
    return this.http.put<PlaylistSummary>(`${this.baseUrl}/${id}`, { name, description });
  }

  remove(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  addTrack(playlistId: string, trackId: string): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${playlistId}/tracks`, { trackId });
  }

  removeTrack(playlistId: string, trackId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${playlistId}/tracks/${trackId}`);
  }

  recommendations(playlistId: string, limit = 6): Observable<Recommendation[]> {
    return this.http.get<Recommendation[]>(`${this.baseUrl}/${playlistId}/recommendations`, {
      params: new HttpParams().set('limit', limit)
    });
  }
}

@Injectable({ providedIn: 'root' })
export class TrackService {
  private readonly http = inject(HttpClient);

  search(term: string, page = 1, pageSize = 20): Observable<PagedResult<Track>> {
    let params = new HttpParams().set('page', page).set('pageSize', pageSize);
    if (term.trim()) {
      params = params.set('search', term.trim());
    }

    return this.http.get<PagedResult<Track>>(`${environment.apiBaseUrl}/tracks`, { params });
  }
}
