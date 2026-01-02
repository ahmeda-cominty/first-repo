using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/auteur")]

public class AuteurController : ControllerBase
{
    private readonly AuteurService _auteurService;

    public AuteurController(AuteurService auteurService)
    {
        _auteurService = auteurService;
    }

    [HttpGet]
    public ActionResult<List<AuteurDto>> RecupererAuteurs()
    {
        var auteurs = _auteurService.GetAllAuteurs();
        return Ok(auteurs.Select(a => AuteurDto.FromModel(a)));
    }

    [HttpGet("{id}")]
    public ActionResult<AuteurDto> RecupererAuteur(int id)
    {
        try
        {
            var auteur = _auteurService.GetAuteurById(id);
            return Ok(AuteurDto.FromModel(auteur));
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPost]
    public ActionResult<AuteurDto> AjouterAuteur(Auteur a)
    {
        try
        {
            var auteur = _auteurService.CreateAuteur(a);
            return CreatedAtAction(
                    nameof(RecupererAuteur),
                    new { id = auteur.Id },
                    AuteurDto.FromModel(auteur)
                    );
        }
        catch (DomainValidationException ex)
        {
            return BadRequest(ex.Message);
        }
        
    }

    [HttpPut("{id}")]
    public ActionResult<AuteurDto> ModifierAuteur(int id, Auteur a)
    {
        try
        {
            var auteur = _auteurService.UpdateAuteur(id, a);
            return Ok(AuteurDto.FromModel(auteur));
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (DomainValidationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public ActionResult<AuteurDto> SupprimerAuteur(int id)
    {
        try
        {
            _auteurService.DeleteAuteur(id);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        
    }
}