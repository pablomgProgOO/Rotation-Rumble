using UnityEngine;

// Commandes envoyées à la toupie (story A-01).

// Suggesiton de claude: objet « commandes » partagé entre le joueur et l'IA.

// Le joueur (PlayerTopInput) et l'IA (AiController) écrivent ici. Les états de la toupie lisent ces commandes et
// décident quoi en faire (ex. l'état Frozen les ignore)
public class TopCommands : MonoBehaviour
{
    private bool superAttackRequested;

    public Vector3 AimPoint { get; private set; }
    public bool Thrust { get; private set; }

    public void SetAim(Vector3 aimPoint)
    {
        AimPoint = aimPoint;
    }

    public void SetThrust(bool thrust)
    {
        Thrust = thrust;
    }

    public void RequestSuperAttack()
    {
        superAttackRequested = true;
    }

    // Retourne vrai une seule fois par demande.
    public bool ConsumeSuperAttackRequest()
    {
        bool requested = superAttackRequested;
        superAttackRequested = false;
        return requested;
    }

    public void Clear()
    {
        AimPoint = transform.position;
        Thrust = false;
        superAttackRequested = false;
    }
}
