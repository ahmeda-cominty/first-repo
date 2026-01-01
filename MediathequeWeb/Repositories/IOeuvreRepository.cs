public interface IOeuvreRepository
{
    IEnumerable<Oeuvre> GetOeuvres();
    IEnumerable<Exemplaire> GetExemplaires(int id);
    IEnumerable<Reservation> GetReservations(int id);
    Oeuvre? GetOeuvre(int id);
    void AddOeuvre(Oeuvre oeuvre);
    void AddExemplaire(Exemplaire exemplaire);
    void UpdateOeuvre(Oeuvre oeuvre);
    void RemoveOeuvre(Oeuvre oeuvre);
    void SaveChanges();
}