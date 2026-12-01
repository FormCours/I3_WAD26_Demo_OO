// ===================================================================================
//  CORRECTION — EXO 03 — Multiplier un Point par un nombre avec *
// ===================================================================================

namespace Exo03;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        Point p = new Point { X = 2, Y = 3 };

        Point resultat1 = p * 4;
        Console.WriteLine($"p * 4 : X = {resultat1.X}, Y = {resultat1.Y}");

        // consigne 4
        // sans la deuxième surcharge => erreur CS0019
        // C# cherche un operator * qui reçoit (int, Point) et il le trouve pas
        // il connait seulement (Point, int)

        // consigne 5
        Point resultat2 = 4 * p;
        Console.WriteLine($"4 * p : X = {resultat2.X}, Y = {resultat2.Y}");
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe Point

    // consigne 1
    internal class Point
    {
        public int X { get; set; }
        public int Y { get; set; }

        // consigne 2
        // deux types différents => un Point à gauche, un int à droite
        public static Point operator *(Point p, int nombre)
        {
            return new Point { X = p.X * nombre, Y = p.Y * nombre };
        }

        // consigne 5
        // même symbole, mais les paramètres sont dans l'autre sens
        // on refait pas le calcul => on appelle la surcharge du dessus
        public static Point operator *(int nombre, Point p)
        {
            return p * nombre;
        }
    }
}
