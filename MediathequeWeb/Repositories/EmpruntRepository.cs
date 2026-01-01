using Microsoft.EntityFrameworkCore;

public class EmpruntRepository : IEmpruntRepository
{
    private readonly DataContext _db;

    public EmpruntRepository(DataContext db)
    {
        _db = db;
    }

    public IEnumerable<Emprunt> GetEmprunts()
    {
        return _db.Emprunts.Include(e => e.Adherent).Include(e => e.Oeuvre).Include(e => e.Exemplaire).ToList();
    }

    public Emprunt? GetEmprunt(int id)
    {
        return _db.Emprunts.Include(e => e.Adherent).Include(e => e.Oeuvre).Include(e => e.Exemplaire).FirstOrDefault(e => e.Id == id);
    }

    public void AddEmprunt(Emprunt emprunt)
    {
        _db.Emprunts.Add(emprunt);
    }

    public void UpdateEmprunt(Emprunt emprunt)
    {
        _db.Emprunts.Update(emprunt);
    }

    public void RemoveEmprunt(Emprunt emprunt)
    {
        _db.Emprunts.Remove(emprunt);
    }

    public void SaveChanges()
    {
        _db.SaveChanges();
    }
}