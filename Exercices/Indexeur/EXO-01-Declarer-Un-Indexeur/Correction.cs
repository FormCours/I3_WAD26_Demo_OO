// ===================================================================================
//  CORRECTION — EXO 01 — Déclarer un indexeur (lecture seule)
// ===================================================================================

namespace Indexeur01;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        Playlist playlist = new Playlist();
        playlist.Ajouter("Bohemian Rhapsody");
        playlist.Ajouter("Imagine");
        playlist.Ajouter("Thriller");

        // consigne 4
        // erreur CS0122 => la liste est private
        //Console.WriteLine(playlist._chansons[0]);

        // consigne 6
        // on lit => ça passe dans le get de l'indexeur
        Console.WriteLine($"Chanson 0 : {playlist[0]}");
        Console.WriteLine($"Chanson 2 : {playlist[2]}");

        // consigne 7
        // erreur CS0200 => l'indexeur a pas de set
        // donc lecture seule, on peut pas remplacer une chanson
        //playlist[0] = "Billie Jean";
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe Playlist

    // consigne 1
    internal class Playlist
    {
        // la liste est private
        // de l'extérieur on peut pas faire playlist._chansons[0]
        private List<string> _chansons = new List<string>();

        // consigne 2
        public void Ajouter(string chanson)
        {
            _chansons.Add(chanson);
        }

        // consigne 5
        // l'indexeur
        // pas de nom => à la place le mot-clé this
        // le paramètre entre crochets [ ]
        // grâce à ça on peut écrire playlist[0] comme avec un tableau
        public string this[int position]
        {
            // get => quand on lit playlist[0]
            get
            {
                return _chansons[position];
            }
        }
    }
}
