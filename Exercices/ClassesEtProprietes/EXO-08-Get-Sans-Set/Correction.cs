// ===================================================================================
//  CORRECTION — EXO 08 — Une propriété avec juste get
// ===================================================================================

namespace Classe08;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        Livre livre = new Livre("978-2070612758") { Titre = "Le Petit Prince" };
        Console.WriteLine($"{livre.Titre} (ISBN {livre.Isbn})");

        // consigne 5
        // { get; private set; } => la classe peut changer la valeur quand elle veut
        //                          (constructeur ou méthode)
        // { get; }              => uniquement dans le constructeur
        //                          après le new la valeur change plus jamais
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe Livre

    // consigne 1
    internal class Livre
    {
        // pas de set du tout
        // l'unique et seul moyen de donner une valeur => le constructeur
        public string Isbn { get; }

        public string Titre { get; set; }

        // consigne 2
        public Livre(string isbn)
        {
            Isbn = isbn;
        }

        // consigne 4
        // erreur CS0200 => Isbn est en lecture seule
        // même DANS la classe on a pas le droit, seulement dans le constructeur
        //public void ChangerIsbn(string isbn)
        //{
        //    Isbn = isbn;
        //}
    }
}
