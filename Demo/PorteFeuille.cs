using System;
using System.Collections.Generic;
using System.Text;

namespace Demo;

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


}

internal class Monnaie
{
    public string Devise { get; set; }

    public decimal Valeur { get; set; }
}

