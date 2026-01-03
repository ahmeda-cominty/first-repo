using System.Collections.Generic;
using System.Linq;

public class MockAdherentRepository : IAdherentRepository
{
    private readonly List<Adherent> _adherents;
    private int _nextId = 3;

    public MockAdherentRepository()
    {
        _adherents = new List<Adherent>
        {
            new Adherent { 
                Id = 1, Nom = "Dupont", Prenom = "Jean", Email = "jean.dupont@test.com",
                Emprunts = new List<Emprunt>(), Reservations = new List<Reservation>() 
            },
            new Adherent { 
                Id = 2, Nom = "Martin", Prenom = "Claire", Email = "claire.martin@test.com",
                Emprunts = new List<Emprunt>(), Reservations = new List<Reservation>() 
            }
        };
    }

    public IEnumerable<Adherent> GetAdherents()
    {
        return _adherents;
    } 

    public Adherent? GetAdherent(int id)
    {
        return _adherents.FirstOrDefault(a => a.Id == id);
    }

    public Adherent? GetAdherentWithReservationsAndEmprunts(int id)
    {
        return GetAdherent(id);
    }

    public IEnumerable<Reservation> GetReservations(Adherent adherent)
    {
        return adherent.Reservations ?? new List<Reservation>();
    }

    public void AddAdherent(Adherent adherent)
    {
        adherent.Id = _nextId++;
        _adherents.Add(adherent);
    }

    public void RemoveAdherent(Adherent adherent)
    {
        _adherents.Remove(adherent);
    }

    public void SaveChanges() 
    { 
        // NE RIEN FAIT 
    }
}