using UnityEngine;

// Effets d'état temporaires

//Négatifs (appliqués par l'adversaire) : empoisonné, ralenti, allégé (moins de poids)
//Positifs (son propre pouvoir) : boost (vitesse/poids), régénération

// Ce ne sont pas des états de la machine à états, une toupie peut être empoisonnée ET ralentie ET en train de
// charger en même temps

//Suggestion de claude de minuter les effets d'état plutôt que de les gérer par des états
// considerant que les effets c'est un cas de juste 3 pouvoirs
public class TopStatusEffects : MonoBehaviour
{
    private TopStamina stamina;
    private TopStateMachine stateMachine;

    private float poisonTimer;
    private float poisonDamagePerSecond;
    private float slowTimer;
    private float slowMultiplier = 1f;
    private float lightenTimer;
    private float lightenMultiplier = 1f;
    private float boostTimer;
    private float boostSpeedMultiplier = 1f;
    private float boostMassMultiplier = 1f;
    private float regenTimer;
    private float regenPerSecond;

    public bool IsPoisoned => poisonTimer > 0;
    public bool IsSlowed => slowTimer > 0;
    public bool IsLightened => lightenTimer > 0;
    public bool IsBoosted => boostTimer > 0;
    public bool IsRegenerating => regenTimer > 0;

    public float SpeedMultiplier
    {
        get
        {
            float multiplier = 1f;
            if (IsSlowed) multiplier *= slowMultiplier;
            if (IsBoosted) multiplier *= boostSpeedMultiplier;
            return multiplier;
        }
    }

    public float MassMultiplier
    {
        get
        {
            float multiplier = 1f;
            if (IsLightened) multiplier *= lightenMultiplier;
            if (IsBoosted) multiplier *= boostMassMultiplier;
            return multiplier;
        }
    }

    private void Awake()
    {
        stamina = GetComponent<TopStamina>();
        stateMachine = GetComponent<TopStateMachine>();
    }

    private void Update()
    {
        if (!stateMachine.IsFighting) return;

        float deltaTime = Time.deltaTime;
        poisonTimer = Mathf.Max(0, poisonTimer - deltaTime);
        slowTimer = Mathf.Max(0, slowTimer - deltaTime);
        lightenTimer = Mathf.Max(0, lightenTimer - deltaTime);
        boostTimer = Mathf.Max(0, boostTimer - deltaTime);
        regenTimer = Mathf.Max(0, regenTimer - deltaTime);

        if (IsPoisoned)
            stamina.Drain(poisonDamagePerSecond * deltaTime);
        if (IsRegenerating)
            stamina.Restore(regenPerSecond * deltaTime);
    }

    public void Apply(StatusEffectPayload effect)
    {
        switch (effect.Type)
        {
            case StatusEffectType.Poison:
                poisonTimer = effect.Duration;
                poisonDamagePerSecond = effect.Magnitude;
                break;
            case StatusEffectType.Slow:
                slowTimer = effect.Duration;
                slowMultiplier = effect.Magnitude;
                break;
            case StatusEffectType.Lighten:
                lightenTimer = effect.Duration;
                lightenMultiplier = effect.Magnitude;
                break;
        }
    }

    public void ApplyBoost(float speedMultiplier, float massMultiplier, float duration)
    {
        boostSpeedMultiplier = speedMultiplier;
        boostMassMultiplier = massMultiplier;
        boostTimer = duration;
    }

    public void ApplyRegeneration(float staminaPerSecond, float duration)
    {
        regenPerSecond = staminaPerSecond;
        regenTimer = duration;
    }

    public void ClearAll()
    {
        poisonTimer = 0;
        slowTimer = 0;
        lightenTimer = 0;
        boostTimer = 0;
        regenTimer = 0;
    }

}
