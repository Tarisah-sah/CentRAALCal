# CentRAALCal : module calendrier pour les employés

Exercice de stage. Calendrier unifié (événements du club, absences et télétravail, rendez-vous, tâches, horaires de l'équipe), avec des droits calculés à partir de l'organigramme : chacun voit tout ce qui le concerne, et un responsable voit tout son sous-arbre. Il n'y a pas de page de connexion : le sélecteur « Voir en tant que » simule la personne connectée.

**Maquette en ligne :** https://VOTRE-PSEUDO.github.io/NOM-DU-DEPOT/ (données fictives uniquement)

## Contenu

| Dossier | Rôle |
|---|---|
| `backend/` | API .NET 9 (API, Application, Domain, Infrastructure), EF Core + SQL Server |
| `database/init.sql` | Création de la base `Raalcal` et données fictives (10 personnes, organigramme sur 4 niveaux) |
| `frontend/` | Angular 22 + FullCalendar 7 + Bootstrap 5 |
| `frontend/src/app/maquette/` | Fausse API en mémoire, utilisée seulement pour la maquette en ligne |

## Lancer en local (avec la vraie API)

1. Base : exécuter `database/init.sql` sur un SQL Server (par exemple dans Docker).
2. API : `cd backend/API` puis `dotnet run` (écoute sur http://localhost:5110).
3. Front : `cd frontend`, `npm ci`, puis `npx ng serve` et ouvrir http://localhost:4200.

## La maquette en ligne

`npx ng build --configuration maquette` remplace l'appel à l'API par la fausse API de `src/app/maquette/` : mêmes URL, mêmes règles de droits, mêmes données que `init.sql`. Les modifications restent en mémoire et un rechargement de la page remet les données de départ. Le workflow `.github/workflows/maquette.yml` publie cette version sur GitHub Pages à chaque push sur `main`.
