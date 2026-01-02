using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR.Protocol;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/reservation")]

public class ReservationController : ControllerBase
{
    private readonly ReservationService _reservationService;

    public ReservationController(ReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    [HttpGet]
    public ActionResult<List<ReservationDto>> RecupererReservations()
    {
        var reservations = _reservationService.GetAllReservations();
        return Ok(reservations.Select(r => ReservationDto.FromModel(r)));
    }

    [HttpPost]
    public ActionResult<ReservationDto> AjouterReservation(ReservationCreateDto dto)
    {
        try
        {
            var reservation = _reservationService.CreateReservation(dto);
            return Ok(ReservationDto.FromModel(reservation));
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public ActionResult<ReservationDto> SupprimerReservation(int id)
    {
        try
        {
            _reservationService.DeleteReservation(id);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}