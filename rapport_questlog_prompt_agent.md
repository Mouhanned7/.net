# Rapport de conception du projet QuestLog

## 1. Objectif du document

Ce document regroupe et clarifie la conception du projet **QuestLog** à partir des diagrammes fournis :

- Diagramme des cas d’utilisation.
- Diagramme de classes.
- Tableaux des relations entre classes.
- Tableaux des responsabilités des classes.

L’objectif est de donner à un agent IA ou à un développeur une vision claire du projet afin qu’il puisse générer correctement l’application, le backend, le frontend, la base de données et les règles métier.

---

# 2. Présentation générale du projet

**QuestLog** est une plateforme web de gamification permettant à des joueurs d’accomplir des quêtes, de gagner de l’XP, de monter de niveau, d’obtenir des récompenses et de débloquer des badges automatiquement.

Le projet contient deux grands espaces :

1. **Espace Joueur**  
   Le joueur consulte les quêtes, accomplit des missions, suit sa progression, consulte ses badges et son historique.

2. **Espace Administrateur / Backoffice**  
   L’administrateur gère les joueurs, les quêtes, les types de quêtes, les récompenses, les badges et le suivi global.

Le système possède aussi des traitements automatiques :

- Calcul du niveau.
- Ajout d’XP.
- Déblocage de badges.
- Mise à jour du classement.
- Génération de PDF.
- Enregistrement des accomplissements.

---

# 3. Vérification et clarification du diagramme des cas d’utilisation

## 3.1 Acteurs identifiés

Le diagramme des cas d’utilisation montre deux acteurs principaux :

### Joueur

Le joueur est l’utilisateur principal de la plateforme. Il peut :

- Consulter la liste des quêtes.
- Filtrer les quêtes.
- Accomplir une quête classique.
- Accomplir une quête mathématique.
- Consulter son profil joueur.
- Voir son historique.
- Voir ses badges obtenus.
- Consulter le classement Top 5.
- Consulter une page publique.
- Exporter son historique en PDF.

### Administrateur

L’administrateur gère le backoffice. Il peut :

- Gérer les types de quête.
- Gérer les récompenses.
- Gérer les quêtes.
- Gérer les joueurs.
- Superviser les données de progression.

### Système automatisé

Le diagramme contient aussi une partie **Systèmes Automatisés**. Ce n’est pas un acteur humain, mais un ensemble de traitements déclenchés automatiquement par l’application.

Le système peut :

- Monter le niveau du joueur.
- Gagner / ajouter de l’XP.
- Débloquer un badge.
- Générer un PDF de badge.

## 3.2 Correction importante pour l’agent

Dans le diagramme, les cas suivants ne doivent pas être considérés comme des actions directement déclenchées manuellement par le joueur :

- **Gagner XP**.
- **Monter de niveau**.
- **Débloquer badge**.
- **Générer PDF badge**.

Ces actions doivent être déclenchées automatiquement après certains événements, par exemple après l’accomplissement d’une quête.

### Interprétation correcte

Quand un joueur accomplit une quête :

1. Le système crée un **Accomplissement**.
2. Le système ajoute les récompenses au joueur.
3. Si une récompense est de type XP, le système ajoute l’XP au joueur.
4. Le système recalcule automatiquement le niveau du joueur.
5. Le système vérifie les conditions des badges.
6. Si une condition est validée, le système crée un **JoueurBadge**.
7. Le classement peut être mis à jour.

---

# 4. Vérification et clarification du diagramme de classes

Le diagramme de classes est cohérent avec le concept du projet. Il contient les classes principales suivantes :

- Joueur.
- Quete.
- QueteMathematique.
- Recompense.
- LigneRecompense.
- Accomplissement.
- Badge.
- JoueurBadge.
- TypeQueteEnum.
- TypeRecompenseEnum.

## 4.1 Classe Joueur

### Rôle

La classe **Joueur** représente l’utilisateur qui accomplit les quêtes.

### Attributs

```text
Id: int
Pseudo: string
Classe: string
Niveau: int
XPTotal: int
```

### Méthodes métier

```text
CalculerNiveau()
AjouterXP(int xp)
VerifierBadges()
```

### Règle métier associée

Le niveau est calculé automatiquement selon la formule :

```text
Niveau = 1 + floor(XPTotal / 100)
```

Exemple :

```text
0 à 99 XP     => Niveau 1
100 à 199 XP => Niveau 2
200 à 299 XP => Niveau 3
```

