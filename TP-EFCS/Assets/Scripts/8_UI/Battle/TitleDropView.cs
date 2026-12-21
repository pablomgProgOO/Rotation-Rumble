using TMPro;
using UnityEngine;

// Écran « VS » avant chaque ronde
// L'animation d'entrée est faite par un Animator sur le panneau : son état par défaut se joue à chaque activation
public class TitleDropView : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text playerNameText;
    [SerializeField] private TMP_Text aiNameText;
    [SerializeField] private TMP_Text roundText;

    public void Show(string playerName, string aiName, int roundNumber)
    {
        playerNameText.text = playerName;
        aiNameText.text = aiName;
        roundText.text = "Manche " + roundNumber;
        panel.SetActive(true);
    }

    public void Hide()
    {
        panel.SetActive(false);
    }
}
