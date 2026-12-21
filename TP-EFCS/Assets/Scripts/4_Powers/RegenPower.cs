using UnityEngine;

// Régénération : la toupie regagne de la stamina pendant quelques secondes (boost de vie)
public class RegenPower : SuperPower
{
    [SerializeField, Min(0)] private float staminaPerSecond = 8f;
    [SerializeField, Min(0)] private float duration = 4f;

    public override void Activate()
    {
        owner.StatusEffects.ApplyRegeneration(staminaPerSecond, duration);
        PlayEffectFor(duration);
    }
}
