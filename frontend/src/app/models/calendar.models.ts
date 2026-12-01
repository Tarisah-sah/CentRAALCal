export interface UtilisateurDto {
  userId: number;
  nom: string;
  prenom: string;
  nomComplet: string;
  email: string;
  fonction: string;               // intitulé affiché, ne donne aucun droit
  serviceId: number;
  serviceNom: string;
  // Organigramme
  managerId: number | null;       // N+1 (null = sommet)
  managerNom: string | null;
  nbPersonnesSousResponsabilite: number; // tous niveaux
  estResponsable: boolean;
}

export interface CalendarItemDto {
  id: string;
  title: string;
  start: string;
  end: string;
  category: 'Event' | 'Entree' | 'RendezVous' | 'Tache';
  subType?: string;
  description?: string;
  location?: string;
  ownerName: string;
  participants: string[];
  linkedItems: string[];
  peutModifier: boolean; // calculé par l'API selon l'organigramme
  proprietaireId: number;  // auteur, organisateur ou porteur de la tâche
  participantIds: number[];
  projetId: number | null; // tâches
  tacheIdsLiees: number[]; // rendez-vous
  commentaires: CommentaireDto[]; // tâches
}

export interface CommentaireDto {
  commentaireId: number;
  auteur: string;
  contenu: string;
  dateCreation: string;
}

export interface ProjetDto {
  projetId: number;
  nomProjet: string;
  echeance: string;
}

export type StatutTache = 'Pas commencé' | 'En cours' | 'Terminé';
export type TypeEntree = 'Congé' | 'Maladie' | 'Télétravail' | 'Autre';

export interface UpdateEntreeDto { dateDebut: string; dateFin: string; typeEntree: TypeEntree; }
export interface UpdateRendezVousDto { titre: string; lieu: string; rdvDate: string; note?: string; tacheIds: number[]; }
export interface UpdateTacheDto {
  titre: string; echeance: string; status: StatutTache; notes?: string;
  responsableId: number; projetId: number | null; participantIds: number[];
}
export interface UpdateEventDto { titre: string; lieu: string; eventDate: string; note?: string; }
export type UpdateItemDto = UpdateEntreeDto | UpdateRendezVousDto | UpdateTacheDto | UpdateEventDto;

export interface CreateEntreeDto {
  dateDebut: string;
  dateFin: string;
  typeEntree: 'Congé' | 'Maladie' | 'Télétravail' | 'Autre';
  userId: number;
}

export interface CreateRendezVousDto {
  titre: string;
  lieu: string;
  rdvDate: string;
  note?: string;
  userId: number;
  participantIds: number[];
  tacheIds: number[];
}

export interface CreateTacheDto {
  titre: string;
  responsableId: number;
  echeance: string;
  status: StatutTache;
  notes?: string;
  projetId?: number | null;
  participantIds: number[];
}

export interface CreateEventDto {
  titre: string;
  lieu: string;
  eventDate: string;
  note?: string;
  userId: number;
  participantIds: number[];
  publierSurPortail: boolean;
}

// Horaires habituels (vue « Horaires de l'équipe » et heures grisées du calendrier)
export interface PlageHoraireDto {
  jourSemaine: number; // 1 = lundi ... 7 = dimanche
  heureDebut: string;  // "08:30"
  heureFin: string;
}

export interface HorairePersonneDto {
  userId: number;
  nomComplet: string;
  fonction: string;
  plages: PlageHoraireDto[];
}
