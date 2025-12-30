using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/auteur")]

public class AuteurController : ControllerBase
{
    private DataContext Db;

    public AuteurController()
    {
        Db = new DataContext();
        Db.Database.EnsureCreated();
    }

    [HttpGet]
    public ActionResult<List<AuteurDto>> GetAuteurs()
    {
        return Ok(Db.Auteurs.Include(a => a.Oeuvres).Select(a => AuteurDto.FromModel(a)).ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<AuteurDto> GetAuteur(int id)
    {
        var auteur = Db.Auteurs.Include(a => a.Oeuvres).FirstOrDefault(a => a.Id == id);
        if (auteur == null)
            return NotFound();

        return Ok(AuteurDto.FromModel(auteur));
    }

    [HttpPost]
    public ActionResult<Auteur> AjouterAuteur(Auteur auteur)
    {
        Db.Auteurs.Add(auteur);
        Db.SaveChanges();
        return CreatedAtAction(
                nameof(GetAuteur),
                new { id = auteur.Id },
                AuteurDto.FromModel(auteur)
                );
    }

    [HttpPut("{id}")]
    public ActionResult<Auteur> ModifierAuteur(int id, Auteur a)
    {
        var auteur = Db.Auteurs.FirstOrDefault(a => a.Id == id);
        if (auteur == null)
            return NotFound();

        auteur.Nom = a.Nom;
        auteur.Prenom = a.Prenom;
        Db.SaveChanges();
        
        return Ok(AuteurDto.FromModel(auteur));
    }

    [HttpDelete("{id}")]
    public ActionResult<Auteur> SupprimerAuteur(int id)
    {
        var auteur = Db.Auteurs.FirstOrDefault(a => a.Id == id);
        if (auteur == null)
            return NotFound();

        Db.Auteurs.Remove(auteur);
        Db.SaveChanges();

        return NoContent();
    }


}