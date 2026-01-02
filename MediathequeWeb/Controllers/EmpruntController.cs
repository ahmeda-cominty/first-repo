using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/emprunt")]

public class EmpruntController : ControllerBase
{
    private readonly EmpruntService _empruntService;

    public EmpruntController(EmpruntService empruntService)
    {
        _empruntService = empruntService;
    }

    [HttpGet]
    public ActionResult<List<EmpruntDto>> RecupererEmprunts()
    {
        var emprunts = _empruntService.GetAllEmprunts();
        return Ok(emprunts.Select(e => EmpruntDto.FromModel(e)));
    }

    [HttpGet("{id}")]
    public ActionResult<EmpruntDto> RecupererEmprunt(int id)
    {
        try
        {
            var emprunt = _empruntService.GetEmpruntById(id);
            return Ok(EmpruntDto.FromModel(emprunt));
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        
        
    }

    [HttpPost]
    public ActionResult<EmpruntDto> AjouterEmprunt(EmpruntCreateDto dto)
    {
        try
        {
            var emprunt = _empruntService.CreateEmprunt(dto);
            return CreatedAtAction(
                    nameof(RecupererEmprunt),
                    new { id = emprunt.Id },
                    EmpruntDto.FromModel(emprunt)
                    );
        }
        catch (DomainValidationException ex)
        {
            return BadRequest(ex.Message);
        }
        
    }

    [HttpPut("{id}")]
    public ActionResult<EmpruntDto> ModifierEmprunt(int id, EmpruntRetourDto dto)
    {
        try
        {
            var emprunt = _empruntService.UpdateEmprunt(id, dto);
            return Ok(EmpruntDto.FromModel(emprunt));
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
    public ActionResult<EmpruntDto> SupprimerEmprunt(int id)
    {
       try
        {
            _empruntService.DeleteEmprunt(id);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        
    }
}