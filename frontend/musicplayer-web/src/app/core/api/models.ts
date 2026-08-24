/** Contratos espelhando os DTOs expostos pela API. */

export interface AuthResult {
  token: string;
  expiresAtUtc: string;
  userId: string;
  email: string;
  displayName: string;
}

export interface Track {
  id: string;
  title: string;
  artist: string;
  genre: string;
  album: string | null;
  durationSeconds: number;
  releaseYear: number;
}

export interface PlaylistSummary {
  id: string;
  name: string;
  description: string | null;
  trackCount: number;
  createdAtUtc: string;
  updatedAtUtc: string;
}

export interface PlaylistTrack {
  trackId: string;
  position: number;
  title: string;
  artist: string;
  genre: string;
  album: string | null;
  durationSeconds: number;
  releaseYear: number;
}

export interface PlaylistDetail {
  id: string;
  name: string;
  description: string | null;
  totalDurationSeconds: number;
  createdAtUtc: string;
  updatedAtUtc: string;
  tracks: PlaylistTrack[];
}

export interface Recommendation {
  track: Track;
  score: number;
  reasons: string[];
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface ProblemDetails {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
}
