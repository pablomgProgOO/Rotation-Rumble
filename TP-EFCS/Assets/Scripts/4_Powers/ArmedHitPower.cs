using UnityEngine;

// Explosion au premier contact

// À l'activation, la toupie s'entoure d'une aura de la couleur de son élément : elle est « armée »
// Le prochain contact avec l'adversaire déclenche l'explosion : dégâts bonus, recul et effet d'état optionnel
// (poison, ralentissement, allègement) Le pouvoir expire si aucun contact n'a lieu à temps (géré par TopCollision)
public class ArmedHitPower : SuperPower
{
    [SerializeField, Min(0)] private float bonusDamage = 25f;
    [SerializeField, Min(0)] private float knockbackImpulse = 8f;
    [SerializeField, Min(0)] private float armDuration = 5f;
    [SerializeField] private StatusEffectPayload statusEffect;

    [SerializeField] private ParticleSystem explosion;

    public float BonusDamage => bonusDamage;
    public float KnockbackImpulse => knockbackImpulse;
    public float ArmDuration => armDuration;
    public StatusEffectPayload StatusEffect => statusEffect;

    public override void Activate()
    {
        owner.Collision.Arm(this);
        PlayEffectFor(armDuration);
    }

    public void Explode(Vector3 position)
    {
        StopEffect();

        if (explosion != null)
        {
            explosion.transform.position = position;
            explosion.Play();
        }

        Finder.Sfx.Play(SfxId.Explosion);
    }
}
