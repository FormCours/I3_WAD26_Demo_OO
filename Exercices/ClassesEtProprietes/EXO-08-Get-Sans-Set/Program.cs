// ===================================================================================
//  EXO 08 — Une propriété avec juste get
//  Exercices · Classes et propriétés
// ===================================================================================
//
//  🎯 OBJECTIF
//     Une propriété qu'on donne UNE seule fois dans le constructeur et qui ne change plus jamais.
//
//  📖 OÙ REGARDER
//     PDF « C# · Orienté objet (C# 14) » : la partie « Propriétés »
//     Démo : Demo02.ClassesEtProprietes/Models/VoiturePrivate.cs (le commentaire au-dessus de Plaque)
//     Exo 06 : private set et constructeur
//
//  ✏️ CONSIGNES (une par une, dans l'ordre)
//     1. Crée une classe   Livre   avec   Isbn   (string) en   { get; }   (pas de set du tout)
//        et   Titre   (string) en   { get; set; }.
//     2. Ajoute un constructeur qui reçoit l'isbn et le met dans Isbn.
//     3. Crée   livre   avec l'isbn   978-2070612758   et le titre   Le Petit Prince, puis affiche-le.
//     4. Dans la classe Livre, ajoute une méthode   ChangerIsbn(string isbn)   qui fait   Isbn = isbn;
//        Note le code de l'erreur en commentaire, puis mets la méthode en commentaire.
//     5. Question en commentaire : quelle différence entre   { get; private set; }   et   { get; }   ?
//
//  🖥️ QUAND TU LANCES, TU DOIS VOIR :
//     ┌────────────────────────────────────────────────────────────
//     │ EXO 08 - Une propriété avec juste get
//     │ Le Petit Prince (ISBN 978-2070612758)
//     └────────────────────────────────────────────────────────────
//
//  💡 INDICE
//     Sans set, il reste un seul endroit où on peut donner la valeur. Lequel ?
//
//  ▶️ POUR LANCER : clic droit sur ce projet > « Définir comme projet de démarrage », puis F5
//  ✅ CORRECTION : le fichier Correction.cs de ce projet (regarde-le seulement après avoir essayé !)
// ===================================================================================

// pour que Program.cs voie les classes du projet
using Classe08;

Console.WriteLine("EXO 08 - Une propriété avec juste get");

// ✅ CORRECTION : pour voir la correction s'exécuter, enlève les // devant la ligne ci-dessous (Ctrl+K puis Ctrl+U)
//Correction.Lancer();

// ↓↓↓ écris ton code en dessous ↓↓↓

