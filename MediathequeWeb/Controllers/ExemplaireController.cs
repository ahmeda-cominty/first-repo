using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/exemplaire")]

public class ExemplaireController : ControllerBase
{
    private DataContext Db;

    public ExemplaireController()
    {
        Db = new DataContext();
        Db.Database.EnsureCreated();
    }

    [HttpGet("{id}")]
    public ExemplaireDto GetExemplaire(int id)
    {
        var exemplaire = Db.Exemplaires.Include(e => e.Oeuvre).FirstOrDefault(e => e.Id == id);
        return ExemplaireDto.FromModel(exemplaire);
    }

    [HttpDelete("{id}")]
    public void SupprimerExemplaire(int id)
    {
        var exemplaire = Db.Exemplaires.FirstOrDefault(e => e.Id == id);
        Db.Exemplaires.Remove(exemplaire);
        Db.SaveChanges();
    }
}