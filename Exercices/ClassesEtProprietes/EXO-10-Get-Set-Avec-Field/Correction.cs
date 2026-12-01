// ===================================================================================
//  CORRECTION — EXO 10 — get et set avec field (nouvelle méthode) : on met tout ensemble
// ===================================================================================

namespace Classe10;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 5
        // le code entre les parenthèses => constructeur
        // le nom et le prix entre les accolades => ça passe dans les set qui vérifient
        Produit pomme = new Produit("P001") { Nom = "Pomme", Prix = 0.50m };
        pomme.Afficher();

        // consigne 6
        try
        {
            // le set de Nom refuse
            Produit produitErreur = new Produit("P002") { Nom = "", Prix = 1 };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur : {ex.Message}");
        }

        // consigne 7
        // un autre try catch sinon on arriverait jamais ici
        try
        {
            // le set de Prix refuse
            Produit produitErreur = new Produit("P003") { Nom = "Pain", Prix = -2 };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur : {ex.Message}");
        }
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe Produit

    internal class Produit
    {
        // consigne 1
        // pas de set => uniquement dans le constructeur
        public string Code { get; }

        // consigne 2
        // Nouvelle méthode (C# 14)
        // plus besoin de créer la variable _nom
        // field c'est la variable cachée que C# crée pour nous
        public string Nom
        {
            get;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("Le nom est vide");
                }
                field = value;
            }
        }

        // consigne 3
        public decimal Prix
        {
            get;
            set
            {
                if (value < 0)
                {
                    throw new Exception("Le prix ne peut pas être négatif");
                }
                field = value;
            }
        }

        public Produit(string code)
        {
            Code = code;
        }

        // consigne 4
        public void Afficher()
        {
            Console.WriteLine($"[{Code}] {Nom} : {Prix} EUR");
        }
    }
}
