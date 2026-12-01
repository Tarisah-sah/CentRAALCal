import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { Observable } from 'rxjs';
import { UtilisateurDto } from '../models/calendar.models';

/**
 * Remplace la connexion : la maquette simule "qui on est" avec un profil fictif
 * choisi dans le sélecteur "Voir en tant que". Les droits sont calculés côté API
 * à partir de l'organigramme.
 */
@Injectable({ providedIn: 'root' })
export class ProfilService {
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5110/api';

  utilisateurCourant = signal<UtilisateurDto | null>(null);

  getUtilisateurs(): Observable<UtilisateurDto[]> {
    return this.http.get<UtilisateurDto[]>(`${this.apiUrl}/Utilisateurs`);
  }

  changerProfil(utilisateur: UtilisateurDto): void {
    this.utilisateurCourant.set(utilisateur);
  }
}
