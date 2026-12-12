using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public GameEventSO winEvent;
    public GameEventSO healthChangedEvent;
    public HealthSO health;
    public KillCounterSO killCounter;
    public GameObject endPanel;
    public TMP_Text endText;

    private bool gameOver;

    private void Awake()
    {
        Time.timeScale = 1f;
        health.ResetHealth();
        if (killCounter != null) killCounter.killCount = 0;
        endPanel.SetActive(false);
    }

    private void OnEnable()
    {
        winEvent.OnRaised += Win;
        healthChangedEvent.OnRaised += CheckHealth;
    }

    private void OnDisable()
    {
        winEvent.OnRaised -= Win;
        healthChangedEvent.OnRaised -= CheckHealth;
    }

    private void Update()
    {
        if (gameOver && Keyboard.current.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private void Win()
    {
        EndGame("You Win!");
    }

    private void CheckHealth()
    {
        if (health.currentHealth <= 0f) EndGame("You Lose!");
    }

    private void EndGame(string message)
    {
        if (gameOver) return;
        gameOver = true;

        Debug.Log("Game over: " + message);
        Time.timeScale = 0f;
        endText.text = message + "\nPress R to restart";
        endPanel.SetActive(true);
    }
}
