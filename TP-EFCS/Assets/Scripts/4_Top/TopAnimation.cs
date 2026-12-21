using UnityEngine;

// Animation de la toupie

// L'Animator
//  Speed (float) : 0 à 1, pour le blend tree rotation lente (Beyspin) / rotation rapide (Beymove)
//  SpinRate (float): 0 à 1, suit la stamina. Suggestion de claude: paramètre utilisé comme multiplicateur.
//  Wobble (float)  : 1 = vacille, 0 = normal. Transitions : vers Beywiggle si Wobble > 0.5, retour si < 0.5
//  Charge (trigger): joue Beycharge

// Aide de claude : L'inclinaison dans le sens du déplacement est faite ici sur TiltPivot
public class TopAnimation : MonoBehaviour
{
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int SpinRateHash = Animator.StringToHash("SpinRate");
    private static readonly int WobbleHash = Animator.StringToHash("Wobble");
    private static readonly int ChargeHash = Animator.StringToHash("Charge");

    [SerializeField] private Animator animator;
    [SerializeField] private Transform tiltPivot;
    [SerializeField, Range(0, 1)] private float minSpinRate = 0.35f;
    [SerializeField, Range(0, 45)] private float maxTiltAngle = 15f;
    [SerializeField, Range(0, 90)] private float knockedOutTiltAngle = 70f;
    [SerializeField, Min(0)] private float minSpeedForDirection = 0.1f;

    private TopMovement movement;
    private TopStamina stamina;
    private bool isKnockedOut;
    private Vector3 lastDirection = Vector3.forward;

    private void Awake()
    {
        movement = GetComponent<TopMovement>();
        stamina = GetComponent<TopStamina>();
    }

    private void LateUpdate()
    {
        float spinRate = isKnockedOut ? 0f : minSpinRate + (1f - minSpinRate) * stamina.Ratio;
        animator.SetFloat(SpeedHash, movement.NormalizedSpeed);
        animator.SetFloat(SpinRateHash, spinRate);
        UpdateTilt();
    }

    public void SetWobble(bool isWobbling)
    {
        // L'Animator peut déjà être détruit quand on quitte la scène
        if (animator != null)
            animator.SetFloat(WobbleHash, isWobbling ? 1f : 0f);
    }

    public void PlayCharge()
    {
        animator.SetTrigger(ChargeHash);
    }

    public void SetKnockedOut()
    {
        isKnockedOut = true;
    }

    public void ResetVisuals()
    {
        isKnockedOut = false;
        animator.SetFloat(WobbleHash, 0f);
        tiltPivot.localRotation = Quaternion.identity;
    }

    // La toupie penche vers l'avant de son déplacement : plus elle va vite, plus elle penche.
    // KO : elle tombe sur le côté.
    private void UpdateTilt()
    {
        Vector3 velocity = movement.HorizontalVelocity;
        if (velocity.magnitude > minSpeedForDirection)
            lastDirection = velocity.normalized;

        float angle = isKnockedOut ? knockedOutTiltAngle : maxTiltAngle * movement.NormalizedSpeed;
        tiltPivot.rotation = Quaternion.LookRotation(lastDirection) * Quaternion.Euler(angle, 0, 0);
    }
}
