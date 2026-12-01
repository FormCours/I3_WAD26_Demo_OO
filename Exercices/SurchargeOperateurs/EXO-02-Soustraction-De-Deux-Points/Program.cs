// ===================================================================================
//  EXO 02 — Soustraire deux Points avec -
//  Exercices · Surcharge d'opérateurs
// ===================================================================================
//
//  🎯 OBJECTIF
//     Avoir plusieurs surcharges d'opérateurs dans la même classe : le + et le -.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Surcharge d'opérateurs »
//     Exo 01 : ta classe Point avec le +
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Recrée la classe   Point   (X et Y en int) avec l'opérateur   +   de l'exo 01.
//     2. Ajoute l'opérateur   -   : il renvoie un NOUVEAU Point avec   a.X - b.X   et   a.Y - b.Y.
//     3. Crée   p1   (X = 10, Y = 8) et   p2   (X = 3, Y = 5).
//     4. Affiche le résultat de   p1 + p2   puis de   p1 - p2.
//     5. Question : est-ce que   p2 - p1   donne la même chose que   p1 - p2   ?
//        Écris ta réponse en commentaire, puis affiche   p2 - p1   pour vérifier.
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 02 - Soustraire deux Points avec -
//     │ p1 + p2 : X = 13, Y = 13
//     │ p1 - p2 : X = 7, Y = 3
//     │ p2 - p1 : X = -7, Y = -3
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Le - s'écrit exactement comme le +, seul le symbole et le calcul changent.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Exo02;

Console.WriteLine("EXO 02 - Soustraire deux Points avec -");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

