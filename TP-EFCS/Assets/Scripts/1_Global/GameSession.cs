using System.Collections.Generic;
using UnityEngine;

// Session de jeu : garde les choix du joueur d'une scène à l'autre (story Q-05).

// Singleton non détruit au changement de scène Le prefab « GameSession » porte aussi la GameDatabase
// Il est placé dans la scène Title et dans la scène Arena pour la tester seule
public class GameSession : MonoBehaviour
{
    [SerializeField] private GameDatabase database;

    public static GameSession Instance { get; private set; }

    public GameDatabase Database => database;
    public MatchSetup CurrentMatch { get; private set; }
    public MatchResult LastResult { get; private set; }

    // Toupie choisie dans TopSelection, en attendant le choix du paysage (ArenaSelection)
    public TopProfile SelectedTop { get; set; }

    // Toutes les toupies jouables (remplies dans l'inspecteur de la GameDatabase)
    public List<TopProfile> GetAllTops()
    {
        return new List<TopProfile>(database.DefaultTops);
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void StartMatch(MatchSetup match)
    {
        CurrentMatch = match;
        LastResult = null;
    }

    public void StoreResult(MatchResult result)
    {
        LastResult = result;
    }
}
