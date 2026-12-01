// ===================================================================================
//  CORRECTION — EXO 03 — internal : seulement dans le projet
// ===================================================================================

namespace Encap03;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        // oui ça marche
        Livre livre = new Livre { Titre = "Le Petit Prince" };

        // consigne 4
        Console.WriteLine($"Titre : {livre.Titre}");
        livre.Lire();

        // consigne 5
        // pourquoi ça marche comme public ?
        // car Livre et Program.cs sont dans le même projet (EXO-03-Internal)

        // et un autre projet ?
        // non => internal c'est uniquement dans le projet
        // un autre projet aurait pas accès au Titre
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe Livre

    // consigne 1
    internal class Livre
    {
        // internal => accessible uniquement dans ce projet
        internal string Titre { get; set; }

        // consigne 2
        public void Lire()
        {
            Console.WriteLine($"Je lis {Titre}");
        }
    }
}
