using System;
using UnityEngine;

public enum StatusEffectType
{
    None,
    Poison,
    Slow,
    Lighten
}

// Effet d'état appliqué à l'adversaire par un superpouvoir
// Magnitude :
// Poison : stamina perdue par seconde
// Slow : multiplicateur de vitesse (ex. 0.6)
// Lighten : multiplicateur de poids (ex. 0.6)
[Serializable]
public struct StatusEffectPayload
{
    [SerializeField] private StatusEffectType type;
    [SerializeField, Min(0)] private float duration;
    [SerializeField, Min(0)] private float magnitude;

    public StatusEffectType Type => type;
    public float Duration => duration;
    public float Magnitude => magnitude;
}
