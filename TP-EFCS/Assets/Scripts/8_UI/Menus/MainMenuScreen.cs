using UnityEngine;
using UnityEngine.UI;

// Menu principal Sur la racine du canvas « MainMenu_Canvas » de la scène MainMenu.
public class MainMenuScreen : MonoBehaviour
{
    [SerializeField] private Button firstSelectedButton;

    private void Start()
    {
        firstSelectedButton.Select();
    }

    public void Play()
    {
        // Choix de la toupie, puis du paysage, puis combat.
        SceneLoader.Load(SceneNames.TopSelection);
    }

    public void OpenTutorial()
    {
        SceneLoader.Load(SceneNames.Tutorial);
    }

    public void QuitGame()
    {
        SceneLoader.QuitGame();
    }
}