---

## 4.2 Classe Quete

### Rôle

La classe **Quete** représente une mission à accomplir.

### Attributs

```text
Id: int
Titre: string
Difficulte: int
Type: TypeQueteEnum
EstMathematique: bool
```

### Méthode métier

```text
ValiderQuete()
```

### Remarque importante

Une quête peut être :

- Classique.
- Mathématique.

Si `EstMathematique = true`, alors la quête doit être liée à une instance de **QueteMathematique**.

---

## 4.3 Classe QueteMathematique

### Rôle

La classe **QueteMathematique** représente une spécialisation de **Quete**.

Elle ajoute les informations nécessaires pour créer un puzzle mathématique.

### Attributs

```text
Nombres: string
Operateurs: string
ResultatCible: int
SolutionAttendue: string
```

### Méthodes métier

```text
EvaluerExpression(string expression)
VerifierSolution(string expression)
```

### Règles du puzzle mathématique

Une solution est valide seulement si :

- Le joueur utilise uniquement les nombres autorisés.
- Le joueur utilise uniquement les opérateurs autorisés.
- Les parenthèses sont autorisées.
- Le résultat de l’expression correspond au résultat cible.
- Chaque nombre imposé ne doit pas être utilisé plus que le nombre de fois autorisé.

### Exemple

```text
Nombres autorisés : 2, 5, 7
Opérateurs autorisés : +, -, *, /
Résultat cible : 19
Solution possible : 2 + 5 + 7 * 2
```

Attention : l’agent doit vérifier la règle d’utilisation des nombres. Si le nombre 2 n’est disponible qu’une seule fois, la solution ci-dessus n’est pas valide.

---

## 4.4 Classe Recompense

### Rôle

La classe **Recompense** définit une récompense obtenue après l’accomplissement d’une quête.

### Attributs

```text
Id: int
Nom: string
Type: TypeRecompenseEnum
Valeur: int
```

### Types possibles

```text
Or
Equipement
Objet
XP
```

---

## 4.5 Classe LigneRecompense

### Rôle

La classe **LigneRecompense** est une classe d’association entre **Quete** et **Recompense**.

Elle permet d’associer une ou plusieurs récompenses à une quête avec une quantité.

### Attributs

```text
Id: int
Quantite: int
Quete: Quete
Recompense: Recompense
```

### Exemple

Une quête peut donner :

```text
100 XP
50 pièces d’or
1 objet spécial
```

Cela donne trois lignes dans **LigneRecompense**.

---

## 4.6 Classe Accomplissement

### Rôle

La classe **Accomplissement** représente l’historique des quêtes accomplies par les joueurs.

### Attributs

```text
Id: int
DateAccomplissement: DateTime
Zone: string
Joueur: Joueur
Quete: Quete
```

### Déclencheur automatique

Quand un joueur accomplit une quête, le système doit automatiquement créer une ligne dans **Accomplissement**.

---

## 4.7 Classe Badge

### Rôle

La classe **Badge** définit un badge et sa condition d’obtention.

### Attributs

```text
Id: int
Nom: string
ConditionDeclencheur: string
```

### Méthode métier

```text
GenererPDF()
```

### Exemples de badges

```text
Badge Régulier : obtenu après 5 quêtes quotidiennes.
Badge Mathématicien : obtenu après 3 quêtes mathématiques réussies.
```

---

## 4.8 Classe JoueurBadge

### Rôle

La classe **JoueurBadge** est une classe d’association entre **Joueur** et **Badge**.

Elle indique quels badges sont obtenus par un joueur et à quelle date.

### Attributs

```text
Id: int
DateObtention: DateTime
Joueur: Joueur
Badge: Badge
```

---

# 5. Relations entre les classes

## 5.1 Joueur et Accomplissement

```text
Joueur 1 ---- 0..* Accomplissement
```

Un joueur peut accomplir plusieurs quêtes.
Un accomplissement appartient à un seul joueur.

---

## 5.2 Quete et Accomplissement

```text
Quete 1 ---- 0..* Accomplissement
```

Une quête peut être accomplie par plusieurs joueurs.
Un accomplissement concerne une seule quête.

---

## 5.3 Quete et LigneRecompense

```text
Quete 1 ---- 1..* LigneRecompense
```

Une quête doit avoir au moins une récompense.
Une ligne de récompense appartient à une seule quête.

---

## 5.4 Recompense et LigneRecompense

