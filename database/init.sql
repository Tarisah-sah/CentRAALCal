CREATE DATABASE Raalcal;
GO

USE Raalcal;
GO

CREATE TABLE Service (
    ServiceId INT PRIMARY KEY IDENTITY(1,1),
    ServiceNom NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE Utilisateur (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Nom NVARCHAR(50) NOT NULL,
    Prenom NVARCHAR(50) NOT NULL,
    Email NVARCHAR(150) UNIQUE NOT NULL,
    Fonction NVARCHAR(100) NOT NULL,          -- intitulé, ne donne aucun droit
    ServiceId INT NOT NULL,
    ManagerId INT NULL,                       -- N+1 dans l'organigramme (NULL = sommet)
    FOREIGN KEY (ServiceId) REFERENCES Service(ServiceId),
    FOREIGN KEY (ManagerId) REFERENCES Utilisateur(UserId),
    CHECK (ManagerId IS NULL OR ManagerId <> UserId)
);
GO

CREATE TABLE Event (
    EventId INT PRIMARY KEY IDENTITY(1,1),
    Titre NVARCHAR(100) NOT NULL,
    Lieu NVARCHAR(100) NOT NULL,
    EventDate DATETIME2 NOT NULL,
    Note NVARCHAR(500) NULL,
    UserId INT NOT NULL, -- Créateur / Organisateur de l'événement
    FOREIGN KEY (UserId) REFERENCES Utilisateur(UserId)
);
GO

CREATE TABLE EventParticipant (
    EventId INT NOT NULL,
    UserId INT NOT NULL,
    PRIMARY KEY (EventId, UserId),
    FOREIGN KEY (EventId) REFERENCES Event(EventId) ON DELETE CASCADE,
    FOREIGN KEY (UserId) REFERENCES Utilisateur(UserId)
);
GO

CREATE TABLE Publication (
    PostId INT PRIMARY KEY IDENTITY(1,1),
    CreateurId INT NOT NULL,
    Legende NVARCHAR(500) NULL,
    Image NVARCHAR(255) NULL,
    DateCreation DATETIME2 NOT NULL DEFAULT GETDATE(),
    EventId INT NULL,
    FOREIGN KEY (CreateurId) REFERENCES Utilisateur(UserId),
    FOREIGN KEY (EventId) REFERENCES Event(EventId) ON DELETE SET NULL
);
GO

CREATE TABLE Projet (
    ProjetId INT PRIMARY KEY IDENTITY(1,1),
    NomProjet NVARCHAR(100) NOT NULL,
    Echeance DATETIME2 NOT NULL
);
GO

CREATE TABLE Tache (
    TacheId INT PRIMARY KEY IDENTITY(1,1),
    Titre NVARCHAR(100) NOT NULL,
    ResponsableId INT NOT NULL,
    Echeance DATETIME2 NOT NULL,
    Status NVARCHAR(50) NOT NULL CHECK (Status IN ('Pas commencé', 'En cours', 'Terminé')),
    Notes NVARCHAR(500) NULL,
    ProjetId INT NULL,
    DateCreation DATETIME2 NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (ResponsableId) REFERENCES Utilisateur(UserId),
    FOREIGN KEY (ProjetId) REFERENCES Projet(ProjetId) ON DELETE SET NULL
);
GO

CREATE TABLE TacheParticipant (
    TacheId INT NOT NULL,
    UserId INT NOT NULL,
    PRIMARY KEY (TacheId, UserId),
    FOREIGN KEY (TacheId) REFERENCES Tache(TacheId) ON DELETE CASCADE,
    FOREIGN KEY (UserId) REFERENCES Utilisateur(UserId)
);
GO

-- Fil de commentaires d'une tâche
CREATE TABLE TacheCommentaire (
    CommentaireId INT PRIMARY KEY IDENTITY(1,1),
    TacheId INT NOT NULL,
    UserId INT NOT NULL,
    Contenu NVARCHAR(500) NOT NULL,
    DateCreation DATETIME2 NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (TacheId) REFERENCES Tache(TacheId) ON DELETE CASCADE,
    FOREIGN KEY (UserId) REFERENCES Utilisateur(UserId)
);
GO

-- Horaires habituels : une ligne par plage (matin / après-midi). Jour sans ligne = non travaillé.
CREATE TABLE Horaire (
    HoraireId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    JourSemaine TINYINT NOT NULL CHECK (JourSemaine BETWEEN 1 AND 7), -- 1 = lundi ... 7 = dimanche
    HeureDebut TIME(0) NOT NULL,
    HeureFin TIME(0) NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Utilisateur(UserId) ON DELETE CASCADE,
    CHECK (HeureFin > HeureDebut)
);
GO

CREATE TABLE Entree (
    EntryId INT PRIMARY KEY IDENTITY(1,1),
    DateDebut DATETIME2 NOT NULL,
    DateFin DATETIME2 NOT NULL,
    TypeEntree NVARCHAR(50) NOT NULL CHECK (TypeEntree IN ('Congé', 'Maladie', 'Télétravail', 'Autre')),
    UserId INT NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Utilisateur(UserId),
    CHECK (DateFin >= DateDebut)
);
GO

CREATE TABLE RendezVous (
    RdvId INT PRIMARY KEY IDENTITY(1,1),
    Titre NVARCHAR(100) NOT NULL,
    Lieu NVARCHAR(100) NOT NULL,
    RdvDate DATETIME2 NOT NULL,
    Note NVARCHAR(500) NULL,
    UserId INT NOT NULL, -- Créateur / Organisateur du RDV
    FOREIGN KEY (UserId) REFERENCES Utilisateur(UserId)
);
GO

CREATE TABLE RdvParticipant (
    RdvId INT NOT NULL,
    UserId INT NOT NULL,
    PRIMARY KEY (RdvId, UserId),
    FOREIGN KEY (RdvId) REFERENCES RendezVous(RdvId) ON DELETE CASCADE,
    FOREIGN KEY (UserId) REFERENCES Utilisateur(UserId)
);
GO

CREATE TABLE RdvTache (
    RdvId INT NOT NULL,
    TacheId INT NOT NULL,
    PRIMARY KEY (RdvId, TacheId),
    FOREIGN KEY (RdvId) REFERENCES RendezVous(RdvId) ON DELETE CASCADE,
    FOREIGN KEY (TacheId) REFERENCES Tache(TacheId) ON DELETE CASCADE
);
GO

-- =====================================================================
--  DONNÉES FICTIVES
-- =====================================================================

-- 1. Services
INSERT INTO Service (ServiceNom) VALUES
    ('Informatique'),         -- 1
    ('Ressources Humaines'),  -- 2
    ('Marketing'),            -- 3
    ('Direction');            -- 4

-- 2. Utilisateurs (les 4 premiers gardent leurs identifiants d'origine)
INSERT INTO Utilisateur (Nom, Prenom, Email, Fonction, ServiceId) VALUES
    ('Dupont',   'Alice',  'alice.dupont@raalcal.be',   'Directrice générale',        4), -- 1
    ('Martin',   'Lucas',  'lucas.martin@raalcal.be',   'Responsable Marketing',      3), -- 2
    ('Leclerc',  'Chloé',  'chloe.leclerc@raalcal.be',  'Développeuse',               1), -- 3
    ('Bernard',  'Thomas', 'thomas.bernard@raalcal.be', 'Gestionnaire RH',            2), -- 4
    ('Moreau',   'Julien', 'julien.moreau@raalcal.be',  'Responsable Informatique',   1), -- 5
    ('Lambert',  'Sarah',  'sarah.lambert@raalcal.be',  'Responsable RH',             2), -- 6
    ('Petit',    'Nadia',  'nadia.petit@raalcal.be',    'Cheffe d''équipe Web',       1), -- 7
    ('Renard',   'Hugo',   'hugo.renard@raalcal.be',    'Développeur web',            1), -- 8
    ('Fontaine', 'Emma',   'emma.fontaine@raalcal.be',  'Chargée de communication',   3), -- 9
    ('Girard',   'Yanis',  'yanis.girard@raalcal.be',   'Graphiste',                  3); -- 10

-- 3. Organigramme (renseigné après coup car un manager doit exister avant d'être référencé)
--
--   Alice (Directrice générale)
--   ├── Julien (Resp. Informatique)
--   │   ├── Chloé (Développeuse)
--   │   └── Nadia (Cheffe d'équipe Web)
--   │       └── Hugo (Développeur web)
--   ├── Sarah (Resp. RH)
--   │   └── Thomas (Gestionnaire RH)
--   └── Lucas (Resp. Marketing)
--       ├── Emma (Chargée de communication)
--       └── Yanis (Graphiste)
UPDATE Utilisateur SET ManagerId = 1 WHERE UserId IN (2, 5, 6);
UPDATE Utilisateur SET ManagerId = 5 WHERE UserId IN (3, 7);
UPDATE Utilisateur SET ManagerId = 7 WHERE UserId = 8;
UPDATE Utilisateur SET ManagerId = 6 WHERE UserId = 4;
UPDATE Utilisateur SET ManagerId = 2 WHERE UserId IN (9, 10);

-- 4. Événements du club (UserId = organisateur)
INSERT INTO Event (Titre, Lieu, EventDate, Note, UserId) VALUES
    ('Séminaire Annuel', 'Salle de conférence A', '2026-12-15 09:00:00', 'Bilan de fin d''année et objectifs 2027', 1),
    ('Atelier Cohésion', 'Espace Détente', '2026-12-04 14:00:00', 'Activité d''équipe organisée par les RH', 4),
    ('Repas de fin d''année', 'Club House', '2026-12-18 12:00:00', 'Inscription auprès des RH avant le 11/12', 6);

INSERT INTO EventParticipant (EventId, UserId) VALUES
    (1, 1), (1, 2), (1, 3), (1, 4), (1, 5), (1, 6), (1, 7), (1, 8), (1, 9), (1, 10),
    (2, 2), (2, 3), (2, 4), (2, 9),
    (3, 1), (3, 4), (3, 6), (3, 7), (3, 10);

-- 5. Publications
INSERT INTO Publication (CreateurId, Legende, Image, DateCreation, EventId) VALUES
    (1, 'Hâte de vous retrouver tous au séminaire annuel !', '/uploads/seminaire_2026.jpg', '2026-11-25 10:30:00', 1),
    (2, 'Super ambiance ce matin au café avec l''équipe Marketing.', '/uploads/cafe_team.jpg', '2026-11-26 09:15:00', NULL),
    (4, 'N''oubliez pas de vous inscrire pour l''atelier de vendredi prochain.', NULL, '2026-11-27 11:00:00', 2);

-- 6. Projets
INSERT INTO Projet (NomProjet, Echeance) VALUES
    ('Refonte Site Web', '2027-02-28 18:00:00'),   -- 1
    ('Campagne Hiver', '2026-12-20 17:00:00');     -- 2

-- 7. Tâches
INSERT INTO Tache (Titre, ResponsableId, Echeance, Status, Notes, ProjetId, DateCreation) VALUES
    ('Préparer la migration du serveur', 5, '2026-12-10 17:00:00', 'En cours', 'Planifier la coupure avec les équipes', NULL, '2026-11-20 08:30:00'),        -- 1
    ('Créer les visuels réseaux sociaux', 2, '2026-12-05 12:00:00', 'Pas commencé', 'Formats Instagram et LinkedIn', 2, '2026-11-24 14:00:00'),                -- 2
    ('Mettre à jour les fiches de paie', 4, '2026-11-30 16:00:00', 'Terminé', 'Vérification des primes de fin d''année', NULL, '2026-11-15 09:00:00'),         -- 3
    ('Mise en ligne de la nouvelle page d''accueil', 7, '2026-12-16 17:00:00', 'En cours', 'Dépend des maquettes du Marketing', 1, '2026-11-26 10:00:00'),  -- 4
    ('Rédiger la newsletter de décembre', 9, '2026-12-11 12:00:00', 'Pas commencé', NULL, 2, '2026-11-27 09:00:00');                                           -- 5

INSERT INTO TacheParticipant (TacheId, UserId) VALUES
    (1, 5), (1, 3),
    (2, 2), (2, 10),
    (3, 4),
    (4, 7), (4, 8), (4, 10),   -- Yanis (Marketing) participe à une tâche de l'équipe Web
    (5, 9);

-- 7 bis. Fil de commentaires des tâches
INSERT INTO TacheCommentaire (TacheId, UserId, Contenu, DateCreation) VALUES
    (4, 7, 'Hugo, tu peux reprendre l''intégration de l''en-tête ?', '2026-11-27 09:10:00'),
    (4, 8, 'Oui, mais j''attends les visuels définitifs.', '2026-11-27 10:02:00'),
    (4, 10, 'Je vous les envoie lundi.', '2026-11-27 14:30:00'),
    (1, 3, 'J''ai listé les services à couper, c''est dans le dossier partagé.', '2026-11-28 16:45:00');

-- 7 ter. Horaires habituels
--   Thomas : vendredi après-midi libre ; Nadia : mercredi après-midi libre ;
--   Hugo : horaires décalés (10h-19h) ; Emma : 4/5 (pas le mercredi) ;
--   Yanis : du mardi au samedi (samedi matin, jour de match au club).
INSERT INTO Horaire (UserId, JourSemaine, HeureDebut, HeureFin) VALUES
    (1, 1, '08:00', '12:00'),
    (1, 1, '13:00', '18:00'),
    (1, 2, '08:00', '12:00'),
    (1, 2, '13:00', '18:00'),
    (1, 3, '08:00', '12:00'),
    (1, 3, '13:00', '18:00'),
    (1, 4, '08:00', '12:00'),
    (1, 4, '13:00', '18:00'),
    (1, 5, '08:00', '12:00'),
    (1, 5, '13:00', '18:00'),
    (2, 1, '08:30', '12:30'),
    (2, 1, '13:30', '17:30'),
    (2, 2, '08:30', '12:30'),
    (2, 2, '13:30', '17:30'),
    (2, 3, '08:30', '12:30'),
    (2, 3, '13:30', '17:30'),
    (2, 4, '08:30', '12:30'),
    (2, 4, '13:30', '17:30'),
    (2, 5, '08:30', '12:30'),
    (2, 5, '13:30', '17:30'),
    (3, 1, '09:00', '12:30'),
    (3, 1, '13:30', '17:30'),
    (3, 2, '09:00', '12:30'),
    (3, 2, '13:30', '17:30'),
    (3, 3, '09:00', '12:30'),
    (3, 3, '13:30', '17:30'),
    (3, 4, '09:00', '12:30'),
    (3, 4, '13:30', '17:30'),
    (3, 5, '09:00', '12:30'),
    (3, 5, '13:30', '17:30'),
    (4, 1, '08:00', '12:00'),
    (4, 1, '13:00', '16:30'),
    (4, 2, '08:00', '12:00'),
    (4, 2, '13:00', '16:30'),
    (4, 3, '08:00', '12:00'),
    (4, 3, '13:00', '16:30'),
    (4, 4, '08:00', '12:00'),
    (4, 4, '13:00', '16:30'),
    (4, 5, '08:00', '12:00'),
    (5, 1, '08:00', '12:00'),
    (5, 1, '13:00', '17:00'),
    (5, 2, '08:00', '12:00'),
    (5, 2, '13:00', '17:00'),
    (5, 3, '08:00', '12:00'),
    (5, 3, '13:00', '17:00'),
    (5, 4, '08:00', '12:00'),
    (5, 4, '13:00', '17:00'),
    (5, 5, '08:00', '12:00'),
    (5, 5, '13:00', '17:00'),
    (6, 1, '08:30', '12:00'),
    (6, 1, '13:00', '17:00'),
    (6, 2, '08:30', '12:00'),
    (6, 2, '13:00', '17:00'),
    (6, 3, '08:30', '12:00'),
    (6, 3, '13:00', '17:00'),
    (6, 4, '08:30', '12:00'),
    (6, 4, '13:00', '17:00'),
    (6, 5, '08:30', '12:00'),
    (6, 5, '13:00', '17:00'),
    (7, 1, '09:00', '12:30'),
    (7, 1, '13:30', '18:00'),
    (7, 2, '09:00', '12:30'),
    (7, 2, '13:30', '18:00'),
    (7, 3, '09:00', '12:30'),
    (7, 4, '09:00', '12:30'),
    (7, 4, '13:30', '18:00'),
    (7, 5, '09:00', '12:30'),
    (7, 5, '13:30', '18:00'),
    (8, 1, '10:00', '13:00'),
    (8, 1, '14:00', '19:00'),
    (8, 2, '10:00', '13:00'),
    (8, 2, '14:00', '19:00'),
    (8, 3, '10:00', '13:00'),
    (8, 3, '14:00', '19:00'),
    (8, 4, '10:00', '13:00'),
    (8, 4, '14:00', '19:00'),
    (8, 5, '10:00', '13:00'),
    (8, 5, '14:00', '19:00'),
    (9, 1, '08:30', '12:30'),
    (9, 1, '13:30', '17:00'),
    (9, 2, '08:30', '12:30'),
    (9, 2, '13:30', '17:00'),
    (9, 4, '08:30', '12:30'),
    (9, 4, '13:30', '17:00'),
    (9, 5, '08:30', '12:30'),
    (9, 5, '13:30', '17:00'),
    (10, 2, '09:00', '12:00'),
    (10, 2, '13:00', '17:00'),
    (10, 3, '09:00', '12:00'),
    (10, 3, '13:00', '17:00'),
    (10, 4, '09:00', '12:00'),
    (10, 4, '13:00', '17:00'),
    (10, 5, '09:00', '12:00'),
    (10, 5, '13:00', '17:00'),
    (10, 6, '10:00', '13:00');

-- 8. Absences : une semaine chargée en Informatique (14-18 décembre) pour la démo
INSERT INTO Entree (DateDebut, DateFin, TypeEntree, UserId) VALUES
    ('2026-11-27 08:30:00', '2026-11-27 17:30:00', 'Télétravail', 3),
    ('2026-12-24 08:00:00', '2026-12-31 18:00:00', 'Congé', 2),
    ('2026-11-23 09:00:00', '2026-11-24 17:00:00', 'Maladie', 4),
    ('2026-12-14 08:00:00', '2026-12-18 18:00:00', 'Congé', 3),
    ('2026-12-14 08:00:00', '2026-12-16 18:00:00', 'Maladie', 8),
    ('2026-12-07 08:30:00', '2026-12-07 17:30:00', 'Télétravail', 9),
    ('2026-12-21 08:00:00', '2026-12-23 18:00:00', 'Congé', 10),
    ('2026-12-09 08:00:00', '2026-12-09 12:00:00', 'Autre', 6),
    -- Télétravail sur une partie de la journée
    ('2026-12-02 08:30:00', '2026-12-02 12:30:00', 'Télétravail', 2),   -- Lucas, le matin
    ('2026-12-03 13:30:00', '2026-12-03 17:30:00', 'Télétravail', 3),   -- Chloé, l'après-midi
    ('2026-12-08 10:00:00', '2026-12-08 13:00:00', 'Télétravail', 8);   -- Hugo, le matin

-- 9. Rendez-vous (UserId = organisateur)
INSERT INTO RendezVous (Titre, Lieu, RdvDate, Note, UserId) VALUES
    ('Point migration serveur', 'Salle Réunion 2', '2026-12-01 10:00:00', 'Choix de la date de coupure', 5),     -- 1
    ('Validation maquettes', 'Visio Teams', '2026-12-02 15:00:00', 'Validation finale avant lancement', 2),        -- 2
    ('Entretien annuel', 'Bureau RH', '2026-12-08 14:00:00', 'Confidentiel', 6),                                  -- 3
    ('Point page d''accueil', 'Salle Réunion 1', '2026-12-10 11:00:00', 'Intégration des visuels', 7);            -- 4

INSERT INTO RdvParticipant (RdvId, UserId) VALUES
    (1, 5), (1, 3),
    (2, 2), (2, 1),
    (3, 6), (3, 4),
    (4, 7), (4, 8), (4, 10);

INSERT INTO RdvTache (RdvId, TacheId) VALUES
    (1, 1),
    (2, 2),
    (4, 4);
GO