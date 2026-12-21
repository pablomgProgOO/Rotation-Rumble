using UnityEngine;

// Collisions entre toupies
public class TopCollision : MonoBehaviour
{
    [SerializeField, Min(0)] private float damagePerImpactSpeed = 2.5f;
    [SerializeField, Min(0)] private float minImpactSpeed = 1f;
    [SerializeField, Min(0)] private float knockbackPerImpactSpeed = 1.2f;
    [SerializeField, Min(0)] private float sparksIntensityPerDamage = 0.08f;

    private Top top;
    private ArmedHitPower armedHit;
    private float armedTimer;

    public bool IsArmed => armedHit != null;

    private void Awake()
    {
        top = GetComponent<Top>();
    }

    private void Update()
    {
        if (!IsArmed) return;

        armedTimer -= Time.deltaTime;
        if (armedTimer <= 0)
            Disarm();
    }

    public void Arm(ArmedHitPower power)
    {
        armedHit = power;
        armedTimer = power.ArmDuration;
    }

    public void Disarm()
    {
        armedHit = null;
    }

    // Dégâts d'impact calculés une seule fois au début du contact
    private void OnCollisionEnter(Collision collision)
    {
        Top other = collision.gameObject.GetComponent<Top>();
        if (other == null || !top.CanFight || !other.CanFight) return;

        float impactSpeed = top.Movement.SpeedBeforeImpact;
        if (impactSpeed < minImpactSpeed && !IsArmed) return;

        Vector3 toOther = (other.Position - top.Position).Flat().normalized;
        Vector3 contactPoint = (top.Position + other.Position) / 2f;

        float damage = impactSpeed * top.Movement.Mass * damagePerImpactSpeed * top.StateMachine.ImpactMultiplier;
        other.Movement.PushAway(toOther * (impactSpeed * knockbackPerImpactSpeed * top.Movement.Mass));

        if (IsArmed)
            damage += TriggerArmedHit(other, toOther, contactPoint);

        float dealt = other.Stamina.TakeDamage(damage);
        top.Gauge.AddFromDamage(dealt);

        Finder.Pools.PlayEffect(Finder.Pools.ImpactSparks, contactPoint, 1f + dealt * sparksIntensityPerDamage);
        Finder.Sfx.Play(SfxId.Impact, Mathf.Clamp01(0.3f + dealt * 0.05f));
    }

    // Suggestion de claude Pendant un contact, les deux toupies perdent de la stamina en continu
    private void OnCollisionStay(Collision collision)
    {
        Top other = collision.gameObject.GetComponent<Top>();
        if (other == null || !top.CanFight || !other.CanFight) return;

        top.Stamina.ApplyContactDrain(Time.fixedDeltaTime);
    }

    private float TriggerArmedHit(Top other, Vector3 toOther, Vector3 contactPoint)
    {
        ArmedHitPower power = armedHit;
        Disarm();

        other.Movement.PushAway(toOther * power.KnockbackImpulse);
        other.StatusEffects.Apply(power.StatusEffect);
        power.Explode(contactPoint);

        return power.BonusDamage;
    }
}
