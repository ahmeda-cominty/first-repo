public class MockEmpruntRepository : IEmpruntRepository
{
    private readonly List<Emprunt> _emprunts = new();
    private readonly List<Adherent> _adherents = new();
    private readonly List<Oeuvre> _oeuvres = new();
    private readonly List<Exemplaire> _exemplaires = new();

    public MockEmpruntRepository()
    {
        var adherent = new Adherent { Id = 1, Nom = "Testeur", Prenom = "User" };
        _adherents.Add(adherent);

        var oeuvre = new Oeuvre { Id = 1, AuteurId = 1, Titre = "Livre test" };
        _oeuvres.Add(oeuvre);

        var exemplaire = new Exemplaire
        {
            Id = 1,
            OeuvreId = 1,
            Status = StatusExemplaire.Disponible,
            Oeuvre = oeuvre
        };
        _exemplaires.Add(exemplaire);

        var emprunt = new Emprunt
        {
            Id = 1,
            AdherentId = 1,
            OeuvreId = 1,
            ExemplaireId = 1,
            DateEmprunt = DateOnly.FromDateTime(DateTime.Today),
            Adherent = adherent,
            Oeuvre = oeuvre,
            Exemplaire = exemplaire
        };
        _emprunts.Add(emprunt);
    }

    public IEnumerable<Emprunt> GetEmprunts()
    {
        return _emprunts;
    }

    public Emprunt? GetEmprunt(int id)
    {
        return _emprunts.FirstOrDefault(e => e.Id == id);
    }

    public void AddEmprunt(Emprunt emprunt)
    {
        emprunt.Id = _emprunts.Any() ? _emprunts.Max(e => e.Id) + 1 : 1;

        if (!_adherents.Any(a => a.Id == emprunt.AdherentId))
        {
            _adherents.Add(new Adherent
            {
                Id = emprunt.AdherentId,
                Nom = "Nom" + emprunt.AdherentId,
                Prenom = "Prenom" + emprunt.AdherentId
            });
        }

        if (!_oeuvres.Any(o => o.Id == emprunt.OeuvreId))
        {
            _oeuvres.Add(new Oeuvre
            {
                Id = emprunt.OeuvreId,
                AuteurId = 1,
                Titre = "Oeuvre " + emprunt.OeuvreId
            });
        }

        if (!_exemplaires.Any(ex => ex.Id == emprunt.ExemplaireId))
        {
            _exemplaires.Add(new Exemplaire
            {
                Id = emprunt.ExemplaireId,
                OeuvreId = emprunt.OeuvreId,
                Status = StatusExemplaire.Disponible,
                Oeuvre = _oeuvres.First(o => o.Id == emprunt.OeuvreId)
            });
        }

        emprunt.Adherent = _adherents.First(a => a.Id == emprunt.AdherentId);
        emprunt.Oeuvre = _oeuvres.First(o => o.Id == emprunt.OeuvreId);
        emprunt.Exemplaire = _exemplaires.First(ex => ex.Id == emprunt.ExemplaireId);

        _emprunts.Add(emprunt);
    }

    public void RemoveEmprunt(Emprunt emprunt)
    {
        _emprunts.Remove(emprunt);
    }

    public void SaveChanges()
    {
        
    }
}
