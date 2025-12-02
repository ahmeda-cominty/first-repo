public class Oeuvre
{
    public int Id { get; set; }
    public string Titre { get; set; }
    public TypeOeuvre Type { get; set; }
    public Auteur Auteur { get; set; }
}