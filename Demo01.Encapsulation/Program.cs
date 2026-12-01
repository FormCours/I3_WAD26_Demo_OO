using Demo01.Encapsulation.Steps;

Public.Executer();
Continuer();

Private.Executer();
Continuer();

Internal.Executer();
Continuer();

Protected.Executer();


static void Continuer()
{
    Console.WriteLine();
    Console.WriteLine("voulez-vous continuer ?");
    Console.ReadKey();
    Console.Clear();
}
