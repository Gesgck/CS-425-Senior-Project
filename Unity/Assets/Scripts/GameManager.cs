using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using Yarn.Unity;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Persistent State")]
    public Vector2 lastPosition;
    public string previousSceneName;
    private HashSet<string> defeatedEnemies = new HashSet<string>();

    private void Awake()
    {
        //Enforce Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // Destroy duplicate copies
            return;
        }

        Instance = this;

        // Prevent this object from being destroyed
        DontDestroyOnLoad(gameObject);
    }

    // Method to handle scene transitions cleanly
    public void ChangeScene(string targetSceneName)
    {
        previousSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(targetSceneName);
    }

    // Check if an enemy has already been beaten
    public bool IsEnemyDefeated(string enemyID)
    {
        return defeatedEnemies.Contains(enemyID);
    }

    // Mark an enemy as defeated
    public void DefeatEnemy(string enemyID)
    {
        if (!string.IsNullOrEmpty(enemyID) && !defeatedEnemies.Contains(enemyID))
        {
            defeatedEnemies.Add(enemyID);
        }
    }

    // Lock and key code
    private HashSet<string> collectedKeys = new HashSet<string>();

    public bool HasKey(string keyID)
    {
        return !string.IsNullOrEmpty(keyID) && collectedKeys.Contains(keyID);
    }

    public void CollectKey(string keyID)
    {
        if (!string.IsNullOrEmpty(keyID))
        {
            collectedKeys.Add(keyID);
        }
    }
    [YarnCommand("Reset")]
    public static void ResetCommand()
    {
        if (Instance != null)
        {
            Instance.ResetProgress();
        }
    }

    public void ResetProgress()
    {
        collectedKeys.Clear();
        defeatedEnemies.Clear();
    }
}