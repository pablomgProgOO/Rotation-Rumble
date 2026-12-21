using UnityEngine;

public class BattleFightState : BattleState
{
    [SerializeField, Min(0)] private float drawWindow = 0.25f;

    private float firstKnockOutTime;
    private bool hasKnockOut;

    protected override void Enter()
    {
        hasKnockOut = false;
        manager.BeginFight();
    }

    protected override void ManageStateChange()
    {
        bool playerOut = manager.PlayerTop.IsKnockedOut;
        bool aiOut = manager.AiTop.IsKnockedOut;
        if (!playerOut && !aiOut) return;

        if (!hasKnockOut)
        {
            hasKnockOut = true;
            firstKnockOutTime = timer;
        }

        bool bothOut = playerOut && aiOut;
        if (!bothOut && timer - firstKnockOutTime < drawWindow) return;

        BattleOutcome outcome;
        if (bothOut)
            outcome = BattleOutcome.Draw;
        else if (playerOut)
            outcome = BattleOutcome.AiWin;
        else
            outcome = BattleOutcome.PlayerWin;

        manager.EndRound(outcome);
        manager.ChangeState(BattleStateId.RoundEnd);
    }
}
