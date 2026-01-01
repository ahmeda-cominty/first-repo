using Microsoft.EntityFrameworkCore;

public class ExemplaireRepository : IExemplaireRepository
{
    private readonly DataContext _db;

    public ExemplaireRepository(DataContext db)
    {
        _db = db;
    }

    public Exemplaire? GetExemplaire(int id)
    {
        return _db.Exemplaires.Include(e => e.Oeuvre).FirstOrDefault(e => e.Id == id);
    }
    
    public void RemoveExemplaire(Exemplaire exemplaire)
    {
        _db.Exemplaires.Remove(exemplaire);
    }
    
    public void SaveChanges()
    {
        _db.SaveChanges();
    }
}