using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

[TestClass]
public class ReservationControllerTests
{
    private MockReservationRepository _mockRepo = null!;
    private MockOeuvreRepository _oeuvreRepo = null!;
    private ReservationController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockRepo = new MockReservationRepository();
        _oeuvreRepo = new MockOeuvreRepository(); 
        
        var service = new ReservationService(
            _mockRepo, 
            new MockAdherentRepository(), 
            _oeuvreRepo
        );
        _controller = new ReservationController(service);
    }


    [TestMethod]
    public void Recuperer_reservations_retourne_ok_avec_la_liste()
    {
        var result = _controller.RecupererReservations();
        var okResult = result.Result as OkObjectResult;
        
        var dtos = okResult?.Value as IEnumerable<ReservationDto>;
        Assert.IsNotNull(dtos);
    }


    [TestMethod]
    public void Ajouter_reservation_valide_retourne_ok_avec_reservation()
    {
        var oeuvre = _oeuvreRepo.GetOeuvre(1);
        var exemplaires = _oeuvreRepo.GetExemplaires(oeuvre!);
        foreach(var ex in exemplaires) {
            ex.Status = StatusExemplaire.Emprunte; 
        }

        var dto = new ReservationCreateDto { AdherentId = 1, OeuvreId = 1 };
        var result = _controller.AjouterReservation(dto);

        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
    }

    [TestMethod]
    public void Ajouter_reservation_id_invalide_retourne_not_found()
    {
        var dto = new ReservationCreateDto { AdherentId = 999, OeuvreId = 888 };

        var result = _controller.AjouterReservation(dto);

        var notFoundResult = result.Result as NotFoundObjectResult;
        Assert.IsNotNull(notFoundResult);
    }

    [TestMethod]
    public void Supprimer_reservation_avec_id_valide_retourne_no_content()
    {
        var res = new Reservation { 
            Id = 1, 
            Adherent = new Adherent { Nom = "Test" }, 
            Oeuvre = new Oeuvre { Titre = "Test" } 
        };
        _mockRepo.AddReservation(res);

        var result = _controller.SupprimerReservation(1);

        Assert.IsInstanceOfType(result.Result, typeof(NoContentResult));
        Assert.IsNull(_mockRepo.GetReservation(1));
    }

    [TestMethod]
    public void Supprimer_reservation_avec_id_invalide_retourne_not_found()
    {
        int invalidId = 777;
        var result = _controller.SupprimerReservation(invalidId);

        var notFoundResult = result.Result as NotFoundObjectResult;
        Assert.IsNotNull(notFoundResult);
    }
}