// ===================================================================================
//  EXO 01 — Additionner deux Points avec +
//  Exercices · Surcharge d'opérateurs
// ===================================================================================
//
//  🎯 OBJECTIF
//     Écrire ta toute première surcharge d'opérateur : apprendre à C# ce que veut dire
//     p1 + p2 quand p1 et p2 sont des objets.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Surcharge d'opérateurs »
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Point   (clic droit sur le projet > Ajouter > Classe)
//        avec deux propriétés int :   X   et   Y.
//     2. Dans Point, surcharge l'opérateur   +   : il reçoit deux Point et renvoie un NOUVEAU Point
//        avec   X = a.X + b.X   et   Y = a.Y + b.Y.
//     3. Ici dans Program.cs, crée   p1   (X = 1, Y = 2) et   p2   (X = 3, Y = 4) avec les accolades { }.
//     4. Écris   Point p3 = p1 + p2;   puis affiche   p3 : X = ..., Y = ...
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 01 - Additionner deux Points avec +
//     │ p3 : X = 4, Y = 6
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Une surcharge d'opérateur c'est une méthode   public static.
//     À la place du nom on écrit le mot-clé   operator   suivi du symbole :
//        public static Point operator +(Point a, Point b)
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Exo01;

Console.WriteLine("EXO 01 - Additionner deux Points avec +");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

