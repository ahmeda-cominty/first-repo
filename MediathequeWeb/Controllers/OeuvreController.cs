using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/oeuvre")]

public class OeuvreController : ControllerBase
{
    private DataContext Db;

    public OeuvreController()
    {
        Db = new DataContext();
        Db.Database.EnsureCreated();
    }

    [HttpGet]
    public List<OeuvreDto> GetOeuvres()
    {
        return Db.Oeuvres
         .Include(o => o.Auteur)
         .Select(o => OeuvreDto.FromModel(o))
         .ToList();

    }

    [HttpGet("{id}")]
    public OeuvreDto GetOeuvre(int id)
    {
        var oeuvre = Db.Oeuvres.Include(o => o.Auteur).FirstOrDefault(o => o.Id == id);
        return OeuvreDto.FromModel(oeuvre);
    }

    [HttpPost]
    public void AjouterOeuvre(Oeuvre oeuvre)
    {
        Db.Oeuvres.Add(oeuvre);
        Db.SaveChanges();
    }

    [HttpPut("{id}")]
    public void ModifierOeuvre(int id, Oeuvre o)
    {
        var oeuvre = Db.Oeuvres.FirstOrDefault(o => o.Id == id);
        oeuvre.Titre = o.Titre;
        oeuvre.Type = o.Type;
        Db.SaveChanges();
    }

    [HttpDelete("{id}")]
    public void SupprimerOeuvre(int id)
    {
        var oeuvre = Db.Oeuvres.FirstOrDefault(o => o.Id == id);
        Db.Oeuvres.Remove(oeuvre);
        Db.SaveChanges();
    }
}
