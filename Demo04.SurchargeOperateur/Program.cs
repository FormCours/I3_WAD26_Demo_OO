using Demo04.SurchargeOperateur.Steps;

AdditionnerDeuxPorteFeuilles.Executer();
Continuer();

ComparerDeuxPorteFeuilles.Executer();
Continuer();

ComparerLesReferences.Executer();
Continuer();

ComparerDeuxMonnaies.Executer();
Continuer();

AjouterUneMonnaie.Executer();
Continuer();

RetirerUneMonnaie.Executer();


static void Continuer()
{
    Console.WriteLine();
    Console.WriteLine("voulez-vous continuer ?");
    Console.ReadKey();
    Console.Clear();
}
