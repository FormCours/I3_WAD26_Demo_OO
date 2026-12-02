namespace Demo04.SurchargeOperateur.Models;

// Visual Studio souligne Monnaie en vert
// il voudrait qu'on écrive aussi Equals et GetHashCode => on verra plus tard
internal class Monnaie
{
    public string Devise { get; set; }

    public decimal Valeur { get; set; }

    // sans cet opérateur => monnaieA == monnaieB compare les références
    // est-ce que c'est le même objet en mémoire ?
    // avec => on compare ce qu'il y a dans la pièce
    public static bool operator ==(Monnaie monnaieA, Monnaie monnaieB)
    {
        // une pièce de 2 EUR et une pièce de 2 USD c'est pas pareil
        // donc on vérifie la valeur ET la devise

        // string == string => compare le texte
        // pourquoi ? car string a aussi sa surcharge de ==
        return monnaieA.Valeur == monnaieB.Valeur && monnaieA.Devise == monnaieB.Devise;
    }

    // si on écrit == C# nous oblige à écrire != aussi
    // ici on réutilise le == juste au dessus
    // pas besoin de tout réécrire
    public static bool operator !=(Monnaie monnaieA, Monnaie monnaieB)
    {
        return !(monnaieA == monnaieB);
    }
}
