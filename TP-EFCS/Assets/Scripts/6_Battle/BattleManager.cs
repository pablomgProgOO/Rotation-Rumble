using UnityEngine;

public enum BattleStateId
{
    Intro,
    Countdown,
    Fight,
    RoundEnd,
    MatchEnd
}

// Machine à états du combat

// Intro     : présentation des deux toupies
// Countdown : 3, 2, 1, Go
// Fight     : combat, attend qu'une toupie tombe KO
// RoundEnd  : affiche le résultat de la ronde, puis ronde suivante ou fin du combat
// MatchEnd  : affiche le résultat final et charge la scène de fin

// Toutes les toupies du combat sont construites une seule fois au début
public class BattleManager : MonoBehaviour
{
    [Header("Toupies")]
    [SerializeField] private Top playerTopPrefab;
    [SerializeField] private Top aiTopPrefab;
    [SerializeField] private Transform topsContainer;
    [SerializeField] private Transform playerSpawnPoint;
    [SerializeField] private Transform aiSpawnPoint;
    [SerializeField] private Transform arenaCenter;

    [Header("Règles")]
    [SerializeField, Min(1)] private int roundCount = 3;
    [SerializeField, Min(1)] private int winsToWinMatch = 2;

    [Header("Références")]
    [SerializeField] private BattleHud hud;
    [SerializeField] private BattleCamera battleCamera;
    [SerializeField] private AudioSource musicSource;

    [Header("Test (scène lancée seule)")]
    [SerializeField, Min(0)] private int debugPlayerTopIndex;
    [SerializeField, Min(0)] private int debugAiTopIndex = 1;
    [SerializeField, Min(0)] private int debugArenaIndex;

    private BattleIntroState introState;
    private BattleCountdownState countdownState;
    private BattleFightState fightState;
    private BattleRoundEndState roundEndState;
    private BattleMatchEndState matchEndState;
    private BattleState currentState;

    private MatchSetup match;

    public BattleHud Hud => hud;
    public Vector3 ArenaCenter => arenaCenter.position;
    public int RoundCount => roundCount;
    public int RoundNumber => RoundsPlayed + 1;
    public int RoundsPlayed { get; private set; }
    public int PlayerWins { get; private set; }
    public int AiWins { get; private set; }
    public Top PlayerTop { get; private set; }
    public Top AiTop { get; private set; }
    public BattleOutcome LastRoundOutcome { get; private set; }
    public bool IsMatchOver =>
        PlayerWins >= winsToWinMatch || AiWins >= winsToWinMatch || RoundsPlayed >= roundCount;

    private void Awake()
    {
        introState = GetComponent<BattleIntroState>();
        countdownState = GetComponent<BattleCountdownState>();
        fightState = GetComponent<BattleFightState>();
        roundEndState = GetComponent<BattleRoundEndState>();
        matchEndState = GetComponent<BattleMatchEndState>();

        introState.enabled = false;
        countdownState.enabled = false;
        fightState.enabled = false;
        roundEndState.enabled = false;
        matchEndState.enabled = false;
    }

    private void Start()
    {
        GameSession session = GameSession.Instance;
        match = session.CurrentMatch != null ? session.CurrentMatch : CreateDebugMatch(session.Database);

        ApplySkybox(match.Arena);
        PlayArenaMusic(match.Arena);
        PlayerTop = BuildTop(playerTopPrefab, match.PlayerTop);
        AiTop = BuildTop(aiTopPrefab, match.AiTop);

        ChangeState(BattleStateId.Intro);
    }

    public void ChangeState(BattleStateId next)
    {
        if (currentState != null)
            currentState.enabled = false;

        switch (next)
        {
            case BattleStateId.Countdown:
                currentState = countdownState;
                break;
            case BattleStateId.Fight:
                currentState = fightState;
                break;
            case BattleStateId.RoundEnd:
                currentState = roundEndState;
                break;
            case BattleStateId.MatchEnd:
                currentState = matchEndState;
                break;
            default:
                currentState = introState;
                break;
        }

        currentState.enabled = true;
    }

    // Replace les deux toupies au début de chaque ronde
    public void PrepareRound()
    {
        PlayerTop.ResetForRound(playerSpawnPoint, AiTop);
        AiTop.ResetForRound(aiSpawnPoint, PlayerTop);
        battleCamera.Bind(PlayerTop, AiTop);
        hud.BindRound(PlayerTop, AiTop, RoundNumber, roundCount);
    }

    public void BeginFight()
    {
        PlayerTop.StartFighting();
        AiTop.StartFighting();
    }

    public void EndRound(BattleOutcome outcome)
    {
        LastRoundOutcome = outcome;
        PlayerTop.Freeze();
        AiTop.Freeze();

        if (outcome == BattleOutcome.PlayerWin) PlayerWins++;
        else if (outcome == BattleOutcome.AiWin) AiWins++;
        RoundsPlayed++;

        hud.SetRoundWins(PlayerWins, AiWins);
    }

    public BattleOutcome GetMatchOutcome()
    {
        if (PlayerWins > AiWins) return BattleOutcome.PlayerWin;
        if (AiWins > PlayerWins) return BattleOutcome.AiWin;
        return BattleOutcome.Draw;
    }

    public void FinishMatch()
    {
        GameSession.Instance.StoreResult(new MatchResult(GetMatchOutcome(), PlayerWins, AiWins));
    }

    // Hors cours RenderSettings.skybox remplace le ciel de la scène par le matériau du paysage choisi
    // Suggestion de claude pour s'adapter au skybox asset https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/rendersettings/skybox
    private void ApplySkybox(ArenaProfile arena)
    {
        if (arena.Skybox != null)
            RenderSettings.skybox = arena.Skybox;
    }
    // Information venant de game session
    private void PlayArenaMusic(ArenaProfile arena)
    {
        if (musicSource == null || arena.Music == null) return;

        musicSource.clip = arena.Music;
        musicSource.loop = true;
        musicSource.Play();
    }

    // Crée la toupie une seule fois pour tout le combat elle est replacée au début de chaque ronde
    private Top BuildTop(Top prefab, TopProfile profile)
    {
        Top top = Instantiate(prefab, topsContainer);
        top.Setup(profile, match.Arena);
        return top;
    }
    // Suggestion de claude pour tester la scene sans dependre du game session de la scene titre 
    private MatchSetup CreateDebugMatch(GameDatabase database)
    {
        return new MatchSetup(database.DefaultTops[debugPlayerTopIndex],
            database.DefaultTops[debugAiTopIndex],
            database.Arenas[debugArenaIndex]);
    }
}
