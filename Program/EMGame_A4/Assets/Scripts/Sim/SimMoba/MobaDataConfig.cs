using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;

/// <summary>
/// 场上心态
/// </summary>
public enum MobaPlayerMentality
{
    playermentality_normal,
    playermentality_aggressive,
    playermentality_defensive
}

/// <summary>
/// 上单，打野,中单，ADC，辅助
/// </summary>
public enum MobaPlayerPosition
{
    top,
    jungle,
    mid,
    adc,
    support,
    any,
}

public enum MobaWarChessAttackCoef
{
    B1,
    B2,
    B3_1,
    B3_2,
    B4_1,
    B4_2,
    B5,
    B6
}

public static class MobaDataConfig
{
    public static float[] _levelUpExperience = new float[18] { 0, 280, 620, 1080, 1720, 2600, 3750, 4930, 6200, 7550, 8975, 10470, 12035, 13720, 15425, 17200, 19070, 20985 };

    public static int[] _playerRespawnTimes = { 10, 13, 16, 19, 22, 25, 34, 44, 55, 67, 80, 95, 111, 128, 146, 165, 186, 208 };

    public static float _creepValue = 180;  // 一堆兵的经济收入

    public static float _firstBloodBonus = 200; //一血的奖励

    public static float _firstTowerBonus = 300; //一塔的奖励

    public static float[] _championCreepDamageEffectWithLevel = { 1f, 1.5f, 2f, 2.5f, 3f, 3.5f, 4f, 4.5f, 5f, 5.5f, 6f, 6.5f, 7f, 7.5f, 8f, 8.5f, 9f, 9.5f }; //英雄等级对兵线伤害的影响

    public static float[] _championDamageEffectWithLevel = { 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1.2f, 1.4f, 1.6f, 1.8f, 2f, 2.4f, 2.8f, 3.2f, 3.6f, 4f }; //英雄等级对伤害的影响

    public static float[] _championConsumeDamageEffectWithLevel = { 1f, 1f, 1f, 1f, 1f, 1.1f, 1.2f, 1.3f, 1.4f, 1.5f, 1.6f, 1.7f, 1.8f, 1.9f, 2f, 2.1f, 2.2f, 2.3f };//英雄等级对消耗敌方英雄伤害的影响

    public static float[] _heroEscapePositionParam = {0.95f, 1, 1, 0.94f, 0.94f, 0.93f };   //英雄角色对英雄逃跑时的属性计算影响

    //双方保守双方都不推线
    public static float[] _pushLaneMannerSaveFactor = { 1.2f, 1.2f, 1.2f, 1.5f, 1.75f }; //推线态度对给mobaplayer 对线上小兵的伤害，从very low 开始
    public static float[] _pushLaneMannerTryKillFactor = { 3f, 2f, 1.7f, 1.3f, 0.9f }; //推线态度对给mobaplayer 对线上小兵的伤害，从very low 开始
    public static float[] _pushLaneMannerCreepDamageFactor = { 1f, 1f, 1f, 1.25f, 1.5f }; //推线态度对给mobaplayer 对线上小兵的伤害，从very low 开始

    public static float[] _pushLaneMannerMoneyFactor = { 0.8f, 0.9f, 1f, 1.1f, 1.2f };  //推线态度对推线的经济收入的影响，从very low 开始

    public static float[] _pushLaneMannerVisionFactor = { 1.5f, 1.25f, 1f, 0.75f, 0.5f };   //推线态度对 发现敌方gank的的视野属性的作用影响 ，从very low 开始
    
    public static float[] _pushLaneMannerAntiGankFactor = { 2f, 1.3f, 0.8f, 0.5f, 0.3f };   //推线态度对 发现敌方gank后，是打是跑的作用影响 ，从very low 开始

    public static int _limitGold = 20000; //提供buff金钱上限

    public static int _unitGold = 100;  //金钱以多少为单位计算战斗等影响

    public static float _unitGoldEffectEveryDef = 1.5f;   //每单位金钱在1点生存能力时带来的英雄基础HP加成

