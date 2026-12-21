using UnityEngine;
using UnityEngine.InputSystem;

// Caméra de combat , aide de claude pour ajuster et corriger les bugs de la caméra

// La caméra regarde le combat d'en haut, entre les deux toupies, et recule quand elles s'éloignent.
// Le bouton « FlipView » la fait pivoter de 180° en douceur pour amméliorer la visibilité
// Suggestion de claude : Le lissage utilise Vector3.Lerp (comme le Mathf.Lerp du TP2) et Mathf.SmoothDampAngle (scripts d'exemple du cours).
public class BattleCamera : MonoBehaviour
{
    [Header("Cadrage")]
    [SerializeField, Min(0)] private float baseDistance = 5f;
    [SerializeField, Min(0)] private float distancePerSeparation = 0.15f;
    [SerializeField, Min(0)] private float height = 9f;
    [SerializeField] private float lookHeight = 0f;
    [SerializeField, Range(0, 1)] private float playerFocusWeight = 0.15f;
    [SerializeField] private bool rotateWithOpponent;

    [Header("Lissage")]
    [SerializeField, Min(0)] private float focusFollowSpeed = 3f;
    [SerializeField, Min(0)] private float yawSmoothTime = 0.6f;
    [SerializeField, Min(0)] private float minSeparationForYaw = 0.75f;

    private Top player;
    private Top opponent;
    private InputAction flipAction;
    private bool isFlipped;
    private float baseYaw;
    private float currentYaw;
    private float yawVelocity;
    private Vector3 focus;

    private float FlipOffset => isFlipped ? 180f : 0f;

    private void Start()
    {
        flipAction = InputSystem.actions.FindAction("Battle/FlipView");
    }

    private void Update()
    {
        if (PauseManager.IsPaused || player == null) return;

        if (flipAction.WasPressedThisFrame())
        {
            isFlipped = !isFlipped;
            Finder.Sfx.Play(SfxId.ViewFlip);
        }
    }

    private void LateUpdate()
    {
        if (player == null) return;

        Vector3 targetFocus = GetTargetFocus();
        focus = Vector3.Lerp(focus, targetFocus, focusFollowSpeed * Time.deltaTime);

        if (rotateWithOpponent)
            UpdateBaseYaw();
        currentYaw = Mathf.SmoothDampAngle(currentYaw, baseYaw + FlipOffset, ref yawVelocity, yawSmoothTime);

        PlaceCamera();
    }

    // Appelée au début de chaque ronde la caméra se replace d'un coup, sans transition.
    public void Bind(Top playerTop, Top opponentTop)
    {
        player = playerTop;
        opponent = opponentTop;
        isFlipped = false;

        focus = GetTargetFocus();
        UpdateBaseYaw();
        currentYaw = baseYaw;
        yawVelocity = 0;
        PlaceCamera();
    }

    // Suggestion de claude : entre le milieu des deux toupies et le joueur.
    private Vector3 GetTargetFocus()
    {
        Vector3 midpoint = (player.Position + opponent.Position) / 2f;
        return midpoint + (player.Position - midpoint) * playerFocusWeight;
    }
    // Suggestion de claude
    private void UpdateBaseYaw()
    {
        Vector3 toOpponent = (opponent.Position - player.Position).Flat();

        // Quand les toupies se touchent, la direction n'est pas fiable : on garde l'angle précédent 
        if (toOpponent.magnitude > minSeparationForYaw)
            baseYaw = toOpponent.Yaw();
    }

    private void PlaceCamera()
    {
        float separation = (opponent.Position - player.Position).Flat().magnitude;
        float distance = baseDistance + separation * distancePerSeparation;
        Vector3 offset = Quaternion.Euler(0, currentYaw, 0) * new Vector3(0, height, -distance);

        transform.position = focus + offset;
        transform.LookAt(focus + Vector3.up * lookHeight);
    }
}
