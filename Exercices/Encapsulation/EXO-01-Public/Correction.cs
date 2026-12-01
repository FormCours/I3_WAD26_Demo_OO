// ===================================================================================
//  CORRECTION — EXO 01 — public : tout le monde y a accès
// ===================================================================================

namespace Encap01;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        // Marque et Batterie sont public
        // donc je peux leur donner une valeur avec les accolades
        Telephone telephone = new Telephone { Marque = "Samsung", Batterie = 80 };

        // consigne 4
        // et je peux les lire
        Console.WriteLine($"Marque : {telephone.Marque}");
        Console.WriteLine($"Batterie : {telephone.Batterie} %");

        telephone.Sonner();

        // consigne 5
        // tout le monde => public
        // n'importe quel code peut lire et changer la marque
    }


    // la classe de la correction est rangée DANS Correction
    // comme ça elle rentre pas en conflit avec ta classe Telephone à toi

    // consigne 1
    internal class Telephone
    {
        public string Marque { get; set; }
        public int Batterie { get; set; }

        // consigne 2
        public void Sonner()
        {
            Console.WriteLine($"Le {Marque} sonne : dring !");
        }
    }
}
