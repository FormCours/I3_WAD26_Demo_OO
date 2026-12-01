// ===================================================================================
//  EXO 05 — Allumer / éteindre une Lampe avec !
//  Exercices · Surcharge d'opérateurs
// ===================================================================================
//
//  🎯 OBJECTIF
//     Surcharger l'opérateur ! (le « pas ») pour inverser l'état d'un objet.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Surcharge d'opérateurs »
//     Exo 04 : un opérateur avec un seul paramètre
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Lampe   avec   Piece   (string) et   Allumee   (bool).
//     2. Ajoute une méthode   Afficher()   qui affiche   Lampe du salon : allumée
//        ou   Lampe du salon : éteinte   (selon Allumee).
//     3. Surcharge l'opérateur   !   : il renvoie une NOUVELLE Lampe, dans la même pièce,
//        mais avec   Allumee   inversé (true devient false, false devient true).
//     4. Crée   lampe   (Piece = salon, Allumee = false) et affiche-la.
//     5. Écris   lampe = !lampe;   et affiche-la. Recommence une deuxième fois.
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 05 - Allumer / éteindre une Lampe avec !
//     │ Lampe du salon : éteinte
//     │ Lampe du salon : allumée
//     │ Lampe du salon : éteinte
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Dans ton opérateur, tu peux utiliser le ! normal sur le bool :   !lampe.Allumee
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Exo05;

Console.WriteLine("EXO 05 - Allumer / éteindre une Lampe avec !");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

