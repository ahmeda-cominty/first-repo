using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR.Protocol;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/reservation")]

public class ReservationController : ControllerBase
{
    private DataContext Db;

    public ReservationController()
    {
        Db = new DataContext();
        Db.Database.EnsureCreated();
    }

    [HttpGet]
    public List<ReservationDto> GetReservations()
    {
        return Db.Reservations.Include(r => r.Adherent).Include(r => r.Oeuvre).Select(r => ReservationDto.FromModel(r)).ToList();
    }

    [HttpPost]
    public void AjouterReservation(int adherentId, int oeuvreId)
    {
        var adherent = Db.Adherents.Include(a => a.Reservations).FirstOrDefault(a => a.Id == adherentId);
        var oeuvre = Db.Oeuvres.Include(o => o.Exemplaires).FirstOrDefault(o => o.Id == oeuvreId);

        if (adherent == null || oeuvre == null)
            return;
        foreach (var exemplaire in oeuvre.Exemplaires)
        {
            if (exemplaire.Status == StatusExemplaire.Disponible)
                return;
        }
        foreach (var r in adherent.Reservations)
        {
            if (r.AdherentId == oeuvreId)
                return;
        }

        var reservation = new Reservation
        {
            AdherentId = adherentId,
            OeuvreId = oeuvreId,
            DateReservation = DateOnly.FromDateTime(DateTime.Now),
            Status = StatusReservation.Active
        };
        adherent.Reservations.Add(reservation);
        Db.SaveChanges();

    }

    [HttpDelete("{id}")]
    public void SupprimerReservation(int id)
    {
        var reservation = Db.Reservations.FirstOrDefault(r => r.Id == id);
        Db.Reservations.Remove(reservation);
        Db.SaveChanges();
    }
}