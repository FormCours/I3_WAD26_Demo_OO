// ===================================================================================
//  CORRECTION — EXO 05 — Pourquoi encapsuler ?
// ===================================================================================

namespace Classe05;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 2
        // un nom vide et un prix négatif
        Produit produit = new Produit
        {
            Nom = "",
            Prix = -5
        };

        // consigne 3
        Console.WriteLine($"Nom : {produit.Nom}");
        Console.WriteLine($"Prix : {produit.Prix} EUR");

        // consigne 4
        // ça n'a aucun sens mais ça passe
        // le compilateur dit rien car pour lui "" c'est un string et -5 c'est un decimal

        // qui doit vérifier ? la classe elle-même
        // comme ça le produit reste toujours correct
        // peu importe qui l'utilise
        // c'est ce qu'on fait dans les exercices suivants
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe Produit

    // consigne 1
    // tout est public et rien est vérifié
    internal class Produit
    {
        public string Nom { get; set; }
        public decimal Prix { get; set; }
    }
}
