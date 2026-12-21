using UnityEngine;

// Catalogue de tout le contenu du jeu, rempli dans l'inspecteur
// Composant placé sur le prefab GameSession (donc disponible dans toutes les scènes)
public class GameDatabase : MonoBehaviour
{
    [SerializeField] private TopProfile[] defaultTops;
    [SerializeField] private ArenaProfile[] arenas;

    public TopProfile[] DefaultTops => defaultTops;
    public ArenaProfile[] Arenas => arenas;

    // Avertit dans la console si une toupie de base n'a pas exactement 20 points.
    private void OnValidate()
    {
        if (defaultTops == null) return;

        foreach (TopProfile top in defaultTops)
        {
            if (top.Stats.Total != TopStats.TotalPoints)
                Debug.LogWarning($"{top.DisplayName} : {top.Stats.Total} points au lieu de {TopStats.TotalPoints}.", this);
        }
    }
}
