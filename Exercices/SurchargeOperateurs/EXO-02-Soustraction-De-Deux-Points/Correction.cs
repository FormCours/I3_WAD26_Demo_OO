// ===================================================================================
//  CORRECTION — EXO 02 — Soustraire deux Points avec -
// ===================================================================================

namespace Exo02;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        Point p1 = new Point { X = 10, Y = 8 };
        Point p2 = new Point { X = 3, Y = 5 };

        // consigne 4
        Point addition = p1 + p2;
        Console.WriteLine($"p1 + p2 : X = {addition.X}, Y = {addition.Y}");

        Point soustraction = p1 - p2;
        Console.WriteLine($"p1 - p2 : X = {soustraction.X}, Y = {soustraction.Y}");

        // consigne 5
        // non ! comme avec des nombres : 10 - 3 c'est pas pareil que 3 - 10
        // a c'est toujours ce qui est à gauche du -, b ce qui est à droite
        Point inverse = p2 - p1;
        Console.WriteLine($"p2 - p1 : X = {inverse.X}, Y = {inverse.Y}");
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe Point

    // consigne 1
    internal class Point
    {
        public int X { get; set; }
        public int Y { get; set; }

        public static Point operator +(Point a, Point b)
        {
            return new Point { X = a.X + b.X, Y = a.Y + b.Y };
        }

        // consigne 2
        // même chose que le + => seul le symbole et le calcul changent
        public static Point operator -(Point a, Point b)
        {
            return new Point { X = a.X - b.X, Y = a.Y - b.Y };
        }
    }
}
