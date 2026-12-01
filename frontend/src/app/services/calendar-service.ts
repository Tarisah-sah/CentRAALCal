import { inject, Service } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  CalendarItemDto,
  CreateEntreeDto,
  CreateEventDto,
  CreateRendezVousDto,
  CreateTacheDto,
  HorairePersonneDto,
  ProjetDto,
  UpdateItemDto,
} from '../models/calendar.models';

// Segment d'URL de l'API pour chaque catégorie (ex : PUT /api/Calendar/rdv/3)
export const SEGMENT_API: Record<CalendarItemDto['category'], string> = {
  Entree: 'entree',
  RendezVous: 'rdv',
  Tache: 'tache',
  Event: 'event',
};

@Service()
export class CalendarService {
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5110/api/Calendar';

  // Le rôle n'est plus envoyé : l'API calcule les droits à partir de l'organigramme
  getCalendarFeed(userId: number): Observable<CalendarItemDto[]> {
    const params = new HttpParams().set('currentUserId', userId);

    return this.http.get<CalendarItemDto[]>(this.apiUrl, { params });
  }

  createEntree(dto: CreateEntreeDto): Observable<any> {
    return this.http.post(`${this.apiUrl}/entree`, dto);
  }

  createRendezVous(dto: CreateRendezVousDto): Observable<any> {
    return this.http.post(`${this.apiUrl}/rdv`, dto);
  }

  // currentUserId : l'API vérifie qu'on peut confier la tâche à ce porteur
  createTache(dto: CreateTacheDto, currentUserId: number): Observable<any> {
    const params = new HttpParams().set('currentUserId', currentUserId);
    return this.http.post(`${this.apiUrl}/tache`, dto, { params });
  }

  ajouterCommentaire(tacheId: number, currentUserId: number, contenu: string): Observable<any> {
    const params = new HttpParams().set('currentUserId', currentUserId);
    return this.http.post(`${this.apiUrl}/tache/${tacheId}/commentaires`, { contenu }, { params });
  }

  // Horaires de moi + des personnes sous moi dans l'organigramme
  getHoraires(currentUserId: number): Observable<HorairePersonneDto[]> {
    const params = new HttpParams().set('currentUserId', currentUserId);
    return this.http.get<HorairePersonneDto[]>(this.apiUrl.replace('/Calendar', '/Horaires'), { params });
  }

  getProjets(): Observable<ProjetDto[]> {
    return this.http.get<ProjetDto[]>(this.apiUrl.replace('/Calendar', '/Projets'));
  }

  createEvent(dto: CreateEventDto): Observable<any> {
    return this.http.post(`${this.apiUrl}/event`, dto);
  }

  // L'id d'un élément du flux ressemble à "rdv-3" : on garde la partie numérique
  idNumerique(item: CalendarItemDto): number {
    return Number(item.id.substring(item.id.lastIndexOf('-') + 1));
  }

  updateItem(item: CalendarItemDto, currentUserId: number, dto: UpdateItemDto): Observable<void> {
    const params = new HttpParams().set('currentUserId', currentUserId);
    return this.http.put<void>(`${this.apiUrl}/${SEGMENT_API[item.category]}/${this.idNumerique(item)}`, dto, { params });
  }

  deleteItem(item: CalendarItemDto, currentUserId: number): Observable<void> {
    const params = new HttpParams().set('currentUserId', currentUserId);
    return this.http.delete<void>(`${this.apiUrl}/${SEGMENT_API[item.category]}/${this.idNumerique(item)}`, { params });
  }
}
