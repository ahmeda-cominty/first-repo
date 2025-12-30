using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/oeuvre")]

public class OeuvreController : ControllerBase
{
    private DataContext Db;

    public OeuvreController()
    {
        Db = new DataContext();
        Db.Database.EnsureCreated();
    }

    [HttpGet]
    public ActionResult<List<OeuvreDto>> GetOeuvres()
    {
        return Ok(Db.Oeuvres
         .Include(o => o.Auteur)
         .Select(o => OeuvreDto.FromModel(o))
         .ToList());

    }

    [HttpGet("{id}")]
    public ActionResult<OeuvreDto> GetOeuvre(int id)
    {
        var oeuvre = Db.Oeuvres.Include(o => o.Auteur).FirstOrDefault(o => o.Id == id);
        if (oeuvre == null)
            return NotFound();

        return Ok(OeuvreDto.FromModel(oeuvre));
    }

    [HttpGet("{id}/exemplaire")]
    public ActionResult<List<ExemplaireDto>> GetExemplaires(int id)
    {
        var oeuvre = Db.Oeuvres.Include(o => o.Exemplaires).FirstOrDefault(o => o.Id == id);
        if (oeuvre == null)
            return NotFound();

        return Ok(Db.Exemplaires.Include(e => e.Oeuvre).Where(e => e.OeuvreId == oeuvre.Id).Select(e => ExemplaireDto.FromModel(e)).ToList());
    }

    [HttpGet("{id}/reservation")]
    public ActionResult<List<ReservationDto>> GetReservations(int id)
    {
        var oeuvre = Db.Oeuvres.Include(o => o.Exemplaires).FirstOrDefault(o => o.Id == id);
        if (oeuvre == null)
            return NotFound();

        return Ok(Db.Reservations.Include(r => r.Adherent).Include(r => r.Oeuvre).Where(r => r.OeuvreId == id).Select(r => ReservationDto.FromModel(r)).ToList());
    }

    [HttpPost]
    public ActionResult<Oeuvre> AjouterOeuvre(Oeuvre oeuvre)
    {
        var auteur = Db.Auteurs.FirstOrDefault(a => a.Id == oeuvre.AuteurId);
        if (auteur == null)
            return NotFound();

        Db.Oeuvres.Add(oeuvre);
        Db.SaveChanges();
        return CreatedAtAction(
                nameof(GetOeuvre),
                new { id = oeuvre.Id },
                OeuvreDto.FromModel(oeuvre)
                );
    }

    [HttpPost("{id}/exemplaire")]
    public ActionResult<Exemplaire> AjouterExemplaire(int id)
    {
        var oeuvre = Db.Oeuvres.FirstOrDefault(o => o.Id == id);
        if (oeuvre == null)
            return NotFound();
      
        var exemplaire = new Exemplaire { OeuvreId = oeuvre.Id, Status = StatusExemplaire.Disponible };
        Db.Exemplaires.Add(exemplaire);
        Db.SaveChanges();
        return CreatedAtAction(
                nameof(GetExemplaires),
                new { id = exemplaire.Id },
                ExemplaireDto.FromModel(exemplaire)
                );
    }

    [HttpPut("{id}")]
    public ActionResult<Oeuvre> ModifierOeuvre(int id, Oeuvre o)
    {
        var auteur = Db.Auteurs.FirstOrDefault(a => a.Id == o.AuteurId);
        if (auteur == null)
            return NotFound();
       
        var oeuvre = Db.Oeuvres.FirstOrDefault(oeuv => oeuv.Id == id);
        if (oeuvre == null)
            return NotFound();

        oeuvre.Titre = o.Titre;
        oeuvre.Type = o.Type;
        oeuvre.AuteurId = o.AuteurId;
        Db.SaveChanges();
        return Ok(OeuvreDto.FromModel(oeuvre));
    }

    [HttpDelete("{id}")]
    public ActionResult<Oeuvre> SupprimerOeuvre(int id)
    {
        var oeuvre = Db.Oeuvres.FirstOrDefault(o => o.Id == id);
        if (oeuvre == null)
            return NotFound();

        Db.Oeuvres.Remove(oeuvre);
        Db.SaveChanges();
        return NoContent();
    }
}
