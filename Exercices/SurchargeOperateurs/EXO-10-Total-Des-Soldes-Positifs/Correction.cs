// ===================================================================================
//  CORRECTION — EXO 10 — Le total des soldes positifs avec decimal + Courant
// ===================================================================================

namespace Exo10;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        try
        {
            // consigne 4
            Courant compte1 = new Courant { Numero = "BE01", LigneCredit = -1000 };
            compte1.Depot(500);

            Courant compte2 = new Courant { Numero = "BE02", LigneCredit = -1000 };
            compte2.Depot(200);

            // 0 - 300 = -300 => autorisé car la ligne de crédit est à -1000
            Courant compte3 = new Courant { Numero = "BE03", LigneCredit = -1000 };
            compte3.Retrait(300);

            // consigne 5
            List<Courant> comptes = new List<Courant>();
            comptes.Add(compte1);
            comptes.Add(compte2);
            comptes.Add(compte3);

            foreach (Courant compte in comptes)
            {
                Console.WriteLine($"{compte.Numero} : {compte.Solde} EUR");
            }

            // consigne 6
            decimal total = 0;
            foreach (Courant compte in comptes)
            {
                // total + compte => decimal + Courant => notre operator +
                // tour 1 : 0 + 500   = 500
                // tour 2 : 500 + 200 = 700
                // tour 3 : 700 + (-300) => négatif donc on l'ajoute pas => 700

                // consigne 7 : total += compte; marche aussi
                // car c'est pareil que total = total + compte
                total = total + compte;
            }

            Console.WriteLine($"Total des soldes positifs : {total} EUR");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERREUR : {ex.Message}");
        }
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe Courant

    // consigne 1
    // le Courant du projet Bank (en plus court)
    internal class Courant
    {
        public string Numero { get; set; }

        public decimal Solde
        {
            get;
            private set
            {
                if (value < LigneCredit)
                {
                    throw new Exception("Le solde ne peut être en-dessous de la ligne de crédit");
                }

                field = value;
            }
        }

        public decimal LigneCredit
        {
            get;
            set
            {
                if (value > 0)
                {
                    throw new Exception("une ligne de crédit est négatif ou égale à 0");
                }

                field = value;
            }
        }

        public void Depot(decimal montant)
        {
            if (montant < 0)
            {
                throw new Exception("Le montant doit être supérieur à 0");
            }

            Solde += montant;
        }

        public void Retrait(decimal montant)
        {
            if (montant < 0)
            {
                throw new Exception($"Le montant suivant {montant} ne peux pas être strictement plus petit que 0");
            }

            if (Solde - montant < LigneCredit)
            {
                throw new Exception($"Votre retrait de {montant} dépasse votre ligne de Credit qui est de {LigneCredit}");
            }

            Solde -= montant;
        }

        // consigne 2
        // le decimal en PREMIER car dans total + compte le decimal est à gauche
        // on renvoie un decimal => le nouveau total
        public static decimal operator +(decimal total, Courant compte)
        {
            // solde négatif => on le compte pas
            // on renvoie le total tel quel
            if (compte.Solde < 0)
            {
                return total;
            }

            return total + compte.Solde;
        }
    }
}
