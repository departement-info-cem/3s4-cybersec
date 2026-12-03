using Microsoft.Data.Sqlite;

namespace ChasseAuxFailles;

/// <summary>
/// Accès aux notes. Plusieurs méthodes construisent leurs requêtes de façon
/// dangereuse... mais pas toutes. À toi de les trouver.
/// </summary>
public class DepotNote
{
    private readonly SqliteConnection _connexion;

    public DepotNote(SqliteConnection connexion)
    {
        _connexion = connexion;
    }

    // titre vient d'un champ de recherche rempli par l'utilisateur.
    public SqliteDataReader ChercherParTitre(string titre)
    {
        using var cmd = _connexion.CreateCommand();
        cmd.CommandText = "SELECT * FROM Note WHERE titre = '" + titre + "'";
        return cmd.ExecuteReader();
    }

    // id arrive en texte depuis l'adresse (?id=...).
    public SqliteDataReader ChercherParId(string id)
    {
        using var cmd = _connexion.CreateCommand();
        cmd.CommandText = $"SELECT * FROM Note WHERE id = {id}";
        return cmd.ExecuteReader();
    }

    // tri est le nom de colonne choisi par l'utilisateur pour l'ordre d'affichage.
    public SqliteDataReader TrierPar(string tri)
    {
        using var cmd = _connexion.CreateCommand();
        cmd.CommandText = "SELECT * FROM Note ORDER BY " + tri;
        return cmd.ExecuteReader();
    }

    // contenu vient de l'utilisateur, utilisateurId vient de la session (déjà un int).
    public void AjouterNote(string contenu, int utilisateurId)
    {
        using var cmd = _connexion.CreateCommand();
        cmd.CommandText = "INSERT INTO Note (contenu, utilisateurId) VALUES (@contenu, @utilisateurId)";
        cmd.Parameters.AddWithValue("@contenu", contenu);
        cmd.Parameters.AddWithValue("@utilisateurId", utilisateurId);
        cmd.ExecuteNonQuery();
    }
}
