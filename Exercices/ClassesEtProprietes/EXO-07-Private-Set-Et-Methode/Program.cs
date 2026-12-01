// ===================================================================================
//  EXO 07 — private set et une méthode qui vérifie
//  Exercices · Classes et propriétés
// ===================================================================================
//
//  🎯 OBJECTIF
//     Changer une propriété en private set avec une méthode de la classe,
//     et c'est la méthode qui refuse les mauvaises valeurs.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Propriétés »
//     Démo : Demo02.ClassesEtProprietes/Models/VoiturePrivate.cs (la méthode Immatriculer)
//     Exo 06 : private set et constructeur
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Joueur   avec   Pseudo   (string) en   { get; private set; }
//        et un constructeur qui reçoit le pseudo.
//     2. Ajoute une méthode public   ChangerPseudo(string nouveauPseudo).
//        Si le nouveau pseudo est vide => throw new Exception("Le pseudo est vide")
//        Sinon => on change le Pseudo.
//     3. Mets tout ton code dans un   try / catch   qui affiche   Erreur :   suivi du message.
//     4. Crée   joueur   avec le pseudo   Ninja   et affiche-le.
//     5. Change son pseudo en   Samouraï   avec ta méthode et affiche-le.
//     6. Essaie de changer son pseudo en   ""   : l'erreur doit s'afficher.
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 07 - private set et une méthode qui vérifie
//     │ Pseudo : Ninja
//     │ Pseudo : Samouraï
//     │ Erreur : Le pseudo est vide
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Pour tester si un texte est vide :   string.IsNullOrWhiteSpace(nouveauPseudo)
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Classe07;

Console.WriteLine("EXO 07 - private set et une méthode qui vérifie");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

