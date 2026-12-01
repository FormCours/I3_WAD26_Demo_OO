namespace Demo01.Encapsulation.Models;

// le suffixe Private c'est juste pour la démo
// normalement la classe s'appelle juste Voiture
public class VoiturePrivate
{
    // private
    // la marque est accessible uniquement dans la classe VoiturePrivate
    // en dehors de la classe personne peut la lire ni la modifier
    private string Marque { get; set; }

    // comme la marque est private
    // le seul moyen de la changer c'est de passer par une méthode de la classe
    public void ChangerMarque(string marque)
    {
        Marque = marque;
    }

    // ici on est dans la classe donc on a accès à Marque
    public void Klaxonner()
    {
        Console.WriteLine($"La {Marque} fait tuuut !");
    }
}
