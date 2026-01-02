using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/adherent")]

public class AdherentController : ControllerBase
{
    private readonly AdherentService _adherentService;

    public AdherentController(AdherentService adherentService)
    {
        _adherentService = adherentService;
    }

    [HttpGet]
    public ActionResult<List<AdherentDto>> RecupererAdherents()
    {
        var Adherents = _adherentService.GetAllAdherents();
        return Ok(Adherents.Select(a => AdherentDto.FromModel(a)));

    }

    [HttpGet("{id}")]
    public ActionResult<AdherentDto> RecupererAdherent(int id)
    {
        try
        {
            var adherent = _adherentService.GetAdherentById(id);
            return Ok(AdherentDto.FromModel(adherent));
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
            var reservations = _adherentService.GetAllReservationsAdherent(id);
            return Ok(reservations.Select(r => ReservationDto.FromModel(r)));
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPost]
    public ActionResult<AdherentDto> AjouterAdherent(Adherent a)
    {
         try
        {
            var adherent = _adherentService.CreateAdherent(a);
            return CreatedAtAction(
                nameof(RecupererAdherent),
                new { id = adherent.Id },
                AdherentDto.FromModel(adherent)
                );
        }
        catch (DomainValidationException ex)
        {
            return BadRequest(ex.Message);
        }
        
    }

    [HttpPut("{id}")]
    public ActionResult<AdherentDto> ModifierAdherent(int id, Adherent a)
    {
        try
        {
            var adherent = _adherentService.UpdateAdherent(id, a);
            return Ok(AdherentDto.FromModel(adherent));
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
    public ActionResult<AdherentDto> SupprimerAdherent(int id)
    {
        try
        {
            _adherentService.DeleteAdherent(id);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}