public class ExemplaireDto
{
    public int Id { get; set; }
    public string TitreOeuvre { get; set; }
    public string Status { get; set; }

    public static ExemplaireDto FromModel(Exemplaire exemplaire)
    {
        return new ExemplaireDto
        {
            Id =  exemplaire.Id,
            TitreOeuvre = exemplaire.Oeuvre.Titre,
            Status = exemplaire.Status.ToString()
        };
    }
}