```text
Recompense 1 ---- 1..* LigneRecompense
```

Une récompense peut être utilisée dans plusieurs quêtes.
Une ligne de récompense correspond à une seule récompense.

### Remarque technique

Dans une base de données réelle, il est préférable d’autoriser :

```text
Recompense 1 ---- 0..* LigneRecompense
```

Car une récompense peut exister dans le backoffice sans être encore associée à une quête.

---

## 5.5 Quete et QueteMathematique

```text
Quete 1 ---- 0..1 QueteMathematique
```

Une quête peut être mathématique ou non.
Une quête mathématique correspond à une seule quête de base.

### Remarque de conception

Deux approches sont possibles :

#### Approche 1 : Héritage

```text
QueteMathematique hérite de Quete
```

Cette approche correspond au diagramme UML.

#### Approche 2 : Composition avec relation 1 à 0..1

```text
Quete possède éventuellement un détail QueteMathematique
```

Cette approche est souvent plus simple avec Entity Framework Core.

Pour un agent qui génère du code, l’approche recommandée est :

```text
Quete contient une propriété optionnelle QueteMathematique
```

---

## 5.6 Joueur et JoueurBadge

```text
Joueur 1 ---- 0..* JoueurBadge
```

Un joueur peut obtenir plusieurs badges.
Un badge obtenu appartient à un seul joueur.

---

## 5.7 Badge et JoueurBadge

```text
Badge 1 ---- 0..* JoueurBadge
```

Un badge peut être obtenu par plusieurs joueurs.
Un JoueurBadge correspond à un seul badge.

---

# 6. Enums du projet

## 6.1 TypeQueteEnum

```text
Principale
Secondaire
Quotidienne
Evenement
```

## 6.2 TypeRecompenseEnum

```text
Or
Equipement
Objet
XP
```

---

# 7. Règles métier principales

## 7.1 Calcul automatique du niveau

Le niveau du joueur est calculé à partir de son XP total.

```text
Niveau = 1 + floor(XPTotal / 100)
```

Le niveau ne doit pas être modifié manuellement par l’utilisateur.

---

## 7.2 Accomplissement d’une quête classique

Lorsqu’un joueur accomplit une quête classique :

1. Le système vérifie que la quête existe.
2. Le système vérifie que la quête n’a pas déjà été accomplie si la règle interdit la répétition.
3. Le système crée un **Accomplissement**.
4. Le système applique les récompenses.
5. Le système ajoute l’XP si une récompense est de type XP.
6. Le système recalcule le niveau.
7. Le système vérifie les badges.
8. Le système met à jour le classement.

---

## 7.3 Accomplissement d’une quête mathématique

Lorsqu’un joueur accomplit une quête mathématique :

1. Le joueur soumet une expression mathématique.
2. Le système vérifie les nombres autorisés.
3. Le système vérifie les opérateurs autorisés.
4. Le système évalue l’expression.
5. Si le résultat est correct, la quête est validée.
6. Le système applique le même processus qu’une quête classique.

---

## 7.4 Déblocage des badges

Après chaque quête accomplie, le système doit vérifier les badges disponibles.

### Badge Régulier

```text
Condition : le joueur accomplit 5 quêtes quotidiennes.
```

### Badge Mathématicien

```text
Condition : le joueur réussit 3 quêtes mathématiques.
```

### Règle importante

Un joueur ne doit pas recevoir deux fois le même badge.

Avant de créer un **JoueurBadge**, le système doit vérifier si ce joueur possède déjà ce badge.

---

## 7.5 Historique

Chaque quête accomplie doit être enregistrée dans la table **Accomplissement** avec :

```text
DateAccomplissement
Zone
JoueurId
QueteId
```

---

## 7.6 Classement Top 5

Le classement peut être calculé selon :

- XP total décroissant.
- Niveau décroissant.
- Nombre de quêtes accomplies décroissant.

Recommandation :

```text
Top 5 = joueurs triés par XPTotal décroissant, puis Niveau décroissant.
```

---

# 8. Backoffice administrateur

L’espace administrateur doit permettre de gérer toutes les données principales.

## 8.1 Gestion des joueurs

Fonctionnalités :

- Afficher la liste des joueurs.
- Créer un joueur.
- Modifier un joueur.
- Supprimer un joueur.
- Consulter le profil d’un joueur.
- Consulter l’historique d’un joueur.
- Consulter les badges obtenus par un joueur.

