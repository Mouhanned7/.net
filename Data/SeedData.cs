using QuestLog.Models;
using QuestLog.Models.Enums;
using QuestLog.Services;
using Microsoft.EntityFrameworkCore;

namespace QuestLog.Data;

public static class SeedData
{
    public static void Initialize(QuestLogContext context)
    {
        context.Database.EnsureCreated();
        AssurerSchemaQuetes(context);
        AssurerSchemaFonctionnalitesJoueur(context);

        if (!context.Utilisateurs.Any())
        {
            context.Utilisateurs.AddRange(
                new Utilisateur
                {
                    Email = "admin@questlog.local",
                    PasswordHash = PasswordService.Hash("Admin123!"),
                    Role = UtilisateurRoleEnum.Admin,
                    NomAffiche = "Administrateur"
                },
                new Utilisateur
                {
                    Email = "joueur@questlog.local",
                    PasswordHash = PasswordService.Hash("Joueur123!"),
                    Role = UtilisateurRoleEnum.Joueur,
                    NomAffiche = "Joueur demo"
                });

            context.SaveChanges();
        }

        SynchroniserBadges(context);
        SynchroniserQuestionsCulture(context);

        if (context.Joueurs.Any())
        {
            return;
        }

        var joueurs = new List<Joueur>
        {
            new() { Pseudo = "Alya", Classe = "Mage", XPTotal = 240 },
            new() { Pseudo = "Nadir", Classe = "Guerrier", XPTotal = 160 },
            new() { Pseudo = "Sarra", Classe = "Archer", XPTotal = 90 },
            new() { Pseudo = "Yassine", Classe = "Alchimiste", XPTotal = 320 },
            new() { Pseudo = "Meriem", Classe = "Paladin", XPTotal = 120 }
        };

        foreach (var joueur in joueurs)
        {
            joueur.CalculerNiveau();
        }

        var quetes = new List<Quete>
        {
            new QueteCulturelle
            {
                Titre = "Defendre le village",
                Description = "Question de culture: quel batiment sert souvent a proteger les habitants d'un village medieval ?",
                Difficulty = 4,
                ReponseA = "Une forge",
                ReponseB = "Un rempart",
                ReponseC = "Une taverne",
                ReponseD = "Un moulin",
                BonneReponse = "B"
            },
            new QueteCulturelle
            {
                Titre = "Culture generale",
                Description = "Question de culture: quelle planete est connue comme la planete rouge ?",
                Difficulty = 2,
                ReponseA = "Venus",
                ReponseB = "Mars",
                ReponseC = "Jupiter",
                ReponseD = "Mercure",
                BonneReponse = "B"
            },
            new QueteCulturelle
            {
                Titre = "Histoire rapide",
                Description = "Question de culture: dans quel pays se trouve la ville de Carthage ?",
                Difficulty = 1,
                ReponseA = "Tunisie",
                ReponseB = "Italie",
                ReponseC = "Grece",
                ReponseD = "Maroc",
                BonneReponse = "A"
            },
            new QueteCulturelle
            {
                Titre = "Geographie",
                Description = "Question de culture: quel continent contient le Sahara ?",
                Difficulty = 6,
                ReponseA = "Asie",
                ReponseB = "Europe",
                ReponseC = "Afrique",
                ReponseD = "Amerique du Sud",
                BonneReponse = "C"
            },
            new QueteMathematique
            {
                Titre = "Puzzle des nombres",
                Description = "Trouver une expression qui atteint le resultat cible.",
                Difficulty = 3,
                Nombres = "2,5,7",
                Operateurs = "+,-,*,/",
                SolutionAttendue = "2+5+7"
            },
            new QueteMathematique
            {
                Titre = "Equation de la tour",
                Description = "Resoudre l'enigme mathematique de la tour.",
                Difficulty = 5,
                Nombres = "3,4,6",
                Operateurs = "+,-,*,/",
                SolutionAttendue = "3*6"
            }
        };

        context.Joueurs.AddRange(joueurs);
        context.Quetes.AddRange(quetes);
        context.SaveChanges();

        var joueurBadges = new List<JoueurBadge>
        {
            new() { JoueurId = joueurs[0].Id, BadgeId = context.Badges.First(b => b.Nom == "Curieux").Id, DateObtention = DateTime.Now.AddDays(-5) },
            new() { JoueurId = joueurs[3].Id, BadgeId = context.Badges.First(b => b.Nom == "Cultive").Id, DateObtention = DateTime.Now.AddDays(-1) }
        };

        context.JoueurBadges.AddRange(joueurBadges);
        context.SaveChanges();
    }

