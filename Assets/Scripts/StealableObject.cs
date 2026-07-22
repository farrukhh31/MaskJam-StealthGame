using UnityEngine;
using UnityEngine.UI; 
using TMPro;

[RequireComponent(typeof(AudioSource))]
public class StealableObject : MonoBehaviour
{
    [Header("UI Components (The Bar)")]
    public TextMeshProUGUI interactText;
    public Image holdProgressImage; 

    [Header("Audio Settings")]
    public AudioClip rummageSound; 
    private AudioSource audioSource;

    [Header("Item Settings")] 
    public float itemValue = 10f;
    public float holdDuration = 1.5f; 

    // --- NEW REFERENCES ---
    private Inventory playerInventory;
    private HeistManager heistManager;
    private PlayerStealthHandler playerStealth; // Reference to the stealth logic
    
    private bool playerInRange;
    private float currentHoldTimer = 0f;

    void Start()
    {
        // Setup Audio
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true; 
        audioSource.playOnAwake = false;
        audioSource.clip = rummageSound;

        // Initialize UI 
        if(interactText != null) interactText.gameObject.SetActive(false);
        if(holdProgressImage != null)
        {
            holdProgressImage.fillAmount = 0;
            holdProgressImage.gameObject.SetActive(false);
        }

        heistManager = FindObjectOfType<HeistManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Get all player components
            playerInventory = other.GetComponent<Inventory>();
            playerStealth = other.GetComponent<PlayerStealthHandler>(); // Get the stealth handler
            
            playerInRange = true;
            if(interactText != null) interactText.gameObject.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            ResetHold(); // Important: This stops the stealing flag
            if(interactText != null) interactText.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (playerInRange)
        {
            if (Input.GetKey(KeyCode.E))
            {
                ProcessHold();
            }
            else if (Input.GetKeyUp(KeyCode.E))
            {
                ResetHold();
            }
        }
    }

    void ProcessHold()
    {
        // --- NEW: TELL PLAYER WE ARE STEALING ---
        if (playerStealth != null)
        {
            playerStealth.isStealing = true; 
        }

        // 1. Play Sound
        if (!audioSource.isPlaying && rummageSound != null)
        {
            audioSource.Play();
        }

        // 2. Show UI
        if (holdProgressImage != null && !holdProgressImage.gameObject.activeSelf)
        {
            holdProgressImage.gameObject.SetActive(true);
        }

        // 3. Update Timer
        currentHoldTimer += Time.deltaTime;

        // 4. Update Fill
        if (holdProgressImage != null)
        {
            holdProgressImage.fillAmount = currentHoldTimer / holdDuration;
        }

        // 5. Check Completion
        if (currentHoldTimer >= holdDuration)
        {
            StealItem();
        }
    }

    void ResetHold()
    {
        currentHoldTimer = 0f;
        
        // --- NEW: STOP STEALING FLAG ---
        if (playerStealth != null)
        {
            playerStealth.isStealing = false;
        }

        // Stop Sound
        if (audioSource.isPlaying) audioSource.Stop();

        // Reset UI
        if (holdProgressImage != null)
        {
            holdProgressImage.fillAmount = 0f;
            holdProgressImage.gameObject.SetActive(false);
        }
    }

    void StealItem()
    {
        // Ensure flag is reset before object destruction
        if (playerStealth != null) playerStealth.isStealing = false;

        audioSource.Stop();

        if (playerInventory != null) playerInventory.AddItem(gameObject.name);
        if (heistManager != null) heistManager.AddStolenValue(itemValue);

        if(interactText != null) interactText.gameObject.SetActive(false);
        if(holdProgressImage != null) holdProgressImage.gameObject.SetActive(false);

        Destroy(gameObject);
    }
}