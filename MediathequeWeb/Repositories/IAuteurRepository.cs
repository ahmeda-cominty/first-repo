public interface IAuteurRepository
{
    IEnumerable<Auteur> GetAuteurs();
    Auteur? GetAuteur(int id);
    void AddAuteur(Auteur auteur);
    void UpdateAuteur(Auteur auteur);
    void RemoveAuteur(Auteur auteur);
    void SaveChanges();
}