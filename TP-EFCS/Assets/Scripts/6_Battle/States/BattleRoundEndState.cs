using UnityEngine;

// Fin de manche : affiche le résultat, puis manche suivante ou fin du combat
// Règle choisie : une manche nulle ne donne de point à personne, et le combat s'arrête dès 2 victoires.
public class BattleRoundEndState : BattleState
{
    [SerializeField, Min(0)] private float duration = 2.5f;

    protected override void Enter()
    {
        hud.ShowCenterMessage(GetMessage(manager.LastRoundOutcome), duration);
        Finder.Sfx.Play(SfxId.RoundEnd);
    }

    protected override void ManageStateChange()
    {
        if (timer < duration) return;

        if (manager.IsMatchOver)
            manager.ChangeState(BattleStateId.MatchEnd);
        else
            manager.ChangeState(BattleStateId.Intro);
    }

    private static string GetMessage(BattleOutcome outcome)
    {
        switch (outcome)
        {
            case BattleOutcome.PlayerWin: return "Manche gagnée !";
            case BattleOutcome.AiWin: return "Manche perdue...";
            default: return "Manche nulle";
        }
    }
}
