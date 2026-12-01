// ===================================================================================
//  EXO 04 — Une méthode qui renvoie une valeur
//  Exercices · Classes et propriétés
// ===================================================================================
//
//  🎯 OBJECTIF
//     Une méthode de la classe qui n'affiche rien mais qui fait un calcul et renvoie le résultat.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Classes »
//     Exo 03 : une méthode qui utilise les propriétés
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Produit   avec   Nom   (string),   Prix   (decimal) et   Quantite   (int).
//     2. Ajoute une méthode public   PrixTotal()   qui RENVOIE un decimal : le prix fois la quantité.
//        Elle n'affiche rien !
//     3. Crée   pomme   (Pomme, 0.50, 3) et   pain   (Pain, 2.20, 2).
//     4. Affiche pour chaque produit la ligne comme ci-dessous en utilisant   PrixTotal().
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 04 - Une méthode qui renvoie une valeur
//     │ 3 x Pomme = 1,50 EUR
//     │ 2 x Pain = 4,40 EUR
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Le type devant le nom de la méthode c'est ce qu'elle renvoie :   public decimal PrixTotal()
//     et dedans on utilise   return.
//     Pour un decimal on met un m derrière le nombre :   0.50m
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Classe04;

Console.WriteLine("EXO 04 - Une méthode qui renvoie une valeur");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

