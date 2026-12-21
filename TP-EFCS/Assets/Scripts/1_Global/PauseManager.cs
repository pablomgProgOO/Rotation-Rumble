using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Gestion de la pause

// Time.timeScale = 0 fige la physique, les animations et les minuteries. AudioListener.pause coupe le son.
public class PauseManager : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private Button firstSelectedButton;

    private InputAction pauseAction;

    public static bool IsPaused { get; private set; }

    private void Start()
    {
        pauseAction = InputSystem.actions.FindAction("Battle/Pause");
        SetPaused(false);
    }

    private void Update()
    {
        if (pauseAction.WasPressedThisFrame())
            SetPaused(!IsPaused);
    }

    private void OnDestroy()
    {
        IsPaused = false;
    }

    // Boutons du menu Pause (assignés dans l'inspecteur, événement OnClick).
    public void Resume()
    {
        SetPaused(false);
    }

    public void GoToMainMenu()
    {
        SceneLoader.Load(SceneNames.MainMenu);
    }

    public void QuitGame()
    {
        SceneLoader.QuitGame();
    }

    private void SetPaused(bool paused)
    {
        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
        AudioListener.pause = paused;
        pauseMenu.SetActive(paused);

        // Sélectionne le premier bouton pour pouvoir naviguer à la manette
        if (paused)
            firstSelectedButton.Select();
    }
}
