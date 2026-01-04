# Médiathèque — Projet ASP.NET Core

## Présentation générale du projet

Ce projet est une application Web ASP.NET Core permettant de gérer une médiathèque.  
Elle offre la gestion des :

- Adhérents
- Auteurs
- Oeuvres
- Exemplaires
- Emprunts
- Réservations

L’architecture suit une structure claire basée sur :
- **Controllers** (API REST)
- **Services** (logique métier)
- **Repositories** (accès aux données)
- **EF Core** pour la persistance

Les règles métier principales incluent :
- gestion des emprunts (création, retour)
- réservation d’oeuvres et notification de disponibilité
- mise à jour du statut des exemplaires
- cohérence entre exemplaires, oeuvres et adhérents

L’objectif du projet est de fournir une API robuste, testée, respectant une architecture propre (MVC + Services + Repositories), et accompagnée de tests unitaires MSTest.


# DTO utilisés pour les échanges JSON

Pour respecter le format d’échange JSON dans les opérations POST (réservations et emprunts) et PUT (retour d'emprunt), trois DTO spécifiques sont utilisés.
Ils ne font pas partie du modèle métier : ils servent uniquement de structure d’entrée/sortie pour les appels API.

  # EmpruntCreateDto

Utilisé lors de la création d’un emprunt.
Permet d’envoyer les informations minimales nécessaires au contrôleur.

Champs :

int AdherentId — identifiant de l’adhérent.
int OeuvreId — identifiant de l’œuvre à emprunter.


  # EmpruntRetourDto

Utilisé lors du retour d’un emprunt (mise à jour).

Champs :

DateOnly DateRetourReelle — date réelle de retour de l’exemplaire.

  # ReservationCreateDto

Utilisé lors de la création d’une réservation.

Champs :

int AdherentId — identifiant de l’adhérent.
int OeuvreId — identifiant de l’œuvre réservée.
---

## Procédure d'installation
   ```bash
   git clone <url-du-dépôt>
   cd glog-classroom-project-ahmedahadi_mameawandiaye
   cd MediathequeWeb
   dotnet build
   dotnet ef database update

   #Lancer le service API
   dotnet run
   #Lancer les tests
   cd ..
   cd MediathequeWeb.UnitTests
   dotnet test
  

# Modélisation UML

# Diagramme de Classe (Modèle Métier)
Ce diagramme représente la structure de nos entités et les relations de navigation entre elles.
![digramme de classes](https://github.com/ensc-glog/glog-classroom-project-ahmedahadi_mameawandiaye/blob/main/diagramme_classes.png?raw=true)

# Diagramme de Séquence (Traitement d'un Emprunt)
Ce schéma détaille le cycle de vie d'une requête de création d'emprunt, illustrant la communication entre le Controller, le Service, le Repository et la persistance.
![diagramme de séquence](https://github.com/ensc-glog/glog-classroom-project-ahmedahadi_mameawandiaye/blob/main/diagramme_sequence.png?raw=true)