## 8.2 Gestion des quêtes

Fonctionnalités :

- Ajouter une quête.
- Modifier une quête.
- Supprimer une quête.
- Définir le type de quête.
- Définir la difficulté.
- Définir si la quête est mathématique.
- Ajouter les détails mathématiques si nécessaire.
- Associer une ou plusieurs récompenses à une quête.

## 8.3 Gestion des récompenses

Fonctionnalités :

- Ajouter une récompense.
- Modifier une récompense.
- Supprimer une récompense.
- Choisir le type de récompense.
- Définir la valeur.

## 8.4 Gestion des badges

Fonctionnalités :

- Ajouter un badge.
- Modifier un badge.
- Supprimer un badge.
- Définir la condition de déclenchement.
- Générer un PDF de badge.

## 8.5 Gestion des types de quêtes

Dans le diagramme, les types sont représentés par un enum.

Si le projet est simple, utiliser :

```text
TypeQueteEnum
```

Si l’administrateur doit réellement créer des types dynamiquement depuis l’interface, il faut remplacer l’enum par une vraie table :

```text
TypeQuete
- Id
- Nom
- Description
```

Recommandation pour respecter le diagramme : garder **TypeQueteEnum**.

---

# 9. Interface joueur attendue

## 9.1 Page d’accueil

Contenu :

- Présentation de QuestLog.
- Bouton vers les quêtes.
- Aperçu du classement Top 5.
- Aperçu des badges.
- Section publique consultable.

## 9.2 Page liste des quêtes

Contenu :

- Liste des quêtes.
- Filtre par type.
- Filtre par difficulté.
- Indication si la quête est mathématique.
- Bouton pour voir ou accomplir la quête.

## 9.3 Page détail d’une quête

Contenu :

- Titre.
- Difficulté.
- Type.
- Récompenses associées.
- Bouton d’accomplissement.

## 9.4 Page quête mathématique

Contenu :

- Nombres disponibles.
- Opérateurs autorisés.
- Résultat cible.
- Champ pour saisir l’expression.
- Bouton de validation.
- Message de succès ou d’erreur.

## 9.5 Page profil joueur

Contenu :

- Pseudo.
- Classe.
- Niveau.
- XP total.
- Barre de progression XP.
- Badges obtenus.
- Historique récent.

## 9.6 Page historique

Contenu :

- Liste des quêtes accomplies.
- Date d’accomplissement.
- Zone.
- Récompenses reçues.
- Bouton d’export PDF.

## 9.7 Page badges

Contenu :

- Badges obtenus.
- Badges non obtenus.
- Condition de chaque badge.
- Date d’obtention pour les badges obtenus.
- Option génération PDF.

## 9.8 Page classement

Contenu :

- Top 5 des joueurs.
- XP.
- Niveau.
- Nombre de quêtes accomplies.

---

# 10. API backend recommandée

## 10.1 Joueurs

```text
GET    /api/joueurs
GET    /api/joueurs/{id}
POST   /api/joueurs
PUT    /api/joueurs/{id}
DELETE /api/joueurs/{id}
GET    /api/joueurs/{id}/historique
GET    /api/joueurs/{id}/badges
GET    /api/joueurs/top5
```

## 10.2 Quêtes

```text
GET    /api/quetes
GET    /api/quetes/{id}
POST   /api/quetes
PUT    /api/quetes/{id}
DELETE /api/quetes/{id}
POST   /api/quetes/{id}/accomplir
POST   /api/quetes/{id}/valider-mathematique
```

## 10.3 Récompenses

```text
GET    /api/recompenses
GET    /api/recompenses/{id}
POST   /api/recompenses
PUT    /api/recompenses/{id}
DELETE /api/recompenses/{id}
```

## 10.4 Badges

```text
GET    /api/badges
GET    /api/badges/{id}
POST   /api/badges
PUT    /api/badges/{id}
DELETE /api/badges/{id}
GET    /api/badges/{id}/pdf
```

## 10.5 Accomplissements

```text
GET /api/accomplissements
GET /api/accomplissements/{id}
```

## 10.6 PDF

```text
GET /api/joueurs/{id}/historique/pdf
GET /api/joueurs/{id}/badges/{badgeId}/pdf
```

---

# 11. Modèle de base de données recommandé

## 11.1 Tables principales

```text
Joueurs
Quetes
QuetesMathematiques
Recompenses
LignesRecompense
Accomplissements
Badges
JoueurBadges
```

