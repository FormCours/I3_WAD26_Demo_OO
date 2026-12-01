// ===================================================================================
//  CORRECTION — EXO 04 — protected : la classe et ses enfants
// ===================================================================================

namespace Encap04;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 2
        // erreur CS0122 => Nom est protected
        // ici on est pas dans Animal et on est pas un enfant
        //Animal animalErreur = new Animal { Nom = "Rex" };

        // consigne 6
        // Chien est un enfant d'Animal
        // c'est lui qui a le droit de changer le nom
        Chien chien = new Chien();
        chien.Baptiser("Rex");

        // Presenter vient d'Animal
        // Chien l'a récupérée car c'est un enfant
        chien.Presenter();
        chien.Aboyer();
    }


    // rangées DANS Correction pour pas entrer en conflit avec tes classes

    // consigne 1
    internal class Animal
    {
        // protected => accessible dans Animal et dans ses enfants
        protected string Nom { get; set; }

        public void Presenter()
        {
            Console.WriteLine($"Je m'appelle {Nom}");
        }
    }

    // consigne 3
    // Chien : Animal => Chien hérite d'Animal
    // Chien est un enfant d'Animal
    internal class Chien : Animal
    {
        // consigne 4
        // oui ça marche
        // pourquoi ? car Chien est un enfant d'Animal et Nom est protected
        public void Baptiser(string nom)
        {
            Nom = nom;
        }

        // consigne 5
        public void Aboyer()
        {
            Console.WriteLine($"{Nom} fait wouf !");
        }
    }
}
