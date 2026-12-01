namespace Demo01.Encapsulation.Models;

// Taxi : VoitureProtected
// ça veut dire que Taxi hérite de VoitureProtected
// Taxi est un enfant de VoitureProtected
// il récupère tout ce qu'elle a (Marque, Klaxonner)
// on verra l'héritage plus en détail plus tard
public class Taxi : VoitureProtected
{
    // Marque est protected
    // Taxi est un enfant donc il a le droit de la modifier
    public void ChangerMarque(string marque)
    {
        Marque = marque;
    }
}
