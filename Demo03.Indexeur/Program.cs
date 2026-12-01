using Demo03.Indexeur.Steps;

LesCrochets.Executer();
Continuer();

DeclarerUnIndexeur.Executer();
Continuer();

SurchargeIndexeur.Executer();


static void Continuer()
{
    Console.WriteLine();
    Console.WriteLine("voulez-vous continuer ?");
    Console.ReadKey();
    Console.Clear();
}
