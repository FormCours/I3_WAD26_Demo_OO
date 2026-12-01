using Demo02.ClassesEtProprietes.Models;
using Demo02.ClassesEtProprietes.Steps;

CreerUneClasse.Executer();
Continuer();

ProprietesEtAccolades.Executer();
Continuer();

PourquoiEncapsuler.Executer();
Continuer();

ConstructeurOuMethode.Executer();
Continuer();

GetSetAncienneMethode.Executer();
Continuer();

GetSetNouvelleMethode.Executer();


static void Continuer()
{
    Console.WriteLine();
    Console.WriteLine("voulez-vous continuer ?");
    Console.ReadKey();
    Console.Clear();
}
