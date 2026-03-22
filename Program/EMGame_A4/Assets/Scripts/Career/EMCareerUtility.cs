using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XL.Game.Language;

public static class EMCareerUtility
{
    public static bool Compare(CompareType type, float value, float target)
    {
        switch(type)
        {
            case CompareType.Equal:
                return value == target;
            case CompareType.LessOrEqual:
                return value <= target;
            case CompareType.LessThan:
                return value < target;
            case CompareType.MoreOrEqual:
                return value >= target;
            case CompareType.MoreThan:
                return value > target;
            case CompareType.NotEqual:
                return value != target;
        }

        return false;
    }

    public static bool CheckCondition(CfgCareerCondition condition)
    {
        switch (condition._type)
        {
            case CareerConditionType.QuestionCheck:
                return GameManager.Instance._careerGame._questionAnswer[(int)condition._indexQuestion - 1];
            case CareerConditionType.QuestionResult:
                int count = 0;
                foreach (var item in GameManager.Instance._careerGame._questionAnswer)
                {
                    if (item == true)
                    {
                        count++;
                    }
                }
                return count == condition._quantity;

            case CareerConditionType.RelationLevel:
                return GameManager.Instance._careerGame._player.GetRelationLevel(condition._relationNPC) >= condition._quantity;
            case CareerConditionType.RelationValue:
                return GameManager.Instance._careerGame._player.GetRelationValue(condition._relationValueNPC) >= condition._quantity;
            case CareerConditionType.TimeRequire:
                foreach(var time in condition._requiredTime)
                {
                    if ((int)time == GameManager.Instance._careerGame.DayScheduleIndex)
                        return true;
                }
                return false;
            case CareerConditionType.Spirit:
                return GameManager.Instance._careerGame._player._spiritCurrent >= condition._quantity;
            case CareerConditionType.Stress:
                return GameManager.Instance._careerGame._player._stressCurrent >= condition._quantity;
            case CareerConditionType.Stamina:
                return GameManager.Instance._careerGame._player._staminaCurrent >= condition._quantity;
            case CareerConditionType.DateRequire:
#if UNITY_EDITOR
                if (condition._requiredDate._year > 2017)
                    Debug.LogError(GameManager.Instance._careerGame.CurrentDate.ToShortDateString() + ">=" + condition._requiredDate.ToDateTime().ToShortDateString());
#endif
                return GameManager.Instance._careerGame.CurrentDate >= condition._requiredDate.ToDateTime();
            case CareerConditionType.CharacterAbilityLevel:
                return GameManager.Instance._careerGame._player.GetCharacterAbilityLevel(condition._characterAbilityLevel) >= condition._quantity;
            case CareerConditionType.CharacterAbilityValue:
                return GameManager.Instance._careerGame._player.GetAvaliableCharacterAbility(condition._characterAbilityValue) >= condition._quantity;
            case CareerConditionType.GameLevel:
                return GameManager.Instance._careerGame._player._level >= condition._quantity;
            case CareerConditionType.GameAbility:
                return GameManager.Instance._careerGame._player._gamerAbility[(int)condition._gameAbility - 1] >= condition._quantity;
            case CareerConditionType.WeedDayRequire:
                return GameManager.Instance._careerGame.CurrentDate.DayOfWeek == condition._requiredWeekday;
            case CareerConditionType.WeedDayRequireList:
                if(condition._requiredWeekdayList!=null)
                {
                    foreach(var item in condition._requiredWeekdayList)
                    {
                        if (GameManager.Instance._careerGame.CurrentDate.DayOfWeek == item)
                            return true;
                    }
                }
                return false;
            case CareerConditionType.InDayIndex:
                return GameManager.Instance._careerGame.DayIndex == condition._requiredInDayIndex;
            case CareerConditionType.MoneyCheck:
                return GameManager.Instance._careerGame._player.Money >= condition._quantity;
            case CareerConditionType.HaveNpc:
                if (GameManager.Instance._careerGame._sceneHaveNpcs == null)
                    return false;
                return GameManager.Instance._careerGame._sceneHaveNpcs.Contains(condition._requiredNpcID);
            case CareerConditionType.Fans:
                return GameManager.Instance._careerGame._player.Fans >= condition._quantity;
            case CareerConditionType.SNSLevel:
                return GameManager.Instance._careerGame._player.SNSLevel >= condition._quantity;
            case CareerConditionType.Item:
                return GameManager.Instance._careerGame.GetGoodsCount(condition._item._id) >= condition._quantity;
            case CareerConditionType.HaveTrainPlan:
                if (null != condition._trainPlan)
                    return GameManager.Instance._careerGame._trainPlans != null && GameManager.Instance._careerGame._trainPlans.Contains(condition._trainPlan.ID);
                break;
            case CareerConditionType.SkillCheck:
                if(null != condition._skillCheck)
                {
                    int skillCount = 0;
                    foreach (var item in GameManager.Instance._careerGame._player._skills)
                    {
                        if(item.hero == 0)
                        {
                            if (!condition._skillCheck._common)
                                continue;

                            if (condition._skillCheck._level != item.star)
                                continue;

                            if (condition._skillCheck._allType || condition._skillCheck._character == item.character)
                                skillCount++;
                        }
                        else
                        {
                            if(condition._skillCheck._common)
                                continue;

                            if (condition._skillCheck._level != item.star)
                                continue;

                            CfgChampionNew cfgHero = GameManager.Instance._careerGame._championManager.GetChampion((uint)item.hero);
                            if(null != cfgHero)
                            {
                                if(condition._skillCheck._allType || null != cfgHero._role.Find((n)=>(n._role == condition._skillCheck._character)))
                                {
                                    skillCount++;
                                }
                            }
                        }
                    }

                    return skillCount >= condition._quantity;
                }
                break;
            default:
                Debug.Log("TODO check " + condition._type);
                break;
        }

        return false;
    }

