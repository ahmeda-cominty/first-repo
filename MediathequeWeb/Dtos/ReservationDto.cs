public class ReservationDto
{
    public int Id { get; set; }
    public int AdherentId { get; set; }
    public int OeuvreId { get; set; }
    public DateOnly DateReservation { get; set; }
    public string Status { get; set; }

    public static ReservationDto FromModel(Reservation reservation)
    {
        return new ReservationDto
        {
            Id = reservation.Id,
            AdherentId = reservation.AdherentId,
            OeuvreId = reservation.OeuvreId,
            DateReservation = reservation.DateReservation,
            Status = reservation.Status.ToString()
        };
    }
}