    public static float _unitGoldEffectEveryAtk = 0.2f; //每单位金钱在1点输出能力时带来的英雄基础ATK加成

    public static float _championDefEffect = 0.06f; //每点生存能力在伤害计算时的buff effect

    public static float _championAtkEffect = 0.06f; //每点输出能力在伤害计算时的buff effect

    public static float _consumeDamageCoef = 0.12f; //对线消耗伤害系数
    public static float[] _consumDamagePeriodCoef = { 1, 1, 1, 1 }; //不同时期的消耗伤害系数(前期 中期 中B期 后期)

    public static float _attackTowerWithEnemyInEarlyLate = 0.1f; //中B期强攻有敌方英雄存在的塔时的伤害系数

    public static int _attackCreepTimeInEarlyLate = 120;                //中B期杀兵Buff轮换时间(秒)
    public static float[] _attackCreepBuffInEarlyLate = { 3f, 3f }; //中B期轮流杀兵Buff(优势，劣势)


    public static float _attackDamageCoef = 2.5f; //攻击伤害系数

    public static float _gankDamageCoef = 1.2f; //GANK伤害系数

    public static float[] _creepExpCoef = new float[3] { 1, 1.3f, 1.6f }; //击杀小兵获得的经验系数  前/中/后

    //游戏中模拟经济
    public static float _goldHaveWithPushLane = 6.2f;
    public static float _goldHaveWithDefenseTower = 4.9f;
    public static int _goldHaveKill = 250;
    public static int _goldHaveAssist = 100;

    public static int _expHaveKill = 800;
    public static int _expHaveAssist = 400;

    //战棋模式技巧攻击系数
    //      B1   B2      B3_1  B3_2   B4_1   B4_2   B5      B6
    //新手	0.7	 0.15	2.4	   0.4	  2.7	 0.1	0.35	0.1
    //路人	0.75 0.2	2.5    0.425  2.8	 0.125	0.4	    0.125
    //路人王	0.8	 0.25	2.6	   0.425  3	     0.15	0.45	0.15
    //职业	0.85 0.3	2.8	   0.425  3.5	 0.175	0.5	    0.175
    //王者	0.9	 0.35	3	   0.45	  4	     0.2	0.55	0.2
    //传说	1	 0.4	3.5	   0.5	  4.5	 0.25	0.65	0.25
    public static float[,] _warchessAttackCoef = new float[6, 8]
    {
        { 5.5f, 5.5f, 5.5f, 0f, 5.5f, 0f, 5.5f, 2.5f},
        { 5.8f, 5.8f, 5.8f, 0f, 5.8f, 0f, 5.8f, 2.6f},
        { 6.1f, 6.1f, 6.1f, 0f, 6.1f, 0f, 6.1f, 2.7f},
        { 6.4f, 6.4f, 6.4f, 0f, 6.4f, 0f, 6.4f, 2.8f},
        { 6.7f, 6.7f, 6.7f, 0f, 6.7f, 0f, 6.7f, 2.9f},
        { 7.2f, 7.2f, 7.2f, 0f, 7.2f, 0f, 7.2f, 3f},
    };

