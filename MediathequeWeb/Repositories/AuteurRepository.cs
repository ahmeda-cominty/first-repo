using Microsoft.EntityFrameworkCore;

public class AuteurRepository : IAuteurRepository
{
    private readonly DataContext _db;

    public AuteurRepository(DataContext db)
    {
        _db = db;
    }

    public IEnumerable<Auteur> GetAuteurs()
    {
        return _db.Auteurs.Include(a => a.Oeuvres).ToList();
    }

    public Auteur? GetAuteur(int id)
    {
        return _db.Auteurs.Include(a => a.Oeuvres).FirstOrDefault(a => a.Id == id);
    }

    public void AddAuteur(Auteur auteur)
    {
        _db.Auteurs.Add(auteur);
    }

    public void UpdateAuteur(Auteur auteur)
    {
        _db.Auteurs.Update(auteur);
    }

    public void RemoveAuteur(Auteur auteur)
    {
        _db.Auteurs.Remove(auteur);
    }

    public void SaveChanges()
    {
        _db.SaveChanges();
    }
}