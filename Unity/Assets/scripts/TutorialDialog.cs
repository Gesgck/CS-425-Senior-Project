using UnityEngine;
using Yarn.Unity;

public class TutorialDialog : MonoBehaviour
{
    [SerializeField] private DialogueRunner dialogueRunner;
    public static bool HasPlayed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetFlag() => HasPlayed = false;

    private void Start()
    {
        if (HasPlayed) return;

        HasPlayed = true;
        dialogueRunner.StartDialogue("TutorialStart");

    }
}

public static class MapPause
{
    public static bool IsPaused { get; private set; }

    [YarnCommand("Pause")]
    public static void PauseMap() => IsPaused = true;

    [YarnCommand("Start")]
    public static void ResumeMap() => IsPaused = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetFlag() => IsPaused = false;
}