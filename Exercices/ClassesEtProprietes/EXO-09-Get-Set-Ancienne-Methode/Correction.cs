// ===================================================================================
//  CORRECTION — EXO 09 — get et set écrits à la main (ancienne méthode)
// ===================================================================================

namespace Classe09;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 4
        // Note = 15 => ça passe dans le set => 15 est entre 0 et 20 => ok
        Eleve eleve1 = new Eleve { Prenom = "Léa", Note = 15 };
        Console.WriteLine($"{eleve1.Prenom} a eu {eleve1.Note}/20");

        // consigne 5
        try
        {
            // le set refuse
            Eleve eleve2 = new Eleve { Prenom = "Tom", Note = 25 };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur : {ex.Message}");
        }
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe Eleve

    // consigne 1
    internal class Eleve
    {
        public string Prenom { get; set; }

        // consigne 2
        // Ancienne méthode
        // convention Csharp
        // quand une variable est private un petit underscore devant
        private int _note;

        // consigne 3
        public int Note
        {
            // get => quand on lit, il renvoie la valeur
            get
            {
                return _note;
            }
            // set => quand on écrit
            // value c'est la valeur qu'on essaie de mettre
            set
            {
                if (value < 0 || value > 20)
                {
                    throw new Exception("La note doit être entre 0 et 20");
                }
                _note = value;
            }
        }
    }
}
