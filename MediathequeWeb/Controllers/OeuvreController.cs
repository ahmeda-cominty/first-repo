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
    public List<OeuvreDto> GetOeuvres()
    {
        return Db.Oeuvres
         .Include(o => o.Auteur)
         .Select(o => OeuvreDto.FromModel(o))
         .ToList();

    }

    [HttpGet("{id}")]
    public OeuvreDto GetOeuvre(int id)
    {
        var oeuvre = Db.Oeuvres.Include(o => o.Auteur).FirstOrDefault(o => o.Id == id);
        return OeuvreDto.FromModel(oeuvre);
    }

    [HttpGet("{id}/exemplaire")]
    public List<ExemplaireDto> GetExemplaires(int id)
    {
        var oeuvre = Db.Oeuvres.Include(o => o.Exemplaires).FirstOrDefault(o => o.Id == id);
        return Db.Exemplaires.Include(e => e.Oeuvre).Where(e => e.OeuvreId == oeuvre.Id).Select(e => ExemplaireDto.FromModel(e)).ToList();
    }

    [HttpGet("{id}/reservation")]
    public List<ReservationDto> GetReservations(int id)
    {
        return Db.Reservations.Include(r => r.Adherent).Include(r => r.Oeuvre).Where(r => r.OeuvreId == id).Select(r => ReservationDto.FromModel(r)).ToList();
    }

    [HttpPost]
    public void AjouterOeuvre(Oeuvre oeuvre)
    {
        var auteur = Db.Auteurs.FirstOrDefault(a => a.Id == oeuvre.AuteurId);
        if (auteur == null)
        {
            return;
        }
        Db.Oeuvres.Add(oeuvre);
        Db.SaveChanges();
    }

    [HttpPost("{id}/exemplaire")]
    public void AjouterExemplaire(int id)
    {
        var oeuvre = Db.Oeuvres.FirstOrDefault(o => o.Id == id);
        if (oeuvre == null)
        {
            return;
        }
        var exemplaire = new Exemplaire { OeuvreId = oeuvre.Id, Status = StatusExemplaire.Disponible };
        Db.Exemplaires.Add(exemplaire);
        Db.SaveChanges();
    }

    [HttpPut("{id}")]
    public void ModifierOeuvre(int id, Oeuvre o)
    {
        var auteur = Db.Auteurs.FirstOrDefault(a => a.Id == o.AuteurId);
        if (auteur == null)
        {
            return;
        }
        var oeuvre = Db.Oeuvres.FirstOrDefault(o => o.Id == id);
        oeuvre.Titre = o.Titre;
        oeuvre.Type = o.Type;
        oeuvre.Auteur = o.Auteur;
        Db.SaveChanges();
    }

    [HttpDelete("{id}")]
    public void SupprimerOeuvre(int id)
    {
        var oeuvre = Db.Oeuvres.FirstOrDefault(o => o.Id == id);
        Db.Oeuvres.Remove(oeuvre);
        Db.SaveChanges();
    }
}
