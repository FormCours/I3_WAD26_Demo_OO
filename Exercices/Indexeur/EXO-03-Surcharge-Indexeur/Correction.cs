// ===================================================================================
//  CORRECTION — EXO 03 — Surcharger un indexeur : chercher par le titre
// ===================================================================================

namespace Indexeur03;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        Etagere etagere = new Etagere();
        etagere.Ajouter(new Livre { Titre = "Le Petit Prince", Auteur = "Saint-Exupéry" });
        etagere.Ajouter(new Livre { Titre = "Harry Potter", Auteur = "J.K. Rowling" });
        etagere.Ajouter(new Livre { Titre = "Les Misérables", Auteur = "Victor Hugo" });

        // consigne 4
        // un int => par la place
        Livre livre1 = etagere[0];
        Console.WriteLine($"Par la place : {livre1.Titre}");

        // consigne 5
        // un string => par le titre
        Livre livre2 = etagere["Harry Potter"];
        Console.WriteLine($"Par le titre : {livre2.Titre} a été écrit par {livre2.Auteur}");

        // consigne 6
        // pas trouvé => l'indexeur renvoie null
        Livre livre3 = etagere["Astérix"];
        if (livre3 is null)
        {
            Console.WriteLine("Livre introuvable : Astérix");
        }

        // consigne 7
        // avec le type de ce qu'on met entre les crochets
        // un int => this[int position], un string => this[string titre]
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal class Livre
    {
        public string Titre { get; set; }
        public string Auteur { get; set; }
    }

    internal class Etagere
    {
        private List<Livre> _livres = new List<Livre>();

        public void Ajouter(Livre livre)
        {
            _livres.Add(livre);
        }

        // par la place
        public Livre this[int position]
        {
            get
            {
                return _livres[position];
            }
            set
            {
                _livres[position] = value;
            }
        }

        // consigne 2
        // la surcharge
        // même mot-clé this mais cette fois un string entre crochets
        // pas de set => lecture seule
        public Livre this[string titre]
        {
            get
            {
                foreach (Livre livre in _livres)
                {
                    if (livre.Titre == titre)
                    {
                        return livre;
                    }
                }
                // pas trouvé
                return null;
            }
        }
    }
}
