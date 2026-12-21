using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Sélection de la toupie (stories P-01 à P-04). Sur la racine du canvas « TopSelection_Canvas »

// Les flèches font défiler les toupies (celles de la GameDatabase). Pour chacune, on affiche
// son nom, ses 3 statistiques, son superpouvoir et son modèle 3D qui tourne sur lui-même (previewRoot)
public class TopSelectionScreen : MonoBehaviour
{
    [Header("Textes")]
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text pageText;
    [SerializeField] private TMP_Text powerNameText;
    [SerializeField] private TMP_Text powerDescriptionText;

    [Header("Statistiques (barres 0 à 1 et valeurs)")]
    [SerializeField] private Slider staminaBar;
    [SerializeField] private Slider speedBar;
    [SerializeField] private Slider weightBar;
    [SerializeField] private TMP_Text staminaValue;
    [SerializeField] private TMP_Text speedValue;
    [SerializeField] private TMP_Text weightValue;

    [Header("Aperçu 3D")]
    [SerializeField] private Transform previewRoot;
    [SerializeField] private float previewSpinSpeed = 360f;

    [SerializeField] private Button firstSelectedButton;

    private List<TopProfile> tops;
    private int index;
    private GameObject previewModel;

    private void Start()
    {
        tops = GameSession.Instance.GetAllTops();

        // On revient sur la toupie déjà choisie (ex. bouton Retour de ArenaSelection).
        int selected = tops.IndexOf(GameSession.Instance.SelectedTop);
        index = selected >= 0 ? selected : 0;

        ShowTop();
        firstSelectedButton.Select();
    }

    private void Update()
    {
        if (previewRoot != null)
            previewRoot.Rotate(Vector3.up, previewSpinSpeed * Time.deltaTime);
    }

    public void Next()
    {
        index = (index + 1) % tops.Count;
        ShowTop();
    }

    public void Previous()
    {
        index = (index - 1 + tops.Count) % tops.Count;
        ShowTop();
    }

    public void Choose()
    {
        GameSession.Instance.SelectedTop = tops[index];
        SceneLoader.Load(SceneNames.ArenaSelection);
    }

    public void Back()
    {
        SceneLoader.Load(SceneNames.MainMenu);
    }

    private void ShowTop()
    {
        TopProfile top = tops[index];

        nameText.text = top.DisplayName;
        pageText.text = (index + 1) + " / " + tops.Count;

        ShowStat(staminaBar, staminaValue, top.Stats.Stamina);
        ShowStat(speedBar, speedValue, top.Stats.Speed);
        ShowStat(weightBar, weightValue, top.Stats.Weight);

        if (top.PowerPrefab != null)
        {
            powerNameText.text = top.PowerPrefab.DisplayName;
            powerDescriptionText.text = top.PowerPrefab.Description;
        }
        else
        {
            powerNameText.text = "Aucun";
            powerDescriptionText.text = "";
        }

        ShowPreview(top);
    }

    private static void ShowStat(Slider bar, TMP_Text value, int points)
    {
        bar.value = (float)points / TopStats.MaxPerStat;
        value.text = points.ToString();
    }

    private void ShowPreview(TopProfile top)
    {
        if (previewRoot == null) return;

        if (previewModel != null)
            Destroy(previewModel);

        if (top.ModelPrefab != null)
            previewModel = Instantiate(top.ModelPrefab, previewRoot);
    }
}
