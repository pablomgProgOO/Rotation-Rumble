using System;
using UnityEngine;

public enum SfxId
{
    ButtonClick,
    Impact,
    SuperAttack,
    KnockOut,
    CountdownTick,
    CountdownGo,
    RoundEnd,
    MatchEnd,
    Explosion,
    ViewFlip
}

// Effets sonores de la scène sur le GameObject « GameManager » accessible avec Finder.Sfx.
// Suggestion de claude Plusieurs clips par son : un clip au hasard est joué pour éviter la répétition.
public class SfxPlayer : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private SfxEntry[] entries;

    public void Play(SfxId id, float volumeScale = 1f)
    {
        foreach (SfxEntry entry in entries)
        {
            if (entry.Id == id && entry.Clips.Length > 0)
            {
                AudioClip clip = entry.Clips[UnityEngine.Random.Range(0, entry.Clips.Length)];
                audioSource.PlayOneShot(clip, entry.Volume * volumeScale);
                return;
            }
        }
    }

    // Raccourci pour les boutons
    public void PlayButtonClick()
    {
        Play(SfxId.ButtonClick);
    }
}

// Un son du jeu et ses variantes, rempli dans l'inspecteur du SfxPlayer
[Serializable]
public class SfxEntry
{
    [SerializeField] private SfxId id;
    [SerializeField] private AudioClip[] clips;
    [SerializeField, Range(0, 1)] private float volume = 1f;

    public SfxId Id => id;
    public AudioClip[] Clips => clips;
    public float Volume => volume;
}
