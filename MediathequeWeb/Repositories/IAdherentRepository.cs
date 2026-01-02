public interface IAdherentRepository
{
    IEnumerable<Adherent> GetAdherents();
    IEnumerable<Reservation> GetReservations(Adherent adherent);
    Adherent? GetAdherentWithReservationsAndEmprunts(int id);
    Adherent? GetAdherent(int id);
    void AddAdherent(Adherent adherent);
    void RemoveAdherent(Adherent adherent);
    void SaveChanges();
}