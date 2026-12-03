using Microsoft.Data.Sqlite;

namespace ChasseAuxFailles;

/// <summary>
/// Accès aux comptes utilisateurs.
/// </summary>
public class DepotUtilisateur
{
    private readonly SqliteConnection _connexion;

    public DepotUtilisateur(SqliteConnection connexion)
    {
        _connexion = connexion;
    }

    // nom et motDePasse viennent des champs du formulaire de connexion.
    public bool Connexion(string nom, string motDePasse)
    {
        using var cmd = _connexion.CreateCommand();
        cmd.CommandText = "SELECT * FROM Utilisateur WHERE nom = '" + nom
                        + "' AND motDePasse = '" + motDePasse + "'";
        using var lecteur = cmd.ExecuteReader();
        return lecteur.Read();
    }
}
