public interface IOeuvreRepository
{
    IEnumerable<Oeuvre> GetOeuvres();
    IEnumerable<Exemplaire> GetExemplaires(Oeuvre oeuvre);
    IEnumerable<Reservation> GetReservations(Oeuvre oeuvre);
    Oeuvre? GetOeuvreWithExemplaires(int id);
    Oeuvre? GetOeuvre(int id);
    void AddOeuvre(Oeuvre oeuvre);
    void AddExemplaire(Exemplaire exemplaire);
    void RemoveOeuvre(Oeuvre oeuvre);
    void SaveChanges();
}