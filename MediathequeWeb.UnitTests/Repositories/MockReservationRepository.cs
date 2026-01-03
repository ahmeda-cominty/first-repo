using System.Collections.Generic;
using System.Linq;

public class MockReservationRepository : IReservationRepository
{
    private readonly List<Reservation> _reservations;
    private int _nextId = 1;

    public MockReservationRepository()
    {
        _reservations = new List<Reservation>();
    }

    public IEnumerable<Reservation> GetReservations()
    {
        return _reservations;
    }

    public Reservation? GetReservation(int id)
    {
        return _reservations.FirstOrDefault(r => r.Id == id);
    }

    public void AddReservation(Reservation reservation)
    {
        reservation.Id = _nextId++;
        _reservations.Add(reservation);
    }

    public void RemoveReservation(Reservation reservation)
    {
        _reservations.Remove(reservation);
    }

    public void SaveChanges()
    {
        
    }
}
