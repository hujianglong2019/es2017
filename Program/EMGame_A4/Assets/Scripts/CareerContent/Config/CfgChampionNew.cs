using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities;
using Sirenix.Utilities.Editor;
#endif

[CreateAssetMenu(fileName = "Champion.asset", menuName = "Config/Create Champion")]
[Serializable]
public class CfgChampionNew : ScriptableObject
{
    public enum StrongPeriod
    {
        EARLYGAME,
        MIDGAME,
        LATEGAME
    }

#if UNITY_EDITOR
    [LabelText("英雄ID")]
#endif
    public uint ID;

#if UNITY_EDITOR
    [LabelText("英雄名字")]
#endif
    public string _name;

#if UNITY_EDITOR
    [LabelText("方形头像(128*128)")]
#endif
    public Sprite _image;

#if UNITY_EDITOR
    [LabelText("圆形头像(128*128)")]
#endif
    public Sprite _simImage;

#if UNITY_EDITOR
    [LabelText("背景图(980*500)可选")]
#endif
    public Sprite _bgImage;

#if UNITY_EDITOR
    [LabelText("攻击类型(物攻AD.魔攻AP)")]
#endif
    public EMMobaChampionTag _tag = EMMobaChampionTag.AD;

#if UNITY_EDITOR
    [FoldoutGroup("基本信息")]
    [LabelText("血量.每级增加")]
    [IncrementalValue]
#endif
    public IncrementalValue _hp = new IncrementalValue();
#if UNITY_EDITOR
    [FoldoutGroup("基本信息")]
    [LabelText("物理攻击.每级增加")]
    [IncrementalValue]
#endif
    public IncrementalValue _ad = new IncrementalValue();            //物理攻击
#if UNITY_EDITOR
    [FoldoutGroup("基本信息")]
    [LabelText("魔法攻击.每级增加")]
    [IncrementalValue]
#endif
    public IncrementalValue _ap = new IncrementalValue();            //魔法攻击
#if UNITY_EDITOR
    [FoldoutGroup("基本信息")]
    [LabelText("物理防御.每级增加")]
    [IncrementalValue]
#endif
    public IncrementalValue _def = new IncrementalValue();           //物理防御
#if UNITY_EDITOR
    [FoldoutGroup("基本信息")]
    [LabelText("魔法防御.每级增加")]
    [IncrementalValue]
#endif
    public IncrementalValue _res = new IncrementalValue();           //魔法防御
#if UNITY_EDITOR
    [FoldoutGroup("基本信息")]
    [LabelText("物理穿透.每级增加")]
    [IncrementalValue]
#endif
    public IncrementalValue _adPenetration = new IncrementalValue(); //物理穿透
#if UNITY_EDITOR
    [FoldoutGroup("基本信息")]
    [LabelText("魔法穿透.每级增加")]
    [IncrementalValue]
#endif
    public IncrementalValue _apPenetration = new IncrementalValue(); //魔法穿透


#if UNITY_EDITOR
    [FoldoutGroup("基本信息")]
    [LabelText("移动范围")]
#endif
    public int _moveRange = 1;

#if UNITY_EDITOR
    [FoldoutGroup("基本信息")]
    [LabelText("攻击距离")]
#endif
    public float _attackRange = 1;

#if UNITY_EDITOR
    [FoldoutGroup("基本信息")]
    [LabelText("生存能力")]
    [Range(0, 100)]
    [HideInInspector]
#endif
    public int _defenseAbility = 50;

#if UNITY_EDITOR
    [FoldoutGroup("基本信息")]
    [LabelText("攻击能力")]
    [Range(0, 100)]
    [HideInInspector]
#endif
    public int _offenseAbility = 50;

#if UNITY_EDITOR
    [LabelText("英雄技能类型")]
    [HeroCharacter]
#endif
    public List<Character> _role = new List<Character>() { new Character()};

#if UNITY_EDITOR
    [FoldoutGroup("强势期")]
    [LabelText("强势期标签")]
#endif
    public StrongPeriod _strongPeriod;

#if UNITY_EDITOR
    [FoldoutGroup("强势期")]
    [LabelText("关键等级")]
    [KeyValueBuff]
#endif
    public List<KeyValueBuff> _keyLevel;

#if UNITY_EDITOR
    [LabelText("经济影响")]
    [KeyValueBuff]
#endif
    public List<KeyValueBuff> _keyECO;

#if UNITY_EDITOR
    [LabelText("搭配英雄")]
    [ChampionRelation]
#endif
    public List<ChampionRelation> _relationTeam;

#if UNITY_EDITOR
    [LabelText("克制英雄")]
    [ChampionRelation]
#endif
    public List<ChampionRelation> _relationFight;

    public CfgChampionNew Clone()
    {
        return (CfgChampionNew)MemberwiseClone();
    }

    [Serializable]
    public class Character
    {
        public EMCharacter _role = EMCharacter.Fighters;
        public int _roleAbility = 5;
    }

    [Serializable]
    public class ChampionRelation
    {
#if UNITY_EDITOR
        [SelectChampion]
#endif
        public uint _champion;

#if UNITY_EDITOR
        [ReadOnly]
        [LabelText("生效条件描述")]
        [CustomValueDrawer("DrawValueDesc")]
#endif
        public string _valueDesc;

#if UNITY_EDITOR
        [LabelText("生效条件")]
#endif
        public List<CfgChampionBuffCondition> _conditions;

        public CfgChampionBuff _buff;

#if UNITY_EDITOR
        string DrawValueDesc(string value, GUIContent label)
        {
            string str = "";

            for(int i=0;i< _conditions.Count;i++)
            {
                str += _conditions[i].ToString() + "\n";
            }

            if (!string.IsNullOrEmpty(str))
            {
                SirenixEditorGUI.BeginIndentedHorizontal();

                var hideLabel = label == null;
                if (hideLabel == false)
                {
                    GUILayout.Label(label, GUILayoutOptions.Width(EditorGUIUtility.labelWidth - 4).ExpandWidth(false));
                }
                else
                {
                    GUILayout.Space(5);
                }

                GUILayout.TextArea(str);

                SirenixEditorGUI.EndIndentedHorizontal();
            }

            return "";
        }
#endif
    }

    [Serializable]
    public class KeyValueBuff
    {
        public int _key;
        public CfgChampionBuff _buff;
    }

    public string GetEditorLabel()
    {
        string label = ID.ToString() + _name + "_" + _tag;
        foreach (var role in _role)
        {
            label += "_" + role._role + role._roleAbility.ToString();
        }
        return label;
    }
}

[Serializable]
public class IncrementalValue
{
    public float _base;
    public float _add;
}
