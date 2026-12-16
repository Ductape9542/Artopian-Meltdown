using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class SoundEffectLibrary : MonoBehaviour
{
    [SerializeField] private SoundEffectGroup[] soundEffectGRoups;
    private Dictionary<string, List<AudioClip>> soundDictionary;

    private void Awake()
    {
        soundDictionary = new Dictionary<string, List<AudioClip>>();

        if (soundEffectGRoups == null) return;

        foreach (SoundEffectGroup group in soundEffectGRoups)
        {
            if (!string.IsNullOrEmpty(group.name) && group.audioClips != null)
            {
                soundDictionary[group.name] = group.audioClips;
            }
        }
    }

    internal AudioClip GetRandomClip(string soundName)
    {
        if (soundDictionary != null && soundDictionary.TryGetValue(soundName, out List<AudioClip> clips) && clips.Count > 0)
        {
            return clips[UnityEngine.Random.Range(0, clips.Count)];
        }

        Debug.LogWarning($"Sound '{soundName}' not found or has no clips in SoundEffectLibrary.");
        return null;
    }


[System.Serializable]
public struct SoundEffectGroup
{
    public string name;
    public List<AudioClip> audioClips;
}
}

