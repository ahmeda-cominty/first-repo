using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/adherent")]

public class AdherentController : ControllerBase
{
    private DataContext Db;

    public AdherentController()
    {
        Db = new DataContext();
        Db.Database.EnsureCreated();
    }

    [HttpGet]
    public ActionResult<List<AdherentDto>> GetAdherent()
    {
        return Ok(Db.Adherents.Include(a => a.Emprunts).ThenInclude(e => e.Oeuvre)
                .Select(a => AdherentDto.FromModel(a)).ToList());

    }

    [HttpGet("{id}")]
    public ActionResult<AdherentDto> GetAdherent(int id)
    {
        var adherent = Db.Adherents.Include(a => a.Emprunts).ThenInclude(e => e.Oeuvre).FirstOrDefault(a => a.Id == id);
        if (adherent == null)
            return NotFound();

        return Ok(AdherentDto.FromModel(adherent));
    }

    [HttpGet("{id}/reservation")]
    public ActionResult<List<ReservationDto>> GetReservations(int id)
    {
        var adherent = Db.Adherents.FirstOrDefault(a => a.Id == id);
        if (adherent == null)
            return NotFound();

        return Ok(Db.Reservations.Include(r => r.Adherent).Include(r => r.Oeuvre).Where(r => r.AdherentId == id).Select(r => ReservationDto.FromModel(r)).ToList());
    }

    [HttpPost]
    public ActionResult<Adherent> AjouterAdherent(Adherent adherent)
    {
        adherent.DateInscription = DateOnly.FromDateTime(DateTime.Now);
        Db.Adherents.Add(adherent);
        Db.SaveChanges();
        return CreatedAtAction(
                nameof(GetAdherent),
                new { id = adherent.Id },
                AdherentDto.FromModel(adherent)
                );
    }

    [HttpPut("{id}")]
    public ActionResult<Adherent> ModifierAdherent(int id, Adherent a)
    {
        var adherent = Db.Adherents.FirstOrDefault(a => a.Id == id);
        if (adherent == null)
            return NotFound();

        adherent.Nom = a.Nom;
        adherent.Prenom = a.Prenom;
        adherent.Email = a.Email;
        Db.SaveChanges();
        return Ok(AdherentDto.FromModel(adherent));
    }

    [HttpDelete("{id}")]
    public ActionResult<AdherentDto> SupprimerAdherent(int id)
    {
        var adherent = Db.Adherents.FirstOrDefault(a => a.Id == id);
        if (adherent == null)
            return NotFound();

        Db.Adherents.Remove(adherent);
        Db.SaveChanges();
        return NoContent();
    }
}