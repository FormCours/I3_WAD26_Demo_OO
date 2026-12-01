// ===================================================================================
//  CORRECTION — EXO 06 — private set et le constructeur
// ===================================================================================

namespace Classe06;

internal static class Correction
{
    public static void Lancer()
    {
        // consigne 3
        // le matricule on le donne entre les parenthèses => constructeur
        // le nom on le donne entre les accolades => set public
        Etudiant etudiant = new Etudiant("E001") { Nom = "Léa" };
        Console.WriteLine($"Étudiant {etudiant.Matricule} : {etudiant.Nom}");

        // consigne 4
        // erreur CS0272 => le set de Matricule est private
        // donc impossible de le donner avec les accolades
        //Etudiant etudiantErreur = new Etudiant("E002") { Matricule = "E003", Nom = "Tom" };

        // consigne 5
        // erreur CS7036 => le constructeur demande un matricule
        // on est obligé de le donner
        //Etudiant etudiantErreur2 = new Etudiant { Nom = "Tom" };
    }


    // rangée DANS Correction pour pas entrer en conflit avec ta classe Etudiant

    // consigne 1
    internal class Etudiant
    {
        // tout le monde peut lire le matricule
        // mais seulement la classe peut le modifier
        public string Matricule { get; private set; }

        public string Nom { get; set; }

        // consigne 2
        // le constructeur
        // même nom que la classe et pas de type de retour
        // on est dans la classe => on a le droit d'utiliser le private set
        public Etudiant(string matricule)
        {
            Matricule = matricule;
        }
    }
}
