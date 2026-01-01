public class AuteurService
{
    private readonly IAuteurRepository _auteurRepos;

    public AuteurService(IAuteurRepository auteurRepos)
    {
        _auteurRepos = auteurRepos;
    }

    public IEnumerable<Auteur> GetAllAuteurs()
    {
        return _auteurRepos.GetAuteurs();
    }

    public Auteur GetAuteurById(int id)
    {
        var auteur = _auteurRepos.GetAuteur(id);
        if (auteur == null)
        {
            throw new NotFoundException($"L'auteur avec l'Id {id} n'existe pas.");
        }
        return auteur;
    }

    public Auteur CreateAuteur(Auteur auteur)
    {
        _auteurRepos.AddAuteur(auteur);
        _auteurRepos.SaveChanges();
        return auteur;
    }

    public Auteur UpdateAuteur(int id, Auteur a)
    {
        var auteur = GetAuteurById(id);
        auteur.Nom = a.Nom;
        auteur.Prenom = a.Prenom;
        _auteurRepos.SaveChanges();
        return auteur;
    }

    public void DeleteAuteur(int id)
    {
        var auteur = GetAuteurById(id);
        _auteurRepos.RemoveAuteur(auteur);
        _auteurRepos.SaveChanges();
    }
}