namespace Demo03.Indexeur.Models;

// un garage qui range des voitures
public class Garage
{
    // la liste est private
    // de l'extérieur on peut pas faire garage._voitures[0]
    private List<Voiture> _voitures = new List<Voiture>();

    public void Ajouter(Voiture voiture)
    {
        _voitures.Add(voiture);
    }


    // l'indexeur
    // c'est une propriété qui reçoit un paramètre
    // pas de nom => à la place on met le mot-clé this
    // le paramètre on le met entre crochets [ ]
    // grâce à ça on peut écrire garage[0] comme avec un tableau
    public Voiture this[int position]
    {
        // get => quand on lit garage[0]
        get
        {
            return _voitures[position];
        }
        // set => quand on écrit garage[0] = ...
        // value c'est la voiture qu'on essaie de mettre
        set
        {
            _voitures[position] = value;
        }
    }


    // la surcharge
    // on peut avoir plusieurs indexeurs dans la même classe
    // à condition que le type entre crochets soit différent
    // ici un string => on cherche par la plaque
    // pas de set => lecture seule
    public Voiture this[string plaque]
    {
        get
        {
            foreach (Voiture voiture in _voitures)
            {
                if (voiture.Plaque == plaque)
                {
                    return voiture;
                }
            }
            // pas trouvée
            return null;
        }
    }
}
