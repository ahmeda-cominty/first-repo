public class OeuvreDto
{
    public int Id { get; set; }
    public string Titre { get; set; }
    public TypeOeuvre Type { get; set; }
    public string NomPrenomAuteur { get; set; }

    public static OeuvreDto FromModel(Oeuvre oeuvre)
    {
        return new OeuvreDto
        {
            Id = oeuvre.Id,
            Titre = oeuvre.Titre,
            Type = oeuvre.Type,
            NomPrenomAuteur = oeuvre.Auteur.Nom + " " + oeuvre.Auteur.Prenom

        };
    }
}