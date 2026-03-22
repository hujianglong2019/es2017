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

public enum TalentType
{
    Talent,
    SkillEffect,
    SkillAttck
}


[CreateAssetMenu(fileName = "Talent.asset", menuName = "Config/Create Talent")]
[Serializable]
public class CfgCareerTalent : ScriptableObject
{
#if UNITY_EDITOR
    [LabelText("ID 不可重复")]
#endif
    public uint ID;

#if UNITY_EDITOR
    [SelectLocalization]
    [LabelText("名字")]
#endif
    public string _name;


#if UNITY_EDITOR
    [LabelText("类型（Talent 天赋，SkillEffect 英雄技巧效果，SkillAttck 英雄技巧）")]
#endif
    public TalentType _talentType;

#if UNITY_EDITOR
    [HideIf("_talentType", TalentType.SkillAttck)]
    [HideIf("_talentType", TalentType.Talent)]
    [LabelText("英雄技巧分类(物理.魔法)")]
#endif
    public EMMobaChampionTag _tag = EMMobaChampionTag.AD;

#if UNITY_EDITOR
    [LabelText("天赋装备条件:英雄必须满足列表所有定位")]
    [HideIf("_talentType", TalentType.SkillEffect)]
    [HideIf("_talentType", TalentType.SkillAttck)]
#endif
    public List<EMCharacter> _heroRequire = new List<EMCharacter>();

#if UNITY_EDITOR
    [PreviewField(64, Sirenix.OdinInspector.ObjectFieldAlignment.Left)]
    [LabelText("图标（128*128）")]
    [HideIf("_talentType", TalentType.SkillEffect)]
#endif
    public Sprite _imageIcon;


#if UNITY_EDITOR
    [LabelText("消耗精神值(每次使用)")]
    [HideIf("_talentType", TalentType.SkillEffect)]
    [HideIf("_talentType", TalentType.SkillAttck)]
#endif
    public int _cost = 50;

#if UNITY_EDITOR
    [LabelText("攻击距离(为0时将取英雄的攻击距离)")]
    [HideIf("_talentType", TalentType.SkillEffect)]
    [HideIf("_talentType", TalentType.SkillAttck)]
#endif
    public float _range = 1;

#if UNITY_EDITOR
    [HideInInspector]
#endif
    public bool _cross = false;

#if UNITY_EDITOR
    [LabelText("释放目标(所有，敌方，队友，自己)")]
#endif
    public TalentTarget _target;

#if UNITY_EDITOR
    [LabelText("释放范围类型(单个，多个，所有)")]
    [HideIf("_talentType", TalentType.SkillEffect)]
#endif
    public TalentTargetCount _targetCount = TalentTargetCount.Single;

#if UNITY_EDITOR
    [ShowIf("_targetCount", TalentTargetCount.Multiple)]
    [HideIf("_talentType", TalentType.SkillEffect)]
    [LabelText("释放范围)")]
#endif
    public float _area;

#if UNITY_EDITOR
    [ReadOnly]
    [LabelText("生效条件公式描述")]
    [CustomValueDrawer("DrawValueDesc")]
#endif
    public string _successRateDesc;

#if UNITY_EDITOR
    [LabelText("生效条件公式")]
#endif
    public List<CfgCareerTalentValue> _successRate = new List<CfgCareerTalentValue>() { new CfgCareerTalentValue() };

#if UNITY_EDITOR
    [LabelText("效果")]
#endif
    public List<CfgCareerTalentEffect> _effects;

#if UNITY_EDITOR
    [LabelText("SpecialEffect(特殊效果)")]
#endif
    public bool _haveSpecialEffect;
#if UNITY_EDITOR
    [ShowIf("_haveSpecialEffect")]
#endif
    public List<CfgCareerTalentSpecialEffect> _specialEffects;

    public CfgCareerTalent Clone()
    {
        return (CfgCareerTalent)this.MemberwiseClone();
    }

