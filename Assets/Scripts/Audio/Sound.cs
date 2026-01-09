using UnityEngine.Audio;
using UnityEngine;
using System;

[Serializable]
public class Sound
{
    public string name;

    public AudioClip clip;

    [Range(0f,2f)]public float pitch;
    [Range(0,1)]public float volume;
    public bool isLoop;

    [HideInInspector]
    public AudioSource source;
}
