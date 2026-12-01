// ===================================================================================
//  CORRECTION — EXO 02 — Un indexeur avec get ET set
// ===================================================================================

namespace Indexeur02;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 4
        Etagere etagere = new Etagere();
        etagere.Ajouter(new Livre { Titre = "Le Petit Prince", Auteur = "Saint-Exupéry" });
        etagere.Ajouter(new Livre { Titre = "Harry Potter", Auteur = "J.K. Rowling" });

        // on lit => ça passe dans le get de l'indexeur
        Console.WriteLine($"Place 0 : {etagere[0].Titre} de {etagere[0].Auteur}");
        Console.WriteLine($"Place 1 : {etagere[1].Titre} de {etagere[1].Auteur}");

        // consigne 5
        // on écrit => ça passe dans le set de l'indexeur
        // on remplace Harry Potter par Les Misérables
        etagere[1] = new Livre { Titre = "Les Misérables", Auteur = "Victor Hugo" };

        Console.WriteLine("Après le remplacement");
        Console.WriteLine($"Place 1 : {etagere[1].Titre} de {etagere[1].Auteur}");

        // consigne 6
        // ArgumentOutOfRangeException
        // pourquoi ? il y a que 2 livres (place 0 et place 1)
        // la place 5 existe pas, c'est comme avec un tableau ou une liste
        //Console.WriteLine(etagere[5].Titre);
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal class Livre
    {
        public string Titre { get; set; }
        public string Auteur { get; set; }
    }

    // consigne 2
    internal class Etagere
    {
        private List<Livre> _livres = new List<Livre>();

        public void Ajouter(Livre livre)
        {
            _livres.Add(livre);
        }

        // consigne 3
        public Livre this[int position]
        {
            // get => quand on lit etagere[0]
            get
            {
                return _livres[position];
            }
            // set => quand on écrit etagere[0] = ...
            // value c'est le livre qu'on essaie de mettre
            set
            {
                _livres[position] = value;
            }
        }
    }
}
