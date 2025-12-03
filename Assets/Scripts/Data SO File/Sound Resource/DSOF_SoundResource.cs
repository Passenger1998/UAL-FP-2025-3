using System.Collections.Generic;
using UnityEngine;

public enum SoundType
{
    BGM,
    SFX,
    VOICE
}

[System.Serializable]
public struct SoundResource
{
    public string soundName;
    public AudioClip audioClip;
    public SoundType soundType;
}

[CreateAssetMenu(menuName = "Data SO File/Sound Resource", fileName = "Sound Resource")]
public class DSOF_SoundResource : ScriptableObject
{
    [SerializeField] private List<SoundResource> bttaleBGMList = new List<SoundResource>();
    public List<SoundResource> BattleBGMList { get { return bttaleBGMList; } }
    [SerializeField] private List<SoundResource> soundEffectList = new List<SoundResource>();
    public List<SoundResource> SoundEffectList { get { return soundEffectList; } }
}