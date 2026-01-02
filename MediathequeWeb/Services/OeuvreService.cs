public class OeuvreService
{
    private IOeuvreRepository _oeuvreRepos;
    private AuteurService _auteurService;

    public OeuvreService(IOeuvreRepository oeuvreRepos, AuteurService auteurService)
    {
        _oeuvreRepos = oeuvreRepos;
        _auteurService = auteurService;
    }

    public IEnumerable<Oeuvre> GetAllOeuvres()
    {
        return _oeuvreRepos.GetOeuvres();
    }
    
    public IEnumerable<Exemplaire> GetAllExemplairesOeuvre(int id)
    {
        var oeuvre = GetOeuvreById(id);
        return _oeuvreRepos.GetExemplaires(oeuvre);
    }
    
    public IEnumerable<Reservation> GetAllReservationsOeuvre(int id)
    {
        var oeuvre = GetOeuvreById(id);
        return _oeuvreRepos.GetReservations(oeuvre);
    }
    
    public Oeuvre GetOeuvreById(int id)
    {
        var oeuvre = _oeuvreRepos.GetOeuvre(id);
        if (oeuvre == null)
        {
            throw new NotFoundException($"L'oeuvre avec l'Id {id} n'existe pas.");
        }
        return oeuvre;
    }
    
    public Oeuvre CreateOeuvre(Oeuvre oeuvre)
    {
        _oeuvreRepos.AddOeuvre(oeuvre);
        _oeuvreRepos.SaveChanges();
        return oeuvre;
    }
    
    public Exemplaire CreateExemplaire(int id)
    {
        var oeuvre = GetOeuvreById(id);
        var exemplaire = new Exemplaire { OeuvreId = oeuvre.Id, Status = StatusExemplaire.Disponible };
        _oeuvreRepos.AddExemplaire(exemplaire);
        _oeuvreRepos.SaveChanges();
        return exemplaire;
    }

    public Oeuvre UpdateOeuvre(int id, Oeuvre o)
    {
        var auteur = _auteurService.GetAuteurById(o.AuteurId);
        var oeuvre = GetOeuvreById(id);
        oeuvre.Titre = o.Titre;
        oeuvre.Type = o.Type;
        oeuvre.AuteurId = o.AuteurId;
        _oeuvreRepos.SaveChanges();
        return oeuvre;
    }
    
    public void DeleteOeuvre(int id)
    {
        var oeuvre = GetOeuvreById(id);
        _oeuvreRepos.RemoveOeuvre(oeuvre);
        _oeuvreRepos.SaveChanges();
    }
}