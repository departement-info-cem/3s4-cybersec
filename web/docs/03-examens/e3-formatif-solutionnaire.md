---
title:         "Examen 3 formatif - Solutionnaire de la partie théorique"
description:   "Réponses de la partie papier de l'examen 3 formatif, automne 2026"
hide_table_of_contents: false
displayed_sidebar: docs
---

Voici les réponses attendues pour la **partie théorique (papier)** de l'[examen 3 formatif](./e3-formatif.md). Vos réponses n'ont pas à être identiques mot pour mot: c'est l'explication qui compte.


## 1. Encodage, hachage et chiffrement

**a)**

| Élément | Réponse |
|--|--|
| Base64 | Encodage |
| AES | Chiffrement |
| bcrypt | Hachage |
| Hexadécimal | Encodage |

**b)** `bcrypt` est une fonction de **hachage**, donc **à sens unique**: il est impossible de retrouver le numéro d'assurance sociale à partir du hash pour le réafficher à l'utilisateur. Il faut plutôt utiliser du **chiffrement** (par exemple AES), qui est réversible avec la clé.


## 2. Hachage des mots de passe

Deux arguments parmi les suivants:

- **Sel aléatoire unique par utilisateur**: `bcrypt` l'intègre automatiquement. Deux utilisateurs ayant le même mot de passe obtiennent des hash différents, ce qui rend inutiles les tables précalculées (comme CrackStation).
- **Lenteur volontaire (facteur de coût)**: SHA-256 est conçu pour être très rapide (des milliards de calculs par seconde sur une carte graphique), ce qui facilite la force brute. `bcrypt` est volontairement lent et son coût peut être augmenté avec le temps.
- **Impact concret en cas de fuite de la BD**: avec SHA-256 sans sel, un attaquant qui vole la BD retrouve rapidement une grande proportion des mots de passe. Avec `bcrypt`, la force brute devient impraticable à grande échelle.

Une réponse vague comme « c'est plus sécuritaire », sans explication, n'est pas suffisante.


## 3. Chiffrement symétrique et asymétrique

**a)**
- **Rôle de l'IV aléatoire**: il garantit que deux textes clairs identiques, chiffrés avec la même clé, produisent des textes chiffrés différents.
- **Problème du mode ECB ou d'un IV fixe**: des données identiques donnent le même résultat chiffré (deux blocs identiques en mode ECB, deux messages identiques avec un IV fixe). Des motifs deviennent visibles: on peut par exemple repérer que deux utilisateurs ont le même salaire, sans même déchiffrer la donnée.

**b)**
- **Rôle de chacun**: le chiffrement asymétrique (RSA) sert au début de la connexion (*handshake*) à échanger de façon sécurisée une clé symétrique temporaire, sans secret partagé à l'avance. Le chiffrement symétrique (AES) chiffre ensuite les données de la communication avec cette clé.
- **Pourquoi pas uniquement RSA**: le chiffrement asymétrique est beaucoup plus lent (coûteux en calcul) que le chiffrement symétrique pour de gros volumes de données.


## 4. Injection SQL

**a)**

1. `' OR '1'='1'; --`

    Requête exécutée:

    ```sql
    SELECT * FROM Comptes WHERE courriel = '' OR '1'='1'; --' AND motDePasse = ''
    ```

    Effet: la condition `'1'='1'` est toujours vraie et le reste de la requête (la vérification du mot de passe) est mis en commentaire par `--`. La requête retourne tous les comptes, ce qui permet de **contourner l'authentification** sans connaître de mot de passe.

2. `eve@exemple.ca'; DROP TABLE Comptes; --`

    Requêtes exécutées:

    ```sql
    SELECT * FROM Comptes WHERE courriel = 'eve@exemple.ca';
    DROP TABLE Comptes; --' AND motDePasse = ''
    ```

    Effet: une deuxième instruction SQL est exécutée et **supprime complètement la table `Comptes`**. Toutes les données des utilisateurs sont perdues.

**b)** Avec une requête paramétrée, la structure de la requête SQL est séparée des valeurs. Les entrées de l'utilisateur sont traitées uniquement comme des **données**, jamais comme du **code SQL**: les apostrophes, les `;` et les `--` n'ont aucun effet sur la requête.


## 5. Ingénierie inverse

- **La clé est lisible dans le `.exe`**: une application C# se décompile facilement avec un outil comme dotPeek ou ILSpy. On retrouve un code très proche de l'original, avec la clé AES en clair. Pas besoin d'avoir accès au dépôt Git.
- **L'emplacement de la BD est observable**: System Informer ou Process Monitor montre les fichiers ouverts par l'application pendant son exécution. Le chemin de la BD se trouve aussi dans le code décompilé.


## 6. Exploit et correctifs

**a) Valide.** Les requêtes paramétrées éliminent la faille d'injection SQL. L'attaquant n'aurait donc pas pu copier la table des utilisateurs au départ.

**b) Valide pour protéger les mots de passe.** Même si la BD fuitait, `bcrypt` (sel aléatoire et lenteur) empêcherait l'attaquant de retrouver les mots de passe avec un outil en ligne, puis de se connecter au panneau d'administration. Par contre, ce correctif n'empêche pas la fuite de la BD elle-même: « partiellement valide » est aussi accepté si vous apportez cette précision.

**c) Invalide.** HTTPS protège uniquement les données en transit entre le navigateur et le serveur. Il n'empêche ni l'injection SQL dans l'application, ni le craquage des hash MD5 de la BD.