    public static void GetTalentAttackSkillCoef(CfgCareerTalent.TalentEffectType type, out EMMobaChampionAbility attackType, out int coefIndex)
    {
        attackType = EMMobaChampionAbility.AD;
        coefIndex = 0;
        switch (type)
        {
            case CfgCareerTalent.TalentEffectType.SkillAttack_Dart_AD:
                attackType = EMMobaChampionAbility.AD;
                coefIndex = (int)MobaWarChessAttackCoef.B3_1;
                break;
            case CfgCareerTalent.TalentEffectType.SkillAttack_Dart_AP:
                attackType = EMMobaChampionAbility.AP;
                coefIndex = (int)MobaWarChessAttackCoef.B4_1;
                break;
            case CfgCareerTalent.TalentEffectType.SkillAttack_MeleeAttack_AD:
                attackType = EMMobaChampionAbility.AD;
                coefIndex = (int)MobaWarChessAttackCoef.B5;
                break;
            case CfgCareerTalent.TalentEffectType.SkillAttack_MeleeAttack_AP:
                attackType = EMMobaChampionAbility.AP;
                coefIndex = (int)MobaWarChessAttackCoef.B5;
                break;
            case CfgCareerTalent.TalentEffectType.SkillAttack_RemotePoke_AD:
                attackType = EMMobaChampionAbility.AD;
                coefIndex = (int)MobaWarChessAttackCoef.B1;
                break;
            case CfgCareerTalent.TalentEffectType.SkillAttack_RemotePoke_AP:
                attackType = EMMobaChampionAbility.AP;
                coefIndex = (int)MobaWarChessAttackCoef.B2;
                break;
            case CfgCareerTalent.TalentEffectType.SkillAttack_Protect_AD:
                attackType = EMMobaChampionAbility.AD;
                coefIndex = (int)MobaWarChessAttackCoef.B6;
                break;
            case CfgCareerTalent.TalentEffectType.SkillAttack_Protect_AP:
                attackType = EMMobaChampionAbility.AP;
                coefIndex = (int)MobaWarChessAttackCoef.B6;
                break;
        }
    }

    public static float ExpectDamageOnTarget(EMMobaWarChessRole attacker, EMMobaWarChessRole target, uint skill)
    {
        float[] damage = new float[3] { 0, 0, 0};

        CfgCareerTalent cfgTalent = EMMobaWarChessManager.Instance.GetCfgTalent(skill);

        foreach (var effect in cfgTalent._effects)
        {
            if (effect._type == CfgCareerTalent.TalentEffectType.CauseDamage)
            {
                float value = MobaDataConfig.AnalizeTalentValue(attacker._player, target._player, effect._value);

                EMMobaChampionAbility damageType = EMMobaChampionAbility.AD;
                switch (effect._damageType)
                {
                    case CfgCareerTalent.TalentCauseDamageType.AD:
                        damageType = EMMobaChampionAbility.AD;
                        break;
                    case CfgCareerTalent.TalentCauseDamageType.AP:
                        damageType = EMMobaChampionAbility.AP;
                        break;
                    case CfgCareerTalent.TalentCauseDamageType.Hero:
                        if (attacker._player._mobaPlayerChampionNew._champion._tag == EMMobaChampionTag.AP)
                            damageType = EMMobaChampionAbility.AP;
                        else
                            damageType = EMMobaChampionAbility.AD;
                        break;
                }
                damage[(int)damageType] += target._player.DamageInWarChess(attacker._player, value, damageType, false, true);
            }
            else
            {
                if(effect._type.ToString().Contains("SkillAttack_"))
                {
                    EMMobaChampionAbility attackType;
                    int coefIndex;
                    GetTalentAttackSkillCoef(effect._type, out attackType, out coefIndex);

                    damage[(int)attackType] += target._player.DamageInWarChess(attacker._player, attacker._player._mobaPlayerChampionNew.GetBaseAbility(attackType) *
                        _warchessAttackCoef[attacker._player._mobaPlayerChampionNew._skillStarLevel, coefIndex], attackType, true, true);
                }
            }
        }

        float result = 0;
        for (int i = 1; i < 3; i++)
        {
            float shield = target.GetShieldValue((EMMobaChampionAbility)i);
            damage[i] -= shield;
            if (damage[i] < 0) damage[i] = 0;

            result += damage[i];
        }

        return result;
    }