    public static string GetTalentValueDescription(List<CfgCareerTalent.CfgCareerTalentValue> value, bool showSign = false, MobaCorePlayerChampionNew champion = null)
    {
        string str = "[";

        int bracketIndex = 0;

        bool plus = true;

        foreach (var item in value)
        {
            switch (item._type)
            {
                case CfgCareerTalent.TalentFormulaType.Bracket:
                    str += bracketIndex % 2 == 0 ? "(" : ")";
                    bracketIndex++;
                    break;
                case CfgCareerTalent.TalentFormulaType.Add:
                    str += "+";
                    break;
                case CfgCareerTalent.TalentFormulaType.Subtract:
                    str += "-";
                    break;
                case CfgCareerTalent.TalentFormulaType.Multiply:
                    str += "*";
                    break;
                case CfgCareerTalent.TalentFormulaType.Divide:
                    str += "/";
                    break;
                case CfgCareerTalent.TalentFormulaType.Value:
                    str += item._value.ToString();
                    if(showSign)
                    {
                        if (item._value < 0) plus = !plus;
                    }
                    break;
                case CfgCareerTalent.TalentFormulaType.Percent:
                    str += item._percent.ToString() + "%";
                    if (showSign)
                    {
                        if (item._percent < 0) plus = !plus;
                    }
                    break;
                case CfgCareerTalent.TalentFormulaType.HeroAbility:
                    str += Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY." + item._championAbility.ToString());
                    break;
                case CfgCareerTalent.TalentFormulaType.HeroCharacter:
                    str += Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.CHARACTER." + item._character.ToString());
                    break;
                case CfgCareerTalent.TalentFormulaType.PlayerAbility:
                    str += Language.Instance.GetText("STRINGS.CONFIG.MOBA_ABILITY." + item._ability.ToString());
                    break;
                case CfgCareerTalent.TalentFormulaType.TargetHeroAbility:
                    str += Language.Instance.GetText("STRINGS.WORD.TARGET") + Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY." + item._targetChampionAbility.ToString());
                    break;
                case CfgCareerTalent.TalentFormulaType.TargetHeroCharacter:
                    str += Language.Instance.GetText("STRINGS.WORD.TARGET") + Language.Instance.GetText("STRINGS.UI.MOBA_BP.MCM_" + item._targetCharacter.ToString());
                    break;
                case CfgCareerTalent.TalentFormulaType.TargetPlayerAbility:
                    str += Language.Instance.GetText("STRINGS.WORD.TARGET") + Language.Instance.GetText("STRINGS.CONFIG.MOBA_ABILITY." + item._targetAbility.ToString());
                    break;
                case CfgCareerTalent.TalentFormulaType.HeroTotalAttack:
                    str += Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.EFFECT.CHAMPION_TOTAL_ATTACK");
                    break;
                default:
                    str += item._type.ToString();
                    break;
            }
        }

        string endStr = "]";
        //if (null != champion)
        //    endStr = "(" + MobaDataConfig.AnalizeTalentValue(champion._player, champion._player, value) + ")";

        if(showSign)
        {
            if (plus)
                str = str.Insert(1, "+"); 
        }

        return str + endStr;
    }

    public static string GetTalentValueDescriptionWithoutBracket(List<CfgCareerTalent.CfgCareerTalentValue> value)
    {
        string str = GetTalentValueDescription(value);
        return str.Substring(1, str.Length - 2);
    }

