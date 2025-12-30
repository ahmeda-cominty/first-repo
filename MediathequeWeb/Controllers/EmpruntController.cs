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
    public List<EmpruntDto> GetEmprunts()
    {
        return Db.Emprunts.Include(e => e.Adherent).Include(e => e.Exemplaire).Include(e => e.Oeuvre).Select(e => EmpruntDto.FromModel(e)).ToList();
    }

    [HttpGet("{id}")]
    public EmpruntDto GetEmprunt(int id)
    {
        var emprunt = Db.Emprunts.Include(e => e.Adherent).Include(e => e.Exemplaire).Include(e => e.Oeuvre).FirstOrDefault(e => e.Id == id);
        return EmpruntDto.FromModel(emprunt);
    }

    [HttpPost]
    public void AjouterEmprunt(int adherentId, int oeuvreId)
    {
        var adherent = Db.Adherents.Include(a => a.Reservations).FirstOrDefault(a => a.Id == adherentId);
        var oeuvre = Db.Oeuvres.Include(o => o.Exemplaires).FirstOrDefault(o => o.Id == oeuvreId);

        if (adherent == null || oeuvre == null)
            return;

        foreach (var exemplaire in oeuvre.Exemplaires)
        {
            if (exemplaire.Status == StatusExemplaire.Disponible)
            {
                var emprunt = new Emprunt
                {
                    AdherentId = adherentId,
                    OeuvreId = oeuvreId,
                    ExemplaireId = exemplaire.Id,
                    DateEmprunt = DateOnly.FromDateTime(DateTime.Now.AddDays(0)),
                    DateRetourPrevue = DateOnly.FromDateTime(DateTime.Now.AddDays(+21)),
                    DateRetourReelle = null

                };

                foreach (var reservation in adherent.Reservations)
                {
                    if (reservation.OeuvreId == oeuvreId)
                    {
                        reservation.Status = StatusReservation.Terminee;
                    }
                }
                adherent.Emprunts.Add(emprunt);
                Db.SaveChanges();
                return;
            }
            
        }

    }

    [HttpPut("{id}")]
    public void ModifierEmprunt(int id, DateOnly dateRetourRelle)
    {
        var emprunt = Db.Emprunts.Include(e => e.Exemplaire).FirstOrDefault(e => e.Id == id);
        emprunt.DateRetourReelle = dateRetourRelle;
        emprunt.Exemplaire.Status = StatusExemplaire.Disponible;
        Db.SaveChanges();

    }

    [HttpDelete("{id}")]
    public void SupprimerEmprunt(int id)
    {
        var emprunt = Db.Emprunts.Include(e => e.Exemplaire).FirstOrDefault(e => e.Id == id);
        if (emprunt.DateRetourReelle == null)
        {
            emprunt.Exemplaire.Status = StatusExemplaire.Disponible;
        }
        Db.Emprunts.Remove(emprunt);
        Db.SaveChanges();
    }
}