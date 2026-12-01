# Exercices — Surcharge d'opérateurs

Exercices sur la surcharge d'opérateurs du PDF « C# · Orienté objet (C# 14) ».
On reste sur ce qu'on a vu dans les démos et dans le projet Bank : classes, propriétés, `private set`, `throw`, `List`, `foreach`.

## Comment travailler

- **Un exercice = un projet console.** Fais-les dans l'ordre : chaque exercice ajoute UNE petite marche.
- **Pour lancer un exercice** : clic droit sur son projet > *Définir comme projet de démarrage*, puis **F5**.
- **L'énoncé est en haut de `Program.cs`** : objectif, où regarder, consignes, et ce que tu dois voir à l'écran.
- **Tes classes** : crée-les dans le projet avec clic droit sur le projet > *Ajouter* > *Classe*.
- **Tu écris ton code de test sous la ligne** `// ↓↓↓ écris ton code en dessous ↓↓↓`.
- **Quand on te demande une réponse** : écris-la en commentaire (`//`).
- **Quand on te demande de PROVOQUER UNE ERREUR** :
  1. écris la ligne ;
  2. passe la souris sur le soulignement rouge et note le code de l'erreur (`CSxxxx`) en commentaire ;
  3. mets la ligne en commentaire (**Ctrl+K puis Ctrl+C**) pour que le programme compile et tourne.
- **La correction** est dans `Correction.cs`, dans chaque projet. Regarde-la seulement après avoir essayé.
- **Pour lancer la correction** : dans `Program.cs`, enlève les `//` devant la ligne `//Correction.Lancer();`
  (sélectionne la ligne puis **Ctrl+K puis Ctrl+U**) et lance avec **F5**. Remets-la en commentaire (**Ctrl+K puis Ctrl+C**) pour retravailler ton code seul.

## Les exercices

| N° | Exercice | Opérateur | Ce qu'on apprend |
|---|---|---|---|
| 01 | Additionner deux Points | `+` | la première surcharge : `public static ... operator +` |
| 02 | Soustraire deux Points | `+` `-` | plusieurs opérateurs dans la même classe |
| 03 | Multiplier un Point par un nombre | `*` | deux types différents, l'ordre des paramètres compte |
| 04 | Augmenter un Score | `++` `--` | un opérateur avec un seul paramètre |
| 05 | Allumer / éteindre une Lampe | `!` | inverser l'état d'un objet |
| 06 | Comparer deux Voitures | `>` `<` | renvoyer un bool, les opérateurs qui vont par deux |
| 07 | Deux Voitures égales | `==` `!=` | décider nous-mêmes quand deux objets sont égaux |
| 08 | Tirelire | `+` `-` | vérifier les règles avec `throw`, le `+=` qui marche tout seul |
| 09 | Additionner deux comptes Courant | `+` | renvoyer un decimal au lieu d'un objet |
| 10 | Total des soldes positifs | `decimal + Courant` | le vrai Courant de Bank, le total dans un `foreach` |
