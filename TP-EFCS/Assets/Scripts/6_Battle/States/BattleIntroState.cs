using UnityEngine;

public class BattleIntroState : BattleState
{
    [SerializeField, Min(0)] private float duration = 2.5f;

    protected override void Enter()
    {
        manager.PrepareRound();
        hud.ShowTitleDrop(manager.PlayerTop.DisplayName, manager.AiTop.DisplayName, manager.RoundNumber);
    }

    private void OnDisable()
    {
        if (hud != null)
            hud.HideTitleDrop();
    }

    protected override void ManageStateChange()
    {
        if (timer >= duration)
            manager.ChangeState(BattleStateId.Countdown);
    }
}
