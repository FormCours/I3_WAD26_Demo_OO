namespace Demo01.Encapsulation.Models;

// le suffixe Protected c'est juste pour la démo
// normalement la classe s'appelle juste Voiture
public class VoitureProtected
{
    // protected
    // la marque est accessible dans la classe VoitureProtected
    // et dans ses enfants (les classes qui héritent d'elle, comme Taxi)
    protected string Marque { get; set; }

    public void Klaxonner()
    {
        Console.WriteLine($"La {Marque} fait tuuut !");
    }
}
