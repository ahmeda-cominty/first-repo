using Microsoft.EntityFrameworkCore;

public class OeuvreRepository : IOeuvreRepository
{
    private readonly DataContext _db;

    public OeuvreRepository(DataContext db)
    {
        _db = db;
    }

    public IEnumerable<Oeuvre> GetOeuvres()
    {
        return _db.Oeuvres.Include(o => o.Auteur).ToList();
    }
    
    public IEnumerable<Exemplaire> GetExemplaires(Oeuvre oeuvre)
    {
        return _db.Exemplaires.Include(e => e.Oeuvre).Where(e => e.OeuvreId == oeuvre.Id).ToList();
    }
    
    public IEnumerable<Reservation> GetReservations(Oeuvre oeuvre)
    {
        return _db.Reservations.Include(r => r.Adherent).Include(r => r.Oeuvre).Where(r => r.OeuvreId == oeuvre.Id).ToList();
    }

    public Oeuvre? GetOeuvreWithExemplaires(int id)
    {
        return _db.Oeuvres.Include(o => o.Exemplaires).FirstOrDefault(o => o.Id == id);
    }
    
    public Oeuvre? GetOeuvre(int id)
    {
        return _db.Oeuvres.Include(o => o.Auteur).FirstOrDefault(o => o.Id == id);
    }
    
    public void AddOeuvre(Oeuvre oeuvre)
    {
        _db.Oeuvres.Add(oeuvre);
    }
    
    public void AddExemplaire(Exemplaire exemplaire)
    {
        _db.Exemplaires.Add(exemplaire);
    }
    
    public void RemoveOeuvre(Oeuvre oeuvre)
    {
        _db.Oeuvres.Remove(oeuvre);
    }
    
    public void SaveChanges()
    {
        _db.SaveChanges();
    }
}