using System.Collections.Generic;
using System.Linq;

public class MockExemplaireRepository : IExemplaireRepository
{
    private readonly List<Exemplaire> _exemplaires;

    public MockExemplaireRepository()
    {
        var oeuvre1 = new Oeuvre { Id = 1, Titre = "Les Misérables", Auteur = new Auteur { Nom = "Hugo" } };
        var oeuvre2 = new Oeuvre { Id = 2, Titre = "L'Étranger", Auteur = new Auteur { Nom = "Camus" } };

        _exemplaires = new List<Exemplaire>
        {
            new Exemplaire { Id = 1, OeuvreId = 1, Oeuvre = oeuvre1, Status = StatusExemplaire.Disponible },
            new Exemplaire { Id = 2, OeuvreId = 2, Oeuvre = oeuvre2, Status = StatusExemplaire.Disponible }
        };
    }

    public Exemplaire? GetExemplaire(int id)
    {
        return _exemplaires.FirstOrDefault(e => e.Id == id);
    }

    public void RemoveExemplaire(Exemplaire exemplaire)
    {
        _exemplaires.Remove(exemplaire);
    }

    public void SaveChanges()
    {
        
    }
}