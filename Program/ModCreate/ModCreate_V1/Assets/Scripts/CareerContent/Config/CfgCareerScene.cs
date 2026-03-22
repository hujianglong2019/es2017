using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
#endif

[Serializable]
public class CfgCareerScene
{
#if UNITY_EDITOR
    [ReadOnly]
    [LabelText("场景ID")]
#endif
    public uint ID;

#if UNITY_EDITOR
    [LabelText("上一层场景")]
    [SelectScene]
#endif
    public uint _parentSceneID;

#if UNITY_EDITOR
    [SelectLocalization]
    [LabelText("场景名称")]
#endif
    public string _name;

#if UNITY_EDITOR
    [LabelText("地图标志")]
#endif
    public Sprite _icon;

#if UNITY_EDITOR
    [LabelText("地图标志-背景")]
#endif
    public Sprite _icon_bg;

#if UNITY_EDITOR
    [LabelText("背景音乐")]
#endif
    public AudioClip _bgAudio;

#if UNITY_EDITOR
    [ListDrawerSettings(IsReadOnly = true)]
    [LabelText("3个时间段的环境音（白天，自由时间，晚上）可空")]
#endif
    public AudioClip[] _environmentalSound = new AudioClip[3];

#if UNITY_EDITOR
    [ListDrawerSettings(IsReadOnly = true)]
    [LabelText("3个时间段的预制件（白天，自由时间，晚上）可空")]
#endif
    public GameObject[] _prefabs = new GameObject[3];

    public List<CfgCareerCondition> _activeConditions;

    public List<CfgCareerCondition> _openConditions;

    [HideInInspector]
    public float _rangeTop;
    [HideInInspector]
    public float _rangeBottom;
    [HideInInspector]
    public float _rangeLeft;
    [HideInInspector]
    public float _rangeRight;
    [HideInInspector]
    public float _rangeEnd;
    //public List<CfgCareerSceneAccess> _accesses;

    public CfgCareerScene Clone()
    {
        return (CfgCareerScene)this.MemberwiseClone();
    }
}

[Serializable]
public class CfgCareerSceneAccess
{
#if UNITY_EDITOR
    [SelectScene]
#endif
    public uint _toScene;

    [HideInInspector]
    public Position2Float _position;
}

[Serializable]
public class CfgCareerScenePosition
{
    public uint _sceneID;
    public Position2Float _position;
}
