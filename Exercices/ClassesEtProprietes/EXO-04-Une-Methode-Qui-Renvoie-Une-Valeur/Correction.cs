// ===================================================================================
//  CORRECTION — EXO 04 — Une méthode qui renvoie une valeur
// ===================================================================================

namespace Classe04;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        Produit pomme = new Produit { Nom = "Pomme", Prix = 0.50m, Quantite = 3 };
        Produit pain = new Produit { Nom = "Pain", Prix = 2.20m, Quantite = 2 };

        // consigne 4
        // PrixTotal() renvoie un decimal => on peut le mettre direct dans le texte
        Console.WriteLine($"{pomme.Quantite} x {pomme.Nom} = {pomme.PrixTotal()} EUR");
        Console.WriteLine($"{pain.Quantite} x {pain.Nom} = {pain.PrixTotal()} EUR");
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe Produit

    // consigne 1
    internal class Produit
    {
        public string Nom { get; set; }
        public decimal Prix { get; set; }
        public int Quantite { get; set; }

        // consigne 2
        // decimal et pas void => la méthode renvoie quelque chose
        // elle affiche rien, c'est Program.cs qui décide quoi en faire
        public decimal PrixTotal()
        {
            return Prix * Quantite;
        }
    }
}
