// ===================================================================================
//  CORRECTION — EXO 01 — Additionner deux Points avec +
// ===================================================================================

namespace Exo01;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        Point p1 = new Point { X = 1, Y = 2 };
        Point p2 = new Point { X = 3, Y = 4 };

        // consigne 4
        // C# voit p1 + p2 => il va chercher l'operator + dans la classe Point
        // a = p1 (à gauche du +) et b = p2 (à droite du +)
        Point p3 = p1 + p2;

        Console.WriteLine($"p3 : X = {p3.X}, Y = {p3.Y}");
    }


    // la classe de la correction est rangée DANS Correction
    // comme ça elle rentre pas en conflit avec ta classe Point à toi

    // consigne 1
    internal class Point
    {
        public int X { get; set; }
        public int Y { get; set; }

        // consigne 2
        // une surcharge d'opérateur c'est une méthode
        // toujours public static
        // pas de nom => à la place le mot-clé operator + le symbole
        // on renvoie un NOUVEAU point, on touche pas à a ni à b
        public static Point operator +(Point a, Point b)
        {
            return new Point { X = a.X + b.X, Y = a.Y + b.Y };
        }
    }
}
