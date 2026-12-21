using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Sélection du paysage Sur la racine du canvas « ArenaSelection_Canvas ».

// Les flèches font défiler les paysages : le ciel de la scène change aussitôt pour montrer celui du paysage,
// avec le nom et le boost (appliqué aux deux toupies) Le bouton Combattre prépare le combat dans la GameSession
// (toupie choisie contre une toupie au hasard pour l'IA) et charge la scène Arena.
// Suggeston de claude pour faciliter le setup : les boutons appellent les méthodes publiques par leur événement OnClick (assigné dans l'inspecteur).
public class ArenaSelectionScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text pageText;
    [SerializeField] private TMP_Text boostText;
    [SerializeField] private Button firstSelectedButton;

    private ArenaProfile[] arenas;
    private int index;

    private void Start()
    {
        arenas = GameSession.Instance.Database.Arenas;
        ShowArena();
        firstSelectedButton.Select();
    }

    public void Next()
    {
        index = (index + 1) % arenas.Length;
        ShowArena();
    }

    public void Previous()
    {
        index = (index - 1 + arenas.Length) % arenas.Length;
        ShowArena();
    }

    public void Fight()
    {
        GameSession session = GameSession.Instance;
        List<TopProfile> tops = session.GetAllTops();

        TopProfile playerTop = session.SelectedTop != null ? session.SelectedTop : tops[0];
        TopProfile aiTop = PickAiTop(tops, playerTop);

        session.StartMatch(new MatchSetup(playerTop, aiTop, arenas[index]));

        SceneLoader.Load(SceneNames.Arena);
    }

    public void Back()
    {
        SceneLoader.Load(SceneNames.TopSelection);
    }

    private void ShowArena()
    {
        ArenaProfile arena = arenas[index];

        nameText.text = arena.DisplayName;
        pageText.text = (index + 1) + " / " + arenas.Length;
        boostText.text = arena.BoostDescription;

        // Hors cours (HC-02) : même méthode que la BattleManager pour changer le ciel.
        if (arena.Skybox != null)
            RenderSettings.skybox = arena.Skybox;
    }

    // L'IA prend une toupie au hasard, différente de celle du joueur quand c'est possible.
    private static TopProfile PickAiTop(List<TopProfile> tops, TopProfile playerTop)
    {
        if (tops.Count == 1)
            return tops[0];

        TopProfile aiTop = playerTop;
        while (aiTop == playerTop)
            aiTop = tops[Random.Range(0, tops.Count)];

        return aiTop;
    }
}
