namespace Demo01.Encapsulation.Models;

// le suffixe Internal c'est juste pour la démo
// normalement la classe s'appelle juste Voiture
public class VoitureInternal
{
    // internal
    // la marque est accessible uniquement dans le projet Demo01.Encapsulation
    // si un autre projet utilisait VoitureInternal
    // il aurait pas accès à la marque
    internal string Marque { get; set; }

    public void Klaxonner()
    {
        Console.WriteLine($"La {Marque} fait tuuut !");
    }
}
