// ===================================================================================
//  CORRECTION — EXO 08 — Mettre et retirer de l'argent d'une Tirelire avec + et -
// ===================================================================================

namespace Exo08;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 4
        try
        {
            // consigne 5
            // pas de Montant ici => private set, on a pas le droit
            Tirelire tirelire = new Tirelire { Proprietaire = "Léa" };

            tirelire = tirelire + 20;
            tirelire = tirelire + 15.50m;
            Console.WriteLine($"Tirelire de {tirelire.Proprietaire} : {tirelire.Montant} EUR");

            // consigne 6
            tirelire = tirelire - 10;
            Console.WriteLine($"Après le retrait : {tirelire.Montant} EUR");

            // consigne 7
            // on a jamais écrit de +=
            // mais tirelire += 5 c'est pareil que tirelire = tirelire + 5
            // donc C# utilise notre operator + tout seul
            tirelire += 5;
            Console.WriteLine($"Après le += : {tirelire.Montant} EUR");

            // consigne 8
            // 30,50 - 100 => pas assez => throw => on saute direct dans le catch
            tirelire = tirelire - 100;
            Console.WriteLine("on arrive jamais ici");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERREUR : {ex.Message}");
        }
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe Tirelire

    // consigne 1
    internal class Tirelire
    {
        public string Proprietaire { get; set; }

        // private set => comme le Solde dans Bank
        // de l'extérieur on peut juste lire le montant
        public decimal Montant { get; private set; }

        // consigne 2
        public static Tirelire operator +(Tirelire tirelire, decimal somme)
        {
            // même vérification que Depot dans Bank
            if (somme <= 0)
            {
                throw new Exception("Le montant doit être supérieur à 0");
            }

            // on est DANS la classe => on a le droit de donner une valeur à Montant
            return new Tirelire { Proprietaire = tirelire.Proprietaire, Montant = tirelire.Montant + somme };
        }

        // consigne 3
        public static Tirelire operator -(Tirelire tirelire, decimal somme)
        {
            if (somme <= 0)
            {
                throw new Exception("Le montant doit être supérieur à 0");
            }

            // pas dans un else car le throw arrête le code
            if (tirelire.Montant - somme < 0)
            {
                throw new Exception("Pas assez d'argent dans la tirelire");
            }

            return new Tirelire { Proprietaire = tirelire.Proprietaire, Montant = tirelire.Montant - somme };
        }
    }
}
