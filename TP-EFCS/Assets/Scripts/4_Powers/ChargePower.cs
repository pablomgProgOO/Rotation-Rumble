using UnityEngine;

// Accélération instantanée, boost de vitesse
//
// La toupie fonce dans la direction visée et frappe plus fort pendant la charge
public class ChargePower : SuperPower
{
    [SerializeField, Min(0)] private float dashSpeed = 12f;
    [SerializeField, Min(0)] private float duration = 0.6f;
    [SerializeField, Min(1)] private float speedCapMultiplier = 2.5f;
    [SerializeField, Min(1)] private float impactMultiplier = 2f;

    public float DashSpeed => dashSpeed;
    public float Duration => duration;
    public float SpeedCapMultiplier => speedCapMultiplier;
    public float ImpactMultiplier => impactMultiplier;

    public override void Activate()
    {
        PlayEffectFor(duration);
        owner.StateMachine.StartCharge(this);
    }
}