## 11.2 Colonnes recommandées

### Joueurs

```text
Id int primary key
Pseudo nvarchar(100)
Classe nvarchar(100)
Niveau int
XPTotal int
```

### Quetes

```text
Id int primary key
Titre nvarchar(200)
Difficulte int
Type int
EstMathematique bit
```

### QuetesMathematiques

```text
Id int primary key
QueteId int foreign key
Nombres nvarchar(200)
Operateurs nvarchar(100)
ResultatCible int
SolutionAttendue nvarchar(300)
```

### Recompenses

```text
Id int primary key
Nom nvarchar(150)
Type int
Valeur int
```

### LignesRecompense

```text
Id int primary key
QueteId int foreign key
RecompenseId int foreign key
Quantite int
```

### Accomplissements

```text
Id int primary key
DateAccomplissement datetime
Zone nvarchar(100)
JoueurId int foreign key
QueteId int foreign key
```

### Badges

```text
Id int primary key
Nom nvarchar(150)
ConditionDeclencheur nvarchar(300)
```

### JoueurBadges

```text
Id int primary key
DateObtention datetime
JoueurId int foreign key
BadgeId int foreign key
```

---

# 12. Points de conception à corriger ou préciser

## 12.1 Gestion des types de quêtes

Le diagramme montre un enum **TypeQueteEnum**, mais le cas d’utilisation indique que l’administrateur peut “gérer types de quête”.

Il y a donc deux options :

### Option A : types fixes avec enum

Simple et cohérent avec le diagramme de classes.

```text
Principale
Secondaire
Quotidienne
Evenement
```

### Option B : types dynamiques avec table

Plus cohérent avec une vraie gestion depuis le backoffice.

```text
TypeQuete
- Id
- Nom
- Description
```

### Recommandation

Pour un projet académique simple, garder l’enum.  
Pour un projet plus complet, créer une table **TypeQuete**.

---

## 12.2 Relation Recompense - LigneRecompense

Le diagramme indique :

```text
Recompense 1 ---- 1..* LigneRecompense
```

Mais techniquement, une récompense peut être créée dans le backoffice sans être encore associée à une quête.

Recommandation technique :

```text
Recompense 1 ---- 0..* LigneRecompense
```

---

## 12.3 QueteMathematique : héritage ou relation optionnelle

Le diagramme montre un héritage entre **Quete** et **QueteMathematique**.

Pour simplifier l’implémentation avec Entity Framework Core, il est recommandé d’utiliser une relation optionnelle :

```text
Quete 1 ---- 0..1 QueteMathematique
```

Avec :

```text
Quete.EstMathematique = true
```

si la quête possède un détail mathématique.

---

## 12.4 Gestion des récompenses du joueur

Le diagramme définit les récompenses associées aux quêtes, mais il ne montre pas une table d’inventaire joueur.

Si les récompenses sont seulement informatives ou utilisées pour l’XP, le diagramme suffit.

Si le joueur doit posséder des objets, de l’or ou des équipements, il faut ajouter une table :

```text
JoueurRecompense
- Id
- JoueurId
- RecompenseId
- Quantite
- DateObtention
```

Recommandation : ajouter cette table si le projet veut afficher l’inventaire du joueur.

---

## 12.5 Authentification

Le diagramme ne montre pas la gestion des comptes et rôles.

Pour une application complète, ajouter :

```text
Utilisateur
- Id
- Email
- PasswordHash
- Role
```

Ou utiliser ASP.NET Core Identity.

Rôles :

```text
Admin
Joueur
```

---

# 13. Architecture recommandée du projet

## 13.1 Backend ASP.NET Core

Architecture conseillée :

```text
QuestLog.Api
│
├── Controllers
│   ├── JoueursController.cs
│   ├── QuetesController.cs
│   ├── RecompensesController.cs
│   ├── BadgesController.cs
│   └── AccomplissementsController.cs
│
├── Models
│   ├── Joueur.cs
│   ├── Quete.cs
│   ├── QueteMathematique.cs
│   ├── Recompense.cs
│   ├── LigneRecompense.cs
│   ├── Accomplissement.cs
│   ├── Badge.cs
│   └── JoueurBadge.cs
│
├── Enums
│   ├── TypeQueteEnum.cs
│   └── TypeRecompenseEnum.cs
│
├── DTOs
│   ├── JoueurDto.cs
│   ├── QueteDto.cs
│   ├── AccomplirQueteDto.cs
│   └── ValiderQueteMathDto.cs
│
├── Services
│   ├── JoueurService.cs
│   ├── QueteService.cs
│   ├── BadgeService.cs
│   ├── RecompenseService.cs
│   └── PdfService.cs
│
├── Data
│   ├── QuestLogDbContext.cs
│   └── SeedData.cs
│
└── Program.cs
```