    private static void SynchroniserBadges(QuestLogContext context)
    {
        UpsertBadge(context, "Cultive", "Reussir 3 questions de culture", "/images/badges/culture.svg", "Regulier");
        UpsertBadge(context, "Mathematicien", "Reussir 3 quetes mathematiques", "/images/badges/math.svg");
        UpsertBadge(context, "Curieux", "Accomplir une premiere question", "/images/badges/curious.svg", "Explorateur");
        context.SaveChanges();
    }

    private static void AssurerSchemaQuetes(QuestLogContext context)
    {
        context.Database.ExecuteSqlRaw("""
            IF COL_LENGTH('Quetes', 'ReponseA') IS NULL ALTER TABLE Quetes ADD ReponseA nvarchar(200) NULL;
            IF COL_LENGTH('Quetes', 'ReponseB') IS NULL ALTER TABLE Quetes ADD ReponseB nvarchar(200) NULL;
            IF COL_LENGTH('Quetes', 'ReponseC') IS NULL ALTER TABLE Quetes ADD ReponseC nvarchar(200) NULL;
            IF COL_LENGTH('Quetes', 'ReponseD') IS NULL ALTER TABLE Quetes ADD ReponseD nvarchar(200) NULL;
            IF COL_LENGTH('Quetes', 'BonneReponse') IS NULL ALTER TABLE Quetes ADD BonneReponse nvarchar(1) NULL;

            IF COL_LENGTH('Quetes', 'Type') IS NOT NULL
                AND COLUMNPROPERTY(OBJECT_ID('Quetes'), 'Type', 'AllowsNull') = 0
                ALTER TABLE Quetes ALTER COLUMN [Type] int NULL;

            IF COL_LENGTH('Quetes', 'ResultatCible') IS NOT NULL
                AND COLUMNPROPERTY(OBJECT_ID('Quetes'), 'ResultatCible', 'AllowsNull') = 0
                ALTER TABLE Quetes ALTER COLUMN ResultatCible int NULL;
            """);
    }

