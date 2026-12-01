// ===================================================================================
//  CORRECTION — EXO 06 — Comparer deux Voitures avec > et <
// ===================================================================================

namespace Exo06;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 5
        Voiture audi = new Voiture { Marque = "Audi", Kilometrage = 120000 };
        Voiture tesla = new Voiture { Marque = "Tesla", Kilometrage = 45000 };

        // consigne 6
        // audi > tesla => C# appelle l'operator > et récupère un bool
        // donc on peut le mettre direct dans un if
        if (audi > tesla)
        {
            Console.WriteLine($"{audi.Marque} a plus roulé que {tesla.Marque}");
        }
        else
        {
            Console.WriteLine($"{tesla.Marque} a plus roulé que {audi.Marque}");
        }
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe Voiture

    // consigne 1
    internal class Voiture
    {
        public string Marque { get; set; }
        public int Kilometrage { get; set; }

        // consigne 2
        // on renvoie pas une Voiture => on renvoie un bool
        public static bool operator >(Voiture a, Voiture b)
        {
            return a.Kilometrage > b.Kilometrage;
        }

        // consigne 3
        // erreur CS0216 => si on écrit > C# nous oblige à écrire < aussi
        // ils vont toujours par deux

        // consigne 4
        public static bool operator <(Voiture a, Voiture b)
        {
            return a.Kilometrage < b.Kilometrage;
        }
    }
}
