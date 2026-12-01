namespace Demo02.ClassesEtProprietes.Models;

// le suffixe Private c'est juste pour la démo
// c'est la même voiture que Voiture
// mais cette fois on protège ses propriétés
public class VoiturePrivate
{
    // si vous mettez le set en private
    // il y a deux moyens de donner une valeur à la plaque
    // via le constructeur
    // via une méthode dans la classe (Immatriculer)

    // si vous enlevez complètement le set => { get; }
    // l'unique et seul moyen de donner une valeur
    // est de passer par le constructeur
    public string Plaque { get; private set; }


    // Ancienne méthode
    // convention Csharp
    // quand une variable est private un petit underscore devant
    private int _kilometrage;

    public int Kilometrage
    {
        // get => quand on lit, il renvoie la valeur
        get
        {
            return _kilometrage;
        }
        // set => quand on écrit
        // value c'est la valeur qu'on essaie de mettre
        set
        {
            if (value < 0)
            {
                throw new Exception("Le kilometrage peut pas être négatif");
            }
            _kilometrage = value;
        }
    }


    // Nouvelle méthode (C# 14)
    // plus besoin de créer la variable _marque
    // field c'est la variable cachée que C# crée pour nous
    public string Marque
    {
        get;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new Exception("La marque est vide");
            }
            field = value;
        }
    }


    // le constructeur
    // c'est la méthode appelée quand on fait new
    // même nom que la classe et pas de type de retour
    public VoiturePrivate(string plaque)
    {
        Plaque = plaque;
    }

    public void Immatriculer(string plaque)
    {
        // logique qui check si la plaque est valide
        if (string.IsNullOrWhiteSpace(plaque))
        {
            throw new Exception("La plaque est vide");
        }
        Plaque = plaque;
    }
}
