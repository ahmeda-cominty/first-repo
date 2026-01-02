public class AdherentService
{
    private readonly IAdherentRepository _adherentRepos;

    public AdherentService(IAdherentRepository adherentRepos)
    {
        _adherentRepos = adherentRepos;
    }

    public IEnumerable<Adherent> GetAllAdherents()
    {
       return _adherentRepos.GetAdherents();
    }

    public IEnumerable<Reservation> GetAllReservationsAdherent(int id)
    {
        var adherent = GetAdherentById(id);
        return _adherentRepos.GetReservations(adherent);
    }

    public Adherent GetAdherentById(int id)
    {
        var adherent =  _adherentRepos.GetAdherent(id);
        if (adherent == null)
        {
            throw new NotFoundException($"L'adhérent avec l'Id {id} n'existe pas.");
        }
        return adherent;
    }

    public Adherent CreateAdherent(Adherent adherent)
    {
        _adherentRepos.AddAdherent(adherent);
        _adherentRepos.SaveChanges();
        return adherent;
    }

    public Adherent UpdateAdherent(int id, Adherent a)
    {
        var adherent = GetAdherentById(id);
        adherent.Nom = a.Nom;
        adherent.Prenom = a.Prenom;
        adherent.Email = a.Email;
        _adherentRepos.SaveChanges();
        return adherent;
    }

    public void DeleteAdherent(int id)
    {
        var adherent = GetAdherentById(id);
        _adherentRepos.RemoveAdherent(adherent);
        _adherentRepos.SaveChanges();
    }

    
}