using UnityEngine;

// Boost temporaire de poids et de vitesse
// Le poids seul rendrait la toupie plus lente à accélérer (plus de masse pour la même force) : le boost de vitesse
// compense et la toupie frappe plus fort (dégâts = vitesse × poids) pendant toute la durée
public class BoostPower : SuperPower
{
    [SerializeField, Min(0)] private float speedMultiplier = 1.3f;
    [SerializeField, Min(0)] private float massMultiplier = 1.5f;
    [SerializeField, Min(0)] private float duration = 6f;

    public override void Activate()
    {
        owner.StatusEffects.ApplyBoost(speedMultiplier, massMultiplier, duration);
        PlayEffectFor(duration);
    }
}
