public interface IEmpruntRepository
{
    IEnumerable<Emprunt> GetEmprunts();
    Emprunt? GetEmprunt(int id);
    void AddEmprunt(EmpruntCreateDto dto);
    void UpdateEmprunt(EmpruntRetourDto dto);
    void RemoveEmprunt(Emprunt emprunt);
}