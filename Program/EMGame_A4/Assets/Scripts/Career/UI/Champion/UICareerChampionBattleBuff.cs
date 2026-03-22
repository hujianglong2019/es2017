using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XL.Game.Language;

public class UICareerChampionBattleBuff : MonoBehaviour
{
    public enum IconType
    {
        buff_hp,
        buff_kill,
        buff_mc,
        buff_mg,
        buff_mk,
        buff_money,
        buff_move,
        buff_wc,
        buff_wg,
        buff_wk,
        buff_qita
    }

    public Image _icon;
    public Image _iconBg, _iconKuang;
    public Text _desc;
    public Text _time;

    public void Show(EMMobaWarChessRole.Buff buff, MobaCorePlayer target)
    {
        Show(buff._effect, buff._source, target, buff._time);

        if (null != _desc)
        {
            if (buff._effect._type == CfgCareerTalent.TalentEffectType.ShieldAD || buff._effect._type == CfgCareerTalent.TalentEffectType.ShieldADSelf)
            {
                _desc.text = Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.BUFF.SHIELD_AD") + " " + ((int)buff._param).ToString();
            }
            else if (buff._effect._type == CfgCareerTalent.TalentEffectType.ShieldAP || buff._effect._type == CfgCareerTalent.TalentEffectType.ShieldAPSelf)
            {
                _desc.text = Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.BUFF.SHIELD_AP") + " " + ((int)buff._param).ToString();
            }
            else if (buff._effect._type == CfgCareerTalent.TalentEffectType.ShieldAll || buff._effect._type == CfgCareerTalent.TalentEffectType.ShieldAllSelf)
            {
                _desc.text = Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.BUFF.SHIELD_ALL") + " " + ((int)buff._param).ToString();
            }
        }
    }

