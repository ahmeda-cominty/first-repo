public class ExemplaireService
{
    private readonly IExemplaireRepository _exemplaireRepos;

    public ExemplaireService(IExemplaireRepository exemplaireRepos)
    {
        _exemplaireRepos = exemplaireRepos;
    }

    public Exemplaire GetExemplaireById(int id)
    {
        var exemplaire = _exemplaireRepos.GetExemplaire(id);
        if (exemplaire == null)
        {
            throw new NotFoundException($"L'exemplaire avec l'Id {id} n'existe pas");
        }
        return exemplaire;
    }
    
    public void DeleteExemplaire(int id)
    {
        var exemplaire = GetExemplaireById(id);
        _exemplaireRepos.RemoveExemplaire(exemplaire);
        _exemplaireRepos.SaveChanges();
    }
    

}