using UnityEngine;

// Stamina basse la toupie bouge moins bien
// Si une régénération la fait remonter, elle revient à l'état normal.
public class WobblingTopState : TopState
{
    [SerializeField, Range(0, 1)] private float controlFactor = 0.6f;

    private void OnEnable()
    {
        topAnimation.SetWobble(true);
    }

    private void OnDisable()
    {
        topAnimation.SetWobble(false);
    }

    protected override void ManageStamina()
    {
        stamina.ApplyPassiveDrain(movement.IsMoving);
        gauge.PassiveFill(Time.deltaTime);
    }

    protected override void Act()
    {
        movement.Steer(commands.AimPoint, commands.Thrust, controlFactor);

        if (commands.ConsumeSuperAttackRequest())
            superAttack.TryActivate();
    }

    protected override void ManageStateChange()
    {
        if (IsOut)
            stateMachine.ChangeState(TopStateId.KnockedOut);
        else if (!stamina.IsLow)
            stateMachine.ChangeState(TopStateId.Spinning);
    }
}
