using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/emprunt")]

public class EmpruntController : ControllerBase
{
    private DataContext Db;

    public EmpruntController()
    {
        Db = new DataContext();
        Db.Database.EnsureCreated();
    }

    [HttpGet]
    public ActionResult<List<EmpruntDto>> GetEmprunts()
    {
        return Ok(Db.Emprunts.Include(e => e.Adherent).Include(e => e.Exemplaire).Include(e => e.Oeuvre).Select(e => EmpruntDto.FromModel(e)).ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<EmpruntDto> GetEmprunt(int id)
    {
        var emprunt = Db.Emprunts.Include(e => e.Adherent).Include(e => e.Exemplaire).Include(e => e.Oeuvre).FirstOrDefault(e => e.Id == id);
        if (emprunt == null)
            return NotFound();

        return Ok(EmpruntDto.FromModel(emprunt));
    }

    [HttpPost]
    public ActionResult<Emprunt> AjouterEmprunt([FromBody] EmpruntCreateDto dto)
    {
        int adherentId = dto.AdherentId;
        int oeuvreId = dto.OeuvreId;

        var adherent = Db.Adherents.Include(a => a.Reservations).FirstOrDefault(a => a.Id == adherentId);
        var oeuvre = Db.Oeuvres.Include(o => o.Exemplaires).FirstOrDefault(o => o.Id == oeuvreId);

        if (adherent == null || oeuvre == null)
            return NotFound();
        if (adherent.Emprunts.Count() >= 10)
            return NotFound();

        var exemplaire = oeuvre.Exemplaires.FirstOrDefault(e => e.Status == StatusExemplaire.Disponible);
        if (exemplaire == null)
            return NotFound();

        var emprunt = new Emprunt
                {
                    AdherentId = adherentId,
                    OeuvreId = oeuvreId,
                    ExemplaireId = exemplaire.Id,
                    DateEmprunt = DateOnly.FromDateTime(DateTime.Now.AddDays(0)),
                    DateRetourPrevue = DateOnly.FromDateTime(DateTime.Now.AddDays(+21)),
                    DateRetourReelle = null

                };
        exemplaire.Status = StatusExemplaire.Emprunte;

        var reservation = adherent.Reservations.FirstOrDefault(r => r.OeuvreId == oeuvreId);
        if (reservation != null)
            reservation.Status = StatusReservation.Terminee;

        adherent.Emprunts.Add(emprunt);
        Db.SaveChanges();
                
        return CreatedAtAction(
                nameof(GetEmprunt),
                new { id = emprunt.Id },
                EmpruntDto.FromModel(emprunt)
                );
    }

    [HttpPut("{id}")]
    public ActionResult<Emprunt> ModifierEmprunt(int id, [FromBody] EmpruntRetourDto dto)
    {
        DateOnly dateRetourRelle = dto.DateRetourReelle;
        
        var emprunt = Db.Emprunts.Include(e => e.Exemplaire).FirstOrDefault(e => e.Id == id);
        if (emprunt == null)
            return NotFound();

        emprunt.DateRetourReelle = dateRetourRelle;
        emprunt.Exemplaire.Status = StatusExemplaire.Disponible;
        Db.SaveChanges();
        return Ok(EmpruntDto.FromModel(emprunt));

    }

    [HttpDelete("{id}")]
    public ActionResult<Emprunt> SupprimerEmprunt(int id)
    {
        var emprunt = Db.Emprunts.Include(e => e.Exemplaire).FirstOrDefault(e => e.Id == id);
        if (emprunt == null)
            return NotFound();

        if (emprunt.DateRetourReelle == null)
        {
            emprunt.Exemplaire.Status = StatusExemplaire.Disponible;
        }
        Db.Emprunts.Remove(emprunt);
        Db.SaveChanges();
        return NoContent();
    }
}