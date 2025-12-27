public static class SeedData
{
    public static void Initialize()
    {
        using var db = new DataContext();

        if (db.Auteurs.Any())
            return;

        var auteur1 = new Auteur { Nom = "Herbert", Prenom = "Frank" };
        var auteur2 = new Auteur { Nom = "Nolan", Prenom = "Christopher" };

        db.Auteurs.AddRange(auteur1, auteur2);
        db.SaveChanges();

        var oeuvre1 = new Oeuvre
        {
            Titre = "Dune",
            Type = TypeOeuvre.Livre,
            AuteurId = auteur1.Id
        };

        var oeuvre2 = new Oeuvre
        {
            Titre = "Interstellar",
            Type = TypeOeuvre.DVD,
            AuteurId = auteur2.Id
        };

        db.Oeuvres.AddRange(oeuvre1, oeuvre2);
        db.SaveChanges();

        var exemplaire1 = new Exemplaire
        {
            OeuvreId = oeuvre1.Id,
            Status = StatusExemplaire.Emprunte 
        };

        var exemplaire2 = new Exemplaire
        {
            OeuvreId = oeuvre2.Id,
            Status = StatusExemplaire.Disponible
        };

        db.Exemplaires.AddRange(exemplaire1, exemplaire2);
        db.SaveChanges();

        var adherent1 = new Adherent
        {
            Nom = "Dupont",
            Prenom = "Jean",
            Email = "jean.dupont@email.com",
            DateInscription = DateOnly.FromDateTime(DateTime.Now)
        };

        var adherent2 = new Adherent
        {
            Nom = "Curie",
            Prenom = "Marie",
            Email = "marie.curie@email.com",
            DateInscription = DateOnly.FromDateTime(DateTime.Now)
        };

        db.Adherents.AddRange(adherent1, adherent2);
        db.SaveChanges();

        
        var emprunt = new Emprunt
        {
            ExemplaireId = exemplaire1.Id,
            OeuvreId = oeuvre1.Id,
            AdherentId = adherent2.Id,
            DateEmprunt = DateOnly.FromDateTime(DateTime.Now.AddDays(-10)),
            DateRetourPrevue = DateOnly.FromDateTime(DateTime.Now.AddDays(11)),
            DateRetourReelle = null
        };

        db.Emprunts.Add(emprunt);
        db.SaveChanges();

        var reservation = new Reservation
        {
            AdherentId = adherent1.Id,
            OeuvreId = oeuvre1.Id,
            DateReservation = DateOnly.FromDateTime(DateTime.Now),
            Status = StatusReservation.Active
        };

        db.Reservations.Add(reservation);
        db.SaveChanges();
    }
}
