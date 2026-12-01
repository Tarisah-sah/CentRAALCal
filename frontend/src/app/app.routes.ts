import { Routes } from '@angular/router';
import { Calendrier } from './calendrier/calendrier';

export const routes: Routes = [
  { path: '', redirectTo: 'calendrier', pathMatch: 'full' },
  { path: 'calendrier', component: Calendrier },
  { path: '**', redirectTo: 'calendrier' }
];
