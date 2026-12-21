using System;
using UnityEngine;
// Une toupie : nom, modèle 3D, superpouvoir et statistiques.

// Les toupies sont remplies dans l'inspecteur de la GameDatabase.
[Serializable]
public class TopProfile
{
    [SerializeField] private string displayName = "Toupie";
    [SerializeField] private GameObject modelPrefab;
    [SerializeField] private SuperPower powerPrefab;
    [SerializeField] private TopStats stats = new TopStats(7, 7, 6);

    public string DisplayName => displayName;
    public GameObject ModelPrefab => modelPrefab;
    public SuperPower PowerPrefab => powerPrefab;
    public TopStats Stats => stats;
}
