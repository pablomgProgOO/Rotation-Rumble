using UnityEngine;

// Stamina = points de vie de la toupie
public class TopStamina : MonoBehaviour
{
    [SerializeField, Min(0)] private float idleDrainPerSecond = 1f;
    [SerializeField, Min(0)] private float movingDrainPerSecond = 2.5f;
    [SerializeField, Min(0)] private float contactDrainPerSecond = 6f;
    [SerializeField, Range(0, 1)] private float lowStaminaRatio = 0.25f;

    public float Current { get; private set; }
    public float Max { get; private set; }
    public float Ratio => Max > 0 ? Current / Max : 0;
    public bool IsDepleted => Current <= 0;
    public bool IsLow => Ratio <= lowStaminaRatio;

    // Boost de paysage : modifie la perte passive
    public float DrainMultiplier { get; set; } = 1f;

    public void ResetFull(float max)
    {
        Max = max;
        Current = max;
    }

    public void ApplyPassiveDrain(bool isMoving)
    {
        float drainPerSecond = isMoving ? movingDrainPerSecond : idleDrainPerSecond;
        Drain(drainPerSecond * DrainMultiplier * Time.deltaTime);
    }

    public void ApplyContactDrain(float deltaTime)
    {
        Drain(contactDrainPerSecond * deltaTime);
    }

    public float TakeDamage(float damage)
    {
        float before = Current;
        Drain(damage);
        return before - Current;
    }

    public void Drain(float amount)
    {
        if (amount <= 0 || IsDepleted) return;

        Current = Mathf.Max(0, Current - amount);
    }

    public void Restore(float amount)
    {
        if (amount <= 0 || IsDepleted) return;

        Current = Mathf.Min(Max, Current + amount);
    }
}
