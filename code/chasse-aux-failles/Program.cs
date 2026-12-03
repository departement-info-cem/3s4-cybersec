// Chasse aux failles — défi d'audit de code (rencontre 3.8).
//
// Ce petit projet contient plusieurs requêtes SQL. Certaines sont vulnérables
// à l'injection, une seule est sûre. Ton travail n'est PAS d'exécuter le
// programme, mais de le COMPILER pour laisser l'analyseur de code travailler :
//
//     dotnet build
//
// Le fichier .editorconfig active la règle CA2100 (injection SQL). Chaque
// requête à risque produira un avertissement « CA2100 » avec son fichier et
// sa ligne. Lis les notes de cours 3.8 pour le format du flag.

using ChasseAuxFailles;
using Microsoft.Data.Sqlite;

using var connexion = new SqliteConnection("Data Source=:memory:");
connexion.Open();

var notes = new DepotNote(connexion);
var utilisateurs = new DepotUtilisateur(connexion);

Console.WriteLine("Ce programme sert de terrain d'audit. Compile-le, ne l'exécute pas.");
Console.WriteLine($"Dépôts chargés : {notes.GetType().Name}, {utilisateurs.GetType().Name}");