    public static float AnalizeTalentValue(MobaCorePlayer player, MobaCorePlayer target, List<CfgCareerTalent.CfgCareerTalentValue> value)
    {
        float result = 0;

        int coef = 1;

        //先算括号里的,暂时不支持多层括号
        bool inBracket = false;
        int bracketIndex = -1;
        List<List<CfgCareerTalent.CfgCareerTalentValue>> bracketValues = new List<List<CfgCareerTalent.CfgCareerTalentValue>>();
        for (int i = 0; i < value.Count; i++)
        {
            if (value[i]._opposite)
                coef = -1;

            if (value[i]._type == CfgCareerTalent.TalentFormulaType.Bracket)
            {
                if (!inBracket)
                {
                    bracketIndex++;
                    bracketValues.Add(new List<CfgCareerTalent.CfgCareerTalentValue>());
                }
                inBracket = !inBracket;
            }
            else
            {
                if (inBracket)
                {
                    bracketValues[bracketIndex].Add(value[i]);
                }
            }
        }

        List<float> bracketNumber = new List<float>();
        foreach (var item in bracketValues)
        {
            bracketNumber.Add(AnalizeTalentValueWithoutBracket(player, target, item));
        }

        bracketIndex = -1;
        List<CfgCareerTalent.CfgCareerTalentValue> noBracketValue = new List<CfgCareerTalent.CfgCareerTalentValue>();
        for (int i = 0; i < value.Count; i++)
        {
            if (value[i]._type == CfgCareerTalent.TalentFormulaType.Bracket)
            {
                if (!inBracket)
                {
                    bracketIndex++;
                    noBracketValue.Add(new CfgCareerTalent.CfgCareerTalentValue() { _type = CfgCareerTalent.TalentFormulaType.Value, _value = bracketNumber[bracketIndex] });
                }
                inBracket = !inBracket;
            }
            else
            {
                if (!inBracket)
                {
                    noBracketValue.Add(value[i]);
                }
            }
        }

        result = AnalizeTalentValueWithoutBracket(player, target, noBracketValue);

        return result * coef;
    }

