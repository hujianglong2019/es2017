using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
#endif


[CreateAssetMenu(fileName = "TrainPlan.asset", menuName = "Config/Create TrainPlan")]
[Serializable]
public class CfgCareerTrainPlan : ScriptableObject
{
    public uint ID;

#if UNITY_EDITOR
    [SelectLocalization]
#endif
    public string _name;

    public Sprite _icon;

    public int _level;

#if UNITY_EDITOR
    [InfoBox("选手经验")]
#endif
    public int _exp = 100;
#if UNITY_EDITOR
    [InfoBox("可选英雄数量")]
#endif
    public int _heroCount = 1;

#if UNITY_EDITOR
    [InfoBox("是否通用理解")]
#endif
    public bool _isCommon = false;
#if UNITY_EDITOR
    [InfoBox("是否可以全选")]
#endif
    public bool _isAll = false;
#if UNITY_EDITOR
    [InfoBox("英雄类型")]
    [HideIf("_isAll")]
#endif
    public EMCharacter _character = EMCharacter.Assassin;
#if UNITY_EDITOR
    [InfoBox("理解数量")]
#endif
    public int _understand = 2;
#if UNITY_EDITOR
    [InfoBox("行动力消耗")]
#endif
    public int _stamina = 10;
#if UNITY_EDITOR
    [InfoBox("粉丝消耗")]
#endif
    public int _fans = 0;

#if UNITY_EDITOR
    [InfoBox("社会属性")]
#endif
    public EMCareerCharacter _roleCharacter = EMCareerCharacter.Aesthetic;

#if UNITY_EDITOR
    [InfoBox("社会属性消耗")]
#endif
    public int _roleCharacterAbility = 0;

#if UNITY_EDITOR
    [InfoBox("压力增加")]
#endif
    public int _stress = 10;
}
