using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class NoiseManager : MonoBehaviour
{
    public static NoiseManager Instance;

    [System.Serializable]
    public class SimpleSoundEvent
    {
        public string name;             // Just for your label (e.g. "Thunder")
        public AudioSource source;      // Drag the object with the AudioSource here
        public AudioClip clip;          // The sound file
        public float loudness = 50f;    // How much noise cover it provides
        public float duration = 2f;     // How long the cover lasts
        [Range(1, 100)] 
        public int chanceWeight = 50;   // Higher = happens more often
    }

    [Header("Settings")]
    public float baseNoiseLevel = 15f;
    public float reactionSpeed = 5f; // How fast the meter fills/drains
    
    [Header("The Event List")]
    public List<SimpleSoundEvent> soundEvents; // Configure everything here!

    // The Player Script reads this property
    public float CurrentNoiseLevel { get; private set; }
    
    private float _targetNoiseLevel;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        CurrentNoiseLevel = baseNoiseLevel;
        _targetNoiseLevel = baseNoiseLevel;
        StartCoroutine(EventLoop());
    }

    void Update()
    {
        // Smoothly transition the noise values
        CurrentNoiseLevel = Mathf.Lerp(CurrentNoiseLevel, _targetNoiseLevel, Time.deltaTime * reactionSpeed);
    }

    IEnumerator EventLoop()
    {
        while (true)
        {
            // Wait for a random time between events
            yield return new WaitForSeconds(Random.Range(5f, 12f));
            
            PlayRandomEvent();
            
            // Wait for the event to finish before starting the timer for the next one
            // (Optional: Remove this line if you want events to overlap)
            yield return new WaitForSeconds(2f); 
        }
    }

    void PlayRandomEvent()
    {
        if (soundEvents.Count == 0) return;

        // 1. Calculate total weight for RNG
        int totalWeight = 0;
        foreach (var evt in soundEvents) totalWeight += evt.chanceWeight;

        // 2. Pick a winner
        int randomValue = Random.Range(0, totalWeight);
        int cursor = 0;

        foreach (var evt in soundEvents)
        {
            cursor += evt.chanceWeight;
            if (randomValue < cursor)
            {
                StartCoroutine(RunEvent(evt));
                return;
            }
        }
    }

    IEnumerator RunEvent(SimpleSoundEvent evt)
    {
        // 1. Set the high noise level
        _targetNoiseLevel = evt.loudness;

        // 2. Play the sound
        if (evt.source != null && evt.clip != null)
        {
            evt.source.PlayOneShot(evt.clip);
        }

        // 3. Wait for the duration
        yield return new WaitForSeconds(evt.duration);

        // 4. Return to silence
        _targetNoiseLevel = baseNoiseLevel;
    }
}