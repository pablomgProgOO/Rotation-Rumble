// Résultat d'une ronde ou d'un combat complet
public enum BattleOutcome
{
    PlayerWin,
    AiWin,
    Draw
}

// Choix faits dans les menus et transmis à la scène de combat
public class MatchSetup
{
    public MatchSetup(TopProfile playerTop, TopProfile aiTop, ArenaProfile arena)
    {
        PlayerTop = playerTop;
        AiTop = aiTop;
        Arena = arena;
    }

    public TopProfile PlayerTop { get; }
    public TopProfile AiTop { get; }
    public ArenaProfile Arena { get; }
}

// Résultat transmis à la scène de fin
public class MatchResult
{
    public MatchResult(BattleOutcome outcome, int playerRoundWins, int aiRoundWins)
    {
        Outcome = outcome;
        PlayerRoundWins = playerRoundWins;
        AiRoundWins = aiRoundWins;
    }

    public BattleOutcome Outcome { get; }
    public int PlayerRoundWins { get; }
    public int AiRoundWins { get; }
}
