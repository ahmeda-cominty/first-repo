public interface IAdherentRepository
{
    IEnumerable<Adherent> GetAdherents();
    IEnumerable<Reservation> GetReservations(int id);
    Adherent? GetAdherent(int id);
    void AddAdherent(Adherent adherent);
    void UpdateAdherent(Adherent adherent);
    void RemoveAdherent(Adherent adherent);
    void SaveChanges();
}