// ===================================================================================
//  CORRECTION — EXO 04 — Augmenter un Score avec ++ et --
// ===================================================================================

namespace Exo04;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 4
        Score score = new Score { Points = 10 };

        // consigne 5
        // score++ => C# appelle l'operator ++
        // et il remet le nouveau Score qu'on renvoie dans la variable score
        score++;
        score++;
        score++;
        Console.WriteLine($"Après 3 fois ++ : {score.Points}");

        // consigne 6
        score--;
        Console.WriteLine($"Après 1 fois -- : {score.Points}");
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe Score

    // consigne 1
    internal class Score
    {
        public int Points { get; set; }

        // consigne 2
        // un seul paramètre => on travaille sur un seul objet
        public static Score operator ++(Score score)
        {
            return new Score { Points = score.Points + 1 };
        }

        // consigne 3
        public static Score operator --(Score score)
        {
            return new Score { Points = score.Points - 1 };
        }
    }
}
