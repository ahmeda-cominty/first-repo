using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

[TestClass]
public class AdherentControllerTests
{
    private MockAdherentRepository _mockRepo = null!;
    private AdherentController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockRepo = new MockAdherentRepository();
        var adherentService = new AdherentService(_mockRepo);
        _controller = new AdherentController(adherentService);
    }

    [TestMethod]
    public void Recuperer_adherents_retourne_ok_avec_la_liste_des_adherents()
    {
        var result = _controller.RecupererAdherents();

        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);

        var dtos = okResult.Value as IEnumerable<AdherentDto>;
        Assert.IsNotNull(dtos);
        Assert.AreEqual(2, dtos.Count());

        var nomsAttendus = new[] { "Dupont", "Martin" };
        var nomsRecus = dtos.Select(a => a.Nom).ToArray();
        CollectionAssert.AreEquivalent(nomsAttendus, nomsRecus);
    }

    [TestMethod]
    public void Recuperer_adherent_avec_id_valide_retourne_ok_avec_adherent()
    {
        int validId = 1;

        var result = _controller.RecupererAdherent(validId);

        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);

        var dto = okResult.Value as AdherentDto;
        Assert.IsNotNull(dto);
        Assert.AreEqual(validId, dto.Id);
        Assert.AreEqual("Dupont", dto.Nom);
    }

    [TestMethod]
    public void Recuperer_adherent_avec_id_invalide_retourne_not_found()
    {
        int invalidId = 999;

        var result = _controller.RecupererAdherent(invalidId);

        var notFoundResult = result.Result as NotFoundObjectResult;
        Assert.IsNotNull(notFoundResult);
    }

    [TestMethod]
    public void Recuperer_reservations_adherent_valide_retourne_ok()
    {
        int validId = 1;

        var result = _controller.RecupererReservations(validId);

        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
        
        var dtos = okResult.Value as IEnumerable<ReservationDto>;
        Assert.IsNotNull(dtos);
    }

    [TestMethod]
    public void Ajouter_adherent_valide_retourne_created_avec_adherent()
    {
        var nouvelAdherent = new Adherent { Nom = "Gaye", Prenom = "Awa", Email = "awa@test.com" };

        var result = _controller.AjouterAdherent(nouvelAdherent);

        var createdResult = result.Result as CreatedAtActionResult;
        Assert.IsNotNull(createdResult);

        var dto = createdResult.Value as AdherentDto;
        Assert.IsNotNull(dto);
        Assert.AreEqual("Gaye", dto.Nom);

        var adherentDansMock = _mockRepo.GetAdherent(dto.Id);
        Assert.IsNotNull(adherentDansMock);
        Assert.AreEqual("Gaye", adherentDansMock.Nom);
    }

    [TestMethod]
    public void Modifier_adherent_avec_id_valide_retourne_ok_avec_adherent_modifie()
    {
        int validId = 1;
        var adherentModifie = new Adherent { Nom = "NomModifie", Prenom = "PrenomModifie" };

        var result = _controller.ModifierAdherent(validId, adherentModifie);

        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);

        var dto = okResult.Value as AdherentDto;
        Assert.IsNotNull(dto);
        Assert.AreEqual("NomModifie", dto.Nom);

        Assert.AreEqual("NomModifie", _mockRepo.GetAdherent(validId)!.Nom);
    }

    [TestMethod]
    public void Supprimer_adherent_avec_id_valide_retourne_no_content()
    {
        int validId = 2;
        Assert.IsNotNull(_mockRepo.GetAdherent(validId));
        var result = _controller.SupprimerAdherent(validId);

        var noContentResult = result.Result as NoContentResult;
        Assert.IsNotNull(noContentResult);

        Assert.IsNull(_mockRepo.GetAdherent(validId));
    }

    [TestMethod]
    public void Supprimer_adherent_avec_id_invalide_retourne_not_found()
    {
        int invalidId = 999;
        var result = _controller.SupprimerAdherent(invalidId);

        var notFoundResult = result.Result as NotFoundObjectResult;
        Assert.IsNotNull(notFoundResult);
    }
}