using UnityEngine;

// État normal du combat : la toupie suit les commandes et peut lancer son superpouvoir
public class SpinningTopState : TopState
{
    protected override void ManageStamina()
    {
        stamina.ApplyPassiveDrain(movement.IsMoving);
        gauge.PassiveFill(Time.deltaTime);
    }

    protected override void Act()
    {
        movement.Steer(commands.AimPoint, commands.Thrust, 1f);

        if (commands.ConsumeSuperAttackRequest())
            superAttack.TryActivate();
    }

    protected override void ManageStateChange()
    {
        if (IsOut)
            stateMachine.ChangeState(TopStateId.KnockedOut);
        else if (stamina.IsLow)
            stateMachine.ChangeState(TopStateId.Wobbling);
    }
}
