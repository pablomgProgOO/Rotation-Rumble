using UnityEngine;
using UnityEngine.UI;

// Tutoriel  un écran avec les commandes (clavier/souris et manette) et les règles du combat.
public class TutorialScreen : MonoBehaviour
{
    [SerializeField] private Button firstSelectedButton;

    private void Start()
    {
        firstSelectedButton.Select();
    }

    public void Back()
    {
        SceneLoader.Load(SceneNames.MainMenu);
    }
}
