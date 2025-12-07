public class Reservation
{
    public int Id { get; set; }

    public int AdherentId { get; set; }
    public Adherent Adherent { get; set; }

    public int OeuvreId { get; set; }
    public Oeuvre Oeuvre { get; set; }
    
    public DateOnly DateReservation { get; set; }
    public StatusReservation Status { get; set; }

}