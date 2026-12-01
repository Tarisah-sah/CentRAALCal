// Données FICTIVES, recopiées de database/init.sql (généré automatiquement, ne pas modifier à la main).
// Elles alimentent la maquette en ligne, qui fonctionne sans base de données.

export interface DonneesFictives {
  services: { id: number; nom: string }[];
  utilisateurs: { id: number; nom: string; prenom: string; email: string; fonction: string; serviceId: number; managerId: number | null }[];
  events: { id: number; titre: string; lieu: string; date: string; note: string | null; userId: number; participantIds: number[] }[];
  publications: { id: number; eventId: number | null; legende: string }[];
  projets: { id: number; nom: string; echeance: string }[];
  taches: { id: number; titre: string; responsableId: number; echeance: string; status: string; notes: string | null; projetId: number | null; participantIds: number[] }[];
  commentaires: { id: number; tacheId: number; userId: number; contenu: string; date: string }[];
  horaires: { userId: number; jour: number; debut: string; fin: string }[];
  entrees: { id: number; debut: string; fin: string; type: string; userId: number }[];
  rdvs: { id: number; titre: string; lieu: string; date: string; note: string | null; userId: number; participantIds: number[]; tacheIds: number[] }[];
}

export const DONNEES_INITIALES: DonneesFictives = {
  "services": [
    {
      "id": 1,
      "nom": "Informatique"
    },
    {
      "id": 2,
      "nom": "Ressources Humaines"
    },
    {
      "id": 3,
      "nom": "Marketing"
    },
    {
      "id": 4,
      "nom": "Direction"
    }
  ],
  "utilisateurs": [
    {
      "id": 1,
      "nom": "Dupont",
      "prenom": "Alice",
      "email": "alice.dupont@raalcal.be",
      "fonction": "Directrice générale",
      "serviceId": 4,
      "managerId": null
    },
    {
      "id": 2,
      "nom": "Martin",
      "prenom": "Lucas",
      "email": "lucas.martin@raalcal.be",
      "fonction": "Responsable Marketing",
      "serviceId": 3,
      "managerId": 1
    },
    {
      "id": 3,
      "nom": "Leclerc",
      "prenom": "Chloé",
      "email": "chloe.leclerc@raalcal.be",
      "fonction": "Développeuse",
      "serviceId": 1,
      "managerId": 5
    },
    {
      "id": 4,
      "nom": "Bernard",
      "prenom": "Thomas",
      "email": "thomas.bernard@raalcal.be",
      "fonction": "Gestionnaire RH",
      "serviceId": 2,
      "managerId": 6
    },
    {
      "id": 5,
      "nom": "Moreau",
      "prenom": "Julien",
      "email": "julien.moreau@raalcal.be",
      "fonction": "Responsable Informatique",
      "serviceId": 1,
      "managerId": 1
    },
    {
      "id": 6,
      "nom": "Lambert",
      "prenom": "Sarah",
      "email": "sarah.lambert@raalcal.be",
      "fonction": "Responsable RH",
      "serviceId": 2,
      "managerId": 1
    },
    {
      "id": 7,
      "nom": "Petit",
      "prenom": "Nadia",
      "email": "nadia.petit@raalcal.be",
      "fonction": "Cheffe d'équipe Web",
      "serviceId": 1,
      "managerId": 5
    },
    {
      "id": 8,
      "nom": "Renard",
      "prenom": "Hugo",
      "email": "hugo.renard@raalcal.be",
      "fonction": "Développeur web",
      "serviceId": 1,
      "managerId": 7
    },
    {
      "id": 9,
      "nom": "Fontaine",
      "prenom": "Emma",
      "email": "emma.fontaine@raalcal.be",
      "fonction": "Chargée de communication",
      "serviceId": 3,
      "managerId": 2
    },
    {
      "id": 10,
      "nom": "Girard",
      "prenom": "Yanis",
      "email": "yanis.girard@raalcal.be",
      "fonction": "Graphiste",
      "serviceId": 3,
      "managerId": 2
    }
  ],
  "events": [
    {
      "id": 1,
      "titre": "Séminaire Annuel",
      "lieu": "Salle de conférence A",
      "date": "2026-12-15T09:00:00",
      "note": "Bilan de fin d'année et objectifs 2027",
      "userId": 1,
      "participantIds": [
        1,
        2,
        3,
        4,
        5,
        6,
        7,
        8,
        9,
        10
      ]
    },
    {
      "id": 2,
      "titre": "Atelier Cohésion",
      "lieu": "Espace Détente",
      "date": "2026-12-04T14:00:00",
      "note": "Activité d'équipe organisée par les RH",
      "userId": 4,
      "participantIds": [
        2,
        3,
        4,
        9
      ]
    },
    {
      "id": 3,
      "titre": "Repas de fin d'année",
      "lieu": "Club House",
      "date": "2026-12-18T12:00:00",
      "note": "Inscription auprès des RH avant le 11/12",
      "userId": 6,
      "participantIds": [
        1,
        4,
        6,
        7,
        10
      ]
    }
  ],
  "publications": [
    {
      "id": 1,
      "eventId": 1,
      "legende": "Hâte de vous retrouver tous au séminaire annuel !"
    },
    {
      "id": 2,
      "eventId": null,
      "legende": "Super ambiance ce matin au café avec l'équipe Marketing."
    },
    {
      "id": 3,
      "eventId": 2,
      "legende": "N'oubliez pas de vous inscrire pour l'atelier de vendredi prochain."
    }
  ],
  "projets": [
    {
      "id": 1,
      "nom": "Refonte Site Web",
      "echeance": "2027-02-28T18:00:00"
    },
    {
      "id": 2,
      "nom": "Campagne Hiver",
      "echeance": "2026-12-20T17:00:00"
    }
  ],
  "taches": [
    {
      "id": 1,
      "titre": "Préparer la migration du serveur",
      "responsableId": 5,
      "echeance": "2026-12-10T17:00:00",
      "status": "En cours",
      "notes": "Planifier la coupure avec les équipes",
      "projetId": null,
      "participantIds": [
        5,
        3
      ]
    },
    {
      "id": 2,
      "titre": "Créer les visuels réseaux sociaux",
      "responsableId": 2,
      "echeance": "2026-12-05T12:00:00",
      "status": "Pas commencé",
      "notes": "Formats Instagram et LinkedIn",
      "projetId": 2,
      "participantIds": [
        2,
        10
      ]
    },
    {
      "id": 3,
      "titre": "Mettre à jour les fiches de paie",
      "responsableId": 4,
      "echeance": "2026-11-30T16:00:00",
      "status": "Terminé",
      "notes": "Vérification des primes de fin d'année",
      "projetId": null,
      "participantIds": [
        4
      ]
    },
    {
      "id": 4,
      "titre": "Mise en ligne de la nouvelle page d'accueil",
      "responsableId": 7,
      "echeance": "2026-12-16T17:00:00",
      "status": "En cours",
      "notes": "Dépend des maquettes du Marketing",
      "projetId": 1,
      "participantIds": [
        7,
        8,
        10
      ]
    },
    {
      "id": 5,
      "titre": "Rédiger la newsletter de décembre",
      "responsableId": 9,
      "echeance": "2026-12-11T12:00:00",
      "status": "Pas commencé",
      "notes": null,
      "projetId": 2,
      "participantIds": [
        9
      ]
    }
  ],
  "commentaires": [
    {
      "id": 1,
      "tacheId": 4,
      "userId": 7,
      "contenu": "Hugo, tu peux reprendre l'intégration de l'en-tête ?",
      "date": "2026-11-27T09:10:00"
    },
    {
      "id": 2,
      "tacheId": 4,
      "userId": 8,
      "contenu": "Oui, mais j'attends les visuels définitifs.",
      "date": "2026-11-27T10:02:00"
    },
    {
      "id": 3,
      "tacheId": 4,
      "userId": 10,
      "contenu": "Je vous les envoie lundi.",
      "date": "2026-11-27T14:30:00"
    },
    {
      "id": 4,
      "tacheId": 1,
      "userId": 3,
      "contenu": "J'ai listé les services à couper, c'est dans le dossier partagé.",
      "date": "2026-11-28T16:45:00"
    }
  ],
  "horaires": [
    {
      "userId": 1,
      "jour": 1,
      "debut": "08:00",
      "fin": "12:00"
    },
    {
      "userId": 1,
      "jour": 1,
      "debut": "13:00",
      "fin": "18:00"
    },
    {
      "userId": 1,
      "jour": 2,
      "debut": "08:00",
      "fin": "12:00"
    },
    {
      "userId": 1,
      "jour": 2,
      "debut": "13:00",
      "fin": "18:00"
    },
    {
      "userId": 1,
      "jour": 3,
      "debut": "08:00",
      "fin": "12:00"
    },
    {
      "userId": 1,
      "jour": 3,
      "debut": "13:00",
      "fin": "18:00"
    },
    {
      "userId": 1,
      "jour": 4,
      "debut": "08:00",
      "fin": "12:00"
    },
    {
      "userId": 1,
      "jour": 4,
      "debut": "13:00",
      "fin": "18:00"
    },
    {
      "userId": 1,
      "jour": 5,
      "debut": "08:00",
      "fin": "12:00"
    },
    {
      "userId": 1,
      "jour": 5,
      "debut": "13:00",
      "fin": "18:00"
    },
    {
      "userId": 2,
      "jour": 1,
      "debut": "08:30",
      "fin": "12:30"
    },
    {
      "userId": 2,
      "jour": 1,
      "debut": "13:30",
      "fin": "17:30"
    },
    {
      "userId": 2,
      "jour": 2,
      "debut": "08:30",
      "fin": "12:30"
    },
    {
      "userId": 2,
      "jour": 2,
      "debut": "13:30",
      "fin": "17:30"
    },
    {
      "userId": 2,
      "jour": 3,
      "debut": "08:30",
      "fin": "12:30"
    },
    {
      "userId": 2,
      "jour": 3,
      "debut": "13:30",
      "fin": "17:30"
    },
    {
      "userId": 2,
      "jour": 4,
      "debut": "08:30",
      "fin": "12:30"
    },
    {
      "userId": 2,
      "jour": 4,
      "debut": "13:30",
      "fin": "17:30"
    },
    {
      "userId": 2,
      "jour": 5,
      "debut": "08:30",
      "fin": "12:30"
    },
    {
      "userId": 2,
      "jour": 5,
      "debut": "13:30",
      "fin": "17:30"
    },
    {
      "userId": 3,
      "jour": 1,
      "debut": "09:00",
      "fin": "12:30"
    },
    {
      "userId": 3,
      "jour": 1,
      "debut": "13:30",
      "fin": "17:30"
    },
    {
      "userId": 3,
      "jour": 2,
      "debut": "09:00",
      "fin": "12:30"
    },
    {
      "userId": 3,
      "jour": 2,
      "debut": "13:30",
      "fin": "17:30"
    },
    {
      "userId": 3,
      "jour": 3,
      "debut": "09:00",
      "fin": "12:30"
    },
    {
      "userId": 3,
      "jour": 3,
      "debut": "13:30",
      "fin": "17:30"
    },
    {
      "userId": 3,
      "jour": 4,
      "debut": "09:00",
      "fin": "12:30"
    },
    {
      "userId": 3,
      "jour": 4,
      "debut": "13:30",
      "fin": "17:30"
    },
    {
      "userId": 3,
      "jour": 5,
      "debut": "09:00",
      "fin": "12:30"
    },
    {
      "userId": 3,
      "jour": 5,
      "debut": "13:30",
      "fin": "17:30"
    },
    {
      "userId": 4,
      "jour": 1,
      "debut": "08:00",
      "fin": "12:00"
    },
    {
      "userId": 4,
      "jour": 1,
      "debut": "13:00",
      "fin": "16:30"
    },
    {
      "userId": 4,
      "jour": 2,
      "debut": "08:00",
      "fin": "12:00"
    },
    {
      "userId": 4,
      "jour": 2,
      "debut": "13:00",
      "fin": "16:30"
    },
    {
      "userId": 4,
      "jour": 3,
      "debut": "08:00",
      "fin": "12:00"
    },
    {
      "userId": 4,
      "jour": 3,
      "debut": "13:00",
      "fin": "16:30"
    },
    {
      "userId": 4,
      "jour": 4,
      "debut": "08:00",
      "fin": "12:00"
    },
    {
      "userId": 4,
      "jour": 4,
      "debut": "13:00",
      "fin": "16:30"
    },
    {
      "userId": 4,
      "jour": 5,
      "debut": "08:00",
      "fin": "12:00"
    },
    {
      "userId": 5,
      "jour": 1,
      "debut": "08:00",
      "fin": "12:00"
    },
    {
      "userId": 5,
      "jour": 1,
      "debut": "13:00",
      "fin": "17:00"
    },
    {
      "userId": 5,
      "jour": 2,
      "debut": "08:00",
      "fin": "12:00"
    },
    {
      "userId": 5,
      "jour": 2,
      "debut": "13:00",
      "fin": "17:00"
    },
    {
      "userId": 5,
      "jour": 3,
      "debut": "08:00",
      "fin": "12:00"
    },
    {
      "userId": 5,
      "jour": 3,
      "debut": "13:00",
      "fin": "17:00"
    },
    {
      "userId": 5,
      "jour": 4,
      "debut": "08:00",
      "fin": "12:00"
    },
    {
      "userId": 5,
      "jour": 4,
      "debut": "13:00",
      "fin": "17:00"
    },
    {
      "userId": 5,
      "jour": 5,
      "debut": "08:00",
      "fin": "12:00"
    },
    {
      "userId": 5,
      "jour": 5,
      "debut": "13:00",
      "fin": "17:00"
    },
    {
      "userId": 6,
      "jour": 1,
      "debut": "08:30",
      "fin": "12:00"
    },
    {
      "userId": 6,
      "jour": 1,
      "debut": "13:00",
      "fin": "17:00"
    },
    {
      "userId": 6,
      "jour": 2,
      "debut": "08:30",
      "fin": "12:00"
    },
    {
      "userId": 6,
      "jour": 2,
      "debut": "13:00",
      "fin": "17:00"
    },
    {
      "userId": 6,
      "jour": 3,
      "debut": "08:30",
      "fin": "12:00"
    },
    {
      "userId": 6,
      "jour": 3,
      "debut": "13:00",
      "fin": "17:00"
    },
    {
      "userId": 6,
      "jour": 4,
      "debut": "08:30",
      "fin": "12:00"
    },
    {
      "userId": 6,
      "jour": 4,
      "debut": "13:00",
      "fin": "17:00"
    },
    {
      "userId": 6,
      "jour": 5,
      "debut": "08:30",
      "fin": "12:00"
    },
    {
      "userId": 6,
      "jour": 5,
      "debut": "13:00",
      "fin": "17:00"
    },
    {
      "userId": 7,
      "jour": 1,
      "debut": "09:00",
      "fin": "12:30"
    },
    {
      "userId": 7,
      "jour": 1,
      "debut": "13:30",
      "fin": "18:00"
    },
    {
      "userId": 7,
      "jour": 2,
      "debut": "09:00",
      "fin": "12:30"
    },
    {
      "userId": 7,
      "jour": 2,
      "debut": "13:30",
      "fin": "18:00"
    },
    {
      "userId": 7,
      "jour": 3,
      "debut": "09:00",
      "fin": "12:30"
    },
    {
      "userId": 7,
      "jour": 4,
      "debut": "09:00",
      "fin": "12:30"
    },
    {
      "userId": 7,
      "jour": 4,
      "debut": "13:30",
      "fin": "18:00"
    },
    {
      "userId": 7,
      "jour": 5,
      "debut": "09:00",
      "fin": "12:30"
    },
    {
      "userId": 7,
      "jour": 5,
      "debut": "13:30",
      "fin": "18:00"
    },
    {
      "userId": 8,
      "jour": 1,
      "debut": "10:00",
      "fin": "13:00"
    },
    {
      "userId": 8,
      "jour": 1,
      "debut": "14:00",
      "fin": "19:00"
    },
    {
      "userId": 8,
      "jour": 2,
      "debut": "10:00",
      "fin": "13:00"
    },
    {
      "userId": 8,
      "jour": 2,
      "debut": "14:00",
      "fin": "19:00"
    },
    {
      "userId": 8,
      "jour": 3,
      "debut": "10:00",
      "fin": "13:00"
    },
    {
      "userId": 8,
      "jour": 3,
      "debut": "14:00",
      "fin": "19:00"
    },
    {
      "userId": 8,
      "jour": 4,
      "debut": "10:00",
      "fin": "13:00"
    },
    {
      "userId": 8,
      "jour": 4,
      "debut": "14:00",
      "fin": "19:00"
    },
    {
      "userId": 8,
      "jour": 5,
      "debut": "10:00",
      "fin": "13:00"
    },
    {
      "userId": 8,
      "jour": 5,
      "debut": "14:00",
      "fin": "19:00"
    },
    {
      "userId": 9,
      "jour": 1,
      "debut": "08:30",
      "fin": "12:30"
    },
    {
      "userId": 9,
      "jour": 1,
      "debut": "13:30",
      "fin": "17:00"
    },
    {
      "userId": 9,
      "jour": 2,
      "debut": "08:30",
      "fin": "12:30"
    },
    {
      "userId": 9,
      "jour": 2,
      "debut": "13:30",
      "fin": "17:00"
    },
    {
      "userId": 9,
      "jour": 4,
      "debut": "08:30",
      "fin": "12:30"
    },
    {
      "userId": 9,
      "jour": 4,
      "debut": "13:30",
      "fin": "17:00"
    },
    {
      "userId": 9,
      "jour": 5,
      "debut": "08:30",
      "fin": "12:30"
    },
    {
      "userId": 9,
      "jour": 5,
      "debut": "13:30",
      "fin": "17:00"
    },
    {
      "userId": 10,
      "jour": 2,
      "debut": "09:00",
      "fin": "12:00"
    },
    {
      "userId": 10,
      "jour": 2,
      "debut": "13:00",
      "fin": "17:00"
    },
    {
      "userId": 10,
      "jour": 3,
      "debut": "09:00",
      "fin": "12:00"
    },
    {
      "userId": 10,
      "jour": 3,
      "debut": "13:00",
      "fin": "17:00"
    },
    {
      "userId": 10,
      "jour": 4,
      "debut": "09:00",
      "fin": "12:00"
    },
    {
      "userId": 10,
      "jour": 4,
      "debut": "13:00",
      "fin": "17:00"
    },
    {
      "userId": 10,
      "jour": 5,
      "debut": "09:00",
      "fin": "12:00"
    },
    {
      "userId": 10,
      "jour": 5,
      "debut": "13:00",
      "fin": "17:00"
    },
    {
      "userId": 10,
      "jour": 6,
      "debut": "10:00",
      "fin": "13:00"
    }
  ],
  "entrees": [
    {
      "id": 1,
      "debut": "2026-11-27T08:30:00",
      "fin": "2026-11-27T17:30:00",
      "type": "Télétravail",
      "userId": 3
    },
    {
      "id": 2,
      "debut": "2026-12-24T08:00:00",
      "fin": "2026-12-31T18:00:00",
      "type": "Congé",
      "userId": 2
    },
    {
      "id": 3,
      "debut": "2026-11-23T09:00:00",
      "fin": "2026-11-24T17:00:00",
      "type": "Maladie",
      "userId": 4
    },
    {
      "id": 4,
      "debut": "2026-12-14T08:00:00",
      "fin": "2026-12-18T18:00:00",
      "type": "Congé",
      "userId": 3
    },
    {
      "id": 5,
      "debut": "2026-12-14T08:00:00",
      "fin": "2026-12-16T18:00:00",
      "type": "Maladie",
      "userId": 8
    },
    {
      "id": 6,
      "debut": "2026-12-07T08:30:00",
      "fin": "2026-12-07T17:30:00",
      "type": "Télétravail",
      "userId": 9
    },
    {
      "id": 7,
      "debut": "2026-12-21T08:00:00",
      "fin": "2026-12-23T18:00:00",
      "type": "Congé",
      "userId": 10
    },
    {
      "id": 8,
      "debut": "2026-12-09T08:00:00",
      "fin": "2026-12-09T12:00:00",
      "type": "Autre",
      "userId": 6
    },
    {
      "id": 9,
      "debut": "2026-12-02T08:30:00",
      "fin": "2026-12-02T12:30:00",
      "type": "Télétravail",
      "userId": 2
    },
    {
      "id": 10,
      "debut": "2026-12-03T13:30:00",
      "fin": "2026-12-03T17:30:00",
      "type": "Télétravail",
      "userId": 3
    },
    {
      "id": 11,
      "debut": "2026-12-08T10:00:00",
      "fin": "2026-12-08T13:00:00",
      "type": "Télétravail",
      "userId": 8
    }
  ],
  "rdvs": [
    {
      "id": 1,
      "titre": "Point migration serveur",
      "lieu": "Salle Réunion 2",
      "date": "2026-12-01T10:00:00",
      "note": "Choix de la date de coupure",
      "userId": 5,
      "participantIds": [
        5,
        3
      ],
      "tacheIds": [
        1
      ]
    },
    {
      "id": 2,
      "titre": "Validation maquettes",
      "lieu": "Visio Teams",
      "date": "2026-12-02T15:00:00",
      "note": "Validation finale avant lancement",
      "userId": 2,
      "participantIds": [
        2,
        1
      ],
      "tacheIds": [
        2
      ]
    },
    {
      "id": 3,
      "titre": "Entretien annuel",
      "lieu": "Bureau RH",
      "date": "2026-12-08T14:00:00",
      "note": "Confidentiel",
      "userId": 6,
      "participantIds": [
        6,
        4
      ],
      "tacheIds": []
    },
    {
      "id": 4,
      "titre": "Point page d'accueil",
      "lieu": "Salle Réunion 1",
      "date": "2026-12-10T11:00:00",
      "note": "Intégration des visuels",
      "userId": 7,
      "participantIds": [
        7,
        8,
        10
      ],
      "tacheIds": [
        4
      ]
    }
  ]
};
