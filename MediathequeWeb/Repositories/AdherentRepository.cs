using Microsoft.EntityFrameworkCore;

public class AdherentRepository : IAdherentRepository
{
    private readonly DataContext _db;

    public AdherentRepository(DataContext db)
    {
        _db = db;
    }

    public IEnumerable<Adherent> GetAdherents()
    {
        return _db.Adherents.Include(a => a.Emprunts).ToList();
    }

    public IEnumerable<Reservation> GetReservations(int id)
    {
        return _db.Reservations.Include(r => r.Adherent).Include(r => r.Oeuvre).Where(r => r.AdherentId == id).ToList();
    }

    public Adherent GetAdherent(int id)
    {
        return _db.Adherents.Include(a => a.Emprunts).FirstOrDefault(a => a.Id == id);
    }

    public void AddAdherent(Adherent adherent)
    {
        _db.Adherents.Add(adherent);
    }

    public void UpdateAdherent(Adherent adherent)
    {
        _db.Adherents.Update(adherent);
    }

    public void RemoveAdherent(Adherent adherent)
    {
        _db.Adherents.Remove(adherent);
    }

    public void SaveChanges()
    {
        _db.SaveChanges();
    }
}