using TMPro;
using UnityEngine;

// Interface du combat
// Le BattleManager et ses états appellent ces méthodes
public class BattleHud : MonoBehaviour
{
    [SerializeField] private TopStatusPanel playerPanel;
    [SerializeField] private TopStatusPanel aiPanel;
    [SerializeField] private SuperGaugeView playerGauge;
    [SerializeField] private TitleDropView titleDrop;
    [SerializeField] private TMP_Text roundText;
    [SerializeField] private TMP_Text centerMessage;

    private float centerMessageTimer;

    private void Update()
    {
        if (centerMessageTimer <= 0) return;

        centerMessageTimer -= Time.deltaTime;
        if (centerMessageTimer <= 0)
            centerMessage.gameObject.SetActive(false);
    }

    public void BindRound(Top playerTop, Top aiTop, int roundNumber, int roundCount)
    {
        playerPanel.Bind(playerTop);
        aiPanel.Bind(aiTop);
        playerGauge.Bind(playerTop.Gauge);
        roundText.text = "Manche " + roundNumber + "/" + roundCount;
    }

    public void SetRoundWins(int playerWins, int aiWins)
    {
        playerPanel.SetWins(playerWins);
        aiPanel.SetWins(aiWins);
    }

    public void ShowTitleDrop(string playerName, string aiName, int roundNumber)
    {
        titleDrop.Show(playerName, aiName, roundNumber);
    }

    public void HideTitleDrop()
    {
        titleDrop.Hide();
    }

    // duration : durée d'affichage en secondes.
    public void ShowCenterMessage(string message, float duration)
    {
        centerMessage.text = message;
        centerMessage.gameObject.SetActive(true);
        centerMessageTimer = duration;
    }
}
