using UnityEngine;

// Superpouvoir de charge
public class ChargingTopState : TopState
{
    private float timer;

    private void OnEnable()
    {
        timer = 0;
        ChargePower charge = stateMachine.ActiveCharge;
        movement.Dash(charge.DashSpeed, charge.SpeedCapMultiplier);
        topAnimation.PlayCharge();
    }

    private void OnDisable()
    {
        movement.EndDash();
    }

    protected override void ManageStamina()
    {
        stamina.ApplyPassiveDrain(true);
    }

    protected override void Act()
    {
        timer += Time.deltaTime;
    }

    protected override void ManageStateChange()
    {
        if (IsOut)
            stateMachine.ChangeState(TopStateId.KnockedOut);
        else if (timer >= stateMachine.ActiveCharge.Duration)
            stateMachine.ChangeState(stamina.IsLow ? TopStateId.Wobbling : TopStateId.Spinning);
    }
}
