public interface IEmpruntRepository
{
    IEnumerable<Emprunt> GetEmprunts();
    Emprunt? GetEmprunt(int id);
    void AddEmprunt(Emprunt emprunt);
    void UpdateEmprunt(Emprunt emprunt);
    void RemoveEmprunt(Emprunt emprunt);
    void SaveChanges();
}