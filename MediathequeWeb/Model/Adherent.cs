public class Adherent
{
    public int Id { get; set; }
    public string Nom { get; set; }
    public string Prenom {get; set; }
    public DateTime dateInscription { get; set; }
    public List<Emprunt> Emprunts { get; set; } = [];

    public Adherent() { }

}