// ===================================================================================
//  EXO 06 — Comparer deux Voitures avec > et <
//  Exercices · Surcharge d'opérateurs
// ===================================================================================
//
//  🎯 OBJECTIF
//     Un opérateur qui ne renvoie pas un objet mais un bool.
//     Et découvrir que certains opérateurs vont toujours par deux.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Surcharge d'opérateurs »
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Voiture   avec   Marque   (string) et   Kilometrage   (int).
//     2. Surcharge l'opérateur   >   : il renvoie   true   si la première voiture a PLUS de kilomètres
//        que la deuxième.
//     3. Regarde le soulignement rouge sous ton opérateur : note le code de l'erreur en commentaire.
//        Qu'est-ce que C# te demande ?
//     4. Ajoute l'opérateur   <   (true si la première voiture a MOINS de kilomètres).
//     5. Crée   audi   (Audi, 120000) et   tesla   (Tesla, 45000).
//     6. Avec un   if   et ton opérateur   >   , affiche laquelle a le plus roulé.
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 06 - Comparer deux Voitures avec > et <
//     │ Audi a plus roulé que Tesla
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Cette fois l'opérateur renvoie un bool :   public static bool operator >(Voiture a, Voiture b)
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Exo06;

Console.WriteLine("EXO 06 - Comparer deux Voitures avec > et <");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

