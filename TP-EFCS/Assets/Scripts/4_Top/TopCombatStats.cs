using UnityEngine;

// Convertit les points de statistiques en valeurs de jeu

//  Stamina -> points de vie maximum
//  Vitesse -> force de déplacement et vitesse maximale
//  Poids -> masse du Rigidbody (plus lourd = frappe plus fort et recule moins)

// Les dégâts d'impact sont calculés dans TopCollision à partir de la vitesse et de la masse
// Toutes les constantes sont réglables dans l'inspecteur du prefab Top pour équilibrer le jeu
public class TopCombatStats : MonoBehaviour
{
    [Header("Stamina")]
    [SerializeField, Min(1)] private float baseStamina = 60f;
    [SerializeField, Min(0)] private float staminaPerPoint = 12f;

    [Header("Vitesse")]
    [SerializeField, Min(0)] private float baseMoveForce = 12f;
    [SerializeField, Min(0)] private float moveForcePerPoint = 2.5f;
    [SerializeField, Min(0)] private float baseMaxSpeed = 5f;
    [SerializeField, Min(0)] private float maxSpeedPerPoint = 0.6f;

    [Header("Poids")]
    [SerializeField, Min(0.1f)] private float baseMass = 1f;
    [SerializeField, Min(0)] private float massPerPoint = 0.2f;

    private TopStats points;

    public TopStats Points => points;
    public float MaxStamina => baseStamina + points.Stamina * staminaPerPoint;
    public float MoveForce => baseMoveForce + points.Speed * moveForcePerPoint;
    public float MaxSpeed => baseMaxSpeed + points.Speed * maxSpeedPerPoint;
    public float Mass => baseMass + points.Weight * massPerPoint;

    public void Configure(TopStats statPoints)
    {
        points = statPoints;
    }
}
