using System.Net;
using System.Net.Mail;
using System.Text;
using QuestLog.Models;

namespace QuestLog.Services;

public class MailService
{
    private readonly IConfiguration _configuration;

    public MailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendProgressAsync(Joueur joueur, string to, string subject)
    {
        var host = _configuration["Smtp:Host"] ?? "smtp.gmail.com";
        var port = int.TryParse(_configuration["Smtp:Port"], out var parsedPort) ? parsedPort : 587;
        var username = _configuration["Smtp:Username"];
        var password = _configuration["Smtp:Password"];
        var from = _configuration["Smtp:From"] ?? username;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(from))
        {
            throw new InvalidOperationException("Configuration SMTP manquante.");
        }

        using var client = new SmtpClient(host, port)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(username, password)
        };

        using var message = new MailMessage(from, to)
        {
            Subject = subject,
            Body = BuildBody(joueur),
            IsBodyHtml = true,
            BodyEncoding = Encoding.UTF8,
            SubjectEncoding = Encoding.UTF8
        };

        await client.SendMailAsync(message);
    }

    private static string BuildBody(Joueur joueur)
    {
        var badges = joueur.JoueurBadges.Any()
            ? string.Join("", joueur.JoueurBadges.Select(jb => $"<li>{jb.Badge?.Nom}</li>"))
            : "<li>Aucun badge pour le moment</li>";

        return $$"""
        <h2>Rapport d'avancement QuestLog</h2>
        <p><strong>Joueur:</strong> {{joueur.Pseudo}}</p>
        <p><strong>Classe:</strong> {{joueur.Classe}} | <strong>Niveau:</strong> {{joueur.Niveau}} | <strong>XP:</strong> {{joueur.XPTotal}}</p>
        <h3>Badges obtenus</h3>
        <ul>{{badges}}</ul>
        """;
    }
}