    static float AnalizeTalentValueWithoutBracket(MobaCorePlayer player, MobaCorePlayer target, List<CfgCareerTalent.CfgCareerTalentValue> value)
    {
        float resoult = 0;

        List<CfgCareerTalent.CfgCareerTalentValue> values = new List<CfgCareerTalent.CfgCareerTalentValue>();
        values.AddRange(value);

        try
        {
            //先算乘除
            List<int> removeIndex = new List<int>();
            for (int i = 0; i < values.Count - 1; i++)
            {
                if (values[i]._type == CfgCareerTalent.TalentFormulaType.Multiply)
                {
                    values[i + 1] = new CfgCareerTalent.CfgCareerTalentValue() { _type = CfgCareerTalent.TalentFormulaType.Value, _value = GetTalentValueNumber(player, target, values[i - 1]) * GetTalentValueNumber(player, target, values[i + 1]) };
                    removeIndex.Add(i - 1);
                    removeIndex.Add(i);
                    i++;
                }
                else if (values[i]._type == CfgCareerTalent.TalentFormulaType.Divide)
                {
                    values[i + 1] = new CfgCareerTalent.CfgCareerTalentValue() { _type = CfgCareerTalent.TalentFormulaType.Value, _value = GetTalentValueNumber(player, target, values[i - 1]) / GetTalentValueNumber(player, target, values[i + 1]) };
                    removeIndex.Add(i - 1);
                    removeIndex.Add(i);
                    i++;
                }
            }

            for (int i = values.Count - 1; i >= 0; i--)
            {
                if (removeIndex.Contains(i))
                    values.RemoveAt(i);
            }

                //for (int i = values.Count - 1; i >= 0; i--)
                //{
                //    if (values[i]._type == CfgCareerTalent.TalentFormulaType.Multiply)
                //    {
                //        values[i - 1] = new CfgCareerTalent.CfgCareerTalentValue() { _type = CfgCareerTalent.TalentFormulaType.Value, _value = GetTalentValueNumber(player, target, values[i - 1]) * GetTalentValueNumber(player, target, values[i + 1]) };
                //        values.RemoveAt(i + 1);
                //        values.RemoveAt(i);
                //        i--;
                //    }
                //    else if (values[i]._type == CfgCareerTalent.TalentFormulaType.Divide)
                //    {
                //        values[i - 1] = new CfgCareerTalent.CfgCareerTalentValue() { _type = CfgCareerTalent.TalentFormulaType.Value, _value = GetTalentValueNumber(player, target, values[i - 1]) / GetTalentValueNumber(player, target, values[i + 1]) };
                //        values.RemoveAt(i + 1);
                //        values.RemoveAt(i);
                //        i--;
                //    }
                //}

                while (values.Count > 0)
            {
                if (values.Count == 1)
                {
                    resoult = GetTalentValueNumber(player, target, values[0]);
                    break;
                }

                bool haveAddSub = false;

                //算加减
                for (int i = values.Count - 1; i >= 0; i--)
                {
                    if (values[i]._type == CfgCareerTalent.TalentFormulaType.Add)
                    {
                        haveAddSub = true;
                        values[i - 1] = new CfgCareerTalent.CfgCareerTalentValue() { _type = CfgCareerTalent.TalentFormulaType.Value, _value = GetTalentValueNumber(player, target, values[i - 1]) + GetTalentValueNumber(player, target, values[i + 1]) };
                        values.RemoveAt(i + 1);
                        values.RemoveAt(i);
                        i--;
                    }
                    else if (values[i]._type == CfgCareerTalent.TalentFormulaType.Subtract)
                    {
                        haveAddSub = true;
                        values[i - 1] = new CfgCareerTalent.CfgCareerTalentValue() { _type = CfgCareerTalent.TalentFormulaType.Value, _value = GetTalentValueNumber(player, target, values[i - 1]) - GetTalentValueNumber(player, target, values[i + 1]) };
                        values.RemoveAt(i + 1);
                        values.RemoveAt(i);
                        i--;
                    }
                }

                if (!haveAddSub && values.Count > 1)
                {
                    Debug.LogError("天赋数值运算符配置错误，请检查...");
                    break;
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogError("天赋数值逻辑配置错误，请检查...");
        }

        return resoult;
    }

    static float GetTalentValueNumber(MobaCorePlayer player, MobaCorePlayer target, CfgCareerTalent.CfgCareerTalentValue value)
    {
        if (value._type == CfgCareerTalent.TalentFormulaType.Value)
            return value._value;

        if (value._type == CfgCareerTalent.TalentFormulaType.Percent)
            return value._percent / 100;

        if (value._type == CfgCareerTalent.TalentFormulaType.PlayerAbility)
        {
            if(null != player.GetRole())
                return player.GetRole().GetPlayerAbility(value._ability);
            return player.GetPlayerAttribute(value._ability);
        }

        if (value._type == CfgCareerTalent.TalentFormulaType.TargetPlayerAbility && null != target)
        {
            if(null != target.GetRole())
                return target.GetRole().GetPlayerAbility(value._ability);
            return target.GetPlayerAttribute(value._ability);
        }

        if (value._type == CfgCareerTalent.TalentFormulaType.HeroCharacter)
        {
            for (int i = 0; i < player._mobaPlayerChampionNew._champion._role.Count; i++)
            {
                if (player._mobaPlayerChampionNew._champion._role[i]._role == value._character)
                {
                    return player._mobaPlayerChampionNew._champion._role[i]._roleAbility;
                }
            }
        }

        if (value._type == CfgCareerTalent.TalentFormulaType.TargetHeroCharacter && null != target)
        {
            for (int i = 0; i < target._mobaPlayerChampionNew._champion._role.Count; i++)
            {
                if (target._mobaPlayerChampionNew._champion._role[i]._role == value._character)
                {
                    return target._mobaPlayerChampionNew._champion._role[i]._roleAbility;
                }
            }
        }

        if (value._type == CfgCareerTalent.TalentFormulaType.HeroAbility)
        {
            return player._mobaPlayerChampionNew.GetBaseAbility(value._championAbility);
        }

        if (value._type == CfgCareerTalent.TalentFormulaType.TargetHeroAbility && null != target)
        {
            return target._mobaPlayerChampionNew.GetBaseAbility(value._championAbility);
        }

        if(value._type == CfgCareerTalent.TalentFormulaType.HeroTotalAttack)
        {
            return player._mobaPlayerChampionNew.GetBaseAbility(EMMobaChampionAbility.AD) + player._mobaPlayerChampionNew.GetBaseAbility(EMMobaChampionAbility.AP);
        }

        return 0;
    }
}