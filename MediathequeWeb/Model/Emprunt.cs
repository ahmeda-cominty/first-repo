public class Emprunt
{
    public int Id { get; set; }

    public int ExemplaireId { get; set; }
    public Exemplaire Exemplaire { get; set; }

    public int OeuvreId { get; set; }
    public Oeuvre Oeuvre { get; set; }

    public int AdherentId { get; set; }
    public Adherent Adherent { get; set; }

    public DateOnly DateEmprunt { get; set; }
    public DateOnly DateRetourPrevue { get; set; }
    public DateOnly? DateRetourReelle { get; set; }  
}