    /// <summary>
    /// 检查英雄是否满足天赋装备条件
    /// </summary>
    /// <param name="hero"></param>
    /// <returns></returns>
    public bool HeroRequireCheck(CfgChampionNew hero)
    {
        if (_heroRequire.Count > 0)
        {
            List<EMCharacter> heroCharacters = new List<EMCharacter>();
            foreach (var role in hero._role)
            {
                heroCharacters.Add(role._role);
            }

            foreach (var item in _heroRequire)
            {
                if (item != EMCharacter.NONE && !heroCharacters.Contains(item))
                {
                    return false;
                }
            }
        }
        return true;
    }

#if UNITY_EDITOR
    string DrawValueDesc(string value, GUIContent label)
    {
        string str = "触发成功条件： 随机（0,1）< 公式值 \n";
        str += "公式:\n";
        int bracketIndex = 0;
        if (null != _successRate)
        {
            foreach (var item in _successRate)
            {
                switch (item._type)
                {
                    case TalentFormulaType.Bracket:
                        str += bracketIndex % 2 == 0 ? "(" : ")";
                        bracketIndex++;
                        break;
                    case TalentFormulaType.Add:
                        str += "+";
                        break;
                    case TalentFormulaType.Subtract:
                        str += "-";
                        break;
                    case TalentFormulaType.Multiply:
                        str += "*";
                        break;
                    case TalentFormulaType.Divide:
                        str += "/";
                        break;
                    case TalentFormulaType.Value:
                        str += item._value.ToString();
                        break;
                    case TalentFormulaType.Percent:
                        str += item._percent.ToString() + "%";
                        break;
                    case TalentFormulaType.HeroAbility:
                        str += "Hero_" + item._championAbility;
                        break;
                    case TalentFormulaType.HeroCharacter:
                        str += "Character_" + item._character;
                        break;
                    case TalentFormulaType.PlayerAbility:
                        str += "Player_" + item._ability;
                        break;
                    case TalentFormulaType.TargetHeroAbility:
                        str += "TargetHero_" + item._targetChampionAbility;
                        break;
                    case TalentFormulaType.TargetHeroCharacter:
                        str += "TargetCharacter_" + item._targetCharacter;
                        break;
                    case TalentFormulaType.TargetPlayerAbility:
                        str += "TargetPlayer_" + item._targetAbility;
                        break;
                    default:
                        str += item._type.ToString();
                        break;
                }
            }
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

    [Serializable]
    public class CfgCareerTalentEffect
    {
#if UNITY_EDITOR
       [LabelText("类型")]
#endif
        public TalentEffectType _type;

#if UNITY_EDITOR
        [ShowIf("_type", TalentEffectType.CauseDamage)]
        [LabelText("伤害类型（根据英雄类型,物理,魔法）")]
#endif
        public TalentCauseDamageType _damageType = TalentCauseDamageType.Hero;

#if UNITY_EDITOR
        [ShowIf("_type", TalentEffectType.ChangeSelfChampionAbility_InSim)]
#endif
        public EMMobaChampionAbility _championAbility = EMMobaChampionAbility.DEF;

#if UNITY_EDITOR
        [ShowIf("_type", TalentEffectType.ChangeTargetChampionAbility_InSim)]
#endif
        public EMMobaChampionAbility _targetChampionAbility;

#if UNITY_EDITOR
        [ShowIf("_type", TalentEffectType.ChangeSelfChampionAbility_InBattle)]
#endif
        public EMMobaChampionAbility _championAbilityTemp;

#if UNITY_EDITOR
        [ShowIf("_type", TalentEffectType.ChangeTargetChampionAbility_InBattle)]
#endif
        public EMMobaChampionAbility _targetChampionAbilityTemp;

#if UNITY_EDITOR
        [ShowIf("_type", TalentEffectType.ChangeSelfChampionAbilityPercent_InSim)]
#endif
        public EMMobaChampionAbility _championAbilityPercent;

#if UNITY_EDITOR
        [ShowIf("_type", TalentEffectType.ChangeSelfChampionAbilityAfterAction_InBattle)]
#endif
        public EMMobaChampionAbility _championAbilityAfterAction;

#if UNITY_EDITOR
        [ShowIf("_type", TalentEffectType.Burst_InSim)]
#endif
        public int _burstCD = 3;

#if UNITY_EDITOR
        [ShowIf("_type", TalentEffectType.Burst_InSim)]
#endif
        public float _inBurstCoef = 3;

#if UNITY_EDITOR
        [ShowIf("_type", TalentEffectType.Burst_InSim)]
#endif
        public float _outBurstCoef = 0.3f;

#if UNITY_EDITOR
        [ShowIf("_type", TalentEffectType.TransferAbilityPercent_InBattle)]
#endif
        public EMGameAblilityMoba _transferAbility;

#if UNITY_EDITOR
        [ShowIf("_type", TalentEffectType.ChangeTargetAbilityValue_InBattle)]
#endif
        public EMGameAblilityMoba _targetAbility;

#if UNITY_EDITOR
        [ShowIf("_type", TalentEffectType.ChangeTargetAbilityPercent_InBattle)]
#endif
        public EMGameAblilityMoba _targetAbilityPercent;

#if UNITY_EDITOR
        [ShowIf("_type", TalentEffectType.ChangeSelfChampionAbilityPercent_InBattle)]
#endif
        public EMMobaChampionAbility _selfChampionAbilityPercentTemp;

#if UNITY_EDITOR
        [ShowIf("_type", TalentEffectType.ChangeTargetChampionAbilityPercent_InBattle)]
#endif
        public EMMobaChampionAbility _targetChampionAbilityPercentTemp;

#if UNITY_EDITOR
        [HideIf("_type", TalentEffectType.SkillAttack_Dart_AD)]
        [HideIf("_type", TalentEffectType.SkillAttack_Dart_AP)]
        [HideIf("_type", TalentEffectType.SkillAttack_RemotePoke_AD)]
        [HideIf("_type", TalentEffectType.SkillAttack_RemotePoke_AP)]
        [HideIf("_type", TalentEffectType.SkillAttack_MeleeAttack_AD)]
        [HideIf("_type", TalentEffectType.SkillAttack_MeleeAttack_AP)]
        [HideIf("_type", TalentEffectType.SkillAttack_Protect_AD)]
        [HideIf("_type", TalentEffectType.SkillAttack_Protect_AP)]
        [LabelText("作用类型（瞬发，持续）")]
#endif
        public TalentEffectEntry _entry = TalentEffectEntry.Instant;

#if UNITY_EDITOR
        [HideIf("_entry", TalentEffectEntry.Instant)]
#endif
        public List<CfgCareerTalentValue> _entryTime;

#if UNITY_EDITOR
        [ReadOnly]
        [LabelText("描述")]
        [CustomValueDrawer("DrawValueDesc")]
#endif
        public string _valueDesc;


#if UNITY_EDITOR
        [LabelText("公式")]
#endif
        public List<CfgCareerTalentValue> _value;

#if UNITY_EDITOR
        string DrawValueDesc(string value, GUIContent label)
        {
            string str = LocalizationWindow.GetString("STRINGS.CAREER.EDITORTIP.TALENT_EFFECT_TYPE." + _type.ToString().ToUpper());
            str += "\n";

            if (_entry == TalentEffectEntry.Instant)
            {
                str += "(瞬发)\n";
            }
            else if (_entry == TalentEffectEntry.Continuous)
            {
                str += "(持续)\n";
            }

            int bracketIndex = 0;
            if (null != _value)
            {
                foreach (var item in _value)
                {
                    switch (item._type)
                    {
                        case TalentFormulaType.Bracket:
                            str += bracketIndex % 2 == 0 ? "(" : ")";
                            bracketIndex++;
                            break;
                        case TalentFormulaType.Add:
                            str += "+";
                            break;
                        case TalentFormulaType.Subtract:
                            str += "-";
                            break;
                        case TalentFormulaType.Multiply:
                            str += "*";
                            break;
                        case TalentFormulaType.Divide:
                            str += "/";
                            break;
                        case TalentFormulaType.Value:
                            str += item._value.ToString();
                            break;
                        case TalentFormulaType.Percent:
                            str += item._percent.ToString() + "%";
                            break;
                        case TalentFormulaType.HeroAbility:
                            str += "Hero_" + item._championAbility;
                            break;
                        case TalentFormulaType.HeroCharacter:
                            str += "Character_" + item._character;
                            break;
                        case TalentFormulaType.PlayerAbility:
                            str += "Player_" + item._ability;
                            break;
                        case TalentFormulaType.TargetHeroAbility:
                            str += "TargetHero_" + item._targetChampionAbility;
                            break;
                        case TalentFormulaType.TargetHeroCharacter:
                            str += "TargetCharacter_" + item._targetCharacter;
                            break;
                        case TalentFormulaType.TargetPlayerAbility:
                            str += "TargetPlayer_" + item._targetAbility;
                            break;
                        default:
                            str += item._type.ToString();
                            break;
                    }
                }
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
    public class CfgCareerTalentSpecialEffect
    {
        public TalentSpecialEffectCondition _condition;
        public List<CfgCareerTalentEffect> _effects;
    }

    [Serializable]
    public class CfgCareerTalentValue
    {
        public TalentFormulaType _type = TalentFormulaType.Value;

        [HideInInspector]
        public bool _opposite = false;

#if UNITY_EDITOR
        [ShowIf("_type", TalentFormulaType.Value)]
#endif
        public float _value = 1;

#if UNITY_EDITOR
        [ShowIf("_type", TalentFormulaType.Percent)]
#endif
        public float _percent = 0.1f;

#if UNITY_EDITOR
        [ShowIf("_type", TalentFormulaType.PlayerAbility)]
#endif
        public EMGameAblilityMoba _ability = EMGameAblilityMoba.judgement;

#if UNITY_EDITOR
        [ShowIf("_type", TalentFormulaType.HeroCharacter)]
#endif
        public EMCharacter _character = EMCharacter.Fighters;

#if UNITY_EDITOR
        [ShowIf("_type", TalentFormulaType.TargetPlayerAbility)]
#endif
        public EMGameAblilityMoba _targetAbility = EMGameAblilityMoba.judgement;

#if UNITY_EDITOR
        [ShowIf("_type", TalentFormulaType.TargetHeroCharacter)]
#endif
        public EMCharacter _targetCharacter = EMCharacter.Fighters;

#if UNITY_EDITOR
        [ShowIf("_type", TalentFormulaType.HeroAbility)]
#endif
        public EMMobaChampionAbility _championAbility = EMMobaChampionAbility.HP;

#if UNITY_EDITOR
        [ShowIf("_type", TalentFormulaType.TargetHeroAbility)]
#endif
        public EMMobaChampionAbility _targetChampionAbility;

    }

    public enum TalentEffectEntry //触发类型
    {
        Instant,      //瞬时
        Continuous,   //持续
    }

    public enum TalentTarget
    {
        Any,
        Enemy,
        Friend,
        Self
    }

    public enum TalentTargetCount
    {
        Single,
        Multiple,
        All,
    }

    public enum TalentFormulaType
    {
        Value = 0, //数值
        Percent = 1, //百分数

        Bracket = 10, //括号
        //LeftBracket = 11,
        //RightBracket = 12,

        PlayerAbility = 20, //选手能力
        HeroCharacter = 21, //英雄定位
        HeroAbility = 22,   //英雄属性
        TargetPlayerAbility = 25,   //目标选手能力
        TargetHeroCharacter = 26,   //目标英雄定位
        TargetHeroAbility = 27,     //目标英雄属性
        HeroTotalAttack = 28 , //英雄双攻总和

        Add = 31, //加
        Subtract = 32, //减
        Multiply = 33, //乘
        Divide = 34, //除
    }

    public enum TalentEffectCondition
    {
        None,
        ChampionLevel
    }

    public enum TalentEffectType
    {
        CauseDamage = 0,        //造成伤害
        CauseRecovery = 1,      //回血

        ChangeTargetStress = 5,        //改变目标单位的压力
        ChangeSelfStress = 6,          //改变自己的压力
        ChangeTargetSpirit = 7,       //改变目标的精神 
        ChangeSelfSpirit = 8,         //改变自己的精神 

        ChangeTargetChampionAbility_InSim = 9, //改变目标英雄能力
        ChangeSelfChampionAbility_InSim = 10,  //改变自己英雄能力
        ChangeTargetChampionAbility_InBattle = 11, //临时改变目标英雄能力
        ChangeSelfChampionAbility_InBattle = 12,   //临时改变自己英雄能力

        ChangeTargetActValue = 14,      //改变目标当前行动值
        ClearTargetActValue = 15,       //清零目标行动值
        ChangeTargetActSpeedValue = 16,      //改变目标行动条速度值
        ChangeSelfActSpeedValue = 17,        //改变自己行动条速度值
        ChangeTargetActSpeedPercent_InBattle = 18,      //改变目标行动条速度比率
        ChangeSelfActSpeedPercent_InBattle = 19,        //改变自己行动条速度比率

        LimitTargetActValue = 20,        //改变目标初始行动值
        LimitSelfActValue = 21,          //改变自己初始行动值

        ChangeSelfChampionAbilityPercent_InSim = 30,  //百分比改变英雄能力
        ChangeSelfChampionAbilityPercent_InBattle = 31, //临时百分比改变英雄能力
        ChangeTargetChampionAbilityPercent_InBattle = 32, //百分比改变目标英雄能力

        //AddAttack = 30,       //增加伤害
        //AddInjure = 31,       //增加受到的伤害

        Shift = 40,        //位移(并尝试挤开)

        ShieldAllSelf = 47,       //全伤害护盾
        ShieldADSelf = 48,        //物理护盾
        ShieldAPSelf = 49,        //法术护盾
        ShieldAll = 50,       //全伤害护盾
        ShieldAD = 51,        //物理护盾
        ShieldAP = 52,        //法术护盾
        Blessing = 53,        //复活祝福

        ChangeSelfChampionAbilityAfterAction_InBattle = 54, //每次行动后改变自身英雄能力
        ChangeSelfActSpeedAfterAction_InBattle = 55, //每次行动后改变自身行动条速度

        Burst_InSim = 56,           //爆发状态
        TransferAbilityPercent_InBattle = 57, //转移属性-将自身选手的X属性转移B%到友方
        ChangeTargetAbilityPercent_InBattle = 58, //临时改变目标选手能力百分比
        ChangeTargetAbilityValue_InBattle = 59,

        KnockBack = 60,       //击退
        PullIn = 61,          //拉近

        LockMove = 70,     //禁止移动
        LockAct = 71,      //锁定行动条
        LockAttack = 72,   //禁止攻击
        LockSkill = 73,    //禁止使用技能

        ReduceSkillSuccessRate = 80, //降低技能成功率

        CreepDamage = 90,       //对小兵的伤害
        CreepMoney = 91,        //来自小兵的收入

        SkillAttack_Dart_AD = 101, //爆发技巧物攻 对目标造成【英雄：总物攻 * B3_1】 伤害
        SkillAttack_Dart_AP = 102, //爆发技巧魔攻 对目标造成【英雄：总魔攻 * B4_1】伤害
        SkillAttack_RemotePoke_AD = 201, //远程技巧物攻 对目标造成【英雄：总物攻 * B1】伤害
        SkillAttack_RemotePoke_AP = 202, //远程技巧魔攻 对目标造成【英雄：总魔攻 * B2】 伤害
        SkillAttack_MeleeAttack_AD = 301, //近身技巧物攻 对目标造成【英雄：总物攻 * B5】 伤害
        SkillAttack_MeleeAttack_AP = 302, //近身技巧魔攻 对目标造成【英雄：总魔攻 * B5】伤害
        SkillAttack_Protect_AD = 401, //对目标造成【英雄：总物攻 * B6】 伤害
        SkillAttack_Protect_AP = 402, //对目标造成【英雄：总魔攻 * B6】 伤害
    }

    public enum TalentCauseDamageType
    {
        Hero,       //根据英雄类型
        AD,         //物理
        AP          //魔法
    }

    public enum TalentSpecialEffectCondition
    {
        TargetDie,      //目标死亡
    }
}

public enum EMMobaChampionTag
{
    None = 0,
    AD = 1,
    AP = 2
}

public enum EMMobaChampionAbility
{
    HP = 0, //生命
    AD = 1, //物攻
    AP = 2, //魔攻
    DEF = 3, //物防
    RES = 4, //魔防
    ADP = 5, //物穿
    APP = 6, //魔穿
    MoveRange = 7,
    AtkRange = 8
}