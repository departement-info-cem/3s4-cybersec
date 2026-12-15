using Microsoft.Data.Sqlite;

namespace JournalTaches;

public static class DonneesAcces
{
    private static readonly string CheminBd = Path.Combine(AppContext.BaseDirectory, "taches.db");

    private static SqliteConnection OuvrirConnexion()
    {
        var connexion = new SqliteConnection($"Data Source={CheminBd}");
        connexion.Open();
        return connexion;
    }

    public static void InitialiserBd()
    {
        using var connexion = OuvrirConnexion();
        using var cmd = connexion.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS Taches (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                titre TEXT NOT NULL,
                statut TEXT NOT NULL
            );
            """;
        cmd.ExecuteNonQuery();

        using var check = connexion.CreateCommand();
        check.CommandText = "SELECT COUNT(*) FROM Taches;";
        long nb = (long)(check.ExecuteScalar() ?? 0L);

        if (nb == 0)
        {
            AjouterTache("Mettre à jour les serveurs Linux");
            AjouterTache("Vérifier les sauvegardes hebdomadaires");
            AjouterTache("Réviser les règles du pare-feu");
        }
    }

    public static void AjouterTache(string titre)
    {
        using var connexion = OuvrirConnexion();
        using var cmd = connexion.CreateCommand();
        cmd.CommandText = "INSERT INTO Taches (titre, statut) VALUES ('" + titre + "', 'En cours');";
        cmd.ExecuteNonQuery();
    }

    public static List<(int Id, string Titre, string Statut)> RechercherTaches(string recherche)
    {
        var resultat = new List<(int, string, string)>();
        using var connexion = OuvrirConnexion();
        using var cmd = connexion.CreateCommand();
        cmd.CommandText = "SELECT id, titre, statut FROM Taches WHERE titre LIKE '%" + recherche + "%';";

        using var lecteur = cmd.ExecuteReader();
        while (lecteur.Read())
        {
            resultat.Add((lecteur.GetInt32(0), lecteur.GetString(1), lecteur.GetString(2)));
        }

        return resultat;
    }

    public static List<(int Id, string Titre, string Statut)> ListerTaches()
    {
        var resultat = new List<(int, string, string)>();
        using var connexion = OuvrirConnexion();
        using var cmd = connexion.CreateCommand();
        cmd.CommandText = "SELECT id, titre, statut FROM Taches ORDER BY id;";

        using var lecteur = cmd.ExecuteReader();
        while (lecteur.Read())
        {
            resultat.Add((lecteur.GetInt32(0), lecteur.GetString(1), lecteur.GetString(2)));
        }

        return resultat;
    }
}
