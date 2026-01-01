public interface IOeuvreRepository
{
    IEnumerable<Oeuvre> GetOeuvres();
    IEnumerable<Exemplaire> GetExemplaires(int id);
    IEnumerable<Reservation> GetReservations(int id);
    Oeuvre? GetOeuvreWithExemplaires(int id);
    Oeuvre? GetOeuvre(int id);
    void AddOeuvre(Oeuvre oeuvre);
    void AddExemplaire(Exemplaire exemplaire);
    void RemoveOeuvre(Oeuvre oeuvre);
    void SaveChanges();
}