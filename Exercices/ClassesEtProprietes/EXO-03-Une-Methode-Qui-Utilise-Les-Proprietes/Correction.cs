// ===================================================================================
//  CORRECTION — EXO 03 — Une méthode qui utilise les propriétés
// ===================================================================================

namespace Classe03;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        Personne personne1 = new Personne { Prenom = "Léa", Age = 25 };
        Personne personne2 = new Personne { Prenom = "Tom", Age = 30 };

        // consigne 4
        personne1.SePresenter();
        personne2.SePresenter();

        // consigne 5
        // la méthode utilise les propriétés de l'objet sur lequel on l'appelle
        // personne1.SePresenter() => Prenom c'est celui de personne1 => Léa
        // personne2.SePresenter() => Prenom c'est celui de personne2 => Tom
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe Personne

    // consigne 1
    internal class Personne
    {
        public string Prenom { get; set; }
        public int Age { get; set; }

        // consigne 2
        // ici on est dans la classe
        // donc on écrit direct Prenom et Age
        public void SePresenter()
        {
            Console.WriteLine($"Bonjour, je m'appelle {Prenom} et j'ai {Age} ans");
        }
    }
}
