using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

[TestClass]
public class EmpruntControllerTests
{
   private MockEmpruntRepository _mockRepo = null!;
    private EmpruntController _controller = null!;
    private MockAdherentRepository _adherentRepo = null!;
    private MockOeuvreRepository _oeuvreRepo = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockRepo = new MockEmpruntRepository();
        _adherentRepo = new MockAdherentRepository();
        _oeuvreRepo = new MockOeuvreRepository();
        
        var service = new EmpruntService(_mockRepo, _adherentRepo, _oeuvreRepo);
        _controller = new EmpruntController(service);
    }

    [TestMethod]
    public void Recuperer_emprunts_retourne_ok_avec_la_liste_des_emprunts()
    {
        _mockRepo.AddEmprunt(new Emprunt { Id = 1 });

        var result = _controller.RecupererEmprunts();

        var okResult = result.Result as OkObjectResult;
        var dtos = okResult?.Value as IEnumerable<EmpruntDto>;
        Assert.IsTrue(dtos?.Any() == true);
    }

    [TestMethod]
    public void Recuperer_emprunt_avec_id_valide_retourne_ok()
    {
        int validId = 1;
        var emprunt = new Emprunt { 
            Id = validId, 
            Adherent = _adherentRepo.GetAdherent(1),
            Exemplaire = _oeuvreRepo.GetExemplaires(_oeuvreRepo.GetOeuvre(1)!).First()
        };
        _mockRepo.AddEmprunt(emprunt);

        var result = _controller.RecupererEmprunt(validId);

        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult, "Le résultat devrait être OkObjectResult");
    }

    [TestMethod]
    public void Recuperer_emprunt_avec_id_invalide_retourne_not_found()
    {
        int invalidId = 999;

        var result = _controller.RecupererEmprunt(invalidId);

        var notFoundResult = result.Result as NotFoundObjectResult;
        Assert.IsNotNull(notFoundResult);
    }

    [TestMethod]
    public void Ajouter_emprunt_valide_retourne_created()
    {
        var dto = new EmpruntCreateDto { AdherentId = 1, OeuvreId = 1 };
        var result = _controller.AjouterEmprunt(dto);

        var createdResult = result.Result as CreatedAtActionResult;
        Assert.IsNotNull(createdResult, "L'ajout a échoué, vérifiez si un exemplaire est dispo");
    }

    [TestMethod]
    public void Modifier_emprunt_valide_retourne_ok()
    {
        int validId = 1;
        var emprunt = new Emprunt { 
            Id = validId, 
            Adherent = _adherentRepo.GetAdherent(1), 
            Exemplaire = _oeuvreRepo.GetExemplaires(_oeuvreRepo.GetOeuvre(1)!).First() 
        };
        _mockRepo.AddEmprunt(emprunt);
        
        var dto = new EmpruntRetourDto { DateRetourReelle = DateOnly.FromDateTime(DateTime.Now) };
        var result = _controller.ModifierEmprunt(validId, dto);

        Assert.IsNotNull(result.Result as OkObjectResult);
    }

    [TestMethod]
    public void Modifier_emprunt_invalide_retourne_not_found()
    {
        int invalidId = 999;
        var dto = new EmpruntRetourDto { DateRetourReelle = DateOnly.FromDateTime(DateTime.Now) };
        var result = _controller.ModifierEmprunt(invalidId, dto);

        var notFoundResult = result.Result as NotFoundObjectResult;
        Assert.IsNotNull(notFoundResult);
    }

    [TestMethod]
    public void Supprimer_emprunt_valide_retourne_no_content()
    {
        int id = 1;
        _mockRepo.AddEmprunt(new Emprunt { Id = id });
        var result = _controller.SupprimerEmprunt(id);
        Assert.IsInstanceOfType(result.Result, typeof(NoContentResult));
    }

    [TestMethod]
    public void Supprimer_emprunt_invalide_retourne_not_found()
    {
        int invalidId = 888;
        var result = _controller.SupprimerEmprunt(invalidId);

        var notFoundResult = result.Result as NotFoundObjectResult;
        Assert.IsNotNull(notFoundResult);
    }
}