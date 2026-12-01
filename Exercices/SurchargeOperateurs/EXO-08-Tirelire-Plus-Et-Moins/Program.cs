// ===================================================================================
//  EXO 08 — Mettre et retirer de l'argent d'une Tirelire avec + et -
//  Exercices · Surcharge d'opérateurs
// ===================================================================================
//
//  🎯 OBJECTIF
//     Un opérateur qui vérifie les règles (comme le set de Solde dans Bank) et lance une exception.
//     Et découvrir que le += marche tout seul quand on a écrit le +.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Surcharge d'opérateurs »
//     Exo 03 : un opérateur avec deux types différents
//     Ton projet Bank : Entities/Courant.cs (le private set de Solde, Depot et Retrait)
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Tirelire   avec   Proprietaire   (string) et   Montant   (decimal).
//        Montant en   private set   : on ne peut pas le changer depuis Program.cs.
//     2. Surcharge l'opérateur   +   : il reçoit une Tirelire et un decimal, et renvoie une NOUVELLE Tirelire
//        avec le même propriétaire et le montant augmenté.
//        Si la somme est plus petite ou égale à 0 => throw new Exception("Le montant doit être supérieur à 0")
//     3. Surcharge l'opérateur   -   de la même façon pour retirer de l'argent.
//        Si la tirelire n'a pas assez => throw new Exception("Pas assez d'argent dans la tirelire")
//     4. Mets tout ton code dans un   try / catch   qui affiche   ERREUR :   suivi du message.
//     5. Crée   tirelire   (Proprietaire = Léa). Ajoute 20 puis 15.50, et affiche le montant.
//     6. Retire 10 et affiche le montant.
//     7. Essaie   tirelire += 5;   (tu n'as pas écrit de += !) et affiche le montant.
//     8. Retire 100 : l'exception doit s'afficher.
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 08 - Mettre et retirer de l'argent d'une Tirelire avec + et -
//     │ Tirelire de Léa : 35,50 EUR
//     │ Après le retrait : 25,50 EUR
//     │ Après le += : 30,50 EUR
//     │ ERREUR : Pas assez d'argent dans la tirelire
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Pour un decimal on met un m derrière le nombre :   15.50m
//     Dans la classe, on a le droit de toucher au private set (dans Program.cs non).
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Exo08;

Console.WriteLine("EXO 08 - Mettre et retirer de l'argent d'une Tirelire avec + et -");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

