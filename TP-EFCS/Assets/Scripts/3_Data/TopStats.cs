using System;
using UnityEngine;

// Les 3 statistiques d'une toupie en points

//Stamina : points de vie de la toupie
//Vitesse : force de déplacement et vitesse maximale
//Poids : masse du Rigidbody

// Il n'y a ni attaque ni défense les dégâts d'un impact dépendent seulement du poids et de la vitesse
// Les valeurs de jeu réelles sont calculées par TopCombatStats
[Serializable]
public struct TopStats
{
    public const int TotalPoints = 20;
    public const int MinPerStat = 1;
    public const int MaxPerStat = 10;

    [SerializeField, Range(MinPerStat, MaxPerStat)] private int stamina;
    [SerializeField, Range(MinPerStat, MaxPerStat)] private int speed;
    [SerializeField, Range(MinPerStat, MaxPerStat)] private int weight;

    public TopStats(int stamina, int speed, int weight)
    {
        this.stamina = stamina;
        this.speed = speed;
        this.weight = weight;
    }

    public int Stamina => stamina;
    public int Speed => speed;
    public int Weight => weight;
    public int Total => stamina + speed + weight;

    // Retourne une copie avec le boost du paysage ajouté
    public TopStats WithBonus(int staminaBonus, int speedBonus, int weightBonus)
    {
        return new TopStats(stamina + staminaBonus, speed + speedBonus, weight + weightBonus);
    }
}
