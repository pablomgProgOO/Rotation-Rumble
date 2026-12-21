public class AiChaseState : AiState
{
    protected override void Act()
    {
        commands.SetAim(top.Opponent.Position + controller.AimOffset);
        commands.SetThrust(true);
        TryUseSuperAttack();
    }

    protected override void ManageStateChange()
    {
        if (controller.ShouldFlee)
            controller.ChangeState(AiStateId.Flee);
    }
}