    public void Show(CfgCareerTalent.CfgCareerTalentEffect effect, MobaCorePlayer player, MobaCorePlayer target, int time = -1)
    {
        IconType type = IconType.buff_qita;
        string desc = "";
        float value = MobaDataConfig.AnalizeTalentValue(player, target, effect._value);
        switch (effect._type)
        {
            case CfgCareerTalent.TalentEffectType.CauseDamage:
                type = IconType.buff_kill;
                desc = string.Format(Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.BUFF.HP_REDUCE"), Mathf.FloorToInt(value).ToString());
                break;
            case CfgCareerTalent.TalentEffectType.CauseRecovery:
                type = IconType.buff_hp;
                desc = string.Format(Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.BUFF.HP_ADD"), Mathf.FloorToInt(value).ToString());
                break;
            case CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbility_InSim:
                type = GetAbilityIcon(effect._championAbility);
                if(effect._championAbility == EMMobaChampionAbility.ADP || effect._championAbility == EMMobaChampionAbility.APP)
                    desc = Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY." + effect._championAbility) + (value >= 0 ? " +" : " ") + (value * 100).ToString() + "%";
                else
                    desc = Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY." + effect._championAbility) + (value >= 0 ? " +" : " ") + value.ToString();
                break;
            case CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbility_InBattle:
                type = GetAbilityIcon(effect._championAbilityTemp);
                if (effect._championAbilityTemp == EMMobaChampionAbility.ADP || effect._championAbilityTemp == EMMobaChampionAbility.APP)
                    desc = Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY." + effect._championAbilityTemp) + (value >= 0 ? " +" : " ") + (value * 100).ToString() + "%";
                else
                    desc = Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY." + effect._championAbilityTemp) + (value >= 0 ? " +" : " ") + value.ToString();
                break;
            case CfgCareerTalent.TalentEffectType.ChangeTargetChampionAbility_InSim:
                type = GetAbilityIcon(effect._targetChampionAbility);
                if (effect._targetChampionAbility == EMMobaChampionAbility.ADP || effect._targetChampionAbility == EMMobaChampionAbility.APP)
                    desc = Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY." + effect._targetChampionAbility) + (value >= 0 ? " +" : " ") + (value * 100).ToString() + "%";
                else
                    desc = Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY." + effect._targetChampionAbility) + (value >= 0 ? " +" : " ") + value.ToString();
                break;
            case CfgCareerTalent.TalentEffectType.ChangeTargetChampionAbility_InBattle:
                type = GetAbilityIcon(effect._targetChampionAbilityTemp);
                if (effect._targetChampionAbilityTemp == EMMobaChampionAbility.ADP || effect._targetChampionAbilityTemp == EMMobaChampionAbility.APP)
                    desc = Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY." + effect._targetChampionAbilityTemp) + (value >= 0 ? " +" : " ") + (value * 100).ToString() + "%";
                else
                    desc = Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY." + effect._targetChampionAbilityTemp) + (value >= 0 ? " +" : " ") + value.ToString();
                break;
            case CfgCareerTalent.TalentEffectType.ChangeTargetChampionAbilityPercent_InBattle:
                type = GetAbilityIcon(effect._targetChampionAbilityTemp);
                desc = Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY." + effect._targetChampionAbilityPercentTemp) + (value >= 0 ? " +" : " ") + (value * 100).ToString() + "%";
                break;
            case CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbilityPercent_InBattle:
                type = GetAbilityIcon(effect._championAbilityTemp);
                desc = Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY." + effect._selfChampionAbilityPercentTemp) + (value >= 0 ? " +" : " ") + (value * 100).ToString() + "%";
                break;
            case CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbilityPercent_InSim:
                type = GetAbilityIcon(effect._championAbilityPercent);
                desc = Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY." + effect._championAbilityPercent) + (value >= 0 ? " +" : " ") + (value * 100).ToString() + "%";
                break;
            case CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbilityAfterAction_InBattle:
                type = GetAbilityIcon(effect._championAbilityAfterAction);
                if (effect._championAbilityAfterAction == EMMobaChampionAbility.ADP || effect._championAbilityAfterAction == EMMobaChampionAbility.APP)
                    desc = Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY." + effect._championAbilityAfterAction) + (value >= 0 ? " +" : " ") + (value * 100).ToString() + "%";
                else
                    desc = string.Format(Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.BUFF.CHANGEAFTERACTION"), Language.Instance.GetText("STRINGS.CONFIG.CAREER_CHAMPION_ABILITY." + effect._championAbilityAfterAction), (value >= 0 ? " +" : " ") + Mathf.FloorToInt(value).ToString());
                break;
            case CfgCareerTalent.TalentEffectType.ChangeTargetActSpeedPercent_InBattle:
            case CfgCareerTalent.TalentEffectType.ChangeSelfActSpeedPercent_InBattle:
                type = IconType.buff_move;
                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.BUFF.ACTSPEED") + (value >= 0 ? " +" : " ") + Mathf.FloorToInt(value * 100).ToString("%");
                break;
            case CfgCareerTalent.TalentEffectType.ChangeSelfActSpeedValue:
            case CfgCareerTalent.TalentEffectType.ChangeTargetActSpeedValue:
                type = IconType.buff_move;
                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.BUFF.ACTSPEED") + (value >= 0 ? " +" : " ") + value.ToString();
                break;
            case CfgCareerTalent.TalentEffectType.ChangeTargetActValue:
                type = IconType.buff_move;
                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.BUFF.ACTVALUE") + (value >= 0 ? " +" : " ") + value.ToString();
                break;
            case CfgCareerTalent.TalentEffectType.LimitSelfActValue:
            case CfgCareerTalent.TalentEffectType.LimitTargetActValue:
                type = IconType.buff_move;
                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.BUFF.ACTVALUELIMIT") + ((int)value).ToString();
                break;
            case CfgCareerTalent.TalentEffectType.ShieldAD:
            case CfgCareerTalent.TalentEffectType.ShieldADSelf:
                type = IconType.buff_hp;
                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.BUFF.SHIELD_AD");
                break;
            case CfgCareerTalent.TalentEffectType.ShieldAP:
            case CfgCareerTalent.TalentEffectType.ShieldAPSelf:
                type = IconType.buff_hp;
                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.BUFF.SHIELD_AP");
                break;
            case CfgCareerTalent.TalentEffectType.ShieldAll:
            case CfgCareerTalent.TalentEffectType.ShieldAllSelf:
                type = IconType.buff_hp;
                desc = Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.BUFF.SHIELD_ALL");
                break;
            case CfgCareerTalent.TalentEffectType.LockAct:
            case CfgCareerTalent.TalentEffectType.LockAttack:
            case CfgCareerTalent.TalentEffectType.LockMove:
            case CfgCareerTalent.TalentEffectType.LockSkill:
                type = IconType.buff_qita;
                desc = Language.Instance.GetText("STRINGS.CONFIG.CAREER_TALENT.EFFECT." + effect._type);
                value = -1;
                break;
            default:
                type = IconType.buff_qita;
                desc = effect._type.ToString();
                break;
        }

        Show(type, value, desc, time);
    }

    public void Show(IconType type, float value, string desc, int time)
    {
        _icon.sprite = ResourceManager.FindSprite("UI/CareerUI2", type.ToString());
        Color bg, kuang;
        if (type == IconType.buff_kill || value < 0)
        {
            bg = new Color(50f / 255, 31f / 255, 33f / 255);
            kuang = new Color(230f / 255, 36f / 255, 66f / 255);
        }
        else
        {
            bg = new Color(37f / 255, 54f / 255, 46f / 255);
            kuang = new Color(53f / 255, 224f / 255, 131f / 255);
        }

        _iconBg.color = bg;
        _iconKuang.color = kuang;

        if (null != _desc)
            _desc.text = desc;

        if (null != _time)
        {
            if (time >= 0)
                _time.text = string.Format(Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.BUFF.DURATION"), time.ToString());
            else
                _time.text = Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.BUFF.CONTINUOUS");
        }

        gameObject.SetActive(true);
    }

    IconType GetAbilityIcon(EMMobaChampionAbility ability)
    {
        switch(ability)
        {
            case EMMobaChampionAbility.HP:
                return IconType.buff_hp;
            case EMMobaChampionAbility.AD:
                return IconType.buff_wg;
            case EMMobaChampionAbility.ADP:
                return IconType.buff_wc;
            case EMMobaChampionAbility.AP:
                return IconType.buff_mg;
            case EMMobaChampionAbility.APP:
                return IconType.buff_mc;
            case EMMobaChampionAbility.DEF:
                return IconType.buff_wk;
            case EMMobaChampionAbility.RES:
                return IconType.buff_mk;
            case EMMobaChampionAbility.MoveRange:
                return IconType.buff_move;
        }

        return IconType.buff_qita;
    }
}