---

## 13.2 Frontend

Pages conseillées :

```text
Accueil
ListeQuetes
DetailQuete
QueteMathematique
ProfilJoueur
Historique
Badges
Classement
AdminDashboard
AdminJoueurs
AdminQuetes
AdminRecompenses
AdminBadges
```

---

# 14. Technologies recommandées

## Frontend

```text
HTML
CSS
JavaScript
React ou Next.js
Bootstrap ou Tailwind CSS
```

## Backend

```text
ASP.NET Core Web API
Entity Framework Core
SQL Server
Swagger
```

## PDF

```text
QuestPDF côté .NET
ou jsPDF côté frontend
```

## Authentification

```text
JWT simple
ou ASP.NET Core Identity
```

---

# 15. Prompt final à donner à un agent IA

```text
Je veux créer une application web appelée QuestLog.

QuestLog est une plateforme de gamification où des joueurs accomplissent des quêtes, gagnent de l’XP, montent de niveau, obtiennent des récompenses et débloquent des badges automatiquement.

L’application doit contenir deux espaces :

1. Espace Joueur :
- Consulter la liste des quêtes.
- Filtrer les quêtes par type et difficulté.
- Consulter le détail d’une quête.
- Accomplir une quête classique.
- Accomplir une quête mathématique.
- Consulter son profil.
- Voir son XP total et son niveau.
- Voir son historique de quêtes accomplies.
- Voir ses badges obtenus.
- Consulter le classement Top 5.
- Exporter son historique en PDF.
- Consulter une page publique.

2. Espace Administrateur / Backoffice :
- Gérer les joueurs.
- Gérer les quêtes.
- Gérer les types de quêtes.
- Gérer les récompenses.
- Gérer les badges.
- Associer des récompenses aux quêtes.
- Consulter les accomplissements des joueurs.

Les classes principales sont :

Joueur :
- Id: int
- Pseudo: string
- Classe: string
- Niveau: int
- XPTotal: int
- CalculerNiveau()
- AjouterXP(int xp)
- VerifierBadges()

Quete :
- Id: int
- Titre: string
- Difficulte: int
- Type: TypeQueteEnum
- EstMathematique: bool
- ValiderQuete()

QueteMathematique :
- Id: int
- QueteId: int
- Nombres: string
- Operateurs: string
- ResultatCible: int
- SolutionAttendue: string
- EvaluerExpression(string expression)
- VerifierSolution(string expression)

Recompense :
- Id: int
- Nom: string
- Type: TypeRecompenseEnum
- Valeur: int

LigneRecompense :
- Id: int
- Quantite: int
- QueteId: int
- RecompenseId: int

Accomplissement :
- Id: int
- DateAccomplissement: DateTime
- Zone: string
- JoueurId: int
- QueteId: int

Badge :
- Id: int
- Nom: string
- ConditionDeclencheur: string
- GenererPDF()

JoueurBadge :
- Id: int
- DateObtention: DateTime
- JoueurId: int
- BadgeId: int

Enums :

TypeQueteEnum :
- Principale
- Secondaire
- Quotidienne
- Evenement

TypeRecompenseEnum :
- Or
- Equipement
- Objet
- XP

Relations :
- Un joueur peut avoir plusieurs accomplissements.
- Une quête peut être accomplie par plusieurs joueurs.
- Une quête possède au moins une récompense.
- Une récompense peut être utilisée dans plusieurs quêtes.
- Une quête peut être mathématique.
- Un joueur peut avoir plusieurs badges.
- Un badge peut être obtenu par plusieurs joueurs.

Règles métier :
- Le niveau est calculé automatiquement avec la formule : Niveau = 1 + floor(XPTotal / 100).
- Quand un joueur accomplit une quête, le système crée un accomplissement.
- Quand un joueur accomplit une quête, le système applique les récompenses.
- Si une récompense est de type XP, elle augmente XPTotal.
- Après l’ajout de l’XP, le niveau est recalculé automatiquement.
- Après chaque accomplissement, le système vérifie les badges.
- Badge Régulier : débloqué après 5 quêtes quotidiennes.
- Badge Mathématicien : débloqué après 3 quêtes mathématiques réussies.
- Un joueur ne peut pas obtenir deux fois le même badge.
- Une quête mathématique doit vérifier que le joueur utilise seulement les nombres et opérateurs autorisés et que le résultat correspond au résultat cible.
- Chaque quête accomplie doit être enregistrée dans l’historique.

Clarifications importantes :
- Les actions gagner XP, monter de niveau et débloquer badge sont automatiques, pas manuelles.
- Pour Entity Framework Core, il est recommandé d’implémenter QueteMathematique comme une relation optionnelle avec Quete plutôt qu’un héritage complexe.
- Si le backoffice doit gérer dynamiquement les types de quêtes, remplacer TypeQueteEnum par une table TypeQuete.
- Si le joueur doit posséder des objets, de l’or ou des équipements, ajouter une table JoueurRecompense.

Technologies souhaitées :
- Backend : ASP.NET Core Web API.
- ORM : Entity Framework Core.
- Base de données : SQL Server.
- Frontend : React ou HTML/CSS/JavaScript.
- PDF : QuestPDF côté backend ou jsPDF côté frontend.
- Authentification : JWT simple avec rôles Admin et Joueur.

Merci de générer :
1. L’architecture complète du projet.
2. Les modèles/classes.
3. Le DbContext Entity Framework Core.
4. Les migrations.
5. Les DTOs.
6. Les services métier.
7. Les contrôleurs API.
8. Les routes API.
9. Les pages frontend.
10. Le design responsive.
11. Le système d’authentification Admin/Joueur.
12. Les données de test.
13. Les instructions d’exécution.
```

