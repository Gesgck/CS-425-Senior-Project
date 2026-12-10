using System.Linq;
using UnityEditor;
using UnityEngine;

public static class CheckVoiceClips
{
    [MenuItem("Tools/Check Voice Clips")]
    static void Check()
    {
        foreach (var path in AssetDatabase.GetAllAssetPaths()
                     .Where(p => p.EndsWith(".yarnproject")))
        {
            int clips = AssetDatabase.GetDependencies(path, true)
                .Count(d => AssetDatabase.GetMainAssetTypeAtPath(d) == typeof(AudioClip));

            Debug.Log($"{path} links to {clips} audio clips");
        }
    }
}