using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;

public class YarnSceneCommands : MonoBehaviour
{
    [SerializeField] private string sceneName;
    public void ChangeScene()
    {
                SceneManager.LoadScene(sceneName);
    }

    
    [YarnCommand("LoadScene")]
    public static void ChangeSceneYarn(string scene)
    {
                SceneManager.LoadScene(scene);
    }
    // [YarnCommand("playMusic")]
    // public class musicPlay: MonoBehavior
    // {
    
    // public AudioClip musicTrack; 
    // private AudioSource audioSource;

    // void Awake()
    // {
    //     audioSource = GetComponent<AudioSource>();
    //     audioSource.clip = musicTrack;
    //     audioSource.loop = true;
    // }

    // void Start()
    // {
    //     PlayMusic();
    // }

    // public void PlayMusic()
    // {
    //     if (audioSource != null && musicTrack != null && !audioSource.isPlaying)
    //     {
    //         audioSource.Play();
    //     }
    // }
    // }
}