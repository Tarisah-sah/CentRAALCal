import { HttpErrorResponse, HttpEvent, HttpHandlerFn, HttpRequest, HttpResponse } from '@angular/common/http';
import { Observable, of, throwError } from 'rxjs';
import { delay } from 'rxjs/operators';
import { CalendarItemDto, HorairePersonneDto, UtilisateurDto } from '../models/calendar.models';
import { DONNEES_INITIALES, DonneesFictives } from './donnees-fictives';

/**
 * MAQUETTE EN LIGNE (sans backend)
 * --------------------------------
 * Cet intercepteur remplace l'API .NET quand l'application est construite avec
 * `ng build --configuration maquette`. Il répond aux mêmes URL que l'API, avec les mêmes
 * règles de droits (organigramme), à partir des données fictives de database/init.sql.
 *
 * Les modifications restent en mémoire : un rechargement de la page remet les données
 * de départ. Le code du calendrier et des services ne change pas.
 */

// Copie de travail : chaque chargement de la page repart des données de départ
const db: DonneesFictives = structuredClone(DONNEES_INITIALES);
const prochainId = (liste: { id: number }[]) => Math.max(0, ...liste.map(x => x.id)) + 1;

// ---------- Organigramme (même algorithme que OrganigrammeService.cs) ----------

function perimetre(userId: number): Set<number> {
  const resultat = new Set<number>();
  const aVisiter = db.utilisateurs.filter(u => u.managerId === userId).map(u => u.id);
  while (aVisiter.length > 0) {
    const id = aVisiter.shift()!;
    if (id === userId || resultat.has(id)) continue; // protège contre un cycle
    resultat.add(id);
    aVisiter.push(...db.utilisateurs.filter(u => u.managerId === id).map(u => u.id));
  }
  return resultat;
}

function droitDeRegard(currentUserId: number): (userId: number) => boolean {
  const p = perimetre(currentUserId);
  return (userId: number) => userId === currentUserId || p.has(userId);
}

const nom = (id: number, parDefaut = '') => {
  const u = db.utilisateurs.find(x => x.id === id);
  return u ? `${u.prenom} ${u.nom}` : parDefaut;
};

// Dates au format de l'API : heure locale, sans "Z" (ex : "2026-12-15T09:00:00")
function isoLocal(d: Date): string {
  const p = (n: number) => String(n).padStart(2, '0');
  return `${d.getFullYear()}-${p(d.getMonth() + 1)}-${p(d.getDate())}T${p(d.getHours())}:${p(d.getMinutes())}:00`;
}

function ajouterHeures(iso: string, heures: number): string {
  const d = new Date(iso);
  d.setHours(d.getHours() + heures);
  return isoLocal(d);
}

const dateFr = (iso: string) => {
  const d = new Date(iso);
  const p = (n: number) => String(n).padStart(2, '0');
  return `${p(d.getDate())}/${p(d.getMonth() + 1)}`;
};
const heureFr = (iso: string) => {
  const d = new Date(iso);
  const p = (n: number) => String(n).padStart(2, '0');
  return `${p(d.getHours())}:${p(d.getMinutes())}`;
};

// ---------- GET /api/Utilisateurs ----------

function utilisateurs(): UtilisateurDto[] {
  return db.utilisateurs.map(u => {
    const nb = perimetre(u.id).size;
    const manager = u.managerId ? db.utilisateurs.find(m => m.id === u.managerId) : undefined;
    return {
      userId: u.id,
      nom: u.nom,
      prenom: u.prenom,
      nomComplet: `${u.prenom} ${u.nom}`,
      email: u.email,
      fonction: u.fonction,
      serviceId: u.serviceId,
      serviceNom: db.services.find(s => s.id === u.serviceId)?.nom ?? '',
      managerId: u.managerId,
      managerNom: manager ? `${manager.prenom} ${manager.nom}` : null,
      nbPersonnesSousResponsabilite: nb,
      estResponsable: nb > 0,
    };
  });
}

// ---------- GET /api/Calendar (même règles que CalendrierService.cs) ----------

