# Diagrammes QuestLog

Les diagrammes ci-dessous sont ecrits en PlantUML. Ils peuvent etre colles dans un rendu PlantUML.

## Diagramme de classes PlantUML

```plantuml
@startuml
title Diagramme de classes - QuestLog sans TypeQueteEnum et sans StatutSessionEnum

skinparam classAttributeIconSize 0

' =========================
' ENUMS
' =========================
enum UtilisateurRoleEnum {
  Admin
  Joueur
}

' =========================
' CLASSES PRINCIPALES
' =========================
class Utilisateur {
  + Id : int
  + Email : string
  + PasswordHash : string
  + Role : UtilisateurRoleEnum
  + NomAffiche : string
}

class Joueur {
  + Id : int
  + Pseudo : string
  + Classe : string
  + Niveau : int
  + XPTotal : int
  + CalculerNiveau() : void
  + AjouterXP(xp : int) : void
}

class Quete {
  + Id : int
  + Titre : string
  + Description : string
  + Difficulte : int
  + GetValeurQuete() : int
  + ValiderQuete() : bool
}

class QueteCulturelle {
  + Question : string
  + ReponseA : string
  + ReponseB : string
  + ReponseC : string
  + ReponseD : string
  + BonneReponse : string
  + VerifierReponseCulture(reponse : string) : bool
}

class QueteMathematique {
  + Nombres : string
  + Operateurs : string
  + ResultatCible : int
  + SolutionAttendue : string
  + VerifierSolution(expression : string) : bool
}

class Badge {
  + Id : int
  + Nom : string
  + ConditionDeclencheur : string
  + Icone : string
}

class JoueurBadge {
  + Id : int
  + DateObtention : DateTime
  + JoueurId : int
  + BadgeId : int
}

' =========================
' NOUVELLES FONCTIONS
' =========================
class FavoriQuete {
  + Id : int
  + DateAjout : DateTime
  + JoueurId : int
  + QueteId : int
}

class SignalementQuete {
  + Id : int
  + Motif : string
  + Description : string
  + DateSignalement : DateTime
  + JoueurId : int
  + QueteId : int
}

class SessionQuete {
  + Id : int
  + DateDebut : DateTime
  + DateFin : DateTime
  + DureeMinutes : int
  + ScoreObtenu : int
  + JoueurId : int
  + QueteId : int
}

class StatistiqueJoueur {
  + Id : int
  + NombreQuetesTerminees : int
  + NombreQuetesMathematiques : int
  + NombreQuetesCulturelles : int
  + TauxReussite : double
  + TempsTotalJeu : int
  + JoueurId : int
}

' =========================
' HERITAGE
' =========================
Quete <|-- QueteCulturelle
Quete <|-- QueteMathematique

' =========================
' RELATIONS
' =========================
Utilisateur --> UtilisateurRoleEnum

Utilisateur "1" -- "0..1" Joueur : possede

Joueur "1" -- "0..*" SessionQuete : lance
Quete "1" -- "0..*" SessionQuete : est jouee dans

Joueur "1" -- "0..*" JoueurBadge : obtient
Badge "1" -- "0..*" JoueurBadge : attribue

Joueur "1" -- "0..*" FavoriQuete : ajoute
Quete "1" -- "0..*" FavoriQuete : est mise en favori

Joueur "1" -- "0..*" SignalementQuete : signale
Quete "1" -- "0..*" SignalementQuete : est signalee

Joueur "1" -- "1" StatistiqueJoueur : possede

@enduml
```

## Diagramme de cas d'utilisation PlantUML

```plantuml
@startuml
left to right direction
skinparam packageStyle rectangle

actor Utilisateur
actor Joueur
actor Admin

Utilisateur <|-- Joueur
Utilisateur <|-- Admin

rectangle "Systeme QuestLog" {

  usecase "Se connecter" as UC1
  usecase "Consulter les quetes" as UC2
  usecase "Consulter les details d'une quete" as UC3
  usecase "Demarrer une session de quete" as UC4
  usecase "Terminer une session de quete" as UC5
  usecase "Ajouter une quete aux favoris" as UC6
  usecase "Supprimer une quete des favoris" as UC7
  usecase "Signaler une quete" as UC8
  usecase "Consulter ses badges" as UC9
  usecase "Consulter ses statistiques" as UC10
  usecase "Consulter son profil" as UC11

  usecase "Gerer les joueurs" as UC12
  usecase "Ajouter un joueur" as UC13
  usecase "Modifier un joueur" as UC14
  usecase "Supprimer un joueur" as UC15
  usecase "Consulter la liste des joueurs" as UC16

  usecase "Gerer les quetes" as UC17
  usecase "Ajouter une quete" as UC18
  usecase "Modifier une quete" as UC19
  usecase "Supprimer une quete" as UC20
  usecase "Consulter la liste des quetes" as UC21

  usecase "Consulter les signalements" as UC22
  usecase "Traiter un signalement" as UC23

  usecase "Consulter les statistiques des joueurs" as UC24
  usecase "Consulter les badges attribues" as UC25
}

Utilisateur --> UC1

Joueur --> UC2
Joueur --> UC3
Joueur --> UC4
Joueur --> UC5
Joueur --> UC6
Joueur --> UC7
Joueur --> UC8
Joueur --> UC9
Joueur --> UC10
Joueur --> UC11

Admin --> UC12
Admin --> UC17
Admin --> UC22
Admin --> UC24
Admin --> UC25
Admin --> UC21
Admin --> UC16

UC12 .> UC13 : <<include>>
UC12 .> UC14 : <<include>>
UC12 .> UC15 : <<include>>
UC12 .> UC16 : <<include>>

UC17 .> UC18 : <<include>>
UC17 .> UC19 : <<include>>
UC17 .> UC20 : <<include>>
UC17 .> UC21 : <<include>>

UC22 .> UC23 : <<include>>

UC4 .> UC3 : <<include>>
UC5 .> UC4 : <<extend>>

@enduml
```
