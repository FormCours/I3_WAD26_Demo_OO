namespace Demo04.SurchargeOperateur.Models;

internal class PorteFeuille
{
    public List<Monnaie> Monnaies { get; set; } = new();

    // static car c'est le nom de la classe PorteFeuille qui va appeler l'opérator
    // et non un objet
    public static PorteFeuille operator +(PorteFeuille pfA, PorteFeuille pfB)
    {
        PorteFeuille nouveauPorteFeuille = new();

        foreach (Monnaie monnaie in pfA.Monnaies)
        {
            nouveauPorteFeuille.Monnaies.Add(monnaie);
        }

        foreach (Monnaie monnaie in pfB.Monnaies)
        {
            nouveauPorteFeuille.Monnaies.Add(monnaie);
        }

        return nouveauPorteFeuille;
    }

    public static bool operator ==(PorteFeuille pfA , PorteFeuille pfB)
    {
        // montant total dans le porte feuille A
        decimal totalPfA = 0;

        // montant total dans le porte feuille B
        decimal totalPfB = 0;

        foreach (Monnaie monnaie in pfA.Monnaies)
        {
            totalPfA += monnaie.Valeur;
        }


        foreach (Monnaie monnaie in pfB.Monnaies)
        {
            totalPfB += monnaie.Valeur;
        }

        //     DECIMAL == DECIMAL C# connait
        // si les deux totaux ne sont pas égale = False
        // sinon True
        return totalPfA == totalPfB;
    }

    public static bool operator !=(PorteFeuille pfA, PorteFeuille pfB)
    {
        // montant total dans le porte feuille A
        decimal totalPfA = 0;

        // montant total dans le porte feuille B
        decimal totalPfB = 0;

        foreach (Monnaie monnaie in pfA.Monnaies)
        {
            totalPfA += monnaie.Valeur;
        }


        foreach (Monnaie monnaie in pfB.Monnaies)
        {
            totalPfB += monnaie.Valeur;
        }

        //     DECIMAL == DECIMAL C# connait
        // si les deux totaux ne sont pas égale = False
        // sinon True
        return totalPfA != totalPfB;
    }

    // ici les deux côtés du + sont pas du même type
    // à gauche un PorteFeuille, à droite une Monnaie
    // => porteFeuille + monnaie
    public static PorteFeuille operator +(PorteFeuille pf, Monnaie monnaieAAjouter)
    {
        PorteFeuille nouveauPorteFeuille = new();

        foreach (Monnaie monnaie in pf.Monnaies)
        {
            nouveauPorteFeuille.Monnaies.Add(monnaie);
        }

        nouveauPorteFeuille.Monnaies.Add(monnaieAAjouter);

        return nouveauPorteFeuille;
    }

    // porteFeuille - monnaie => on retire la pièce
    public static PorteFeuille operator -(PorteFeuille pf, Monnaie monnaieARetirer)
    {
        PorteFeuille nouveauPorteFeuille = new();

        // on retire une seule pièce
        // si j'ai deux pièces de 2 EUR, on en retire une, pas les deux
        bool dejaRetiree = false;

        foreach (Monnaie monnaie in pf.Monnaies)
        {
            // Monnaie == Monnaie => ça passe dans l'operator == de Monnaie
            // donc on compare la valeur et la devise, pas la référence
            if (monnaie == monnaieARetirer && dejaRetiree == false)
            {
                // on la met pas dans le nouveau portefeuille
                dejaRetiree = true;
            }
            else
            {
                nouveauPorteFeuille.Monnaies.Add(monnaie);
            }
        }

        // si la pièce est pas dans le portefeuille => rien ne change
        return nouveauPorteFeuille;
    }
}
