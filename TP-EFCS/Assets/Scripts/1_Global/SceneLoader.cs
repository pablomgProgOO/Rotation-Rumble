using UnityEngine;
using UnityEngine.SceneManagement;

using UnityEditor;

// Point d'entrée unique pour changer de scène ou quitter le jeu
// Suggestion de claude d'utiliser unity editor
public static class SceneLoader
{
    public static void Load(string sceneName)
    {
        // On s'assure qu'une pause ne « survit » jamais à un changement de scène.
        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene(sceneName);
    }

    public static void QuitGame()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}
