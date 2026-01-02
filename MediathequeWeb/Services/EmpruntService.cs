public class EmpruntService
{
    private readonly IEmpruntRepository _empruntRepos;
    private readonly IAdherentRepository _adherentRepos;
    private readonly IOeuvreRepository _oeuvreRepos;

    public EmpruntService(IEmpruntRepository empruntRepos, IAdherentRepository adherentRepos, IOeuvreRepository oeuvreRepos)
    {
        _empruntRepos = empruntRepos;
        _adherentRepos = adherentRepos;
        _oeuvreRepos = oeuvreRepos;
    }

    public IEnumerable<Emprunt> GetAllEmprunts()
    {
        return _empruntRepos.GetEmprunts();
    }

    public Emprunt GetEmpruntById(int id)
    {
        var emprunt = _empruntRepos.GetEmprunt(id);
        if (emprunt == null)
        {
            throw new NotFoundException($"L'emprunt avec l'Id {id} n'existe pas.");
        }
        return emprunt;
    }

    public Emprunt CreateEmprunt(EmpruntCreateDto dto)
    {
        int adherentId = dto.AdherentId;
        int oeuvreId = dto.OeuvreId;

        var adherent = _adherentRepos.GetAdherentWithReservationsAndEmprunts(adherentId);
        var oeuvre = _oeuvreRepos.GetOeuvreWithExemplaires(oeuvreId);

        if (adherent == null || oeuvre == null)
        {
            throw new NotFoundException($"L'adhérent avec l'Id {adherentId} ou l'oeuvre avec l'Id {oeuvreId} n'existe pas");
        }
        if (adherent.Emprunts.Count() >= 10)
        {
            throw new DomainValidationException("Limite de 10 emprunts en cours atteinte");
        }
        var exemplaire = oeuvre.Exemplaires.FirstOrDefault(e => e.Status == StatusExemplaire.Disponible);
        if (exemplaire == null)
        {
            throw new NotFoundException("Aucun exemplaire disponible");
        }

        var emprunt = new Emprunt
                {
                    AdherentId = adherentId,
                    OeuvreId = oeuvreId,
                    ExemplaireId = exemplaire.Id,
                    DateEmprunt = DateOnly.FromDateTime(DateTime.Now.AddDays(0)),
                    DateRetourPrevue = DateOnly.FromDateTime(DateTime.Now.AddDays(+21)),
                    DateRetourReelle = null

                };
        exemplaire.Status = StatusExemplaire.Emprunte;

        var reservation = adherent.Reservations.FirstOrDefault(r => r.OeuvreId == oeuvreId);
        if (reservation != null)
        {
            reservation.Status = StatusReservation.Terminee;
        }

        _empruntRepos.AddEmprunt(emprunt);
        _empruntRepos.SaveChanges();
        return emprunt;
    }

    public Emprunt UpdateEmprunt(int id, EmpruntRetourDto dto)
    {
        var emprunt = GetEmpruntById(id);
        emprunt.DateRetourReelle = dto.DateRetourReelle;
        emprunt.Exemplaire.Status = StatusExemplaire.Disponible;
        _empruntRepos.SaveChanges();
        return emprunt;
    }

    public void DeleteEmprunt(int id)
    {
        var emprunt = GetEmpruntById(id);
        if (emprunt.DateRetourReelle == null)
        {
            emprunt.Exemplaire.Status = StatusExemplaire.Disponible;
        }
        _empruntRepos.RemoveEmprunt(emprunt);
        _empruntRepos.SaveChanges();
    }

}