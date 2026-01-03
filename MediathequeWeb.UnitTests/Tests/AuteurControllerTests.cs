using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

[TestClass]
public class AuteurControllerTests
{
    private MockAuteurRepository _mockRepo = null!;
    private AuteurController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockRepo = new MockAuteurRepository();
        var auteurService = new AuteurService(_mockRepo);
        _controller = new AuteurController(auteurService);
    }

    [TestMethod]
    public void Recuperer_auteurs_retourne_ok_avec_la_liste_des_auteurs()
    {
        var result = _controller.RecupererAuteurs();
        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);

        var dtos = okResult.Value as IEnumerable<AuteurDto>;
        Assert.IsNotNull(dtos);
        Assert.AreEqual(2, dtos.Count());

        var nomsAttendus = new[] { "Hugo", "Camus" };
        var nomsRecus = dtos.Select(a => a.Nom).ToArray();
        CollectionAssert.AreEquivalent(nomsAttendus, nomsRecus);
    }

    [TestMethod]
    public void Recuperer_auteur_avec_id_valide_retourne_ok_avec_auteur()
    {
        int validId = 1;
        var result = _controller.RecupererAuteur(validId);

        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);

        var dto = okResult.Value as AuteurDto;
        Assert.IsNotNull(dto);
        Assert.AreEqual(validId, dto.Id);
        Assert.AreEqual("Hugo", dto.Nom);
    }

    [TestMethod]
    public void Recuperer_auteur_avec_id_invalide_retourne_not_found()
    {
        int invalidId = 999;

        var result = _controller.RecupererAuteur(invalidId);

        var notFoundResult = result.Result as NotFoundObjectResult;
        Assert.IsNotNull(notFoundResult);
    }

    [TestMethod]
    public void Ajouter_auteur_valide_retourne_created_avec_auteur()
    {
        var nouvelAuteur = new Auteur { Nom = "Zola", Prenom = "Emile" };
        var result = _controller.AjouterAuteur(nouvelAuteur);

        var createdResult = result.Result as CreatedAtActionResult;
        Assert.IsNotNull(createdResult);

        var dto = createdResult.Value as AuteurDto;
        Assert.IsNotNull(dto);
        Assert.AreEqual("Zola", dto.Nom);

        var auteurDansMock = _mockRepo.GetAuteur(dto.Id);
        Assert.IsNotNull(auteurDansMock);
        Assert.AreEqual("Zola", auteurDansMock.Nom);
    }

    [TestMethod]
    public void Modifier_auteur_avec_id_valide_retourne_ok_avec_auteur_modifie()
    {
        int validId = 1;
        var auteurModifie = new Auteur { Nom = "Hugo-Modifie", Prenom = "Victor" };
        var result = _controller.ModifierAuteur(validId, auteurModifie);

        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);

        var dto = okResult.Value as AuteurDto;
        Assert.IsNotNull(dto);
        Assert.AreEqual("Hugo-Modifie", dto.Nom);

        Assert.AreEqual("Hugo-Modifie", _mockRepo.GetAuteur(validId)!.Nom);
    }

    [TestMethod]
    public void Supprimer_auteur_avec_id_valide_retourne_no_content()
    {
        int validId = 2;
        Assert.IsNotNull(_mockRepo.GetAuteur(validId));
        var result = _controller.SupprimerAuteur(validId);

        var noContentResult = result.Result as NoContentResult;
        Assert.IsNotNull(noContentResult);

        Assert.IsNull(_mockRepo.GetAuteur(validId));
    }

    [TestMethod]
    public void Supprimer_auteur_avec_id_invalide_retourne_not_found()
    {
        int invalidId = 999;
        var result = _controller.SupprimerAuteur(invalidId);

        var notFoundResult = result.Result as NotFoundObjectResult;
        Assert.IsNotNull(notFoundResult);
    }
}