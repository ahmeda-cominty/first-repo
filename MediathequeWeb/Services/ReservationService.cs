using System.Linq.Expressions;

public class ReservationService
{
    private readonly IReservationRepository _reservationRepos;
    private readonly IAdherentRepository _adherentRepos;
    private readonly IOeuvreRepository _oeuvreRepos;

    public ReservationService(IReservationRepository reservationRepos, IAdherentRepository adherentRepos, IOeuvreRepository oeuvreRepos)
    {
        _reservationRepos = reservationRepos;
        _adherentRepos = adherentRepos;
        _oeuvreRepos = oeuvreRepos;
    }

    public IEnumerable<Reservation> GetAllReservations()
    {
        return _reservationRepos.GetReservations();
    }
    
    public Reservation GetReservationById(int id)
    {
        var reservation = _reservationRepos.GetReservation(id);
        if (reservation == null)
        {
            throw new NotFoundException($"La réservation avec l'Id {id} n'existe pas");
        }
        return reservation;
    }
    
    public Reservation CreateReservation(ReservationCreateDto dto)
    {
        int adherentId = dto.AdherentId;
        int oeuvreId = dto.OeuvreId;

        var adherent = _adherentRepos.GetAdherentWithReservationsAndEmprunts(adherentId);
        var oeuvre = _oeuvreRepos.GetOeuvreWithExemplaires(oeuvreId);

        if (adherent == null || oeuvre == null)
        {
            throw new NotFoundException($"L'adhérent avec l'Id {adherentId} ou l'oeuvre avec l'Id {oeuvreId} n'existe pas");
        }
        
        var exemplaire = oeuvre.Exemplaires.FirstOrDefault(e => e.Status == StatusExemplaire.Disponible);
        if (exemplaire != null)
        {
            throw new DomainValidationException("Réservation impossible : un exemplaire est disponible immédiatement");
        }

        var r = adherent.Reservations.FirstOrDefault(r => r.OeuvreId == oeuvreId &&  r.Status == StatusReservation.Active);
        if (r != null)
        {
            throw new DomainValidationException("Cette oeuvre est déjà réservée par cet adhérent");
        }

        var reservation = new Reservation
        {
            AdherentId = adherentId,
            OeuvreId = oeuvreId,
            DateReservation = DateOnly.FromDateTime(DateTime.Now),
            Status = StatusReservation.Active
        };
        _reservationRepos.AddReservation(reservation);
        _reservationRepos.SaveChanges();
        return reservation;

    }
    
    public void DeleteReservation(int id)
    {
        var reservation = GetReservationById(id);
        _reservationRepos.RemoveReservation(reservation);
        _reservationRepos.SaveChanges();
    }
}