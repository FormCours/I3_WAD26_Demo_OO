// ===================================================================================
//  CORRECTION — EXO 07 — private set et une méthode qui vérifie
// ===================================================================================

namespace Classe07;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        try
        {
            // consigne 4
            Joueur joueur = new Joueur("Ninja");
            Console.WriteLine($"Pseudo : {joueur.Pseudo}");

            // consigne 5
            // pas d'accolades possibles => private set
            // on passe par la méthode de la classe
            joueur.ChangerPseudo("Samouraï");
            Console.WriteLine($"Pseudo : {joueur.Pseudo}");

            // consigne 6
            // la méthode refuse => throw => on saute direct dans le catch
            joueur.ChangerPseudo("");
            Console.WriteLine("on arrive jamais ici");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur : {ex.Message}");
        }
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe Joueur

    // consigne 1
    internal class Joueur
    {
        public string Pseudo { get; private set; }

        public Joueur(string pseudo)
        {
            Pseudo = pseudo;
        }

        // consigne 2
        // c'est la classe qui vérifie
        // comme ça le pseudo est jamais vide
        public void ChangerPseudo(string nouveauPseudo)
        {
            if (string.IsNullOrWhiteSpace(nouveauPseudo))
            {
                throw new Exception("Le pseudo est vide");
            }

            // pas dans un else car le throw arrête le code
            Pseudo = nouveauPseudo;
        }
    }
}
