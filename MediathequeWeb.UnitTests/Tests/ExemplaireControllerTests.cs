using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.AspNetCore.Mvc;

[TestClass]
public class ExemplaireControllerTests
{
    private MockExemplaireRepository _mockRepo = null!;
    private ExemplaireController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockRepo = new MockExemplaireRepository();
        var exemplaireService = new ExemplaireService(_mockRepo);
        _controller = new ExemplaireController(exemplaireService);
    }

    [TestMethod]
    public void Recuperer_exemplaire_valide_retourne_ok_avec_exemplaire()
    {
        int validId = 1;
        var result = _controller.RecupererExemplaire(validId);

        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);

        var dto = okResult.Value as ExemplaireDto;
        Assert.IsNotNull(dto);
        Assert.AreEqual(validId, dto.Id);
    }

    [TestMethod]
    public void Recuperer_exemplaire_avec_id_invalide_retourne_not_found()
    {
        int invalidId = 999;

        var result = _controller.RecupererExemplaire(invalidId);

        var notFoundResult = result.Result as NotFoundObjectResult;
        Assert.IsNotNull(notFoundResult);
    }

    [TestMethod]
    public void Supprimer_exemplaire_avec_id_valide_retourne_no_content()
    {
        int validId = 1;
        Assert.IsNotNull(_mockRepo.GetExemplaire(validId));

        var result = _controller.SupprimerExemplaire(validId);

        var noContentResult = result.Result as NoContentResult;
        Assert.IsNotNull(noContentResult);
        Assert.IsNull(_mockRepo.GetExemplaire(validId));
    }

    [TestMethod]
    public void Supprimer_exemplaire_avec_id_invalide_retourne_not_found()
    {
        int invalidId = 888;

        var result = _controller.SupprimerExemplaire(invalidId);

        var notFoundResult = result.Result as NotFoundObjectResult;
        Assert.IsNotNull(notFoundResult);
    }
}