using UnityEngine;

// Déplacement physique de la toupie

// Les états appellent Steer à chaque Update ; la force est appliquée dans FixedUpdate
// La masse plus élevée rend la toupie plus lente à accélérer, mais plus difficile à repousser

// la rotation visuelle est faite par l'Animator de l'enfant Spin
public class TopMovement : MonoBehaviour
{
    // Suggestion de claude pour eviter de faire voler la toupie hors de l'arène
    [SerializeField, Min(0)] private float movingSpeedThreshold = 0.5f;
    [SerializeField, Min(0)] private float maxUpwardSpeed = 1.5f;
    [SerializeField, Min(0)] private float aimDeadZone = 0.3f;

    private Rigidbody rb;
    private TopCombatStats stats;
    private TopStatusEffects statusEffects;

    private Vector3 steerDirection;
    private bool thrust;
    private float controlFactor = 1f;
    private float speedCapMultiplier = 1f;

    public Vector3 Position => rb.position;
    public Vector3 Facing { get; private set; } = Vector3.forward;
    public float Mass => rb.mass;
    public Vector3 HorizontalVelocity => rb.linearVelocity.Flat();
    public float HorizontalSpeed => HorizontalVelocity.magnitude;
    public bool IsMoving => HorizontalSpeed > movingSpeedThreshold;
    public float MaxSpeed => stats.MaxSpeed * statusEffects.SpeedMultiplier;
    public float NormalizedSpeed => MaxSpeed > 0 ? Mathf.Clamp01(HorizontalSpeed / MaxSpeed) : 0;

    
    // Suggestion de claude pour calculet le premier contact
    public float SpeedBeforeImpact { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        stats = GetComponent<TopCombatStats>();
        statusEffects = GetComponent<TopStatusEffects>();
    }

    private void FixedUpdate()
    {
        SpeedBeforeImpact = HorizontalSpeed;
        rb.mass = stats.Mass * statusEffects.MassMultiplier;

        if (thrust)
        {
            float force = stats.MoveForce * statusEffects.SpeedMultiplier * controlFactor;
            rb.AddForce(steerDirection * force);
        }

        ClampHorizontalSpeed();
    }

    // aimPoint : point visé sur le sol
    public void Steer(Vector3 aimPoint, bool wantsThrust, float control)
    {
        Vector3 toAim = (aimPoint - rb.position).Flat();
        bool hasDirection = toAim.magnitude > aimDeadZone;

        if (hasDirection)
        {
            steerDirection = toAim.normalized;
            Facing = steerDirection;
        }

        thrust = wantsThrust && hasDirection;
        controlFactor = control;
    }

    public void StopSteering()
    {
        thrust = false;
    }

    // Suggestion de claude: ForceMode.VelocityChange change la vitesse d'un coup, peu importe la masse.
    public void Dash(float speed, float capMultiplier)
    {
        thrust = false;
        speedCapMultiplier = capMultiplier;
        rb.AddForce(Facing * speed, ForceMode.VelocityChange);
    }

    public void EndDash()
    {
        speedCapMultiplier = 1f;
    }

    public void PushAway(Vector3 impulse)
    {
        rb.AddForce(impulse, ForceMode.Impulse);
    }

    public void Stop()
    {
        thrust = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    public void TeleportTo(Vector3 position, Quaternion rotation)
    {
        rb.position = position;
        rb.rotation = rotation;
        transform.position = position;
        transform.rotation = rotation;
        Facing = (rotation * Vector3.forward).Flat().normalized;
        EndDash();
        Stop();
    }

    private void ClampHorizontalSpeed()
    {
        Vector3 velocity = rb.linearVelocity;
        Vector3 horizontal = velocity.Flat();
        float cap = MaxSpeed * speedCapMultiplier;

        if (horizontal.magnitude > cap)
        {
            horizontal = horizontal.normalized * cap;
            rb.linearVelocity = new Vector3(horizontal.x, velocity.y, horizontal.z);
        }

        ClampUpwardSpeed();
    }

    private void ClampUpwardSpeed()
    {
        Vector3 velocity = rb.linearVelocity;
        if (velocity.y > maxUpwardSpeed)
            rb.linearVelocity = new Vector3(velocity.x, maxUpwardSpeed, velocity.z);
    }
}
