public class AdherentDto
{
    public int Id { get; set; }
    public string Nom { get; set; }
    public string Prenom {get; set; }
    public string Email { get; set; }
    public DateOnly DateInscription { get; set; }

    public List<string> Emprunts { get; set; } = [];
    public List<Reservation> Reservations { get; set; } = [];

    public static AdherentDto FromModel(Adherent adherent)
    {
        return new AdherentDto
        {

            Id = adherent.Id,
            Nom = adherent.Nom,
            Prenom = adherent.Prenom,
            Email = adherent.Email,
            DateInscription = adherent.DateInscription,
            Emprunts = adherent.Emprunts.Select(e => e.Oeuvre.Titre).ToList(),
            Reservations = adherent.Reservations

        };
    }
}