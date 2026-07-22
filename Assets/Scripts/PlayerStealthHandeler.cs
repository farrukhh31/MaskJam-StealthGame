using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement; // Required for switching scenes

[RequireComponent(typeof(AudioSource))]
public class PlayerStealthHandler : MonoBehaviour
{
    [Header("Scene Settings")]
    public string loseSceneName = "LoseScene"; // Type the EXACT name of your Lose Scene here

    [Header("Noise Logic")]
    public float idleNoise = 0f;
    public float sneakNoise = 10f; 
    public float walkNoise = 30f;
    public float stealActionNoise = 45f;
    public float gracePeriod = 0.5f;

    [Header("Audio Settings")]
    public float sneakPitch = 0.8f; 
    public float walkPitch = 1.0f;

    // State Variables
    public float DetectionMeter { get; private set; }
    public bool isStealing = false;
    private bool _isCaught = false;
    private AudioSource _audioSource;
    private float _currentGraceTimer = 0f;

    public UnityEvent OnCaught;
    public float CurrentNoiseOutput { get; private set; }

    void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.loop = true; 
        _audioSource.playOnAwake = false;
    }

    void Update()
    {
        if (_isCaught) return;

        float logicNoise = CalculateLogicNoise();
        CurrentNoiseOutput = logicNoise;
        HandleAudioLoop();

        if (NoiseManager.Instance != null)
        {
            float envCover = NoiseManager.Instance.CurrentNoiseLevel;
            
            if (logicNoise > envCover)
            {
                // Too loud! Count up.
                _currentGraceTimer += Time.deltaTime;
                if (_currentGraceTimer >= gracePeriod) LoseGame();
            }
            else
            {
                // Safe. Recover.
                _currentGraceTimer -= Time.deltaTime * 2f;
                _currentGraceTimer = Mathf.Max(0, _currentGraceTimer);
            }
            DetectionMeter = Mathf.Clamp01(_currentGraceTimer / gracePeriod);
        }
    }

    float CalculateLogicNoise()
    {
        if (isStealing) return stealActionNoise;
        bool isMoving = Input.GetAxisRaw("Horizontal") != 0 || Input.GetAxisRaw("Vertical") != 0;
        if (!isMoving) return idleNoise;
        if (Input.GetKey(KeyCode.LeftShift)) return walkNoise; // Walking (Loud)
        return sneakNoise; // Default (Quiet)
    }

    void HandleAudioLoop()
    {
        bool isMoving = Input.GetAxisRaw("Horizontal") != 0 || Input.GetAxisRaw("Vertical") != 0;
        if (!isMoving || isStealing)
        {
            if (_audioSource.isPlaying) _audioSource.Stop();
            return;
        }
        if (!_audioSource.isPlaying) _audioSource.Play();

        if (Input.GetKey(KeyCode.LeftShift))
        {
            _audioSource.pitch = Mathf.Lerp(_audioSource.pitch, walkPitch, Time.deltaTime * 5f);
            _audioSource.volume = 0.6f;
        }
        else
        {
            _audioSource.pitch = Mathf.Lerp(_audioSource.pitch, sneakPitch, Time.deltaTime * 5f);
            _audioSource.volume = 0.3f; 
        }
    }

    void LoseGame()
    {
        if (_isCaught) return;
        _isCaught = true;
        
        _audioSource.Stop();
        OnCaught.Invoke();
        Debug.Log("CAUGHT!");

        // Switch Scene Immediately
        SceneManager.LoadScene(loseSceneName);
    }
}