// ===================================================================================
//  EXO 04 — Un indexeur sur un dictionnaire : la banque
//  Exercices · Indexeur
// ===================================================================================
//
//  🎯 OBJECTIF
//     Ranger des comptes dans un Dictionary private et les retrouver avec banque["numéro"].
//
//  📖 OÙ REGARDER
//     Démo : Demo03.Indexeur/Models/Garage.cs (l'indexeur this[string plaque])
//     Bank : BankCorrection-2/Entities/Banque.cs (l'indexeur this[string key])
//     Exo 03 : l'indexeur qui renvoie null quand il trouve rien
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Compte   avec   Numero   (string),   Titulaire   (string) et   Solde   (decimal).
//     2. Crée une classe   Banque   avec un   Dictionary<string, Compte>   private.
//        La clé du dictionnaire, c'est le numéro du compte.
//     3. Dans Banque, ajoute une méthode   Ajouter(Compte compte)   qui range le compte
//        dans le dictionnaire avec son numéro comme clé.
//     4. Dans Banque, ajoute un indexeur   this[string numero]   avec SEULEMENT un get :
//        si le numéro existe dans le dictionnaire, il renvoie le compte, sinon il renvoie   null.
//     5. Crée   banque   et ajoute 2 comptes :
//           BE01   Alice   500
//           BE02   Bob     1200
//     6. Affiche les deux comptes en utilisant   banque["BE01"]   et   banque["BE02"].
//     7. Cherche   banque["BE99"]   : si le compte est   null, affiche   Compte introuvable : BE99
//     8. Question en commentaire : pourquoi on fait pas directement   banque._comptes["BE01"]   ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 04 - Un indexeur sur un dictionnaire : la banque
//     │ Compte BE01 : Alice - 500 €
//     │ Compte BE02 : Bob - 1200 €
//     │ Compte introuvable : BE99
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Pour savoir si une clé existe dans un dictionnaire :   _comptes.ContainsKey(numero)
//     Pour ajouter dans un dictionnaire :   _comptes.Add(cle, valeur)
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Indexeur04;

Console.WriteLine("EXO 04 - Un indexeur sur un dictionnaire : la banque");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

