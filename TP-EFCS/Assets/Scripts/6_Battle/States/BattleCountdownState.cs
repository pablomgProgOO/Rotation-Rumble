using UnityEngine;

// Décompte 3, 2, 1, Go Les toupies restent gelées jusqu'au Go
public class BattleCountdownState : BattleState
{
    [SerializeField, Min(1)] private int countFrom = 3;
    [SerializeField, Min(0.1f)] private float stepDuration = 0.8f;
    [SerializeField, Min(0)] private float goMessageDuration = 0.6f;

    private int remaining;

    protected override void Enter()
    {
        remaining = countFrom;
        ShowStep();
    }

    protected override void Act()
    {
        if (timer < stepDuration) return;

        timer = 0;
        remaining--;
        if (remaining > 0)
            ShowStep();
    }

    protected override void ManageStateChange()
    {
        if (remaining > 0) return;

        hud.ShowCenterMessage("GO !", goMessageDuration);
        Finder.Sfx.Play(SfxId.CountdownGo);
        manager.ChangeState(BattleStateId.Fight);
    }

    private void ShowStep()
    {
        hud.ShowCenterMessage(remaining.ToString(), stepDuration);
        Finder.Sfx.Play(SfxId.CountdownTick);
    }
}
