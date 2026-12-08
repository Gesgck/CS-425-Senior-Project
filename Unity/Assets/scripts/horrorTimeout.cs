using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTimeout : MonoBehaviour
{
    [Tooltip("Time in seconds before the scene changes")]
    public float timeoutDuration = 33.0f;

    [Tooltip("Exact name of the scene to load")]
    public string nextSceneName;

    void Start()
    {
        StartCoroutine(WaitAndLoadScene());
    }

    private IEnumerator WaitAndLoadScene()
    {
        // Wait for the specified timeout duration
        yield return new WaitForSeconds(timeoutDuration);

        // Load the target scene
        SceneManager.LoadScene(nextSceneName);
    }
}