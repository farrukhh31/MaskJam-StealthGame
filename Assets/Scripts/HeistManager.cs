using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement; // Required for switching scenes

public class HeistManager : MonoBehaviour
{
    [Header("UI Components")]
    public Image progressBar;
    
    [Header("Scene Settings")]
    public string winSceneName = "WinScene"; // Type the EXACT name of your Win Scene here

    [Header("Game Settings")]
    public float totalValueNeeded = 100f;

    private float currentStolenValue = 0f;
    private bool gameEnded = false;

    void Start()
    {
        if (progressBar != null) progressBar.fillAmount = 0;
    }

    public void AddStolenValue(float value)
    {
        if (gameEnded) return;

        currentStolenValue += value;

        // Update UI
        float fillPercentage = currentStolenValue / totalValueNeeded;
        if (progressBar != null) progressBar.fillAmount = fillPercentage;

        // Check for Win
        if (currentStolenValue >= totalValueNeeded)
        {
            WinGame();
        }
    }

    void WinGame()
    {
        if (gameEnded) return;
        gameEnded = true;

        if(progressBar != null) progressBar.fillAmount = 1f;
        Debug.Log("You Win!");

        // Switch Scene Immediately
        SceneManager.LoadScene(winSceneName);
    }
}