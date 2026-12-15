---
title:         "Examen 3 formatif"
description:   "Énoncé de l'examen 3 formatif, automne 2026"
hide_table_of_contents: false
displayed_sidebar: docs
---

Voici l'énoncé de l'examen 3 formatif de l'automne 2026. Il ne compte pas dans la note finale: il vous prépare à l'examen 3, qui suit le même format. Le matériel permis et la durée sont décrits au [cours 3.10](../01-cours/29-r3.10.md).

- [Partie 1: théorique](#partie-1-théorique) (18 points), sur papier
- [Partie 2: pratique](#partie-2-pratique) (12 points), sur ordinateur

:::tip

Faites la partie théorique sur papier, sans ordinateur, avant de consulter le [solutionnaire de la partie théorique](./e3-formatif-solutionnaire.md).

:::


## Partie 1: Théorique

### 1. Encodage, hachage et chiffrement (4 points) {#theorie-1}

**a)** Pour chacun des éléments suivants, indiquez s'il s'agit d'**encodage**, de **hachage** ou de **chiffrement**. (2 points)

| Élément | Encodage, hachage ou chiffrement? |
|--|--|
| Base64 | |
| AES | |
| bcrypt | |
| Hexadécimal | |

**b)** Pourquoi ne devrait-on pas **hacher** avec `bcrypt` un numéro d'assurance sociale que l'application doit pouvoir réafficher à l'utilisateur dans son profil? (2 points)


### 2. Hachage des mots de passe (2 points) {#theorie-2}

Vous avez proposé de passer deux semaines à migrer le stockage des mots de passe de votre application de **SHA-256 (sans sel)** vers **bcrypt**. Votre gestionnaire vous demande pourquoi l'entreprise devrait payer pour remplacer quelque chose qui « fonctionne déjà ».

Donnez **deux arguments concrets** pour le convaincre (une réponse plus élaborée que « c'est plus sécuritaire » est attendue).


### 3. Chiffrement symétrique et asymétrique (4 points) {#theorie-3}

**a)** Lorsqu'on chiffre des données sensibles avec **AES** en mode CBC, pourquoi génère-t-on un **vecteur d'initialisation (IV) aléatoire et différent** pour chaque donnée chiffrée? Quel problème apparaît si on utilise le mode ECB (ou toujours le même IV)? (2 points)

**b)** Lors d'une connexion **HTTPS**, le navigateur et le serveur combinent le chiffrement **asymétrique** (RSA) et le chiffrement **symétrique** (AES). Expliquez le rôle de chacun dans cette approche hybride, et pourquoi on n'utilise pas uniquement RSA pour toute la communication. (2 points)


### 4. Injection SQL (4 points) {#theorie-4}

Une application utilise la requête suivante pour vérifier la connexion d'un utilisateur dans la table `Comptes(id, courriel, motDePasse)`:

```csharp
cmd.CommandText = "SELECT * FROM Comptes WHERE courriel = '" + courriel + "' AND motDePasse = '" + motDePasse + "'";
```

**a)** Pour chacune des deux valeurs saisies dans le champ `courriel` (le champ `motDePasse` est laissé vide), indiquez la ou les instructions SQL réellement exécutées ainsi que leur effet. (3 points)

1. `' OR '1'='1'; --` (1,5 point)
2. `eve@exemple.ca'; DROP TABLE Comptes; --` (1,5 point)

**b)** Expliquez pourquoi l'utilisation d'une **requête paramétrée** empêche ces deux attaques. (1 point)


### 5. Ingénierie inverse (1 point) {#theorie-5}

Un collègue vous affirme: « J'ai mis notre clé AES directement dans le code C# de l'application Windows, mais personne n'a accès à notre dépôt Git, alors personne ne peut la trouver dans le fichier `.exe`, ni savoir où la base de données locale est enregistrée. »

Donnez **deux explications** qui prouvent qu'il a tort.


### 6. Exploit et correctifs (3 points) {#theorie-6}

