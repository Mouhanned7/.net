using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestLog.Data;
using QuestLog.Models.ViewModels;
using QuestLog.Services;

namespace QuestLog.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/ai/quetes")]
public class AiQuestsApiController : ControllerBase
{
    private readonly QuestLogContext _context;
    private readonly AiQuestService _aiQuestService;

    public AiQuestsApiController(QuestLogContext context, AiQuestService aiQuestService)
    {
        _context = context;
        _aiQuestService = aiQuestService;
    }

    [HttpPost("generate")]
    public async Task<ActionResult<GeneratedQuestResponse>> Generate(GenerateQuestRequest request)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        GeneratedQuestResponse generated;
        try
        {
            generated = await _aiQuestService.GenerateAsync(request);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }

        if (request.SaveToDatabase)
        {
            var quete = AiQuestService.ToEntity(generated);
            try
            {
                _context.Quetes.Add(quete);
                await _context.SaveChangesAsync();
                generated.Id = quete.Id;
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.GetBaseException().Message });
            }
        }

        return Ok(generated);
    }
}
