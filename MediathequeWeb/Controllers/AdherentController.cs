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
    public List<AdherentDto> GetAdherent()
    {
        return Db.Adherents.Include(a => a.Emprunts).ThenInclude(e => e.Oeuvre)
                .Select(a => AdherentDto.FromModel(a)).ToList();

    }

    [HttpGet("{id}")]
    public AdherentDto GetAdherent(int id)
    {
        var adherent = Db.Adherents.Include(a => a.Emprunts).ThenInclude(e => e.Oeuvre).FirstOrDefault(a => a.Id == id);
        return AdherentDto.FromModel(adherent);
    }

    [HttpGet("{id}/reservation")]
    public List<ReservationDto> GetReservations(int id)
    {
        return Db.Reservations.Include(r => r.Adherent).Include(r => r.Oeuvre).Where(r => r.AdherentId == id).Select(r => ReservationDto.FromModel(r)).ToList();
    }

    [HttpPost]
    public void AjouterAdherent(Adherent adherent)
    {
        adherent.DateInscription = DateOnly.FromDateTime(DateTime.Now);
        Db.Adherents.Add(adherent);
        Db.SaveChanges();
    }

    [HttpPut("{id}")]
    public void ModifierAdherent(int id, Adherent a)
    {
        var adherent = Db.Adherents.FirstOrDefault(a => a.Id == id);
        adherent.Nom = a.Nom;
        adherent.Prenom = a.Prenom;
        adherent.Email = a.Email;
        Db.SaveChanges();
    }

    [HttpDelete("{id}")]
    public void SupprimerAdherent(int id)
    {
        var adherent = Db.Adherents.FirstOrDefault(a => a.Id == id);
        Db.Adherents.Remove(adherent);
        Db.SaveChanges();
    }




}