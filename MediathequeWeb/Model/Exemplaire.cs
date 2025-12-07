public class Exemplaire
{
    public int id { get; set; }

    public int OeuvreId { get; set; }
    public Oeuvre Oeuvre { get; set; }
    
    public StatusExemplaire Status { get; set; }
}