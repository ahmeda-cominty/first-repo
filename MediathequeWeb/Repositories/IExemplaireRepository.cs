public interface IExemplaireRepository
{
    Exemplaire? GetExemplaire(int id);
    void RemoveExemplaire(Exemplaire exemplaire);
    void SaveChanges();
}