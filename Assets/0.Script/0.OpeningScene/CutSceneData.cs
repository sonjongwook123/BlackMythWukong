using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "CutSceneData", menuName = "CutScene/New Data")]
public class CutSceneData : ScriptableObject
{
    public List<BigGroupActor> bigGroupActors;
    public List<Actor> actors;
    public List<cutData> cutList;
    public bool isCameraPosOriginWhenEnd = false;
    public bool isSceneChangeWhenEnd = false;
    public string nextSceneName = "";
}

[Serializable]
public class cutData
{
    public float cutTime;
    public List<subTitleData> subTitleList;
    public List<CutAudioClip> audioClips;
    public List<ActingData> actingList;
    public List<CameraData> cameraDataList;
    public bool isChangeMusic = false;
    public MusicData musicData;
}

[Serializable]
public class MusicData
{
    public Enums.Bgm bgm;
}

[Serializable]
public class CameraData
{
    public Vector3 position;
    public Vector3 rotation;
    public float time;
}

[Serializable]
public class VfxObject
{
    public GameObject prefab;
    public Vector3 position;
    public Vector3 rotation;
    public float time;
}

[Serializable]
public class subTitleData
{
    public float showTime;
    public string subTitle;
}

public enum ActingType
{
    Move,
    ImpossibleMove,
    Explosion,
    Emotion,
    Attack
}

[Serializable]
public class ActingData
{
    public string actorName;
    public ActingType actingType;
    public ActorAudioData  actorAudioData;
}

[Serializable]
public class CutAudioClip
{
    public float playTime;
    public AudioClip clip;
}

[Serializable]
public enum DestroyType
{
    NoDestroy,
    WillDestroy
}

[Serializable]
public enum AudioType
{
    Voice,
    Emotion
}

[Serializable]
public enum AudioVoiceType
{
    Talk,
    Attack,
    Damaged,
}

[Serializable]
public enum AudioEmotionType
{
    Happy,
    Angry,
    Sad,
    Ambress
}

[Serializable]
public abstract class ActingAble
{
    public string name;
    public Vector3 position;
}

[Serializable]
public class Actor: ActingAble
{
    public GameObject actPrefab;
    public List<ActorAudioClip> audioClips;
}

[Serializable]
public class BigGroupActor: ActingAble
{
    public List<Actor> actors;
}

[Serializable]
public class ActorAudioClip
{
    public AudioType  audioType;
    public AudioVoiceType audioVoiceType;
    public AudioEmotionType audioEmotionType;
    public AudioClip audioClip;
    public string clipId;
}

[Serializable]
public class ActorAudioData
{
    public AudioClip clip;
}