// ===================================================================================
//  CORRECTION — EXO 02 — private : seulement dans la classe
// ===================================================================================

namespace Encap02;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 2
        // erreur CS0122 => Code est private
        // donc uniquement accessible dans la classe Coffre
        //Coffre coffreErreur = new Coffre { Code = "1234" };

        // consigne 5
        Coffre coffre = new Coffre();

        // on est obligé de passer par la méthode de la classe
        coffre.ChangerCode("1234");

        coffre.Ouvrir("0000");
        coffre.Ouvrir("1234");

        // consigne 6
        // erreur CS0122 => impossible de lire le code non plus
        //Console.WriteLine(coffre.Code);
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe Coffre

    // consigne 1
    internal class Coffre
    {
        // private => personne en dehors du coffre peut lire ou changer le code
        private string Code { get; set; }

        // consigne 3
        // ici on est dans la classe donc on a accès à Code
        public void ChangerCode(string code)
        {
            Code = code;
        }

        // consigne 4
        public void Ouvrir(string essai)
        {
            if (essai == Code)
            {
                Console.WriteLine("Coffre ouvert !");
            }
            else
            {
                Console.WriteLine("Mauvais code");
            }
        }
    }
}