function calendrier(currentUserId: number): CalendarItemDto[] {
  const regard = droitDeRegard(currentUserId);
  const items: CalendarItemDto[] = [];
  const base = { participants: [], linkedItems: [], participantIds: [], projetId: null, tacheIdsLiees: [], commentaires: [] };

  // 1. Événements : visibles par tout le club
  for (const e of db.events) {
    items.push({
      ...base,
      id: `event-${e.id}`, title: e.titre, start: e.date, end: ajouterHeures(e.date, 2),
      category: 'Event', subType: 'Événement Club', description: e.note ?? undefined, location: e.lieu,
      ownerName: nom(e.userId, 'Club'), peutModifier: regard(e.userId), proprietaireId: e.userId,
      participantIds: [...e.participantIds], participants: e.participantIds.map(id => nom(id)),
      linkedItems: db.publications.filter(p => p.eventId === e.id).map(p => `Publication #${p.id} : ${p.legende}`),
    });
  }

  // 2. Absences : motif masqué hors de mon périmètre (sauf télétravail)
  for (const a of db.entrees) {
    const type = regard(a.userId) || a.type === 'Télétravail' ? a.type : 'Indisponible';
    items.push({
      ...base,
      id: `entree-${a.id}`, title: `${type} - ${nom(a.userId)}`, start: a.debut, end: a.fin,
      category: 'Entree', subType: type, ownerName: nom(a.userId, 'Utilisateur'),
      peutModifier: regard(a.userId), proprietaireId: a.userId,
    });
  }

  // 3. Rendez-vous : les miens, ceux de mon périmètre, ou ceux où mon périmètre participe
  for (const r of db.rdvs.filter(r => regard(r.userId) || r.participantIds.some(regard))) {
    items.push({
      ...base,
      id: `rdv-${r.id}`, title: r.titre, start: r.date, end: ajouterHeures(r.date, 1),
      category: 'RendezVous', subType: 'Rendez-vous', description: r.note ?? undefined, location: r.lieu,
      ownerName: nom(r.userId, 'Organisateur'), peutModifier: regard(r.userId), proprietaireId: r.userId,
      participantIds: [...r.participantIds], tacheIdsLiees: [...r.tacheIds],
      participants: r.participantIds.map(id => nom(id)),
      linkedItems: r.tacheIds
        .map(id => db.taches.find(t => t.id === id))
        .filter(t => !!t)
        .map(t => `Tâche : ${t!.titre} (${t!.status})`),
    });
  }

  // 4. Tâches : idem, avec le porteur et les participants
  for (const t of db.taches.filter(t => regard(t.responsableId) || t.participantIds.some(regard))) {
    const projet = db.projets.find(p => p.id === t.projetId);
    items.push({
      ...base,
      id: `tache-${t.id}`, title: `[Tâche] ${t.titre}`, start: ajouterHeures(t.echeance, -1), end: t.echeance,
      category: 'Tache', subType: t.status, description: t.notes ?? undefined,
      ownerName: nom(t.responsableId, 'Porteur'), peutModifier: regard(t.responsableId), proprietaireId: t.responsableId,
      participantIds: [...t.participantIds], projetId: t.projetId,
      participants: t.participantIds.map(id => nom(id)),
      commentaires: db.commentaires
        .filter(c => c.tacheId === t.id)
        .sort((a, b) => a.date.localeCompare(b.date))
        .map(c => ({ commentaireId: c.id, auteur: nom(c.userId, '?'), contenu: c.contenu, dateCreation: c.date })),
      linkedItems: [
        ...(projet ? [`Projet : ${projet.nom}`] : []),
        ...db.rdvs.filter(r => r.tacheIds.includes(t.id)).map(r => `Rendez-vous : ${r.titre} (${dateFr(r.date)} ${heureFr(r.date)})`),
      ],
    });
  }

  return items;
}

// ---------- GET /api/Horaires ----------

function horaires(currentUserId: number): HorairePersonneDto[] {
  const regard = droitDeRegard(currentUserId);
  return db.utilisateurs
    .filter(u => regard(u.id))
    .sort((a, b) => (a.id === currentUserId ? -1 : b.id === currentUserId ? 1 : a.nom.localeCompare(b.nom)))
    .map(u => ({
      userId: u.id,
      nomComplet: `${u.prenom} ${u.nom}`,
      fonction: u.fonction,
      plages: db.horaires.filter(h => h.userId === u.id).map(h => ({ jourSemaine: h.jour, heureDebut: h.debut, heureFin: h.fin })),
    }));
}

