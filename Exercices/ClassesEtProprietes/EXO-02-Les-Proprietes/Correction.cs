// ===================================================================================
//  CORRECTION — EXO 02 — Les propriétés et les accolades
// ===================================================================================

namespace Classe02;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 2
        // avec les accolades on donne les valeurs
        // directement quand on crée la personne
        // ça passe dans le set de chaque propriété
        Personne personne1 = new Personne
        {
            Prenom = "Léa",
            Age = 25
        };

        // consigne 3
        // la même chose en plus court avec new()
        Personne personne2 = new() { Prenom = "Tom", Age = 30 };

        // consigne 4
        // quand on lit ça passe dans le get
        Console.WriteLine($"{personne1.Prenom} a {personne1.Age} ans");
        Console.WriteLine($"{personne2.Prenom} a {personne2.Age} ans");
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe Personne

    // consigne 1
    internal class Personne
    {
        // les propriétés
        // ce que la personne a
        public string Prenom { get; set; }
        public int Age { get; set; }
    }
}
