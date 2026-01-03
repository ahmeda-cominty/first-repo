public class Oeuvre
{
    public int Id { get; set; }
    public string Titre { get; set; }
    public TypeOeuvre Type { get; set; }

    public int AuteurId { get; set; }
    public Auteur Auteur { get; set; }

    public List<Exemplaire> Exemplaires { get; set; } = [];
    public List<Reservation> Reservations { get; set; } = [];

}