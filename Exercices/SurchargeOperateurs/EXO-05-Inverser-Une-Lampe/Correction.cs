// ===================================================================================
//  CORRECTION — EXO 05 — Allumer / éteindre une Lampe avec !
// ===================================================================================

namespace Exo05;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 4
        Lampe lampe = new Lampe { Piece = "salon", Allumee = false };
        lampe.Afficher();

        // consigne 5
        // !lampe => C# appelle l'operator ! de Lampe
        lampe = !lampe;
        lampe.Afficher();

        lampe = !lampe;
        lampe.Afficher();
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe Lampe

    // consigne 1
    internal class Lampe
    {
        public string Piece { get; set; }
        public bool Allumee { get; set; }

        // consigne 2
        public void Afficher()
        {
            if (Allumee)
            {
                Console.WriteLine($"Lampe du {Piece} : allumée");
            }
            else
            {
                Console.WriteLine($"Lampe du {Piece} : éteinte");
            }
        }

        // consigne 3
        // un seul paramètre comme le ++
        // la pièce on la garde, on inverse juste Allumee
        // ici !lampe.Allumee c'est le ! normal sur un bool
        public static Lampe operator !(Lampe lampe)
        {
            return new Lampe { Piece = lampe.Piece, Allumee = !lampe.Allumee };
        }
    }
}
