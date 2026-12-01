// ===================================================================================
//  CORRECTION — EXO 05 — Utiliser l'indexeur DANS la classe : Ajouter et Supprimer
// ===================================================================================

namespace Indexeur05;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 4
        Banque banque = new Banque();
        banque.Ajouter(new Compte { Numero = "BE01", Titulaire = "Alice", Solde = 500 });
        Console.WriteLine($"Compte BE01 : {banque["BE01"].Titulaire}");

        // consigne 5
        // même numéro => Ajouter lance l'exception
        try
        {
            banque.Ajouter(new Compte { Numero = "BE01", Titulaire = "Bob", Solde = 300 });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur : {ex.Message}");
        }

        // consigne 6
        banque.Supprimer("BE01");
        Console.WriteLine("Compte BE01 supprimé");

        // consigne 7
        // il existe plus => Supprimer lance l'exception
        try
        {
            banque.Supprimer("BE01");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur : {ex.Message}");
        }

        // consigne 8
        // this c'est l'objet actuel => une Banque
        // donc this["BE01"] dans la classe c'est comme banque["BE01"] dehors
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
        private Dictionary<string, Compte> _comptes = new Dictionary<string, Compte>();

        public Compte this[string numero]
        {
            get
            {
                if (_comptes.ContainsKey(numero))
                {
                    return _comptes[numero];
                }
                return null;
            }
        }

        // consigne 2
        public void Ajouter(Compte compte)
        {
            // on est dans la classe => pas de variable banque
            // on passe par this = la banque actuelle
            Compte compteExistant = this[compte.Numero];

            if (compteExistant is not null)
            {
                throw new Exception("Ce numéro de compte existe déjà");
            }

            // pas dans un else car le throw arrête le code
            _comptes.Add(compte.Numero, compte);
        }

        // consigne 3
        public void Supprimer(string numero)
        {
            Compte compteExistant = this[numero];

            if (compteExistant is null)
            {
                throw new Exception("Ce numéro de compte n'existe pas");
            }

            _comptes.Remove(numero);
        }
    }
}
