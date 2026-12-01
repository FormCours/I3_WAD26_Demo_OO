// ===================================================================================
//  CORRECTION — EXO 09 — Additionner deux comptes Courant avec +
// ===================================================================================

namespace Exo09;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        Courant compte1 = new Courant { Numero = "BE01", Solde = 1500 };
        Courant compte2 = new Courant { Numero = "BE02", Solde = 250 };

        // consigne 4
        // compte1 + compte2 => on récupère un decimal, pas un Courant
        decimal total = compte1 + compte2;
        Console.WriteLine($"Total des deux comptes : {total} EUR");

        // consigne 5
        // si on renvoyait un Courant => il aurait quel numéro ? BE01 ? BE02 ?
        // ça veut rien dire, on veut juste connaitre la somme

        // consigne 6
        Courant compte3 = new Courant { Numero = "BE03", Solde = 100 };
        // erreur CS0019
        // C# fait d'abord compte1 + compte2 => ça donne un decimal (1750)
        // ensuite il doit faire 1750 + compte3 => decimal + Courant
        // et ça on l'a jamais écrit ! on a seulement Courant + Courant
        //decimal totalTrois = compte1 + compte2 + compte3;
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe Courant

    // consigne 1
    internal class Courant
    {
        public string Numero { get; set; }
        public decimal Solde { get; set; }

        // consigne 2
        // le type devant operator = ce qu'on renvoie
        // deux Courant en entrée, un decimal en sortie
        public static decimal operator +(Courant a, Courant b)
        {
            return a.Solde + b.Solde;
        }
    }
}
