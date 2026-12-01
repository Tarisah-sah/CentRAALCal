import { Component, OnInit, HostListener, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { FullCalendarModule } from '@fullcalendar/angular';
import { CalendarOptions } from 'fullcalendar';
import dayGridPlugin from 'fullcalendar/daygrid';
import timeGridPlugin from 'fullcalendar/timegrid';
import listPlugin from 'fullcalendar/list';
import interactionPlugin from 'fullcalendar/interaction';
import bootstrap5Plugin from '@fullcalendar/bootstrap5';
import frLocale from 'fullcalendar/locales/fr';

import { ProfilService } from '../services/profil-service';
import { CalendarService } from '../services/calendar-service';
import { CalendarItemDto, HorairePersonneDto, ProjetDto, StatutTache, TypeEntree, UtilisateurDto } from '../models/calendar.models';
import { HttpErrorResponse } from '@angular/common/http';

export interface IosDayCell {
  date: Date;
  dayNumber: number;
  isCurrentMonth: boolean;
  isToday: boolean;
  isSelected: boolean;
  items: CalendarItemDto[];
}

@Component({
  selector: 'app-calendrier',
  standalone: true,
  imports: [CommonModule, FormsModule, FullCalendarModule],
  templateUrl: './calendrier.html',
  styleUrl: './calendrier.css'
})
export class Calendrier implements OnInit {
  profil = inject(ProfilService);
  private calendarService = inject(CalendarService);

  utilisateurs = signal<UtilisateurDto[]>([]);
  allItems = signal<CalendarItemDto[]>([]);
  selectedItem = signal<CalendarItemDto | null>(null);
  showCreateModal = signal<boolean>(false);

  // Détection responsive (iPhone sur mobile, FullCalendar Bootstrap 5 sur desktop)
  isMobile = signal<boolean>(window.innerWidth < 768);
  selectedMobileDate = signal<Date>(new Date(2026, 11, 1)); // Jour sélectionné sur mobile
  mobileMonthDate = signal<Date>(new Date(2026, 11, 1));    // Mois affiché sur mobile
  weekDaysShort = ['L', 'M', 'M', 'J', 'V', 'S', 'D'];

  activeFilters = signal<Record<string, boolean>>({
    Event: true,
    Entree: true,
    RendezVous: true,
    Tache: true
  });

  createType = signal<'Entree' | 'RendezVous' | 'Tache' | 'Event'>('Entree');
  formTitle = '';
  formLocation = '';
  formStart = '';
  formEnd = '';
  formSubType: TypeEntree = 'Télétravail';
  formStatus: StatutTache = 'Pas commencé';
  formNote = '';
  formPublierPortail = true;

  // --- Horaires ---
  vue = signal<'calendrier' | 'horaires'>('calendrier');
  horaires = signal<HorairePersonneDto[]>([]);
  debutSemaine = signal<Date>(this.lundiDe(new Date()));
  private readonly nomsJours = ['Lundi', 'Mardi', 'Mercredi', 'Jeudi', 'Vendredi', 'Samedi', 'Dimanche'];

  // Jours affichés : lundi à vendredi, + samedi / dimanche si quelqu'un y travaille
  joursSemaine = computed(() => {
    const debut = this.debutSemaine();
    const travailles = new Set(this.horaires().flatMap(h => h.plages.map(p => p.jourSemaine)));
    return [1, 2, 3, 4, 5, 6, 7]
      .filter(j => j <= 5 || travailles.has(j))
      .map(j => ({
        jour: j,
        date: new Date(debut.getFullYear(), debut.getMonth(), debut.getDate() + j - 1),
        nom: this.nomsJours[j - 1]
      }));
  });

  libelleSemaine = computed(() => {
    const jours = this.joursSemaine();
    const f = (d: Date) => d.toLocaleDateString('fr-FR', { day: 'numeric', month: 'short' });
    return `Semaine du ${f(jours[0].date)} au ${f(jours[jours.length - 1].date)}`;
  });

  // Une ligne par personne, une cellule par jour : horaires habituels + absence / télétravail du jour
  grilleHoraires = computed(() => {
    const jours = this.joursSemaine();
    const absences = this.allItems().filter(i => i.category === 'Entree');
    const aujourdHui = new Date();

    return this.horaires().map(h => ({
      personne: h,
      cellules: jours.map(j => {
        const plages = h.plages
          .filter(p => p.jourSemaine === j.jour)
          .map(p => `${p.heureDebut}–${p.heureFin}`);
        const statuts = absences
          .filter(a => a.proprietaireId === h.userId && this.isDateInRange(j.date, a.start, a.end))
          .map(a => ({ libelle: this.libelleStatut(a), classe: this.classeStatut(a.subType) }));
        return { plages, statuts, travaille: plages.length > 0, estAujourdhui: this.isSameDay(j.date, aujourdHui) };
      })
    }));
  });

  // Mes heures de travail : FullCalendar grise le reste dans les vues semaine et jour
  mesHeuresDeTravail = computed(() => {
    const moi = this.profil.utilisateurCourant();
    const mesHoraires = this.horaires().find(h => h.userId === moi?.userId);
    if (!mesHoraires || mesHoraires.plages.length === 0) return false;
    return mesHoraires.plages.map(p => ({
      daysOfWeek: [p.jourSemaine % 7], // FullCalendar : 0 = dimanche
      startTime: p.heureDebut,
      endTime: p.heureFin
    }));
  });

  semainePrecedente(): void { this.decalerSemaine(-7); }
  semaineSuivante(): void { this.decalerSemaine(7); }
  cetteSemaine(): void { this.debutSemaine.set(this.lundiDe(new Date())); }

  private decalerSemaine(jours: number): void {
    const d = this.debutSemaine();
    this.debutSemaine.set(new Date(d.getFullYear(), d.getMonth(), d.getDate() + jours));
  }

  private lundiDe(d: Date): Date {
    const decalage = (d.getDay() + 6) % 7; // lundi = 0
    return new Date(d.getFullYear(), d.getMonth(), d.getDate() - decalage);
  }

  // "Télétravail 13:30–17:30" si c'est une partie de journée, sinon juste le type
  private libelleStatut(a: CalendarItemDto): string {
    const debut = new Date(a.start);
    const fin = new Date(a.end);
    if (this.isSameDay(debut, fin)) {
      const h = (d: Date) => d.toTimeString().substring(0, 5);
      return `${a.subType} ${h(debut)}–${h(fin)}`;
    }
    return a.subType ?? 'Absent';
  }

  private classeStatut(subType?: string): string {
    switch (subType) {
      case 'Télétravail': return 'statut-tt';
      case 'Indisponible': return 'statut-indispo';
      default: return 'statut-absent';
    }
  }

  // Tâches : porteur, participants, projet ; rendez-vous : tâches reliées
  projets = signal<ProjetDto[]>([]);
  formPorteurId: number | null = null;
  formProjetId: number | null = null;
  formParticipantIds: number[] = [];
  formTacheIds: number[] = [];
  commentaireTexte = '';

  // Personnes à qui je peux confier une tâche : moi + toutes les personnes sous moi dans l'organigramme
  // (même règle que l'API, recalculée ici seulement pour remplir la liste)
  porteursPossibles = computed<UtilisateurDto[]>(() => {
    const moi = this.profil.utilisateurCourant();
    if (!moi) return [];
    const users = this.utilisateurs();
    const ids = new Set<number>([moi.userId]);
    let ajoute = true;
    while (ajoute) {
      ajoute = false;
      for (const u of users) {
        if (u.managerId !== null && ids.has(u.managerId) && !ids.has(u.userId)) {
          ids.add(u.userId);
          ajoute = true;
        }
      }
    }
    return users.filter(u => ids.has(u.userId));
  });

  // Tâches que je vois, pour les relier à un rendez-vous
  tachesVisibles = computed(() =>
    this.allItems()
      .filter(i => i.category === 'Tache')
      .map(i => ({ id: this.calendarService.idNumerique(i), titre: i.title.replace(/^\[Tâche\]\s*/, '') }))
  );

  // Modification / suppression
  editingItem = signal<CalendarItemDto | null>(null); // non null = le formulaire modifie cet élément
  confirmDelete = signal<boolean>(false);
  actionError = signal<string>('');

  @HostListener('window:resize')
  onResize(): void {
    this.isMobile.set(window.innerWidth < 768);
  }

  // Éléments filtrés
  filteredItems = computed(() => {
    const filters = this.activeFilters();
    return this.allItems().filter(item => filters[item.category]);
  });

  // Configuration FullCalendar Desktop (sans semaines inutiles du mois suivant)
  calendarOptions = computed<CalendarOptions>(() => {
    const filteredEvents = this.filteredItems().map(item => ({
      id: item.id,
      title: item.title,
      start: item.start,
      end: item.end,
      backgroundColor: this.getCategoryColor(item.category, item.subType),
      borderColor: this.getCategoryColor(item.category, item.subType),
      extendedProps: item
    }));

    return {
      plugins: [dayGridPlugin, timeGridPlugin, listPlugin, interactionPlugin, bootstrap5Plugin],
      locale: frLocale,
      initialView: 'dayGridMonth',
      headerToolbar: {
        left: 'prev,next today',
        center: 'title',
        right: 'dayGridMonth,timeGridWeek,timeGridDay,listWeek'
      },
      fixedWeekCount: false,      // Masque la semaine supplémentaire du mois suivant
      showNonCurrentDates: false, // Masque les jours grisés hors du mois en cours
      height: 'auto',
      weekNumbers: true,
      dayMaxEvents: 3,
      navLinks: true,
      nowIndicator: true,
      businessHours: this.mesHeuresDeTravail(), // mes horaires : le reste est grisé (vues semaine / jour)
      scrollTime: '07:30:00', // vues semaine / jour : on arrive sur le début de journée, pas sur minuit
      events: filteredEvents,
      // Sans ce gestionnaire, FullCalendar ne fait rien au clic : la fiche de détail
      // (selectedItem) n'était ouverte que par la vue mobile.
      eventClick: info => {
        info.jsEvent.preventDefault();
        this.selectedItem.set(info.event.extendedProps as CalendarItemDto);
      }
    };
  });

  // --- Logique Vue Style iPhone (Mobile < 768px) ---
  iosMonthLabel = computed(() => {
    const label = this.mobileMonthDate().toLocaleDateString('fr-FR', { month: 'long', year: 'numeric' });
    return label.charAt(0).toUpperCase() + label.slice(1);
  });

  iosSelectedDayLabel = computed(() => {
    const label = this.selectedMobileDate().toLocaleDateString('fr-FR', {
      weekday: 'long',
      day: 'numeric',
      month: 'long'
    });
    return label.charAt(0).toUpperCase() + label.slice(1);
  });

  iosGridCells = computed<IosDayCell[]>(() => {
    const ref = this.mobileMonthDate();
    const year = ref.getFullYear();
    const month = ref.getMonth();

    const firstDay = new Date(year, month, 1);
    const startOffset = (firstDay.getDay() + 6) % 7;
    const gridStart = new Date(year, month, 1 - startOffset);

    const lastDay = new Date(year, month + 1, 0);
    const totalDays = startOffset + lastDay.getDate();
    const cellCount = totalDays <= 35 ? 35 : 42;

    const today = new Date();
    const selected = this.selectedMobileDate();
    const items = this.filteredItems();
    const cells: IosDayCell[] = [];

    for (let i = 0; i < cellCount; i++) {
      const d = new Date(gridStart.getFullYear(), gridStart.getMonth(), gridStart.getDate() + i);
      const isCurrent = d.getMonth() === month;

      cells.push({
        date: d,
        dayNumber: d.getDate(),
        isCurrentMonth: isCurrent,
        isToday: this.isSameDay(d, today),
        isSelected: this.isSameDay(d, selected),
        items: isCurrent ? items.filter(item => this.isDateInRange(d, item.start, item.end)) : []
      });
    }
    return cells;
  });

  iosSelectedDayEvents = computed(() => {
    const selected = this.selectedMobileDate();
    return this.filteredItems().filter(item => this.isDateInRange(selected, item.start, item.end));
  });

  ngOnInit(): void {
    this.profil.getUtilisateurs().subscribe(users => {
      this.utilisateurs.set(users);
      // Profil par défaut : la première personne (sommet de l'organigramme dans les données fictives)
      if (!this.profil.utilisateurCourant() && users.length > 0) {
        this.profil.changerProfil(users[0]);
      }
      this.loadCalendar();
    });
    this.calendarService.getProjets().subscribe(p => this.projets.set(p));
  }

  loadCalendar(): void {
    const user = this.profil.utilisateurCourant();
    if (!user) return;
    this.calendarService.getCalendarFeed(user.userId).subscribe(items => {
      this.allItems.set(items);
      // Si une fiche est ouverte, on la rafraîchit (ex : nouveau commentaire)
      const ouvert = this.selectedItem();
      if (ouvert) this.selectedItem.set(items.find(i => i.id === ouvert.id) ?? null);
    });
    this.calendarService.getHoraires(user.userId).subscribe(h => this.horaires.set(h));
  }

  // --- Cases à cocher (participants, tâches reliées) ---
  basculer(liste: 'participants' | 'taches', id: number): void {
    const cle = liste === 'participants' ? 'formParticipantIds' : 'formTacheIds';
    this[cle] = this[cle].includes(id) ? this[cle].filter(x => x !== id) : [...this[cle], id];
  }

  libelleProprietaire(item: CalendarItemDto): string {
    switch (item.category) {
      case 'Entree': return 'Personne';
      case 'Tache': return 'Porteur';
      default: return 'Organisateur';
    }
  }

  ajouterCommentaire(item: CalendarItemDto): void {
    const user = this.profil.utilisateurCourant();
    const texte = this.commentaireTexte.trim();
    if (!user || !texte) return;
    this.calendarService.ajouterCommentaire(this.calendarService.idNumerique(item), user.userId, texte).subscribe({
      next: () => {
        this.commentaireTexte = '';
        this.loadCalendar();
      },
      error: err => this.actionError.set(this.messageErreur(err))
    });
  }

  prevIosMonth(): void {
    const d = this.mobileMonthDate();
    const next = new Date(d.getFullYear(), d.getMonth() - 1, 1);
    this.mobileMonthDate.set(next);
    this.selectedMobileDate.set(next);
  }

  nextIosMonth(): void {
    const d = this.mobileMonthDate();
    const next = new Date(d.getFullYear(), d.getMonth() + 1, 1);
    this.mobileMonthDate.set(next);
    this.selectedMobileDate.set(next);
  }

  selectIosDay(cell: IosDayCell): void {
    if (!cell.isCurrentMonth) return;
    this.selectedMobileDate.set(cell.date);
  }

  onProfileChange(userIdStr: string): void {
    const id = Number(userIdStr);
    const found = this.utilisateurs().find(u => u.userId === id);
    if (found) {
      this.profil.changerProfil(found);
      this.loadCalendar();
    }
  }

  toggleFilter(category: string): void {
    this.activeFilters.update(f => ({ ...f, [category]: !f[category] }));
  }

  getCategoryColor(category: string, subType?: string): string {
    switch (category) {
      case 'Event': return '#4b7a4d';
      case 'RendezVous': return '#2e6f95';
      case 'Tache': return '#d97706';
      case 'Entree':
        if (subType === 'Télétravail') return '#5a7a56';
        if (subType === 'Indisponible') return '#6b7280';
        return '#b91c1c';
      default: return '#4b7a4d';
    }
  }

  private isSameDay(a: Date, b: Date): boolean {
    return a.getDate() === b.getDate() &&
      a.getMonth() === b.getMonth() &&
      a.getFullYear() === b.getFullYear();
  }

  private isDateInRange(target: Date, startStr: string, endStr: string): boolean {
    const t = new Date(target.getFullYear(), target.getMonth(), target.getDate()).getTime();
    const sRaw = new Date(startStr);
    const eRaw = new Date(endStr || startStr);
    const s = new Date(sRaw.getFullYear(), sRaw.getMonth(), sRaw.getDate()).getTime();
    const e = new Date(eRaw.getFullYear(), eRaw.getMonth(), eRaw.getDate()).getTime();
    return t >= s && t <= e;
  }

  // --- Création / modification / suppression ---

  ouvrirCreation(): void {
    this.editingItem.set(null);
    this.resetForm();
    this.createType.set('Entree');
    this.actionError.set('');
    this.showCreateModal.set(true);
  }

  fermerDetail(): void {
    this.selectedItem.set(null);
    this.confirmDelete.set(false);
    this.actionError.set('');
  }

  fermerFormulaire(): void {
    this.showCreateModal.set(false);
    this.editingItem.set(null);
    this.actionError.set('');
  }

  // Pré-remplit le formulaire avec l'élément choisi
  ouvrirModification(item: CalendarItemDto): void {
    this.resetForm();
    this.editingItem.set(item);
    this.createType.set(item.category);

    switch (item.category) {
      case 'Entree':
        this.formSubType = (item.subType as TypeEntree) ?? 'Autre';
        this.formStart = this.versChampDate(item.start);
        this.formEnd = this.versChampDate(item.end);
        break;
      case 'Tache':
        this.formTitle = item.title.replace(/^\[Tâche\]\s*/, '');
        this.formStart = this.versChampDate(item.end); // l'échéance est la fin du créneau affiché
        this.formStatus = (item.subType as StatutTache) ?? 'Pas commencé';
        this.formNote = item.description ?? '';
        this.formPorteurId = item.proprietaireId;
        this.formProjetId = item.projetId;
        this.formParticipantIds = item.participantIds.filter(id => id !== item.proprietaireId);
        break;
      default: // RendezVous, Event
        this.formTitle = item.title;
        this.formStart = this.versChampDate(item.start);
        this.formLocation = item.location ?? '';
        this.formNote = item.description ?? '';
        this.formTacheIds = [...item.tacheIdsLiees];
    }

    this.fermerDetail();
    this.showCreateModal.set(true);
  }

  supprimer(item: CalendarItemDto): void {
    const user = this.profil.utilisateurCourant();
    if (!user) return;
    this.calendarService.deleteItem(item, user.userId).subscribe({
      next: () => {
        this.fermerDetail();
        this.loadCalendar();
      },
      error: err => this.actionError.set(this.messageErreur(err))
    });
  }

  private enregistrerModification(item: CalendarItemDto, userId: number): void {
    const done = {
      next: () => this.afterCreate(),
      error: (err: HttpErrorResponse) => this.actionError.set(this.messageErreur(err))
    };
    switch (item.category) {
      case 'Entree':
        this.calendarService.updateItem(item, userId, {
          dateDebut: this.formStart, dateFin: this.formEnd || this.formStart, typeEntree: this.formSubType
        }).subscribe(done);
        break;
      case 'RendezVous':
        this.calendarService.updateItem(item, userId, {
          titre: this.formTitle, lieu: this.formLocation || 'Salle Réunion 1', rdvDate: this.formStart, note: this.formNote,
          tacheIds: this.formTacheIds
        }).subscribe(done);
        break;
      case 'Tache':
        this.calendarService.updateItem(item, userId, {
          titre: this.formTitle, echeance: this.formStart, status: this.formStatus, notes: this.formNote,
          responsableId: this.formPorteurId ?? userId,
          projetId: this.formProjetId,
          participantIds: this.formParticipantIds
        }).subscribe(done);
        break;
      case 'Event':
        this.calendarService.updateItem(item, userId, {
          titre: this.formTitle, lieu: this.formLocation || 'Club House', eventDate: this.formStart, note: this.formNote
        }).subscribe(done);
        break;
    }
  }

  private messageErreur(err: HttpErrorResponse): string {
    if (err.status === 403) return typeof err.error === 'string' ? err.error : "Vous n'avez pas le droit de modifier cet élément.";
    if (err.status === 404) return "Cet élément n'existe plus.";
    if (err.status === 400) return typeof err.error === 'string' ? err.error : 'Certaines valeurs sont invalides.';
    return "L'enregistrement a échoué. Réessayez.";
  }

  // "2026-12-10T10:00:00" -> "2026-12-10T10:00" (format attendu par <input type="datetime-local">)
  private versChampDate(iso: string): string {
    return iso ? iso.substring(0, 16) : '';
  }

  private resetForm(): void {
    this.formTitle = '';
    this.formLocation = '';
    this.formStart = '';
    this.formEnd = '';
    this.formNote = '';
    this.formSubType = 'Télétravail';
    this.formStatus = 'Pas commencé';
    this.formPorteurId = this.profil.utilisateurCourant()?.userId ?? null;
    this.formProjetId = null;
    this.formParticipantIds = [];
    this.formTacheIds = [];
  }

  submitCreate(): void {
    const user = this.profil.utilisateurCourant();
    if (!user) return;

    const enCours = this.editingItem();
    if (enCours) {
      this.enregistrerModification(enCours, user.userId);
      return;
    }

    const done = {
      next: () => this.afterCreate(),
      error: (err: HttpErrorResponse) => this.actionError.set(this.messageErreur(err))
    };

    const type = this.createType();
    if (type === 'Entree') {
      this.calendarService.createEntree({
        dateDebut: this.formStart,
        dateFin: this.formEnd || this.formStart,
        typeEntree: this.formSubType,
        userId: user.userId
      }).subscribe(done);
    } else if (type === 'RendezVous') {
      this.calendarService.createRendezVous({
        titre: this.formTitle,
        lieu: this.formLocation || 'Salle Réunion 1',
        rdvDate: this.formStart,
        note: this.formNote,
        userId: user.userId,
        participantIds: [user.userId, ...this.formParticipantIds],
        tacheIds: this.formTacheIds
      }).subscribe(done);
    } else if (type === 'Tache') {
      this.calendarService.createTache({
        titre: this.formTitle,
        responsableId: this.formPorteurId ?? user.userId,
        echeance: this.formStart,
        status: this.formStatus,
        notes: this.formNote,
        projetId: this.formProjetId,
        participantIds: this.formParticipantIds
      }, user.userId).subscribe(done);
    } else if (type === 'Event') {
      this.calendarService.createEvent({
        titre: this.formTitle,
        lieu: this.formLocation || 'Club House',
        eventDate: this.formStart,
        note: this.formNote,
        userId: user.userId,
        participantIds: [user.userId],
        publierSurPortail: this.formPublierPortail
      }).subscribe(done);
    }
  }

  private afterCreate(): void {
    this.fermerFormulaire();
    this.resetForm();
    this.loadCalendar();
  }
}
