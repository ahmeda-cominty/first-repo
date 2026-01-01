public interface IReservationRepository
{
    IEnumerable<Reservation> GetReservations();
    Reservation? GetReservation(int id);
    void AddReservation(Reservation reservation);
    void RemoveReservation(Reservation reservation);
    void SaveChanges();
}