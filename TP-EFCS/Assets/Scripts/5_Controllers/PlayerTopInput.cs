using UnityEngine;
using UnityEngine.InputSystem;

// Entrées du joueur

// Souris : la toupie vise le point du sol sous le curseur (raycast sur le layer Arena, cours 17.1).
// Manette : le stick gauche donne une direction relative à la caméra.
// Les deux restent cohérents après la rotation de 180° de la caméra, car tout est calculé depuis la caméra.
public class PlayerTopInput : MonoBehaviour
{
    [SerializeField] private LayerMask groundMask;
    [SerializeField, Min(0)] private float maxRayDistance = 200f;
    [SerializeField, Min(0)] private float stickAimDistance = 4f;
    [SerializeField, Range(0, 1)] private float stickDeadZone = 0.25f;

    private TopCommands commands;
    private Camera mainCamera;
    private InputAction pointAction;
    private InputAction stickAction;
    private InputAction advanceAction;
    private InputAction superAttackAction;
    private Vector2 lastPointerPosition;
    private bool isUsingStick;

    private void Awake()
    {
        commands = GetComponent<TopCommands>();
        mainCamera = Camera.main;
        pointAction = InputSystem.actions.FindAction("Battle/Point");
        stickAction = InputSystem.actions.FindAction("Battle/StickAim");
        advanceAction = InputSystem.actions.FindAction("Battle/Advance");
        superAttackAction = InputSystem.actions.FindAction("Battle/SuperAttack");
    }

    private void Update()
    {
        if (PauseManager.IsPaused) return;

        ReadAim();
        commands.SetThrust(advanceAction.IsPressed());

        if (superAttackAction.WasPressedThisFrame())
            commands.RequestSuperAttack();
    }

    // Suggestion de claude on utilise le dernier périphérique touché : le stick, ou la souris si elle a bougé.
    private void ReadAim()
    {
        Vector2 stick = stickAction.ReadValue<Vector2>();
        Vector2 pointer = pointAction.ReadValue<Vector2>();

        if (stick.magnitude > stickDeadZone)
            isUsingStick = true;
        else if (pointer != lastPointerPosition)
            isUsingStick = false;
        lastPointerPosition = pointer;

        if (isUsingStick)
            AimWithStick(stick);
        else
            AimWithPointer(pointer);
    }

    private void AimWithStick(Vector2 stick)
    {
        if (stick.magnitude <= stickDeadZone) return;

        Vector3 forward = mainCamera.transform.forward.Flat().normalized;
        Vector3 right = mainCamera.transform.right.Flat().normalized;
        Vector3 direction = (forward * stick.y + right * stick.x).normalized;
        commands.SetAim(transform.position + direction * stickAimDistance);
    }

    private void AimWithPointer(Vector2 pointer)
    {
        // Hors cours ScreenPointToRay crée un rayon qui part de la caméra et passe par le pixel de la souris
        // Suggestion de claude : https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/physics/raycast = 
        // https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/camera/screenpointtoray
        Ray ray = mainCamera.ScreenPointToRay(pointer);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, maxRayDistance, groundMask))
            commands.SetAim(hit.point);
    }
}
