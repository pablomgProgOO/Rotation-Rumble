using UnityEngine;

// À quelle distance de l'adversaire l'IA préfère utiliser ce superpouvoir (story A-04).
public enum AiUseRange
{
    Close,
    Far,
    Any,
    LowStamina
}

// Superpouvoir Classe abstraite : chaque type de pouvoir est une classe enfant

// Suggestion de claude: chaque pouvoir est un prefab instancié une fois sous la toupie
public abstract class SuperPower : MonoBehaviour
{
    [SerializeField] private string displayName = "Superpouvoir";
    [SerializeField] private string description;
    [SerializeField, Range(1, SuperGauge.BoxCount)] private int gaugeCost = 1;
    [SerializeField] private AiUseRange aiUseRange = AiUseRange.Any;
    [SerializeField] protected ParticleSystem effect;

    protected Top owner;
    private float effectTimer;

    public string DisplayName => displayName;
    public string Description => description;
    public int GaugeCost => gaugeCost;
    public AiUseRange AiUseRange => aiUseRange;

    private void Update()
    {
        if (effectTimer <= 0) return;

        effectTimer -= Time.deltaTime;
        if (effectTimer <= 0)
            StopEffect();
    }

    // Appelée une fois, juste après l'instanciation du prefab sous la toupie.
    public virtual void Init(Top top)
    {
        owner = top;
        StopEffect();
    }

    public virtual bool CanActivate()
    {
        return true;
    }

    public abstract void Activate();

    // Appelée au début de chaque ronde
    public virtual void ResetPower()
    {
        StopEffect();
    }

    // Aide de claude: ParticleSystem.Play et Stop
    // Joue l'effet de particules pendant une durée, puis l'arrête
    protected void PlayEffectFor(float seconds)
    {
        if (effect == null) return;

        effect.Play();
        effectTimer = seconds;
    }

    protected void StopEffect()
    {
        effectTimer = 0;
        if (effect != null)
            effect.Stop();
    }
}
