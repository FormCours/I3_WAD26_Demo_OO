// See https://aka.ms/new-console-template for more information
using WAD_Oriente_objet_Demo;


// une classe a été instancier en objet
// classe ? une structure à respecté quand vous voulez crée un objet
// objet ? l'objet c'est juste sa création


// Je vous donne un plan pour construire une voiture c'est une classe
// la voiture construite devant moi c'est un objet
VoiturePublic voiture = new()
{
    Kilometrage = -500,
    Couleur = "Red"
};

voiture.InitPlaque("1 - ABC - 123");

Console.WriteLine($"plaque : {voiture.Plaque}");

// Impossible d'accéder à voiture.Plaque
// Car son get est private
// donc uniquement accèssible dans voiturePublic
//Console.WriteLine($"plaque : {voiture.Plaque}");
//voiture.AfficherPlaque();

