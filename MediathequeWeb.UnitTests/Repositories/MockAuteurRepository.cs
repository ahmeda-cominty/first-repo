using System.Collections.Generic;
using System.Linq;

public class MockAuteurRepository : IAuteurRepository
{
    private readonly List<Auteur> _auteurs;
    private int _nextId = 3;

    public MockAuteurRepository()
    {
        _auteurs = new List<Auteur>
        {
            new Auteur { Id = 1, Nom = "Hugo", Prenom = "Victor", Oeuvres = new List<Oeuvre>() },
            new Auteur { Id = 2, Nom = "Camus", Prenom = "Albert", Oeuvres = new List<Oeuvre>() }
        };
    }

    public IEnumerable<Auteur> GetAuteurs()
    {
        return _auteurs;
    }

    public Auteur? GetAuteur(int id)
    {
        return _auteurs.FirstOrDefault(a => a.Id == id);
    }

    public void AddAuteur(Auteur auteur)
    {
        auteur.Id = _nextId++;
        _auteurs.Add(auteur);
    }

    public void RemoveAuteur(Auteur auteur)
    {
        _auteurs.Remove(auteur);
    }

    public void SaveChanges()
    {
        
    }
}