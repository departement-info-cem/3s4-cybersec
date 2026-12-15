namespace JournalTaches;

class Program
{
    static void Main()
    {
        DonneesAcces.InitialiserBd();
        Console.WriteLine("=== JournalTaches ===");

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1. Ajouter une tâche");
            Console.WriteLine("2. Rechercher une tâche par titre");
            Console.WriteLine("3. Afficher toutes les tâches");
            Console.WriteLine("4. Quitter");
            Console.Write("Votre choix : ");
            string? choix = Console.ReadLine()?.Trim();

            try
            {
                if (choix == "1")
                {
                    Console.Write("Titre de la tâche : ");
                    string titre = Console.ReadLine() ?? "";
                    DonneesAcces.AjouterTache(titre);
                    Console.WriteLine("Tâche ajoutée.");
                }
                else if (choix == "2")
                {
                    Console.Write("Mot-clé à rechercher : ");
                    string recherche = Console.ReadLine() ?? "";
                    Afficher(DonneesAcces.RechercherTaches(recherche));
                }
                else if (choix == "3")
                {
                    Afficher(DonneesAcces.ListerTaches());
                }
                else if (choix == "4")
                {
                    break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur : {ex.Message}");
            }
        }
    }

    static void Afficher(List<(int Id, string Titre, string Statut)> taches)
    {
        if (taches.Count == 0)
        {
            Console.WriteLine("Aucune tâche trouvée.");
            return;
        }

        foreach (var t in taches)
        {
            Console.WriteLine($"[{t.Id}] {t.Titre} ({t.Statut})");
        }
    }
}
