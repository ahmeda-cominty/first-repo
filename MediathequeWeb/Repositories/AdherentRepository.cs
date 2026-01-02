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
        return _db.Adherents.Include(a => a.Emprunts).ThenInclude(e => e.Oeuvre).ToList();
    }

    public Adherent GetAdherentWithReservationsAndEmprunts(int id)
    {
        return _db.Adherents.Include(a => a.Reservations).Include(a => a.Emprunts).FirstOrDefault(a => a.Id == id);
    }

    public IEnumerable<Reservation> GetReservations(Adherent adherent)
    {
        return _db.Reservations.Include(r => r.Adherent).Include(r => r.Oeuvre).Where(r => r.AdherentId == adherent.Id).ToList();
    }

    public Adherent GetAdherent(int id)
    {
        return _db.Adherents.Include(a => a.Emprunts).FirstOrDefault(a => a.Id == id);
    }

    public void AddAdherent(Adherent adherent)
    {
        _db.Adherents.Add(adherent);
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