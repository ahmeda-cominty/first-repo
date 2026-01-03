using System.Collections.Generic;
using System.Linq;

public class MockOeuvreRepository : IOeuvreRepository
{
    private readonly List<Oeuvre> _oeuvres;
    private readonly List<Exemplaire> _exemplaires;
    private int _nextOeuvreId = 3;
    private int _nextExemplaireId = 3;

    public MockOeuvreRepository()
    {
        var auteur1 = new Auteur { Id = 1, Nom = "Hugo", Prenom = "Victor" };
        var auteur2 = new Auteur { Id = 2, Nom = "Camus", Prenom = "Albert" };

        _oeuvres = new List<Oeuvre>
        {
            new Oeuvre { Id = 1, Titre = "Les Misérables", AuteurId = 1, Auteur = auteur1, Type = TypeOeuvre.Livre, Exemplaires = new List<Exemplaire>() },
            new Oeuvre { Id = 2, Titre = "L'Étranger", AuteurId = 2, Auteur = auteur2, Type = TypeOeuvre.Livre, Exemplaires = new List<Exemplaire>() }
        };

        _exemplaires = new List<Exemplaire>
        {
            new Exemplaire { Id = 1, OeuvreId = 1, Oeuvre = _oeuvres[0], Status = StatusExemplaire.Disponible },
            new Exemplaire { Id = 2, OeuvreId = 2, Oeuvre = _oeuvres[1], Status = StatusExemplaire.Disponible }
        };
        
        _oeuvres[0].Exemplaires.Add(_exemplaires[0]);
        _oeuvres[1].Exemplaires.Add(_exemplaires[1]);
    }

    public IEnumerable<Oeuvre> GetOeuvres()
    {
        return _oeuvres;
    }

    public Oeuvre? GetOeuvre(int id)
    {
        return _oeuvres.FirstOrDefault(o => o.Id == id);
    }

    public Oeuvre? GetOeuvreWithExemplaires(int id)
    {
        return GetOeuvre(id);
    }

    public IEnumerable<Exemplaire> GetExemplaires(Oeuvre oeuvre)
    {
        return _exemplaires.Where(e => e.OeuvreId == oeuvre.Id);
    }

    public IEnumerable<Reservation> GetReservations(Oeuvre oeuvre)
    {
        return new List<Reservation>();
    }

    public void AddOeuvre(Oeuvre oeuvre)
    {
        if (oeuvre.Auteur == null) oeuvre.Auteur = new Auteur { Nom = "Inconnu" };
        oeuvre.Id = _nextOeuvreId++;
        _oeuvres.Add(oeuvre);
    }

    public void AddExemplaire(Exemplaire exemplaire)
    {
        exemplaire.Id = _nextExemplaireId++;
        //on attache l'objet Oeuvre pour que le DTO puisse lire le titre
        if (exemplaire.Oeuvre == null && exemplaire.OeuvreId != 0)
        {
            exemplaire.Oeuvre = GetOeuvre(exemplaire.OeuvreId);
        }
        _exemplaires.Add(exemplaire);
    }

    public void RemoveOeuvre(Oeuvre oeuvre)
    {
        _oeuvres.Remove(oeuvre);
    }

    public void SaveChanges()
    {
        
    }
}