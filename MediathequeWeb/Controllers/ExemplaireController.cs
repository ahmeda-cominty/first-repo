using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/exemplaire")]

public class ExemplaireController : ControllerBase
{
    private readonly ExemplaireService _exemplaireService;

    public ExemplaireController(ExemplaireService exemplaireService)
    {
        _exemplaireService = exemplaireService;
    }

    [HttpGet("{id}")]
    public ActionResult<ExemplaireDto> RecupererExemplaire(int id)
    {
        try
        {
            var exemplaire = _exemplaireService.GetExemplaireById(id);
            return Ok(ExemplaireDto.FromModel(exemplaire));
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        
    }

    [HttpDelete("{id}")]
    public ActionResult<ExemplaireDto> SupprimerExemplaire(int id)
    {
        try
        {
            _exemplaireService.DeleteExemplaire(id);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}