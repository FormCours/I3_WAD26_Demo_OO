namespace Demo01.Encapsulation.Models;

// le suffixe Public à la fin du nom c'est juste pour la démo
// normalement la classe s'appelle juste Voiture
// ici on fait la même classe 4 fois pour voir la différence
// entre public, private, internal et protected
public class VoiturePublic
{
    // public
    // tout le monde a accès à la marque
    public string Marque { get; set; }

    public void Klaxonner()
    {
        Console.WriteLine($"La {Marque} fait tuuut !");
    }
}
