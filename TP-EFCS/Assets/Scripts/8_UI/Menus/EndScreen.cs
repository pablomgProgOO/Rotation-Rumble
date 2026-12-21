using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Scène de fin: affiche le gagnant et le score en rondes, puis propose de rejouer
// de retourner au menu ou de quitter. Sur la racine du canvas « End_Canvas » de la scène End

// Le résultat vient de GameSession (enregistré par la BattleManager à la fin du combat)
public class EndScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private Button firstSelectedButton;

    [Header("Couleurs")]
    [SerializeField] private Color winColor = new Color(0.25f, 0.65f, 1f);
    [SerializeField] private Color loseColor = new Color(1f, 0.3f, 0.3f);
    [SerializeField] private Color drawColor = Color.white;

    [Header("Sons")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip winSound;
    [SerializeField] private AudioClip loseSound;
    [SerializeField] private AudioClip drawSound;

    private void Start()
    {
        ShowResult();
        firstSelectedButton.Select();
    }

    private void ShowResult()
    {
        // Suggesiton de claude Scène testée seule (sans combat avant) : aucun résultat à afficher.
        if (GameSession.Instance == null || GameSession.Instance.LastResult == null)
        {
            resultText.text = "FIN DU COMBAT";
            scoreText.text = "-";
            return;
        }

        MatchResult result = GameSession.Instance.LastResult;
        switch (result.Outcome)
        {
            case BattleOutcome.PlayerWin:
                resultText.text = "VICTOIRE !";
                resultText.color = winColor;
                PlaySound(winSound);
                break;
            case BattleOutcome.AiWin:
                resultText.text = "DÉFAITE";
                resultText.color = loseColor;
                PlaySound(loseSound);
                break;
            default:
                resultText.text = "ÉGALITÉ";
                resultText.color = drawColor;
                PlaySound(drawSound);
                break;
        }

        scoreText.text = result.PlayerRoundWins + "  -  " + result.AiRoundWins;
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }

    // Rejoue le même combat les choix du joueur sont encore dans GameSession.
    public void Replay()
    {
        SceneLoader.Load(SceneNames.Arena);
    }

    public void GoToMainMenu()
    {
        SceneLoader.Load(SceneNames.MainMenu);
    }

    public void QuitGame()
    {
        SceneLoader.QuitGame();
    }
}
