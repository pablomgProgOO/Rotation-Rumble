using System;
using UnityEngine;

// Paysage

// Tous les combats ont lieu dans la même arène (scène Arena) Un paysage change seulement :
//   - le ciel
//   - la musique du combat
//   - le boost, appliqué aux deux toupies (joueur et IA)
[Serializable]
public class ArenaProfile
{
    [SerializeField] private string displayName = "Paysage";
    [SerializeField] private string boostDescription;
    [SerializeField] private Sprite preview;
    [SerializeField] private Material skybox;
    [SerializeField] private AudioClip music;

    [Header("Boost (points ajoutés aux statistiques)")]
    [SerializeField, Range(0, 3)] private int staminaBonus;
    [SerializeField, Range(0, 3)] private int speedBonus;
    [SerializeField, Range(0, 3)] private int weightBonus;
    [SerializeField, Min(0)] private float staminaDrainMultiplier = 1f;

    public string DisplayName => displayName;
    public string BoostDescription => boostDescription;
    public Sprite Preview => preview;
    public Material Skybox => skybox;
    public AudioClip Music => music;
    public float StaminaDrainMultiplier => staminaDrainMultiplier;

    public TopStats ApplyBonus(TopStats stats)
    {
        return stats.WithBonus(staminaBonus, speedBonus, weightBonus);
    }
}
