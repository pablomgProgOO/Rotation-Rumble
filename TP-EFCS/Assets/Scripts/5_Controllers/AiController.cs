using UnityEngine;

public enum AiStateId
{
    Chase,
    Flee
}

// Machine à états de l'IA

// Chase : fonce sur le joueur
// Flee  : stamina basse, s'éloigne du joueur et évite le contact
public class AiController : MonoBehaviour
{
    [Header("Réactions")]
    [SerializeField, Min(0.02f)] private float decisionInterval = 0.25f;
    [SerializeField, Min(0)] private float aimError = 0.6f;

    [Header("Fuite")]
    [SerializeField, Range(0, 1)] private float fleeStaminaRatio = 0.3f;
    [SerializeField, Min(0)] private float fleeRadius = 4f;

    [Header("Superpouvoir")]
    [SerializeField, Min(0)] private float closeRange = 2.5f;
    [SerializeField, Min(0)] private float farRange = 5f;
    [SerializeField, Range(0, 1)] private float lowStaminaRatio = 0.4f;

    private AiChaseState chaseState;
    private AiFleeState fleeState;
    private AiState currentState;
    private Top top;
    private float decisionTimer;
    private bool wasFighting;

    public Top Top => top;
    public float FleeRadius => fleeRadius;
    public Vector3 AimOffset { get; private set; }
    public bool IsDecisionTick { get; private set; }
    public bool ShouldFlee => top.Stamina.Ratio <= fleeStaminaRatio;

    private void Awake()
    {
        top = GetComponent<Top>();
        chaseState = GetComponent<AiChaseState>();
        fleeState = GetComponent<AiFleeState>();

        chaseState.enabled = false;
        fleeState.enabled = false;
    }

    private void Update()
    {
        // Début d'une ronde : la toupie vient de pouvoir combattre repart en poursuite
        if (top.CanFight && !wasFighting)
        {
            decisionTimer = 0;
            ChangeState(AiStateId.Chase);
        }
        wasFighting = top.CanFight;

        // Suggestion de claide,  l'IA ne décide qu'à intervalle régulier, ce qui lui donne un temps de réaction
        decisionTimer += Time.deltaTime;
        IsDecisionTick = decisionTimer >= decisionInterval;
        if (IsDecisionTick)
        {
            decisionTimer = 0;
            AimOffset = new Vector3(Random.Range(-aimError, aimError), 0, Random.Range(-aimError, aimError));
        }
    }

    public void ChangeState(AiStateId next)
    {
        if (currentState != null)
            currentState.enabled = false;

        switch (next)
        {
            case AiStateId.Flee:
                currentState = fleeState;
                break;
            default:
                currentState = chaseState;
                break;
        }

        currentState.enabled = true;
    }

    // L'IA utilise son superpouvoir quand la situation correspond au type de pouvoir
    public bool ShouldUseSuperAttack()
    {
        if (!top.SuperAttack.IsReady) return false;

        float distance = Vector3.Distance(top.Position, top.Opponent.Position);
        switch (top.SuperAttack.Power.AiUseRange)
        {
            case AiUseRange.Close: return distance <= closeRange;
            case AiUseRange.Far: return distance >= farRange;
            case AiUseRange.LowStamina: return top.Stamina.Ratio <= lowStaminaRatio;
            default: return true;
        }
    }
}
