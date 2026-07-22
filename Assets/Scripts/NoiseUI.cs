using UnityEngine;
using UnityEngine.UI;

public class NoiseUI : MonoBehaviour
{
    [Header("UI References")]
    public Image environmentBar; // The "Safe Limit" bar (Green)
    public Image playerBar;      // The player's actual noise (White)
    public PlayerStealthHandler player;

    [Header("Settings")]
    public float maxPossibleNoise = 100f; // Max volume for the bars (e.g., Thunder is 100)
    public Color safeColor = Color.white;
    public Color dangerColor = Color.red;

    void Update()
    {
        if (NoiseManager.Instance == null || player == null) return;

        // 1. Get Values
        float envNoise = NoiseManager.Instance.CurrentNoiseLevel;
        float playerNoise = player.CurrentNoiseOutput;

        // 2. Update Environment Bar (The Cover)
        // We normalize by dividing by 100 to get a 0.0 to 1.0 value for fillAmount
        environmentBar.fillAmount = Mathf.Lerp(environmentBar.fillAmount, envNoise / maxPossibleNoise, Time.deltaTime * 5f);

        // 3. Update Player Bar (The Noise)
        playerBar.fillAmount = Mathf.Lerp(playerBar.fillAmount, playerNoise / maxPossibleNoise, Time.deltaTime * 10f);

        // 4. Visual Feedback (Turn Red if too loud)
        if (playerNoise > envNoise)
        {
            playerBar.color = dangerColor;
        }
        else
        {
            playerBar.color = safeColor;
        }
    }
}