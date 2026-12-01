// ===================================================================================
//  EXO 09 — Additionner deux comptes Courant avec +
//  Exercices · Surcharge d'opérateurs
// ===================================================================================
//
//  🎯 OBJECTIF
//     Un + qui reçoit deux objets mais qui renvoie un nombre (un decimal), pas un objet.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Surcharge d'opérateurs »
//     Ton projet Bank : Entities/Courant.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Courant   avec   Numero   (string) et   Solde   (decimal).
//        Ici on met Solde en simple { get; set; } pour aller plus vite (on reprend le vrai Courant à l'exo 10).
//     2. Surcharge l'opérateur   +   : il reçoit deux Courant et renvoie un   decimal   : la somme des deux soldes.
//     3. Crée   compte1   (BE01, 1500) et   compte2   (BE02, 250).
//     4. Affiche   Total des deux comptes :   suivi de   compte1 + compte2.
//     5. Question en commentaire : pourquoi ça n'aurait pas de sens de renvoyer un Courant ici ?
//     6. Crée   compte3   (BE03, 100) et essaie   compte1 + compte2 + compte3.
//        Note le code de l'erreur en commentaire, puis mets la ligne en commentaire (Ctrl+K puis Ctrl+C).
//        Pourquoi ça ne marche pas ? (on règle ça à l'exo 10)
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 09 - Additionner deux comptes Courant avec +
//     │ Total des deux comptes : 1750 EUR
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Le type devant   operator   c'est le type de ce qu'on renvoie :   public static decimal operator +(...)
//     Pour la consigne 6 : C# calcule de gauche à droite. Que donne   compte1 + compte2   ? Et ensuite ?
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Exo09;

Console.WriteLine("EXO 09 - Additionner deux comptes Courant avec +");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

