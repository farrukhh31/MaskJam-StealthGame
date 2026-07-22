using UnityEngine;

[CreateAssetMenu(fileName = "New 3D Event", menuName = "Audio/Sound Event")]
public class SoundEvent : ScriptableObject
{
    public string eventName;
    public AudioClip clip;
    
    [Header("3D Settings")]
    [Tooltip("Which object in the scene plays this? (e.g., 'Bedroom', 'Outside', 'Kitchen')")]
    public string emitterID; 

    [Header("Stats")]
    [Range(0, 100)] public float loudnessPeak = 50f;
    [Range(1, 100)] public int rarityWeight = 50;
    public float duration = 2.0f;
}