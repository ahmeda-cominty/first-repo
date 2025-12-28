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
}
