using UnityEngine;

public class BattleMatchEndState : BattleState
{
    [SerializeField, Min(0)] private float duration = 3f;

    protected override void Enter()
    {
        manager.FinishMatch();
        hud.ShowCenterMessage(GetMessage(manager.GetMatchOutcome()), duration);
        Finder.Sfx.Play(SfxId.MatchEnd);
    }

    protected override void ManageStateChange()
    {
        if (timer >= duration)
            SceneLoader.Load(SceneNames.End);
    }

    private static string GetMessage(BattleOutcome outcome)
    {
        switch (outcome)
        {
            case BattleOutcome.PlayerWin: return "VICTOIRE !";
            case BattleOutcome.AiWin: return "DÉFAITE";
            default: return "ÉGALITÉ";
        }
    }
}
