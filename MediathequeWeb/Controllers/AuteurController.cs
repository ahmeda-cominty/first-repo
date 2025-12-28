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
    public List<AuteurDto> GetAuteurs()
    {
        return Db.Auteurs.Include(a => a.Oeuvres).Select(a => AuteurDto.FromModel(a)).ToList();
    }

    [HttpGet("{id}")]
    public AuteurDto GetAuteur(int id)
    {
        var auteur = Db.Auteurs.Include(a => a.Oeuvres).FirstOrDefault(a => a.Id == id);
        return AuteurDto.FromModel(auteur);
    }

    [HttpPost]
    public void AjouterAuteur(Auteur auteur)
    {
        Db.Auteurs.Add(auteur);
        Db.SaveChanges();
    }

    [HttpPut("{id}")]
    public void ModifierAuteur(int id, Auteur a)
    {
        var auteur = Db.Auteurs.FirstOrDefault(a => a.Id == id);
        auteur.Nom = a.Nom;
        auteur.Prenom = a.Prenom;
        Db.SaveChanges();
    }

    [HttpDelete("{id}")]
    public void SupprimerAuteur(int id)
    {
        var auteur = Db.Auteurs.FirstOrDefault(a => a.Id == id);
        Db.Auteurs.Remove(auteur);
        Db.SaveChanges();
    }


}