// ===================================================================================
//  EXO 10 — Le total des soldes positifs avec decimal + Courant
//  Exercices · Surcharge d'opérateurs
// ===================================================================================
//
//  🎯 OBJECTIF
//     Reprendre le vrai Courant du projet Bank et lui ajouter un + pour calculer
//     le total de plusieurs comptes dans une boucle, sans compter les soldes négatifs.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Surcharge d'opérateurs »
//     Exo 09 : l'erreur de   compte1 + compte2 + compte3
//     Ton projet Bank : Entities/Courant.cs
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Reprends ta classe   Courant   du projet Bank (copier-coller) :
//        Numero, Solde (private set), LigneCredit, Depot() et Retrait().
//     2. Surcharge l'opérateur   +   : il reçoit un   decimal   puis un   Courant   et renvoie un   decimal   :
//        le decimal + le solde du compte.
//        MAIS si le solde du compte est négatif, on ne l'ajoute pas (on renvoie le decimal tel quel).
//     3. Mets tout ton code dans un   try / catch   qui affiche   ERREUR :   suivi du message.
//     4. Crée 3 comptes avec   LigneCredit = -1000   :
//           compte1 (BE01) => Depot de 500
//           compte2 (BE02) => Depot de 200
//           compte3 (BE03) => Retrait de 300   (son solde devient négatif)
//     5. Mets les 3 comptes dans une   List<Courant>   et affiche le numéro et le solde de chacun avec un foreach.
//     6. Crée   decimal total = 0;   puis avec un foreach :   total = total + compte;
//        Affiche le total.
//     7. Remplace   total = total + compte;   par   total += compte;   : ça marche aussi ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 10 - Le total des soldes positifs avec decimal + Courant
//     │ BE01 : 500 EUR
//     │ BE02 : 200 EUR
//     │ BE03 : -300 EUR
//     │ Total des soldes positifs : 700 EUR
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Le decimal est à GAUCHE du + dans   total + compte   => c'est lui le premier paramètre.
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Exo10;

Console.WriteLine("EXO 10 - Le total des soldes positifs avec decimal + Courant");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

