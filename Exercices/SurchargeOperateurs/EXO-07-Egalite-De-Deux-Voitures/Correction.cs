// ===================================================================================
//  CORRECTION — EXO 07 — Deux Voitures égales avec == et !=
// ===================================================================================

namespace Exo07;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 2
        Voiture v1 = new Voiture { Plaque = "1-ABC-123", Marque = "Audi" };
        Voiture v2 = new Voiture { Plaque = "1-ABC-123", Marque = "Audi" };

        // AVANT la surcharge => False
        // pourquoi ? car on a construit DEUX voitures avec le même plan
        // elles se ressemblent mais c'est deux objets différents
        // par défaut == regarde si c'est le MÊME objet, pas si ça se ressemble

        // consigne 5
        // APRÈS la surcharge => True car même plaque
        Console.WriteLine($"v1 == v2 : {v1 == v2}");

        // consigne 6
        Voiture v3 = new Voiture { Plaque = "2-DEF-456", Marque = "Audi" };
        Console.WriteLine($"v1 == v3 : {v1 == v3}");
        Console.WriteLine($"v1 != v3 : {v1 != v3}");
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe Voiture
    // le souligné vert sur Voiture c'est un avertissement, pas une erreur

    // consigne 1
    internal class Voiture
    {
        public string Plaque { get; set; }
        public string Marque { get; set; }

        // consigne 3
        // c'est nous qui décidons quand deux voitures sont égales
        // ici => même plaque
        public static bool operator ==(Voiture a, Voiture b)
        {
            return a.Plaque == b.Plaque;
        }

        // consigne 4
        // erreur CS0216 si on l'oublie => == et != vont par deux
        // le != c'est juste le contraire du ==
        // donc on réutilise le == qu'on vient d'écrire
        public static bool operator !=(Voiture a, Voiture b)
        {
            return !(a == b);
        }
    }
}