Un attaquant a trouvé une faille d'injection SQL sur un site Web et a réussi à copier toute la table des utilisateurs de la base de données. Dans cette table, les mots de passe étaient hachés avec **MD5 sans sel**. À l'aide d'un outil en ligne, l'attaquant a retrouvé environ 40 % des mots de passe, puis il s'est connecté au panneau d'administration avec le compte d'un employé.

Pour chaque correctif proposé, indiquez s'il s'agit d'un **correctif valide** qui aurait empêché cette compromission (ou son impact sur les mots de passe), et **justifiez votre réponse**.

**a)** Remplacer la concaténation de chaînes par des requêtes paramétrées partout dans l'application Web. (1 point)

**b)** Remplacer MD5 par `bcrypt` (avec un sel aléatoire unique par utilisateur) pour hacher les mots de passe. (1 point)

**c)** Activer HTTPS sur le serveur Web. (1 point)


## Partie 2: Pratique

Fichiers nécessaires:
- [CoffreNotes.exe](https://github.com/departement-info-cem/3s4-cybersec/raw/refs/heads/main/stock/formatif3/CoffreNotes.exe) pour la question 1 (le **runtime .NET 8** doit être installé sur votre poste, déjà fait au cégep)
- [code-journal-taches.zip](https://github.com/departement-info-cem/3s4-cybersec/releases/latest/download/code-journal-taches.zip), le projet `JournalTaches`, pour la question 2

### 1. Sécurité applicative et CyberChef (6 points) {#pratique-1}

L'application **`CoffreNotes.exe`** permet d'enregistrer des notes confidentielles chiffrées dans une base de données locale. Au premier démarrage, elle crée automatiquement quelques notes d'exemple.

**a)** Décompilez et affichez le code de la classe responsable du chiffrement (`Chiffrement`). Indiquez:

- l'algorithme;
- la clé de chiffrement;
- la façon dont le vecteur d'initialisation (IV) est généré et stocké.

Joignez une capture d'écran du code décompilé. (2 points)

**b)** Lancez `CoffreNotes.exe` pour qu'elle initialise sa base de données, puis localisez le fichier de base de données SQLite. Ouvrez-le avec DataGrip ou DB Browser for SQLite et affichez le contenu de la table des notes. Joignez une capture d'écran. (1 point)

**c)** À l'aide de [CyberChef](https://gchq.github.io/CyberChef/), déchiffrez la note confidentielle de l'utilisateur `admin` trouvée dans la base de données. Indiquez le texte en clair obtenu et joignez une capture d'écran montrant votre recette CyberChef et le résultat. (2 points)

**d)** Nommez **un problème de sécurité** lié au chiffrement dans cette application et expliquez brièvement comment le corriger. (1 point)


### 2. Corriger une application vulnérable à l'injection SQL (6 points) {#pratique-2}

Le projet C# **`JournalTaches`** est une petite application console de gestion de tâches utilisant SQLite. Elle est vulnérable aux injections SQL.

**a)** Avant de modifier le code, lancez l'application originale et démontrez une attaque par injection SQL qui fonctionne (par exemple, supprimer la table ou afficher/modifier des données de façon non prévue). Indiquez exactement ce que vous avez saisi et joignez une capture d'écran prouvant l'effet de l'attaque. (1 point)

**b)** Corrigez **toutes** les failles d'injection SQL dans le fichier `DonneesAcces.cs`. Ajoutez un bref commentaire (`// Correctif ...`) à chaque endroit modifié. Vérifiez que l'application compile et que toutes ses fonctionnalités (ajouter une tâche, rechercher, afficher toutes les tâches) fonctionnent encore normalement. (3 points)

**c)** Démontrez, captures d'écran à l'appui, que votre injection de la partie **a)** ne fonctionne plus sur votre version corrigée et que l'application fonctionne toujours normalement. (1 point)

**d)** Expliquez en une ou deux phrases pourquoi les requêtes paramétrées empêchent l'injection SQL. (1 point)
