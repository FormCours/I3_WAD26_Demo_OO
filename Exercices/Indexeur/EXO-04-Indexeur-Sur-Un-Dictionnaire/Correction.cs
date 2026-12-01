// ===================================================================================
//  CORRECTION — EXO 04 — Un indexeur sur un dictionnaire : la banque
// ===================================================================================

namespace Indexeur04;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 5
        Banque banque = new Banque();
        banque.Ajouter(new Compte { Numero = "BE01", Titulaire = "Alice", Solde = 500 });
        banque.Ajouter(new Compte { Numero = "BE02", Titulaire = "Bob", Solde = 1200 });

        // consigne 6
        // un string entre les crochets => ça passe dans le get de l'indexeur
        Compte compte1 = banque["BE01"];
        Console.WriteLine($"Compte {compte1.Numero} : {compte1.Titulaire} - {compte1.Solde} €");

        Compte compte2 = banque["BE02"];
        Console.WriteLine($"Compte {compte2.Numero} : {compte2.Titulaire} - {compte2.Solde} €");

        // consigne 7
        // le numéro existe pas => l'indexeur renvoie null
        Compte compte3 = banque["BE99"];
        if (compte3 is null)
        {
            Console.WriteLine("Compte introuvable : BE99");
        }

        // consigne 8
        // car le dictionnaire est private
        // de l'extérieur on y a pas accès => c'est l'indexeur qui fait le lien
        //Console.WriteLine(banque._comptes["BE01"].Titulaire);
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal class Compte
    {
        public string Numero { get; set; }
        public string Titulaire { get; set; }
        public decimal Solde { get; set; }
    }

    internal class Banque
    {
        // consigne 2
        // la clé => le numéro, la valeur => le compte
        private Dictionary<string, Compte> _comptes = new Dictionary<string, Compte>();

        // consigne 3
        public void Ajouter(Compte compte)
        {
            _comptes.Add(compte.Numero, compte);
        }

        // consigne 4
        // pareil que this[string plaque] dans le garage
        // mais ici pas besoin de foreach, le dictionnaire cherche pour nous avec la clé
        public Compte this[string numero]
        {
            get
            {
                if (_comptes.ContainsKey(numero))
                {
                    return _comptes[numero];
                }
                // pas trouvé
                return null;
            }
        }

        // dans Bank on l'a fait avec TryGetValue, ça marche aussi
        //_comptes.TryGetValue(numero, out Compte compte);
        //return compte;
    }
}