    private static void AssurerSchemaFonctionnalitesJoueur(QuestLogContext context)
    {
        context.Database.ExecuteSqlRaw("""
            IF COL_LENGTH('Joueurs', 'UtilisateurId') IS NULL ALTER TABLE Joueurs ADD UtilisateurId int NULL;

            IF OBJECT_ID('SessionsQuetes', 'U') IS NULL
            BEGIN
                CREATE TABLE SessionsQuetes (
                    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_SessionsQuetes PRIMARY KEY,
                    DateDebut datetime2 NOT NULL,
                    DateFin datetime2 NULL,
                    DureeMinutes int NOT NULL,
                    ScoreObtenu int NOT NULL,
                    Reussie bit NOT NULL,
                    JoueurId int NOT NULL,
                    QueteId int NOT NULL,
                    CONSTRAINT FK_SessionsQuetes_Joueurs_JoueurId FOREIGN KEY (JoueurId) REFERENCES Joueurs(Id) ON DELETE CASCADE,
                    CONSTRAINT FK_SessionsQuetes_Quetes_QueteId FOREIGN KEY (QueteId) REFERENCES Quetes(Id) ON DELETE CASCADE
                );
            END

            IF OBJECT_ID('FavorisQuetes', 'U') IS NULL
            BEGIN
                CREATE TABLE FavorisQuetes (
                    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_FavorisQuetes PRIMARY KEY,
                    DateAjout datetime2 NOT NULL,
                    JoueurId int NOT NULL,
                    QueteId int NOT NULL,
                    CONSTRAINT FK_FavorisQuetes_Joueurs_JoueurId FOREIGN KEY (JoueurId) REFERENCES Joueurs(Id) ON DELETE CASCADE,
                    CONSTRAINT FK_FavorisQuetes_Quetes_QueteId FOREIGN KEY (QueteId) REFERENCES Quetes(Id) ON DELETE CASCADE
                );
            END

            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_FavorisQuetes_JoueurId_QueteId' AND object_id = OBJECT_ID('FavorisQuetes'))
                CREATE UNIQUE INDEX IX_FavorisQuetes_JoueurId_QueteId ON FavorisQuetes(JoueurId, QueteId);

            IF OBJECT_ID('SignalementsQuetes', 'U') IS NULL
            BEGIN
                CREATE TABLE SignalementsQuetes (
                    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_SignalementsQuetes PRIMARY KEY,
                    Motif nvarchar(80) NOT NULL,
                    Description nvarchar(500) NOT NULL,
                    DateSignalement datetime2 NOT NULL,
                    EstTraite bit NOT NULL,
                    JoueurId int NOT NULL,
                    QueteId int NOT NULL,
                    CONSTRAINT FK_SignalementsQuetes_Joueurs_JoueurId FOREIGN KEY (JoueurId) REFERENCES Joueurs(Id) ON DELETE CASCADE,
                    CONSTRAINT FK_SignalementsQuetes_Quetes_QueteId FOREIGN KEY (QueteId) REFERENCES Quetes(Id) ON DELETE CASCADE
                );
            END

            IF OBJECT_ID('StatistiquesJoueurs', 'U') IS NULL
            BEGIN
                CREATE TABLE StatistiquesJoueurs (
                    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_StatistiquesJoueurs PRIMARY KEY,
                    NombreQuetesTerminees int NOT NULL,
                    NombreQuetesMathematiques int NOT NULL,
                    NombreQuetesCulturelles int NOT NULL,
                    TauxReussite float NOT NULL,
                    TempsTotalJeu int NOT NULL,
                    JoueurId int NOT NULL,
                    CONSTRAINT FK_StatistiquesJoueurs_Joueurs_JoueurId FOREIGN KEY (JoueurId) REFERENCES Joueurs(Id) ON DELETE CASCADE
                );
            END

            IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_StatistiquesJoueurs_JoueurId' AND object_id = OBJECT_ID('StatistiquesJoueurs'))
                CREATE UNIQUE INDEX IX_StatistiquesJoueurs_JoueurId ON StatistiquesJoueurs(JoueurId);
            """);
    }

    private static void SynchroniserQuestionsCulture(QuestLogContext context)
    {
        var quetesCulture = context.QuetesCulturelles.ToList();
        foreach (var quete in quetesCulture)
        {
            if (!string.IsNullOrWhiteSpace(quete.ReponseA)
                && !string.IsNullOrWhiteSpace(quete.ReponseB)
                && !string.IsNullOrWhiteSpace(quete.ReponseC)
                && !string.IsNullOrWhiteSpace(quete.ReponseD)
                && !string.IsNullOrWhiteSpace(quete.BonneReponse))
            {
                continue;
            }

            quete.ReponseA = "Option A";
            quete.ReponseB = "Option B";
            quete.ReponseC = "Option C";
            quete.ReponseD = "Option D";
            quete.BonneReponse = "A";
        }

        context.SaveChanges();
    }

    private static void UpsertBadge(QuestLogContext context, string nom, string condition, string image, string? ancienNom = null)
    {
        var badge = context.Badges.FirstOrDefault(b => b.Nom == nom || (ancienNom != null && b.Nom == ancienNom));
        if (badge == null)
        {
            context.Badges.Add(new Badge { Nom = nom, ConditionDeclencheur = condition, Icone = image });
            return;
        }

        badge.Nom = nom;
        badge.ConditionDeclencheur = condition;
        badge.Icone = image;
    }
}
