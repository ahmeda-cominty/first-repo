using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;


[ApiController]
[Route("api/oeuvre")]

public class OeuvreController : ControllerBase
{
    private readonly OeuvreService _oeuvreService;

    public OeuvreController(OeuvreService oeuvreService)
    {
        _oeuvreService = oeuvreService;
    }

    [HttpGet]
    public ActionResult<List<OeuvreDto>> RecupererOeuvres()
    {
        var oeuvres = _oeuvreService.GetAllOeuvres();
        return Ok(oeuvres.Select(o => OeuvreDto.FromModel(o)));
    }

    [HttpGet("{id}")]
    public ActionResult<OeuvreDto> RecupererOeuvre(int id)
    {
        try
        {
            var oeuvre = _oeuvreService.GetOeuvreById(id);
            return Ok(OeuvreDto.FromModel(oeuvre));
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpGet("{id}/exemplaire")]
    public ActionResult<List<ExemplaireDto>> RecupererExemplaires(int id)
    {
        try
        {
            var exemplaires = _oeuvreService.GetAllExemplairesOeuvre(id);
            return Ok(exemplaires.Select(e => ExemplaireDto.FromModel(e)));
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpGet("{id}/reservation")]
    public ActionResult<List<ReservationDto>> RecupererReservations(int id)
    {
        try
        {
            var reservations = _oeuvreService.GetAllReservationsOeuvre(id);
            return Ok(reservations.Select(r => ReservationDto.FromModel(r)));
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPost]
    public ActionResult<OeuvreDto> AjouterOeuvre(Oeuvre o)
    {
        try
        {
            var oeuvre = _oeuvreService.CreateOeuvre(o);
            return CreatedAtAction(
                    nameof(RecupererOeuvre),
                    new { id = oeuvre.Id },
                    OeuvreDto.FromModel(oeuvre)
                    );
        }
        catch (DomainValidationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("{id}/exemplaire")]
    public ActionResult<ExemplaireDto> AjouterExemplaire(int id)
    {
        try
        {
            var exemplaire = _oeuvreService.CreateExemplaire(id);
            return CreatedAtAction(
                    nameof(ExemplaireController.RecupererExemplaire),
                    new { id = exemplaire.Id },
                    ExemplaireDto.FromModel(exemplaire)
                    );
        }
        catch (DomainValidationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public ActionResult<OeuvreDto> ModifierOeuvre(int id, Oeuvre o)
    {
        try
        {
            var oeuvre = _oeuvreService.UpdateOeuvre(id, o);
            return Ok(OeuvreDto.FromModel(oeuvre));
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
    public ActionResult<OeuvreDto> SupprimerOeuvre(int id)
    {
        try
        {
            _oeuvreService.DeleteOeuvre(id);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
