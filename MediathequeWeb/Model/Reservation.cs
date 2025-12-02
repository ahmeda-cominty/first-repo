public class Reservation
{
    public int Id { get; set; }
    public Adherent Adherent { get; set; }
    public Oeuvre Oeuvre { get; set; }
    public DateOnly DateReservation { get; set; }

}