    /// <summary>
    /// 技能效果描述
    /// </summary>
    /// <param name="effect"></param>
    /// <param name="champion"></param>
    /// <returns></returns>
	public static string GetTalentEffectDescription(CfgCareerTalent.CfgCareerTalentEffect effect, MobaCorePlayerChampionNew champion = null)
    {
        string str = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.EFFECT." + effect._type.ToString());

        List<string> strParam = new List<string>();
        float numParm;
        switch (effect._type)
        {
            //区分物理/魔法
            case CfgCareerTalent.TalentEffectType.CauseDamage:        //造成伤害
                if(null != champion && !float.TryParse(GetTalentValueDescriptionWithoutBracket(effect._value), out numParm))
                    strParam.Add(GetTalentValueDescription(effect._value) + "(" + Mathf.FloorToInt(MobaDataConfig.AnalizeTalentValue(champion._player, champion._player, effect._value)) + ")");
                else
                    strParam.Add(GetTalentValueDescription(effect._value));
                break;
            //无符号数值
            case CfgCareerTalent.TalentEffectType.CauseRecovery:      //回血
            case CfgCareerTalent.TalentEffectType.LimitTargetActValue:        //改变目标初始行动值
            case CfgCareerTalent.TalentEffectType.LimitSelfActValue:         //改变自己初始行动值
            case CfgCareerTalent.TalentEffectType.ShieldAllSelf:
            case CfgCareerTalent.TalentEffectType.ShieldADSelf:
            case CfgCareerTalent.TalentEffectType.ShieldAPSelf:
            case CfgCareerTalent.TalentEffectType.ShieldAll:      //全伤害护盾
            case CfgCareerTalent.TalentEffectType.ShieldAD:       //物理护盾
            case CfgCareerTalent.TalentEffectType.ShieldAP:        //法术护盾
                if (null != champion && !float.TryParse(GetTalentValueDescriptionWithoutBracket(effect._value), out numParm))
                    strParam.Add(GetTalentValueDescription(effect._value) + "(" + Mathf.FloorToInt(MobaDataConfig.AnalizeTalentValue(champion._player, champion._player, effect._value)) + ")");
                else
                    strParam.Add(GetTalentValueDescription(effect._value));
                break;

            case CfgCareerTalent.TalentEffectType.ReduceSkillSuccessRate: //降低技能成功率
                if (null != champion && !float.TryParse(GetTalentValueDescriptionWithoutBracket(effect._value), out numParm))
                    strParam.Add(GetTalentValueDescription(effect._value) + "(" + Mathf.FloorToInt(MobaDataConfig.AnalizeTalentValue(champion._player, champion._player, effect._value) * 100) + "%)");
                else
                    strParam.Add(GetTalentValueDescription(effect._value));
                break;

            //带正负号数值
            case CfgCareerTalent.TalentEffectType.ChangeTargetStress:        //改变目标单位的压力
            case CfgCareerTalent.TalentEffectType.ChangeSelfStress:        //改变自己的压力
            case CfgCareerTalent.TalentEffectType.ChangeTargetSpirit:      //改变目标的精神 
            case CfgCareerTalent.TalentEffectType.ChangeSelfSpirit:       //改变自己的精神 
            case CfgCareerTalent.TalentEffectType.ChangeTargetActValue:      //改变目标当前行动值
            case CfgCareerTalent.TalentEffectType.ChangeTargetActSpeedValue:      //改变目标行动条速度值
            case CfgCareerTalent.TalentEffectType.ChangeSelfActSpeedValue:       //改变自己行动条速度值
            case CfgCareerTalent.TalentEffectType.CreepDamage:       //对小兵的伤害
            case CfgCareerTalent.TalentEffectType.CreepMoney:       //来自小兵的收入
                if (null != champion && !float.TryParse(GetTalentValueDescriptionWithoutBracket(effect._value), out numParm))
                    strParam.Add(GetTalentValueDescription(effect._value, true) + "(" + (MobaDataConfig.AnalizeTalentValue(champion._player, champion._player, effect._value)) + ")");
                else
                    strParam.Add(GetTalentValueDescription(effect._value, true));
                break;

            case CfgCareerTalent.TalentEffectType.ChangeTargetActSpeedPercent_InBattle:      //改变目标行动条速度比率
            case CfgCareerTalent.TalentEffectType.ChangeSelfActSpeedPercent_InBattle:       //改变自己行动条速度比率
                if (null != champion && !float.TryParse(GetTalentValueDescriptionWithoutBracket(effect._value), out numParm))
                    strParam.Add(GetTalentValueDescription(effect._value, true) + "(" + Mathf.FloorToInt(MobaDataConfig.AnalizeTalentValue(champion._player, champion._player, effect._value) * 100) + "%)");
                else
                    strParam.Add(GetTalentValueDescription(effect._value, true));
                break;

            //数值 & 能力名
            case CfgCareerTalent.TalentEffectType.ChangeTargetChampionAbility_InSim: //改变目标英雄能力
                if (null != champion && !float.TryParse(GetTalentValueDescriptionWithoutBracket(effect._value), out numParm))
                    strParam.Add(GetTalentValueDescription(effect._value, true) + "(" + (MobaDataConfig.AnalizeTalentValue(champion._player, champion._player, effect._value)) + ")");
                else
                    strParam.Add(GetTalentValueDescription(effect._value, true));
                strParam.Add(Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY." + effect._targetChampionAbility.ToString()));
                break;
            case CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbility_InSim:  //改变自己英雄能力
                if (null != champion && !float.TryParse(GetTalentValueDescriptionWithoutBracket(effect._value), out numParm))
                    strParam.Add(GetTalentValueDescription(effect._value, true) + "(" + (MobaDataConfig.AnalizeTalentValue(champion._player, champion._player, effect._value)) + ")");
                else
                    strParam.Add(GetTalentValueDescription(effect._value, true));
                strParam.Add(Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY." + effect._championAbility.ToString()));
                break;
            case CfgCareerTalent.TalentEffectType.ChangeTargetChampionAbility_InBattle: //临时改变目标英雄能力
                if (null != champion && !float.TryParse(GetTalentValueDescriptionWithoutBracket(effect._value), out numParm))
                    strParam.Add(GetTalentValueDescription(effect._value, true) + "(" + (MobaDataConfig.AnalizeTalentValue(champion._player, champion._player, effect._value)) + ")");
                else
                    strParam.Add(GetTalentValueDescription(effect._value, true));
                strParam.Add(Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY." + effect._targetChampionAbilityTemp.ToString()));
                break;
            case CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbility_InBattle:   //临时改变自己英雄能力
                if (null != champion && !float.TryParse(GetTalentValueDescriptionWithoutBracket(effect._value), out numParm))
                    strParam.Add(GetTalentValueDescription(effect._value, true) + "(" + (MobaDataConfig.AnalizeTalentValue(champion._player, champion._player, effect._value)) + ")");
                else
                    strParam.Add(GetTalentValueDescription(effect._value, true));
                strParam.Add(Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY." + effect._championAbilityTemp.ToString()));
                break;

            //无数值
            case CfgCareerTalent.TalentEffectType.ClearTargetActValue:       //清零目标行动值
            case CfgCareerTalent.TalentEffectType.Shift:       //位移(并尝试挤开)
            case CfgCareerTalent.TalentEffectType.Blessing:      //复活祝福
            case CfgCareerTalent.TalentEffectType.KnockBack:       //击退
            case CfgCareerTalent.TalentEffectType.LockMove:    //禁止移动
            case CfgCareerTalent.TalentEffectType.LockAct:     //锁定行动条
            case CfgCareerTalent.TalentEffectType.LockAttack:  //禁止攻击
            case CfgCareerTalent.TalentEffectType.LockSkill:    //禁止使用技能
            case CfgCareerTalent.TalentEffectType.PullIn:         //拉近
                break;

            case CfgCareerTalent.TalentEffectType.Burst_InSim:
                strParam.Add("[" + effect._burstCD + "]");
                strParam.Add("[" + effect._inBurstCoef + "]");
                strParam.Add("[" + effect._outBurstCoef + "]");
                break;

            case CfgCareerTalent.TalentEffectType.ChangeTargetAbilityValue_InBattle:
                strParam.Add(Language.Instance.GetText("STRINGS.CONFIG.MOBA_ABILITY." + effect._targetAbility));
                if (null != champion && !float.TryParse(GetTalentValueDescriptionWithoutBracket(effect._value), out numParm))
                    strParam.Add(GetTalentValueDescription(effect._value, true) + "(" + Mathf.FloorToInt(MobaDataConfig.AnalizeTalentValue(champion._player, champion._player, effect._value)) + ")");
                else
                    strParam.Add(GetTalentValueDescription(effect._value, true));
                break;
            case CfgCareerTalent.TalentEffectType.ChangeTargetAbilityPercent_InBattle:
                strParam.Add(Language.Instance.GetText("STRINGS.CONFIG.MOBA_ABILITY." + effect._targetAbilityPercent));
                if (null != champion && !float.TryParse(GetTalentValueDescriptionWithoutBracket(effect._value), out numParm))
                    strParam.Add(GetTalentValueDescription(effect._value, true) + "(" + Mathf.FloorToInt(MobaDataConfig.AnalizeTalentValue(champion._player, champion._player, effect._value)) + ")");
                else
                    strParam.Add(GetTalentValueDescription(effect._value, true));
                break;
            case CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbilityPercent_InSim:
                strParam.Add(Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY." + effect._championAbilityPercent));
                if (null != champion && !float.TryParse(GetTalentValueDescriptionWithoutBracket(effect._value), out numParm))
                    strParam.Add(GetTalentValueDescription(effect._value, true) + "(" + (MobaDataConfig.AnalizeTalentValue(champion._player, champion._player, effect._value)) + ")");
                else
                    strParam.Add(GetTalentValueDescription(effect._value, true));
                break;
            case CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbilityPercent_InBattle:
                strParam.Add(Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY." + effect._selfChampionAbilityPercentTemp));
                if (null != champion && !float.TryParse(GetTalentValueDescriptionWithoutBracket(effect._value), out numParm))
                    strParam.Add(GetTalentValueDescription(effect._value, true) + "(" + Mathf.FloorToInt(MobaDataConfig.AnalizeTalentValue(champion._player, champion._player, effect._value) * 100) + "%)");
                else
                    strParam.Add(GetTalentValueDescription(effect._value, true));
                break;

            case CfgCareerTalent.TalentEffectType.ChangeTargetChampionAbilityPercent_InBattle:
                strParam.Add(Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY." + effect._targetChampionAbilityPercentTemp));
                if (null != champion && !float.TryParse(GetTalentValueDescriptionWithoutBracket(effect._value), out numParm))
                    strParam.Add(GetTalentValueDescription(effect._value, true) + "(" + Mathf.FloorToInt(MobaDataConfig.AnalizeTalentValue(champion._player, champion._player, effect._value) * 100) + "%)");
                else
                    strParam.Add(GetTalentValueDescription(effect._value, true));
                break;

            case CfgCareerTalent.TalentEffectType.TransferAbilityPercent_InBattle:
                strParam.Add(Language.Instance.GetText("STRINGS.CONFIG.MOBA_ABILITY." + effect._transferAbility));
                if (null != champion && !float.TryParse(GetTalentValueDescriptionWithoutBracket(effect._value), out numParm))
                    strParam.Add(GetTalentValueDescription(effect._value, true) + "(" + Mathf.FloorToInt(MobaDataConfig.AnalizeTalentValue(champion._player, champion._player, effect._value)) + ")");
                else
                    strParam.Add(GetTalentValueDescription(effect._value, true));
                break;


            //特殊描述
            case CfgCareerTalent.TalentEffectType.SkillAttack_Dart_AD: //爆发技巧物攻 可爆发时，对目标造成【英雄：总物攻 * B3_1】 伤害，不可爆发时，对目标造成【英雄：总物攻 * B3_2】伤害.如果目标是远程技巧，减少其行动条A(和刺客或战士定位值相关) A = （英雄定位：刺客+英雄定位：战士） * 3
                if (null == champion)
                {
                    str = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.EFFECT." + effect._type.ToString() + "_WITHOUTCHAMPION");
                    break;
                }
                strParam.Add("[" + Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY.AD") + "*" + MobaDataConfig._warchessAttackCoef[champion._skillStarLevel, (int)MobaWarChessAttackCoef.B3_1] + "](" + Mathf.FloorToInt(champion._player.GetRole().GetChampionAbility(EMMobaChampionAbility.AD) * MobaDataConfig._warchessAttackCoef[champion._skillStarLevel, (int)MobaWarChessAttackCoef.B3_1]) + ")");
                //strParam.Add("[" + Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY.AD") + "*" + MobaDataConfig._warchessAttackCoef[champion._skillStarLevel, (int)MobaWarChessAttackCoef.B3_2] + "](" + Mathf.FloorToInt(champion._player.GetRole().GetChampionAbility(EMMobaChampionAbility.AD) * MobaDataConfig._warchessAttackCoef[champion._skillStarLevel, (int)MobaWarChessAttackCoef.B3_2]) + ")");
                //int dartAD = 0;
                //foreach (var role in GameManager.Instance._careerGame._championManager.GetChampion(champion._champion.ID)._role)
                //{
                //    if (role._role == EMCharacter.Assassin || role._role == EMCharacter.Fighters)
                //        dartAD += role._roleAbility;
                //}
                //strParam.Add("[" + (dartAD * 3) + "]");
                break;
            case CfgCareerTalent.TalentEffectType.SkillAttack_Dart_AP: //爆发技巧魔攻可爆发时，对目标造成【英雄：总魔攻 * B4_1】伤害，不可爆发时，对目标造成【英雄：总魔攻 * B4_2】伤害.如果目标是远程技巧，减少其行动条A(和刺客或战士定位值相关) A = (英雄定位：刺客+ 英雄定位：法师)* 3
                if (null == champion)
                {
                    str = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.EFFECT." + effect._type.ToString() + "_WITHOUTCHAMPION");
                    break;
                }
                strParam.Add("[" + Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY.AP") + "*" + MobaDataConfig._warchessAttackCoef[champion._skillStarLevel, (int)MobaWarChessAttackCoef.B4_1] + "](" + Mathf.FloorToInt(champion._player.GetRole().GetChampionAbility(EMMobaChampionAbility.AP) * MobaDataConfig._warchessAttackCoef[champion._skillStarLevel, (int)MobaWarChessAttackCoef.B4_1]) + ")");
                //strParam.Add("[" + Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY.AP") + "*" + MobaDataConfig._warchessAttackCoef[champion._skillStarLevel, (int)MobaWarChessAttackCoef.B4_2] + "](" + Mathf.FloorToInt(champion._player.GetRole().GetChampionAbility(EMMobaChampionAbility.AP) * MobaDataConfig._warchessAttackCoef[champion._skillStarLevel, (int)MobaWarChessAttackCoef.B4_2]) + ")");
                //int dartAP = 0;
                //foreach (var role in GameManager.Instance._careerGame._championManager.GetChampion(champion._champion.ID)._role)
                //{
                //    if (role._role == EMCharacter.Assassin || role._role == EMCharacter.Master)
                //        dartAP += role._roleAbility;
                //}
                //strParam.Add("[" + (dartAP * 3) + "]");
                break;
            case CfgCareerTalent.TalentEffectType.SkillAttack_RemotePoke_AD: //远程技巧物攻1 对目标造成【英雄：总物攻 * B1】伤害，如果周围1格内没有敌方单位，重置行动条到A(和射手定位值相关) A = 英雄定位：射手 * 4
                if (null == champion)
                {
                    str = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.EFFECT." + effect._type.ToString() + "_WITHOUTCHAMPION");
                    break;
                }
                strParam.Add("[" + Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY.AD") + "*" + MobaDataConfig._warchessAttackCoef[champion._skillStarLevel, (int)MobaWarChessAttackCoef.B1] + "](" + Mathf.FloorToInt(champion._player.GetRole().GetChampionAbility(EMMobaChampionAbility.AD) * MobaDataConfig._warchessAttackCoef[champion._skillStarLevel, (int)MobaWarChessAttackCoef.B1]) + ")");
                //int remoteAD = 0;
                //foreach (var role in GameManager.Instance._careerGame._championManager.GetChampion(champion._champion.ID)._role)
                //{
                //    if (role._role == EMCharacter.Shooter)
                //        remoteAD += role._roleAbility;
                //}
                //strParam.Add("[" + (remoteAD * 4) + "]");
                break;
            case CfgCareerTalent.TalentEffectType.SkillAttack_RemotePoke_AP: //远程技巧魔攻1 对目标造成【英雄：总魔攻 * B2】 伤害，如果周围1格内没有敌方单位，重置行动条到A(和法师定位值相关) A = 英雄定位：法师 * 4
                if (null == champion)
                {
                    str = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.EFFECT." + effect._type.ToString() + "_WITHOUTCHAMPION");
                    break;
                }
                strParam.Add("[" + Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY.AP") + "*" + MobaDataConfig._warchessAttackCoef[champion._skillStarLevel, (int)MobaWarChessAttackCoef.B2] + "](" + Mathf.FloorToInt(champion._player.GetRole().GetChampionAbility(EMMobaChampionAbility.AP) * MobaDataConfig._warchessAttackCoef[champion._skillStarLevel, (int)MobaWarChessAttackCoef.B2]) + ")");
                //int remoteAP = 0;
                //foreach (var role in GameManager.Instance._careerGame._championManager.GetChampion(champion._champion.ID)._role)
                //{
                //    if (role._role == EMCharacter.Master)
                //        remoteAP += role._roleAbility;
                //}
                //strParam.Add("[" + (remoteAP * 4) + "]");
                break;
            case CfgCareerTalent.TalentEffectType.SkillAttack_MeleeAttack_AD: //近身技巧物攻 对目标造成【英雄：总物攻 * B5】伤害
                if (null == champion)
                {
                    str = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.EFFECT." + effect._type.ToString() + "_WITHOUTCHAMPION");
                    break;
                }
                strParam.Add("[" + Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY.AD") + "*" + MobaDataConfig._warchessAttackCoef[champion._skillStarLevel, (int)MobaWarChessAttackCoef.B5] + "](" + Mathf.FloorToInt(champion._player.GetRole().GetChampionAbility(EMMobaChampionAbility.AD) * MobaDataConfig._warchessAttackCoef[champion._skillStarLevel, (int)MobaWarChessAttackCoef.B5]) + ")");
                break;
            case CfgCareerTalent.TalentEffectType.SkillAttack_MeleeAttack_AP: //近身技巧魔攻 对目标造成【英雄：总魔攻 * B5】伤害
                if (null == champion)
                {
                    str = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.EFFECT." + effect._type.ToString() + "_WITHOUTCHAMPION");
                    break;
                }
                strParam.Add("[" + Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY.AP") + "*" + MobaDataConfig._warchessAttackCoef[champion._skillStarLevel, (int)MobaWarChessAttackCoef.B5] + "](" + Mathf.FloorToInt(champion._player.GetRole().GetChampionAbility(EMMobaChampionAbility.AP) * MobaDataConfig._warchessAttackCoef[champion._skillStarLevel, (int)MobaWarChessAttackCoef.B5]) + ")");
                //int meleeAD = 0;
                //foreach (var role in GameManager.Instance._careerGame._championManager.GetChampion(champion._champion.ID)._role)
                //{
                //    if (role._role == EMCharacter.Tank)
                //        meleeAD += role._roleAbility;
                //}
                //strParam.Add("[" + (meleeAD * 8) + "]");
                break;
            case CfgCareerTalent.TalentEffectType.SkillAttack_Protect_AD: //对目标造成【英雄：总物攻 * B6】 伤害，随机增加相邻1格的友方行动条A A = 英雄定位：辅助 * 1.5
                if (null == champion)
                {
                    str = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.EFFECT." + effect._type.ToString() + "_WITHOUTCHAMPION");
                    break;
                }
                strParam.Add("[" + Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY.AD") + "*" + MobaDataConfig._warchessAttackCoef[champion._skillStarLevel, (int)MobaWarChessAttackCoef.B6] + "](" + Mathf.FloorToInt(champion._player.GetRole().GetChampionAbility(EMMobaChampionAbility.AD) * MobaDataConfig._warchessAttackCoef[champion._skillStarLevel, (int)MobaWarChessAttackCoef.B6]) + ")");
                //int supportAD = 0;
                //foreach (var role in GameManager.Instance._careerGame._championManager.GetChampion(champion._champion.ID)._role)
                //{
                //    if (role._role == EMCharacter.Support)
                //        supportAD += role._roleAbility;
                //}
                //strParam.Add("[" + (int)(supportAD * 1.5f) + "]");
                break;
            case CfgCareerTalent.TalentEffectType.SkillAttack_Protect_AP: //对目标造成【英雄：总魔攻 * B6】 伤害，随机增加相邻1格的友方行动条A A = 英雄定位：辅助 * 1.5
                if (null == champion)
                {
                    str = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.EFFECT." + effect._type.ToString() + "_WITHOUTCHAMPION");
                    break;
                }
                strParam.Add("[" + Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY.AP") + "*" + MobaDataConfig._warchessAttackCoef[champion._skillStarLevel, (int)MobaWarChessAttackCoef.B6] + "](" + Mathf.FloorToInt(champion._player.GetRole().GetChampionAbility(EMMobaChampionAbility.AP) * MobaDataConfig._warchessAttackCoef[champion._skillStarLevel, (int)MobaWarChessAttackCoef.B6]) + ")");
                //int supportAP = 0;
                //foreach (var role in GameManager.Instance._careerGame._championManager.GetChampion(champion._champion.ID)._role)
                //{
                //    if (role._role == EMCharacter.Support)
                //        supportAP += role._roleAbility;
                //}
                //strParam.Add("[" + (int)(supportAP * 1.5f) + "]");
                break;
        }

        for (int i = 0; i < strParam.Count; i++)
        {
            strParam[i] = "<color=#FD8B0E>" + strParam[i] + "</color>";
        }

        str = string.Format(str, strParam.ToArray());

        if(effect._entry == CfgCareerTalent.TalentEffectEntry.Continuous)
        {
            str += string.Format(Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.EFFECT.ENTRYTIME"), "<color=#FD8B0E>" + GetTalentValueDescription(effect._entryTime) + "</color>");
        }

        return str;
    }

    public static string GetTalentDescription(CfgCareerTalent talent, MobaCorePlayerChampionNew champion = null, bool showRange = true, bool showTarget = true)
    {
        string target = "";
        string range = "";
        string result = "";

        if (showTarget)
        {
            switch (talent._target)
            {
                case CfgCareerTalent.TalentTarget.Self:
                    target = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.DESCRIPTION.TARGET_SELF");
                    break;
                case CfgCareerTalent.TalentTarget.Enemy:
                    if (talent._targetCount == CfgCareerTalent.TalentTargetCount.Single)
                        target = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.DESCRIPTION.TARGET_ENEMY_SINGLE");
                    else if (talent._targetCount == CfgCareerTalent.TalentTargetCount.Multiple)
                        target = string.Format(Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.DESCRIPTION.TARGET_ENEMY_AREA"), talent._area.ToString());
                    else
                        target = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.DESCRIPTION.TARGET_ENEMY_ALL");
                    break;
                case CfgCareerTalent.TalentTarget.Friend:
                    if (talent._targetCount == CfgCareerTalent.TalentTargetCount.Single)
                        target = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.DESCRIPTION.TARGET_FRIEND_SINGLE");
                    else if (talent._targetCount == CfgCareerTalent.TalentTargetCount.Multiple)
                        target = string.Format(Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.DESCRIPTION.TARGET_FRIEND_AREA"), talent._area.ToString());
                    else
                        target = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.DESCRIPTION.TARGET_FRIEND_ALL");
                    break;
                case CfgCareerTalent.TalentTarget.Any:
                    if (talent._targetCount == CfgCareerTalent.TalentTargetCount.Single)
                        target = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.DESCRIPTION.TARGET_ANY_SINGLE");
                    else if (talent._targetCount == CfgCareerTalent.TalentTargetCount.Multiple)
                        target = string.Format(Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.DESCRIPTION.TARGET_ANY_AREA"), talent._area.ToString());
                    else
                        target = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.DESCRIPTION.TARGET_ANY_ALL");
                    break;
            }

            result += string.Format(Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.DESCRIPTION.TARGET"), target) + "\n";
        }
        if(showRange)
        { 
            if (talent._range <= 0)
            {
                range = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.DESCRIPTION.RANGE_SELF");
                if(null != champion)
                {
                    range += "<color=#FD8B0E>(" + champion.GetBaseAbility(EMMobaChampionAbility.AtkRange).ToString() + ")</color>";
                }
            }
            else
            {
                range = string.Format(Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.DESCRIPTION.RANGE_NUMBER"), talent._range.ToString());
            }
            result += string.Format(Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.DESCRIPTION.RANGE"), range) + "\n" + Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.DESCRIPTION.CONTROL") + ",";
        }

        foreach (var effect in talent._effects)
        {
            result += GetTalentEffectDescription(effect, champion) + ".";
        }

        if(talent._haveSpecialEffect)
        {
            foreach (var special in talent._specialEffects)
            {
                string spEffects = "";
                foreach (var spEffect in special._effects)
                {
                    spEffects += GetTalentEffectDescription(spEffect, champion) + ".";
                }
                switch (special._condition)
                {
                    case CfgCareerTalent.TalentSpecialEffectCondition.TargetDie:
                        result += string.Format(Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.DESCRIPTION.SPECIAL_TARGETDIE"), spEffects);
                        break;
                }
            }
        }

        return result;
    }

    /// <summary>
    /// 技巧效果描述
    /// </summary>
    /// <param name="effect"></param>
    /// <param name="showTarget"></param>
    /// <returns></returns>
    public static string GetTalentEffectDescription(CfgCareerTalentSkillEffect effect, MobaCorePlayerChampionNew champion = null, bool showTarget = true)
    {
        string desc = GetTalentDescription(effect, champion, false, showTarget);

        if (effect._condition != CfgCareerTalentSkillEffect.ConditionType.None)
        {
            if(showTarget)
                desc = desc.Insert(desc.IndexOf("\n") + 1, GetTalentEffectConditionDesc(effect) + ",");
            else
                desc = GetTalentEffectConditionDesc(effect) + "," + desc;
        }

        if(effect._showTypeDesc && effect._type != CfgCareerTalentSkillEffect.EffectType.Sim)
        {
            if (showTarget)
                desc = desc.Insert(desc.IndexOf("\n") + 1, Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.CONDITION.TALENTEFFECT_TYPE_CONDITION_" + effect._type) + ",");
            else
                desc = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.CONDITION.TALENTEFFECT_TYPE_CONDITION_" + effect._type) + "," + desc;
        }

        return desc;
    }

    /// <summary>
    /// 技巧效果条件描述
    /// </summary>
    /// <param name="cfgEffect"></param>
    /// <returns></returns>
    public static string GetTalentEffectConditionDesc(CfgCareerTalentSkillEffect cfgEffect)
    {
        string desc = "";
        if (cfgEffect._condition != CfgCareerTalentSkillEffect.ConditionType.None)
        {
            switch (cfgEffect._condition)
            {
                case CfgCareerTalentSkillEffect.ConditionType.ChampionLevel:
                    desc = string.Format(Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.CONDITION"),
                        Language.Instance.GetText("STRINGS.WORD.COMPARE." + cfgEffect._conditionCompare.ToString()), cfgEffect._conditionValue.ToString());
                    break;
                case CfgCareerTalentSkillEffect.ConditionType.PlayerAbility:
                    desc = string.Format(Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.CONDITION.PLAYER_ABILITY_REQUIRE"), Language.Instance.GetText("STRINGS.CONFIG.MOBA_ABILITY." + cfgEffect._playerAbility),
                        Language.Instance.GetText("STRINGS.WORD.COMPARE." + cfgEffect._conditionCompare.ToString()), cfgEffect._conditionValue.ToString());
                    break;
                case CfgCareerTalentSkillEffect.ConditionType.ChampionHPValue:
                    desc = string.Format(Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.CONDITION.CHAMPION_HP_REQUIRE"),
                        Language.Instance.GetText("STRINGS.WORD.COMPARE." + cfgEffect._conditionCompare.ToString()), cfgEffect._conditionValue.ToString());
                    break;
                case CfgCareerTalentSkillEffect.ConditionType.ChampionHPPercent:
                    desc = string.Format(Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.CONDITION.CHAMPION_HP_REQUIRE"),
                        Language.Instance.GetText("STRINGS.WORD.COMPARE." + cfgEffect._conditionCompare.ToString()), cfgEffect._conditionValue.ToString() + "%");
                    break;
                case CfgCareerTalentSkillEffect.ConditionType.PlayerCountInArea:
                    string playerType = "";
                    switch(cfgEffect._playerType)
                    {
                        case CfgCareerTalent.TalentTarget.Self:
                            //playerType = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.DESCRIPTION.TARGET_SELF");
                            break;
                        case CfgCareerTalent.TalentTarget.Enemy:
                        case CfgCareerTalent.TalentTarget.Friend:
                        case CfgCareerTalent.TalentTarget.Any:
                            playerType = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.DESCRIPTION." + cfgEffect._playerType.ToString());
                            break;
                    }
                    desc = string.Format(Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.CONDITION.PLAYER_COUNT_INAREA"), cfgEffect._playerCountRange.ToString(),
                        Language.Instance.GetText("STRINGS.WORD.COMPARE." + cfgEffect._conditionCompare.ToString()), cfgEffect._conditionValue.ToString(), playerType);
                    break;
                case CfgCareerTalentSkillEffect.ConditionType.TargetActValue:
                    desc = string.Format(Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.CONDITION.TARGET_ACTVALUE_REQUIRE"),
                        Language.Instance.GetText("STRINGS.WORD.COMPARE." + cfgEffect._conditionCompare.ToString()), cfgEffect._conditionValue.ToString());
                    break;
                case CfgCareerTalentSkillEffect.ConditionType.TargetAbilityDiffValue:
                    desc = string.Format(Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.CONDITION.PLAYER_ABILITY_DIFF"), Language.Instance.GetText("STRINGS.CONFIG.MOBA_ABILITY." + cfgEffect._abilityDiffPlayer),
                        Language.Instance.GetText("STRINGS.WORD.COMPARE." + cfgEffect._conditionCompare.ToString()),
                        Language.Instance.GetText("STRINGS.CONFIG.MOBA_ABILITY." + cfgEffect._abilityDiffEnemy), cfgEffect._conditionValue.ToString());
                    break;
                case CfgCareerTalentSkillEffect.ConditionType.TargetDieAfterAttack:
                    desc = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.CONDITION.TARGET_DIE_AFTERATTACK");
                    break;
                case CfgCareerTalentSkillEffect.ConditionType.TargetSkillType:
                    desc = string.Format(Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.CONDITION.TARGET_SKILLTYPE"), Language.Instance.GetText("STRINGS.UI.MOBA_BP." + cfgEffect._targetSkillType + "_MOBASKILL"));
                    break;
                case CfgCareerTalentSkillEffect.ConditionType.TargetDistance:
                    desc = string.Format(Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.CONDITION.TARGET_DISTANCE_REQUIRE"),
                        Language.Instance.GetText("STRINGS.WORD.COMPARE." + cfgEffect._conditionCompare.ToString()), cfgEffect._conditionValue.ToString());
                    break;
                case CfgCareerTalentSkillEffect.ConditionType.TargetChampionHPPercent:
                    desc = string.Format(Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.CONDITION.TARGET_HP_REQUIRE"),
                        Language.Instance.GetText("STRINGS.WORD.COMPARE." + cfgEffect._conditionCompare.ToString()), cfgEffect._conditionValue.ToString() + "%");
                    break;
                default:
                    desc += "TODO 显示" + cfgEffect._condition.ToString() + "条件";
                    break;
            }
        }

        return desc;
    }

    /// <summary>
    /// 技巧效果检查
    /// </summary>
    /// <param name="cfgEffect"></param>
    /// <param name="role"></param>
    /// <param name="target"></param>
    /// <param name="skill"></param>
    /// <returns></returns>
    public static bool CheckTalentEffectCondition(CfgCareerTalentSkillEffect cfgEffect, EMMobaWarChessRole role, EMMobaWarChessRole target, uint skill)
    {
        if (null == role)
            return false;

        if (skill == 0)
            skill = role._player._mobaPlayerChampionNew._skillAttack;

        switch(cfgEffect._condition)
        {
            case CfgCareerTalentSkillEffect.ConditionType.PlayerAbility:
                return Compare(cfgEffect._conditionCompare, role.GetPlayerAbility(cfgEffect._playerAbility), cfgEffect._conditionValue);
            case CfgCareerTalentSkillEffect.ConditionType.ChampionHPValue:   //英雄当前生命值
                return Compare(cfgEffect._conditionCompare, role._player.CurrentHp, cfgEffect._conditionValue);
            case CfgCareerTalentSkillEffect.ConditionType.ChampionHPPercent: //英雄当前生命百分比
                return Compare(cfgEffect._conditionCompare, role._player.CurrentHp / role._player.MaxHp(), cfgEffect._conditionValue / 100);
            case CfgCareerTalentSkillEffect.ConditionType.PlayerCountInArea:  //范围内选手数量
                if(EMMobaWarChessManager.Exists)
                {
                    int count = 0;
                    Vector2 pos = role.position.Vector2;
                    if (cfgEffect._playerType == CfgCareerTalent.TalentTarget.Any)
                    {
                        foreach (var r in EMMobaWarChessManager.Instance._roles)
                        {
                            if (!r._player.IsDead() && Vector2.Distance(pos, r.position.Vector2) <= cfgEffect._playerCountRange)
                            {
                                count++;
                            }
                        }
                    }
                    else if (cfgEffect._playerType == CfgCareerTalent.TalentTarget.Enemy)
                    {
                        foreach (var r in EMMobaWarChessManager.Instance._roles)
                        {
                            if (!r._player.IsDead() && r._player._side != role._player._side && Vector2.Distance(pos, r.position.Vector2) <= cfgEffect._playerCountRange)
                            {
                                count++;
                            }
                        }
                    }
                    else if (cfgEffect._playerType == CfgCareerTalent.TalentTarget.Friend)
                    {
                        foreach (var r in EMMobaWarChessManager.Instance._roles)
                        {
                            if (!r._player.IsDead() && r._player._side == role._player._side && Vector2.Distance(pos, r.position.Vector2) <= cfgEffect._playerCountRange)
                            {
                                count++;
                            }
                        }
                    }
                    else
                        count = 1;

                    return Compare(cfgEffect._conditionCompare, count, cfgEffect._conditionValue);
                }
                break;
            case CfgCareerTalentSkillEffect.ConditionType.TargetActValue:    //目标行动值
                if(null != target)
                {
                    return Compare(cfgEffect._conditionCompare, target.actValue, cfgEffect._conditionValue);
                }
                break;
            case CfgCareerTalentSkillEffect.ConditionType.TargetAbilityDiffValue:  //自身选手A属性与目标选手B属性的差值
                if (null != target)
                {
                    return Compare(cfgEffect._conditionCompare, role.GetPlayerAbility(cfgEffect._abilityDiffPlayer) - target.GetPlayerAbility(cfgEffect._abilityDiffEnemy), cfgEffect._conditionValue);
                }
                break;
            case CfgCareerTalentSkillEffect.ConditionType.TargetDieAfterAttack: //攻击后目标死亡
                if (null != target)
                {
                    return target._player.IsDead();
                    //float causeDamage = MobaDataConfig.ExpectDamageOnTarget(role, target, skill);
                    //return causeDamage >= target._player.CurrentHp;
                }
                break;
            case CfgCareerTalentSkillEffect.ConditionType.TargetSkillType: //目标技巧类型
                if(null != target)
                {
                    return target._player._mobaPlayerChampionNew._skillType == cfgEffect._targetSkillType;
                }
                break;
            case CfgCareerTalentSkillEffect.ConditionType.TargetDistance:    //目标距离
                if (null != target)
                {
                    return Compare(cfgEffect._conditionCompare, Vector2.Distance(role.position.Vector2, target.position.Vector2), cfgEffect._conditionValue);
                }
                break;
            case CfgCareerTalentSkillEffect.ConditionType.TargetChampionHPPercent:
                if (null != target)
                    return Compare(cfgEffect._conditionCompare, target._player.CurrentHp / target._player.MaxHp(), cfgEffect._conditionValue / 100);
                break;
        }

        return false;
    } 

    #region CfgCareerRole

    public static float Get_Spirit_CfgCareerRole(this CfgCareerRole roleCfg)
    {
        return roleCfg._spirit._base + roleCfg._level* roleCfg._spirit._add;
    }

    public static float Get_Stress_CfgCareerRole(this CfgCareerRole roleCfg)
    {
        return roleCfg._stress._base + roleCfg._level * roleCfg._stress._add;
    }


    #endregion

    #region CfgStore

    public static List<CfgCareerGoods> GetAvalibleGoods(CfgCareerStore store)
    {
        List<CfgCareerGoods> goods = new List<CfgCareerGoods>();

        int week = GameManager.Instance._careerGame.GetWeekIndex();

        foreach (var g in store._goods)
        {
            CfgCareerGoods cfg = g._good;// GameManager.Instance._careerGame._goodsManager.GetGoods(g);

            //useOnce check
            if (cfg._useOnce)
            {
                if(GameManager.Instance._careerGame.CheckComsumedGoods(cfg._id))
                {
                    continue;
                }
            }

            goods.Add(cfg);
        }

        return goods;
    }

    #endregion
}
