namespace WAD_Oriente_objet_Demo;


// Tous les projets dont qui dépendent de moi
// ont accès à moi 
// si un projet me référence
// il peut avoir accès à ma classe
public class VoiturePublic
{
    // le kilometrage 
    // est accessible et modifiable
    // uniquement dans la classe VoiturePublic
    //private int Kilometrage { get; set;}

    // la plaque
    // est accessible et modifiable
    // uniquement dans l'assembly
    //internal string Plaque { get; set; }


    // convention Csharp 
    // quand une propriété est private un petit underscore devant
    // Ancienne méthode
    // mais très souvent utilisé dans les projet ancien de un an
    public int _kilometrage;
    public int Kilometrage
    {
        get
        {
            return _kilometrage;
        }
        set
        {
            if (value < 0)
            {
                throw new Exception("Erreur");
            }
            _kilometrage = value;
        }
    }

    // si vous enlevez le set
    // l'unique et seul moyen de donner une valeur
    // à la plaque
    // est de passer par le constructeur
    //public string Plaque { get; }

    // si vous mettez le set en private
    // il y'a deux moyen de donner une valeur
    // via une méthode dans la classe (uniquement dans la classe)
    // via le constructeur
    public string Plaque { get; private set; }


    public string Couleur { get; set; }
    

    public void InitPlaque(string plaque)
    {
        // logique qui check si la plaque valide
        Plaque = plaque;
    }

    public void AfficherPlaque()
    {
        Console.WriteLine($"Plaque : {Plaque}");
    }

    public void ChangerKilometrage(int kilometrage)
    {
        if(kilometrage < 0)
        {
            Console.WriteLine("Erreur");
        }
        Kilometrage = kilometrage;
    }
}
