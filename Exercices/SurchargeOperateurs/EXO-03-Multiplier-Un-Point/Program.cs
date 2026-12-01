// ===================================================================================
//  EXO 03 — Multiplier un Point par un nombre avec *
//  Exercices · Surcharge d'opérateurs
// ===================================================================================
//
//  🎯 OBJECTIF
//     Faire un opérateur avec deux types différents : un Point et un int.
//     Et comprendre que l'ordre des paramètres compte.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Surcharge d'opérateurs »
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Recrée la classe   Point   (X et Y en int).
//     2. Surcharge l'opérateur   *   : il reçoit un   Point   puis un   int   et renvoie un NOUVEAU Point
//        avec X et Y multipliés par ce nombre.
//     3. Crée   p   (X = 2, Y = 3) et affiche le résultat de   p * 4.
//     4. Essaie maintenant d'écrire   4 * p   (le nombre en premier).
//        Passe la souris sur le soulignement rouge et note le code de l'erreur en commentaire.
//     5. Ajoute une DEUXIÈME surcharge de   *   qui reçoit d'abord le   int   puis le   Point.
//        Maintenant   4 * p   marche : affiche son résultat.
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 03 - Multiplier un Point par un nombre avec *
//     │ p * 4 : X = 8, Y = 12
//     │ 4 * p : X = 8, Y = 12
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Le premier paramètre c'est ce qui est à GAUCHE du symbole, le deuxième ce qui est à DROITE.
//     Pour la deuxième surcharge, pas besoin de refaire le calcul : tu peux réutiliser la première.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Exo03;

Console.WriteLine("EXO 03 - Multiplier un Point par un nombre avec *");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

