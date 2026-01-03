using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

[TestClass]
public class OeuvreControllerTests
{
    private MockOeuvreRepository _mockRepo = null!;
    private OeuvreController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockRepo = new MockOeuvreRepository();
        
        var auteurService = new AuteurService(new MockAuteurRepository());
        var oeuvreService = new OeuvreService(_mockRepo, auteurService);
        _controller = new OeuvreController(oeuvreService);
    }

    [TestMethod]
    public void Recuperer_oeuvres_retourne_ok_avec_la_liste()
    {
        var result = _controller.RecupererOeuvres();
        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);

        var dtos = okResult.Value as IEnumerable<OeuvreDto>;
        Assert.IsNotNull(dtos);
        Assert.AreEqual(2, dtos.Count());

        var titresAttendus = new[] { "Les Misérables", "L'Étranger" };
        var titresRecus = dtos.Select(o => o.Titre).ToArray();
        CollectionAssert.AreEquivalent(titresAttendus, titresRecus);
    }

    [TestMethod]
    public void Recuperer_oeuvre_avec_id_valide_retourne_ok()
    {
        int validId = 1;
        var result = _controller.RecupererOeuvre(validId);

        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
        var dto = okResult.Value as OeuvreDto;
        Assert.AreEqual(validId, dto?.Id);
    }

    [TestMethod]
    public void Recuperer_exemplaires_oeuvre_valide_retourne_liste()
    {
        int validId = 1;
        var result = _controller.RecupererExemplaires(validId);

        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
        var dtos = okResult.Value as IEnumerable<ExemplaireDto>;
        Assert.IsNotNull(dtos);
    }

    [TestMethod]
    public void Ajouter_oeuvre_valide_retourne_created()
    {
        var auteur = new Auteur { Id = 1, Nom = "Hugo" };
        var nouvelleOeuvre = new Oeuvre { Titre = "Germinal", AuteurId = 1, Auteur = auteur };
        var result = _controller.AjouterOeuvre(nouvelleOeuvre);

        var createdResult = result.Result as CreatedAtActionResult;
        Assert.IsNotNull(createdResult);
    }

    [TestMethod]
    public void Ajouter_exemplaire_valide_retourne_created()
    {
        int validOeuvreId = 1;
        var result = _controller.AjouterExemplaire(validOeuvreId);

        var createdResult = result.Result as CreatedAtActionResult;
        Assert.IsNotNull(createdResult);
    }

    [TestMethod]
    public void Modifier_oeuvre_valide_retourne_ok()
    {
        int validId = 1; 
        var oeuvreExistante = _mockRepo.GetOeuvre(validId);
    
        var oeuvreModifiee = new Oeuvre { 
            Id = validId, 
            Titre = "Nouveau Titre", 
            AuteurId = oeuvreExistante!.AuteurId 
        };

        var result = _controller.ModifierOeuvre(validId, oeuvreModifiee);

        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult, "Le contrôleur devrait retourner OkObjectResult car l'ID existe");
    }
    
    [TestMethod]
    public void Supprimer_oeuvre_valide_retourne_no_content()
    {
        int validId = 1;
        var result = _controller.SupprimerOeuvre(validId);

        Assert.IsInstanceOfType(result.Result, typeof(NoContentResult));
        Assert.IsNull(_mockRepo.GetOeuvre(validId));
    }

    [TestMethod]
    public void Supprimer_oeuvre_invalide_retourne_not_found()
    {
        int invalidId = 999;
        var result = _controller.SupprimerOeuvre(invalidId);

        Assert.IsInstanceOfType(result.Result, typeof(NotFoundObjectResult));
    }
}