// ---------- Réponses ----------

const ok = (body: unknown = null, status = 200) => of(new HttpResponse({ status, body })).pipe(delay(120));
const erreur = (status: number, message: string, url: string) =>
  throwError(() => new HttpErrorResponse({ status, error: message, url, statusText: String(status) }));

const REFUS = "Vous ne pouvez modifier que vos éléments ou ceux des personnes sous vous dans l'organigramme.";

export function fausseApiInterceptor(req: HttpRequest<unknown>, next: HttpHandlerFn): Observable<HttpEvent<unknown>> {
  const url = new URL(req.urlWithParams, 'http://localhost');
  const chemin = url.pathname.replace(/\/+$/, '');
  if (!chemin.startsWith('/api/')) return next(req);

  const moi = Number(url.searchParams.get('currentUserId'));
  const corps = (req.body ?? {}) as any;
  const regard = droitDeRegard(moi);
  const m = req.method;

  if (m === 'GET' && chemin === '/api/Utilisateurs') return ok(utilisateurs());
  if (m === 'GET' && chemin === '/api/Projets')
    return ok(db.projets.map(p => ({ projetId: p.id, nomProjet: p.nom, echeance: p.echeance })));
  if (m === 'GET' && chemin === '/api/Horaires') return ok(horaires(moi));
  if (m === 'GET' && chemin === '/api/Calendar') {
    if (!db.utilisateurs.some(u => u.id === moi)) return erreur(404, `Utilisateur ${moi} introuvable.`, req.url);
    return ok(calendrier(moi));
  }

  // --- Création ---
  if (m === 'POST' && chemin === '/api/Calendar/entree') {
    if (corps.dateFin < corps.dateDebut) return erreur(400, 'La date de fin doit être postérieure à la date de début.', req.url);
    const id = prochainId(db.entrees);
    db.entrees.push({ id, debut: corps.dateDebut, fin: corps.dateFin, type: corps.typeEntree, userId: corps.userId });
    return ok({ message: 'Entrée créée', id });
  }
  if (m === 'POST' && chemin === '/api/Calendar/rdv') {
    const id = prochainId(db.rdvs);
    db.rdvs.push({
      id, titre: corps.titre, lieu: corps.lieu, date: corps.rdvDate, note: corps.note ?? null, userId: corps.userId,
      participantIds: [...new Set<number>(corps.participantIds ?? [])], tacheIds: [...new Set<number>(corps.tacheIds ?? [])],
    });
    return ok({ message: 'Rendez-vous créé', id });
  }
  if (m === 'POST' && chemin === '/api/Calendar/tache') {
    if (!regard(corps.responsableId))
      return erreur(403, "Vous pouvez vous confier une tâche, ou en confier une aux personnes sous vous dans l'organigramme.", req.url);
    const id = prochainId(db.taches);
    db.taches.push({
      id, titre: corps.titre, responsableId: corps.responsableId, echeance: corps.echeance, status: corps.status,
      notes: corps.notes ?? null, projetId: corps.projetId ?? null,
      participantIds: [...new Set<number>([...(corps.participantIds ?? []), corps.responsableId])],
    });
    return ok({ message: 'Tâche créée', id });
  }
  if (m === 'POST' && chemin === '/api/Calendar/event') {
    const id = prochainId(db.events);
    db.events.push({
      id, titre: corps.titre, lieu: corps.lieu, date: corps.eventDate, note: corps.note ?? null, userId: corps.userId,
      participantIds: [...new Set<number>(corps.participantIds ?? [])],
    });
    if (corps.publierSurPortail) {
      db.publications.push({
        id: prochainId(db.publications), eventId: id,
        legende: `Nouvel événement : ${corps.titre} le ${dateFr(corps.eventDate)} à ${heureFr(corps.eventDate)} (${corps.lieu})`,
      });
    }
    return ok({ message: 'Événement créé', id });
  }

  // --- Commentaire de tâche ---
  const comm = chemin.match(/^\/api\/Calendar\/tache\/(\d+)\/commentaires$/);
  if (m === 'POST' && comm) {
    const t = db.taches.find(x => x.id === Number(comm[1]));
    if (!t) return erreur(404, 'Introuvable', req.url);
    if (!(regard(t.responsableId) || t.participantIds.some(regard))) return erreur(403, 'Vous ne voyez pas cette tâche.', req.url);
    const id = prochainId(db.commentaires);
    const maintenant = isoLocal(new Date());
    db.commentaires.push({ id, tacheId: t.id, userId: moi, contenu: String(corps.contenu ?? '').trim(), date: maintenant });
    return ok({ id });
  }

  // --- Modification / suppression ---
  const cible = chemin.match(/^\/api\/Calendar\/(entree|rdv|tache|event)\/(\d+)$/);
  if (cible && (m === 'PUT' || m === 'DELETE')) {
    const id = Number(cible[2]);
    const type = cible[1];

    if (type === 'entree') {
      const e = db.entrees.find(x => x.id === id);
      if (!e) return erreur(404, 'Introuvable', req.url);
      if (!regard(e.userId)) return erreur(403, REFUS, req.url);
      if (m === 'DELETE') { db.entrees = db.entrees.filter(x => x !== e); return ok(null, 204); }
      if (corps.dateFin < corps.dateDebut) return erreur(400, 'La date de fin doit être postérieure à la date de début.', req.url);
      Object.assign(e, { debut: corps.dateDebut, fin: corps.dateFin, type: corps.typeEntree });
      return ok(null, 204);
    }

    if (type === 'rdv') {
      const r = db.rdvs.find(x => x.id === id);
      if (!r) return erreur(404, 'Introuvable', req.url);
      if (!regard(r.userId)) return erreur(403, REFUS, req.url);
      if (m === 'DELETE') { db.rdvs = db.rdvs.filter(x => x !== r); return ok(null, 204); }
      Object.assign(r, { titre: corps.titre, lieu: corps.lieu, date: corps.rdvDate, note: corps.note ?? null,
        tacheIds: [...new Set<number>(corps.tacheIds ?? [])] });
      return ok(null, 204);
    }

    if (type === 'tache') {
      const t = db.taches.find(x => x.id === id);
      if (!t) return erreur(404, 'Introuvable', req.url);
      if (!regard(t.responsableId)) return erreur(403, REFUS, req.url);
      if (m === 'DELETE') {
        db.taches = db.taches.filter(x => x !== t);
        db.commentaires = db.commentaires.filter(c => c.tacheId !== id);
        db.rdvs.forEach(r => (r.tacheIds = r.tacheIds.filter(x => x !== id)));
        return ok(null, 204);
      }
      if (corps.responsableId !== t.responsableId && !regard(corps.responsableId))
        return erreur(403, "Vous ne pouvez confier une tâche qu'à vous-même ou aux personnes sous vous dans l'organigramme.", req.url);
      Object.assign(t, {
        titre: corps.titre, echeance: corps.echeance, status: corps.status, notes: corps.notes ?? null,
        responsableId: corps.responsableId, projetId: corps.projetId ?? null,
        participantIds: [...new Set<number>([...(corps.participantIds ?? []), corps.responsableId])],
      });
      return ok(null, 204);
    }

    const ev = db.events.find(x => x.id === id);
    if (!ev) return erreur(404, 'Introuvable', req.url);
    if (!regard(ev.userId)) return erreur(403, REFUS, req.url);
    if (m === 'DELETE') {
      db.events = db.events.filter(x => x !== ev);
      db.publications.forEach(p => { if (p.eventId === id) p.eventId = null; }); // comme ON DELETE SET NULL
      return ok(null, 204);
    }
    Object.assign(ev, { titre: corps.titre, lieu: corps.lieu, date: corps.eventDate, note: corps.note ?? null });
    return ok(null, 204);
  }

  return erreur(404, `Route inconnue dans la maquette : ${m} ${chemin}`, req.url);
}
