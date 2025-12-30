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
    public ActionResult<List<ReservationDto>> GetReservations()
    {
        return Ok(Db.Reservations.Include(r => r.Adherent).Include(r => r.Oeuvre).Select(r => ReservationDto.FromModel(r)).ToList());
    }

    [HttpPost]
    public ActionResult<Reservation> AjouterReservation([FromBody] ReservationCreateDto dto)
    {
        int adherentId = dto.AdherentId;
        int oeuvreId = dto.OeuvreId;

        var adherent = Db.Adherents.Include(a => a.Reservations).FirstOrDefault(a => a.Id == adherentId);
        var oeuvre = Db.Oeuvres.Include(o => o.Exemplaires).FirstOrDefault(o => o.Id == oeuvreId);

        if (adherent == null || oeuvre == null)
            return NotFound();
        
        var exemplaire = oeuvre.Exemplaires.FirstOrDefault(e => e.Status != StatusExemplaire.Disponible);
        if (exemplaire == null)
            return NotFound();

        var r = adherent.Reservations.FirstOrDefault(r => r.OeuvreId == oeuvreId);
        if (r != null)
            return NotFound();

        var reservation = new Reservation
        {
            AdherentId = adherentId,
            OeuvreId = oeuvreId,
            DateReservation = DateOnly.FromDateTime(DateTime.Now),
            Status = StatusReservation.Active
        };
        adherent.Reservations.Add(reservation);
        Db.SaveChanges();
        return Ok(ReservationDto.FromModel(reservation));

    }

    [HttpDelete("{id}")]
    public ActionResult<Reservation> SupprimerReservation(int id)
    {
        var reservation = Db.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)
            return NotFound();

        Db.Reservations.Remove(reservation);
        Db.SaveChanges();
        return NoContent();
    }
}