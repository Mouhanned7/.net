using QuestLog.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuestLog.Services;

public class PdfReportService
{
    public byte[] GeneratePlayerHistory(Joueur joueur)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(36);
                page.Size(PageSizes.A4);
                page.DefaultTextStyle(x => x.FontSize(10));
                page.Header().Text($"Historique - {joueur.Pseudo}").FontSize(20).Bold().FontColor(Colors.Blue.Darken2);
                page.Content().PaddingVertical(18).Column(column =>
                {
                    column.Spacing(12);
                    column.Item().Text($"Classe: {joueur.Classe} | Niveau: {joueur.Niveau} | XP: {joueur.XPTotal}");
                    column.Item().Text("Badges obtenus").Bold();
                    column.Item().Column(list =>
                    {
                        if (joueur.JoueurBadges.Any())
                        {
                            foreach (var badge in joueur.JoueurBadges.OrderByDescending(jb => jb.DateObtention))
                            {
                                list.Item().Text($"- {badge.Badge?.Nom} ({badge.DateObtention:dd/MM/yyyy})");
                            }
                            return;
                        }

                        list.Item().Text("- Aucun badge");
                    });
                });
                page.Footer().AlignCenter().Text($"QuestLog - {DateTime.Now:dd/MM/yyyy HH:mm}");
            });
        }).GeneratePdf();
    }

    public byte[] GenerateLeaderboard(IEnumerable<Joueur> joueurs)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(36);
                page.Size(PageSizes.A4);
                page.Header().Text("Classement Top 5").FontSize(20).Bold().FontColor(Colors.Blue.Darken2);
                page.Content().PaddingVertical(18).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(45);
                        columns.RelativeColumn(3);
                        columns.RelativeColumn();
                        columns.RelativeColumn();
                        columns.RelativeColumn();
                    });

                    AddHeader(table, "Rang", "Joueur", "Niveau", "XP", "Badges");
                    var rank = 1;
                    foreach (var joueur in joueurs)
                    {
                        table.Cell().Text($"#{rank++}");
                        table.Cell().Text(joueur.Pseudo);
                        table.Cell().Text(joueur.Niveau.ToString());
                        table.Cell().Text(joueur.XPTotal.ToString());
                        table.Cell().Text(joueur.JoueurBadges.Count.ToString());
                    }
                });
                page.Footer().AlignCenter().Text($"QuestLog - {DateTime.Now:dd/MM/yyyy HH:mm}");
            });
        }).GeneratePdf();
    }

    public byte[] GenerateDashboard(int joueurs, int quetes, int badges)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(36);
                page.Size(PageSizes.A4);
                page.Header().Text("Rapport global QuestLog").FontSize(20).Bold().FontColor(Colors.Blue.Darken2);
                page.Content().PaddingVertical(18).Column(column =>
                {
                    column.Spacing(10);
                    column.Item().Text($"Joueurs: {joueurs}").FontSize(14);
                    column.Item().Text($"Quetes: {quetes}").FontSize(14);
                    column.Item().Text($"Badges: {badges}").FontSize(14);
                });
                page.Footer().AlignCenter().Text($"QuestLog - {DateTime.Now:dd/MM/yyyy HH:mm}");
            });
        }).GeneratePdf();
    }

    private static void AddHeader(TableDescriptor table, params string[] titles)
    {
        foreach (var title in titles)
        {
            table.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text(title).Bold();
        }
    }
}
