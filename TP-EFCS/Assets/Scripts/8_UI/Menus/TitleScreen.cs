using UnityEngine;
using UnityEngine.UI;

// Écran titre sur la racine du canvas « Title_Canvas » de la scène Title.
public class TitleScreen : MonoBehaviour
{
    [SerializeField] private Button firstSelectedButton;

    private void Start()
    {
        firstSelectedButton.Select();
    }

    public void StartGame()
    {
        SceneLoader.Load(SceneNames.MainMenu);
    }

    public void QuitGame()
    {
        SceneLoader.QuitGame();
    }
}
