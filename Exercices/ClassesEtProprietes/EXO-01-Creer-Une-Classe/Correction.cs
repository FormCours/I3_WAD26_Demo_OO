// ===================================================================================
//  CORRECTION — EXO 01 — Créer une classe et construire des objets
// ===================================================================================

namespace Classe01;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        // new => on construit un chat à partir du plan
        // on dit qu'on instancie la classe
        Chat chat1 = new Chat();

        // instanciation moderne, c'est pareil en plus court
        Chat chat2 = new();

        // consigne 4
        // deux chats construits avec le même plan
        // les deux savent miauler
        chat1.Miauler();
        chat2.Miauler();

        // consigne 5
        // la classe => Chat (le plan)
        // les objets => chat1 et chat2 (les chats construits)
    }


    // la classe de la correction est rangée DANS Correction
    // comme ça elle rentre pas en conflit avec ta classe Chat à toi

    // consigne 1
    internal class Chat
    {
        // consigne 2
        // la méthode => ce que le chat sait faire
        public void Miauler()
        {
            Console.WriteLine("Miaou !");
        }
    }
}