---

# 16. Prompt court pour générer uniquement le frontend

```text
Crée une interface web responsive pour une plateforme appelée QuestLog.

QuestLog est une application de gamification où les joueurs accomplissent des quêtes, gagnent de l’XP, montent de niveau, obtiennent des récompenses et débloquent des badges.

Pages à créer :
- Accueil
- Liste des quêtes
- Détail d’une quête
- Quête mathématique
- Profil joueur
- Historique
- Badges
- Classement Top 5
- Backoffice administrateur
- Gestion des joueurs
- Gestion des quêtes
- Gestion des récompenses
- Gestion des badges

Design souhaité :
- Style moderne gaming/fantasy.
- Interface claire.
- Couleurs dynamiques.
- Cartes pour les quêtes.
- Barre de progression XP.
- Badges visuels.
- Tableau de classement.
- Sidebar pour l’admin.
- Responsive mobile/tablette/desktop.

Utilise HTML, CSS et JavaScript ou React.
Le code doit être propre, organisé et commenté.
```

---

# 17. Prompt court pour générer uniquement le backend

```text
Crée un backend ASP.NET Core Web API pour une application appelée QuestLog.

L’application permet à des joueurs d’accomplir des quêtes, de gagner de l’XP, de monter de niveau, de recevoir des récompenses et de débloquer des badges.

Utilise :
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Architecture en couches : Controllers, Services, Models, DTOs, Data
- Swagger
- Validation des données
- Authentification JWT avec rôles Admin et Joueur

Entités :
- Joueur
- Quete
- QueteMathematique
- Recompense
- LigneRecompense
- Accomplissement
- Badge
- JoueurBadge

Enums :
- TypeQueteEnum : Principale, Secondaire, Quotidienne, Evenement
- TypeRecompenseEnum : Or, Equipement, Objet, XP

Fonctionnalités API :
- CRUD joueurs
- CRUD quêtes
- CRUD récompenses
- CRUD badges
- Accomplir une quête
- Valider une quête mathématique
- Ajouter XP au joueur
- Calculer niveau automatiquement
- Vérifier badges automatiquement
- Consulter historique joueur
- Consulter badges joueur
- Consulter classement Top 5
- Export PDF historique ou badge

Règles métier :
- Niveau = 1 + floor(XPTotal / 100)
- Badge Régulier après 5 quêtes quotidiennes
- Badge Mathématicien après 3 quêtes mathématiques réussies
- Une quête doit avoir au moins une récompense
- Chaque accomplissement doit être enregistré
- Un joueur ne peut pas obtenir deux fois le même badge

Génère le code complet avec les migrations Entity Framework et les instructions d’exécution.
```
