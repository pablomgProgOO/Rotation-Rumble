using UnityEngine;
using UnityEngine.UI;

// Jauge de superpouvoir à 3 boîtes en bas de l'écran
public class SuperGaugeView : MonoBehaviour
{
    [SerializeField] private Slider[] boxBars = new Slider[SuperGauge.BoxCount];
    [SerializeField] private GameObject[] fullIndicators = new GameObject[SuperGauge.BoxCount];

    private SuperGauge gauge;

    // La jauge est mise à jour à chaque image en lisant la valeur de la toupie du joueur.
    private void Update()
    {
        if (gauge == null) return;

        for (int i = 0; i < boxBars.Length; i++)
        {
            float fill = Mathf.Clamp01(gauge.Value - i);
            boxBars[i].value = fill;
            fullIndicators[i].SetActive(fill >= 1f);
        }
    }

    public void Bind(SuperGauge superGauge)
    {
        gauge = superGauge;
    }
}
