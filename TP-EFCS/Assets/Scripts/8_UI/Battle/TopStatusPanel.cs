using TMPro;
using UnityEngine;
using UnityEngine.UI;
// Suggestion de claude, les win pips
// winPips : un GameObject par manche gagnable (ex. 2 étoiles), activé quand la manche est gagnée.
public class TopStatusPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private Slider staminaBar;
    [SerializeField] private GameObject[] winPips;

    private TopStamina stamina;

    // La barre est mise à jour à chaque image en lisant la stamina de la toupie.
    private void Update()
    {
        if (stamina != null)
            staminaBar.value = stamina.Ratio;
    }

    public void Bind(Top top)
    {
        stamina = top.Stamina;
        nameText.text = top.DisplayName;
        staminaBar.value = stamina.Ratio;
    }

    public void SetWins(int wins)
    {
        for (int i = 0; i < winPips.Length; i++)
            winPips[i].SetActive(i < wins);
    }
}
