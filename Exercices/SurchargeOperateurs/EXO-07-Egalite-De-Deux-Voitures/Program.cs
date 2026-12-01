// ===================================================================================
//  EXO 07 — Deux Voitures égales avec == et !=
//  Exercices · Surcharge d'opérateurs
// ===================================================================================
//
//  🎯 OBJECTIF
//     Décider nous-mêmes quand deux objets sont « égaux ».
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Surcharge d'opérateurs »
//     Exo 06 : les opérateurs qui vont par deux
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Voiture   avec   Plaque   (string) et   Marque   (string).
//     2. Crée   v1   (1-ABC-123, Audi) et   v2   (1-ABC-123, Audi). Même plaque, même marque.
//        Écris en commentaire ce que tu penses que   v1 == v2   va donner, puis affiche-le.
//        Surpris ? Écris en commentaire pourquoi.
//     3. Surcharge l'opérateur   ==   : deux voitures sont égales si elles ont la même plaque.
//     4. Comme pour > et < , C# t'oblige à écrire aussi   !=   . Ajoute-le.
//     5. Relance :   v1 == v2   donne maintenant   True.
//     6. Crée   v3   (2-DEF-456, Audi) et affiche   v1 == v3   puis   v1 != v3.
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 07 - Deux Voitures égales avec == et !=
//     │ v1 == v2 : True
//     │ v1 == v3 : False
//     │ v1 != v3 : True
//     └────────────────────────────────────────────────────────────
//     (quand tous les opérateurs sont écrits)
//
//  💡 INDICE
//     Pour le != , pas besoin de refaire la comparaison : c'est juste le contraire du ==.
//     Visual Studio va souligner ta classe en VERT : c'est juste un avertissement, ça compile quand même.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Exo07;

Console.WriteLine("EXO 07 - Deux Voitures égales avec == et !=");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

