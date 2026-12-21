using UnityEngine;

// Finder (même principe que celui fourni au TP2) avec des corrections l'aide de claude

// Accès aux managers de la scène courante
public static class Finder
{
    private const string MANAGER_TAG = "GameManager";

    private static BattleManager battleManager;
    private static BattlePools battlePools;
    private static SfxPlayer sfxPlayer;

    public static BattleManager BattleManager
    {
        get
        {
            if (battleManager == null)
                battleManager = FindWithTag<BattleManager>(MANAGER_TAG);
            return battleManager;
        }
    }

    public static BattlePools Pools
    {
        get
        {
            if (battlePools == null)
                battlePools = FindWithTag<BattlePools>(MANAGER_TAG);
            return battlePools;
        }
    }

    public static SfxPlayer Sfx
    {
        get
        {
            if (sfxPlayer == null)
                sfxPlayer = FindWithTag<SfxPlayer>(MANAGER_TAG);
            return sfxPlayer;
        }
    }

    private static T FindWithTag<T>(string tag) where T : Component
    {
        GameObject gameObject = GameObject.FindWithTag(tag);
        if (gameObject == null) return null;
        return gameObject.GetComponent<T>();
    }
}
