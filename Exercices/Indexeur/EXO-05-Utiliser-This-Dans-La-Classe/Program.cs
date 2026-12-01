// ===================================================================================
//  EXO 05 — Utiliser l'indexeur DANS la classe : Ajouter et Supprimer
//  Exercices · Indexeur
// ===================================================================================
//
//  🎯 OBJECTIF
//     Se servir de   this[numero]   à l'intérieur de la classe Banque pour vérifier
//     si un compte existe avant d'ajouter ou de supprimer.
//
//  📖 OÙ REGARDER
//     Bank : BankCorrection-2/Entities/Banque.cs (les méthodes Ajouter et Supprimer)
//     Exo 04 : tes classes Compte et Banque
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Reprends tes classes   Compte   et   Banque   de l'exo 04 (avec l'indexeur this[string numero]).
//     2. Modifie   Ajouter(Compte compte)   : utilise   this[compte.Numero]   pour vérifier
//        si le compte existe déjà. Si oui =>   throw new Exception("Ce numéro de compte existe déjà");
//     3. Ajoute une méthode   Supprimer(string numero)   : utilise   this[numero]   pour vérifier
//        que le compte existe. Si non =>   throw new Exception("Ce numéro de compte n'existe pas");
//        Sinon tu l'enlèves du dictionnaire.
//     4. Crée   banque, ajoute   BE01   Alice   500   et affiche le titulaire avec   banque["BE01"].
//     5. Dans un try/catch, essaie d'ajouter un AUTRE compte avec le même numéro   BE01   (Bob   300).
//        Dans le catch, affiche   Erreur :   suivi du message de l'exception.
//     6. Supprime   BE01, puis affiche   Compte BE01 supprimé
//     7. Dans un try/catch, essaie de supprimer   BE01   une deuxième fois et affiche l'erreur.
//     8. Question en commentaire : dans la classe Banque, à quoi correspond   this   ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 05 - Utiliser l'indexeur DANS la classe : Ajouter et Supprimer
//     │ Compte BE01 : Alice
//     │ Erreur : Ce numéro de compte existe déjà
//     │ Compte BE01 supprimé
//     │ Erreur : Ce numéro de compte n'existe pas
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Dehors on écrit   banque["BE01"], dedans la classe on a pas de variable banque => on écrit   this["BE01"]
//     Pour enlever d'un dictionnaire :   _comptes.Remove(numero)
//     Le message d'une exception :   catch (Exception ex)   puis   ex.Message
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Indexeur05;

Console.WriteLine("EXO 05 - Utiliser l'indexeur DANS la classe : Ajouter et Supprimer");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

