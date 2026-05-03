using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using QuestLog.Models;
using QuestLog.Models.ViewModels;

namespace QuestLog.Services;

public class AiQuestService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public AiQuestService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<GeneratedQuestResponse> GenerateAsync(GenerateQuestRequest request)
    {
        var token = _configuration["HuggingFace:Token"];
        var endpoint = _configuration["HuggingFace:Endpoint"];
        var model = _configuration["HuggingFace:Model"];

        if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(model))
        {
            throw new InvalidOperationException("Configuration HuggingFace manquante.");
        }

        var themeLine = request.EstMathematique
            ? "- pas de theme necessaire pour une question mathematique"
            : $"- theme = {request.Theme}";

        var prompt = $"""
        Genere une quete pour QuestLog en JSON strict sans markdown.
        Champs obligatoires: titre, description, difficulty, estMathematique.
        Si estMathematique=true, ajoute nombres, operateurs, solutionAttendue.
        Pour une question mathematique, description peut etre courte et generique.
        Si estMathematique=false, genere une question de culture generale dans description,
        puis ajoute reponseA, reponseB, reponseC, reponseD et bonneReponse.
        Contraintes:
        - difficulty = {request.Difficulty}
        - estMathematique = {request.EstMathematique.ToString().ToLowerInvariant()}
        {themeLine}
        - bonneReponse doit valoir A, B, C ou D
        - texte en francais simple
        """;

        var payload = new
        {
            model,
            messages = new[] { new { role = "user", content = prompt } },
            max_tokens = 500,
            response_format = new { type = "json_object" }
        };

        using var message = new HttpRequestMessage(HttpMethod.Post, endpoint);
        message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        message.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        var response = await _httpClient.SendAsync(message);
        var json = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"Hugging Face a retourne {(int)response.StatusCode}: {json}");
        }

        var content = ExtractAssistantContent(json);
        try
        {
            return ParseQuest(content, request);
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException($"JSON IA invalide: {ex.Message}. Reponse: {content}");
        }
    }

    public static Quete ToEntity(GeneratedQuestResponse response)
    {
        if (response.EstMathematique)
        {
            return new QueteMathematique
            {
                Titre = response.Titre,
                Description = string.IsNullOrWhiteSpace(response.Description) ? "Question mathematique" : response.Description,
                Difficulty = response.Difficulty,
                Nombres = response.Nombres ?? "1,2,3",
                Operateurs = response.Operateurs ?? "+,-,*,/",
                SolutionAttendue = response.SolutionAttendue ?? "1+2+3"
            };
        }

        return new QueteCulturelle
        {
            Titre = response.Titre,
            Description = string.IsNullOrWhiteSpace(response.Description) ? "Question de culture" : response.Description,
            Difficulty = response.Difficulty,
            ReponseA = response.ReponseA ?? "Option A",
            ReponseB = response.ReponseB ?? "Option B",
            ReponseC = response.ReponseC ?? "Option C",
            ReponseD = response.ReponseD ?? "Option D",
            BonneReponse = NormalizeAnswer(response.BonneReponse)
        };
    }

    private static string ExtractAssistantContent(string responseJson)
    {
        using var document = JsonDocument.Parse(responseJson);
        return document.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? string.Empty;
    }

    private static GeneratedQuestResponse ParseQuest(string content, GenerateQuestRequest fallback)
    {
        content = ExtractFirstJsonObject(content);

        using var document = JsonDocument.Parse(content);
        var root = document.RootElement;

        return new GeneratedQuestResponse
        {
            Titre = ReadString(root, "titre", $"Quete {fallback.Theme}"),
            Description = ReadString(root, "description", $"Une question de culture sur le theme {fallback.Theme}."),
            Difficulty = ReadInt(root, "difficulty", fallback.Difficulty),
            EstMathematique = ReadBool(root, "estMathematique", fallback.EstMathematique),
            Nombres = ReadOptionalString(root, "nombres"),
            Operateurs = ReadOptionalString(root, "operateurs"),
            SolutionAttendue = ReadOptionalString(root, "solutionAttendue"),
            ReponseA = ReadOptionalString(root, "reponseA"),
            ReponseB = ReadOptionalString(root, "reponseB"),
            ReponseC = ReadOptionalString(root, "reponseC"),
            ReponseD = ReadOptionalString(root, "reponseD"),
            BonneReponse = NormalizeAnswer(ReadOptionalString(root, "bonneReponse"))
        };
    }

    private static string NormalizeAnswer(string? answer)
    {
        var normalized = answer?.Trim().ToUpperInvariant();
        return normalized is "A" or "B" or "C" or "D" ? normalized : "A";
    }

    private static string ReadString(JsonElement root, string name, string fallback)
        => root.TryGetProperty(name, out var value) ? value.ToString() : fallback;

    private static string? ReadOptionalString(JsonElement root, string name)
        => root.TryGetProperty(name, out var value) ? value.ToString() : null;

    private static int ReadInt(JsonElement root, string name, int fallback)
        => root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var result) ? result : fallback;

    private static bool ReadBool(JsonElement root, string name, bool fallback)
        => root.TryGetProperty(name, out var value) && value.ValueKind is JsonValueKind.True or JsonValueKind.False ? value.GetBoolean() : fallback;

    private static string ExtractFirstJsonObject(string content)
    {
        var start = content.IndexOf('{');
        if (start < 0)
        {
            throw new InvalidOperationException($"La reponse IA ne contient pas de JSON: {content}");
        }

        var depth = 0;
        var inString = false;
        var escaped = false;

        for (var i = start; i < content.Length; i++)
        {
            var c = content[i];
            if (escaped)
            {
                escaped = false;
                continue;
            }

            if (c == '\\' && inString)
            {
                escaped = true;
                continue;
            }

            if (c == '"')
            {
                inString = !inString;
                continue;
            }

            if (inString)
            {
                continue;
            }

            if (c == '{')
            {
                depth++;
            }
            else if (c == '}')
            {
                depth--;
                if (depth == 0)
                {
                    return content[start..(i + 1)];
                }
            }
        }

        throw new InvalidOperationException($"JSON incomplet retourne par l'IA: {content}");
    }
}
