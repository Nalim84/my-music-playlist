import { Routes } from '@angular/router';
import { authGuard } from './core/auth/auth.guard';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'tracks' },
  {
    path: 'login',
    title: 'Entrar - MusicPlayer',
    loadComponent: () => import('./features/auth/login').then(m => m.LoginComponent)
  },
  {
    path: 'tracks',
    title: 'Catalogo - MusicPlayer',
    loadComponent: () => import('./features/tracks/track-catalog').then(m => m.TrackCatalogComponent)
  },
  {
    path: 'playlists',
    title: 'Minhas playlists - MusicPlayer',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/playlists/playlist-list').then(m => m.PlaylistListComponent)
  },
  {
    path: 'playlists/:id',
    title: 'Playlist - MusicPlayer',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/playlists/playlist-detail').then(m => m.PlaylistDetailComponent)
  },
  { path: '**', redirectTo: 'tracks' }
];
