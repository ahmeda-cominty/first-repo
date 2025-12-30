public class EmpruntDto
{
    public int Id { get; set; }
    public int ExemplaireId { get; set; }
    public string OeuvreTitre { get; set; }
    public string Adherent { get; set; }
    public DateOnly DateEmprunt { get; set; }
    public DateOnly DateRetourPrevue { get; set; }
    public DateOnly? DateRetourReelle { get; set; }  

    public static EmpruntDto FromModel(Emprunt emprunt)
    {
        return new EmpruntDto
        {
            Id = emprunt.Id,
            ExemplaireId = emprunt.ExemplaireId,
            OeuvreTitre = emprunt.Oeuvre.Titre,
            Adherent = emprunt.Adherent.Nom + " " + emprunt.Adherent.Prenom,
            DateEmprunt = emprunt.DateEmprunt,
            DateRetourPrevue = emprunt.DateRetourPrevue,
            DateRetourReelle = emprunt.DateRetourReelle

        }
        ;
    }
}