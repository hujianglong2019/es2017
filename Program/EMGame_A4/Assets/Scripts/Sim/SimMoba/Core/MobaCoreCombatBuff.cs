using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;
using XL.Game.Language;

[Serializable]
public class MobaCombatBuff
{
    public EMCombatBuffType buff;
    public List<float> values;
    public List<MobaPlayerPosition> targets;

    public void Init(string param, int level)
    {
        values = new List<float>();
        targets = new List<MobaPlayerPosition>();

        string[] str = param.Split('_');

        buff = (EMCombatBuffType)Enum.Parse(typeof(EMCombatBuffType), str[0]);

        switch(buff)
        {
            case EMCombatBuffType.AttractDamage:
                values.Add(GetValue(str[1], level));
                break;
            case EMCombatBuffType.OddEvenDamage:
                values.Add(GetValue(str[1], level));
                values.Add(GetValue(str[2], level));
                break;
            case EMCombatBuffType.AddDamageToPosition:
                values.Add(GetValue(str[1], level));
                for (int i = 2; i < str.Length; i++)
                {
                    targets.Add(GetTarget(str[i]));
                }
                break;
            case EMCombatBuffType.Protect:
                values.Add(GetValue(str[1], level));
                break;
            case EMCombatBuffType.ProtectPosition:
                values.Add(GetValue(str[1], level));
                for (int i = 2; i < str.Length; i++)
                {
                    targets.Add(GetTarget(str[i]));
                }
                break;
            case EMCombatBuffType.AddDamage:
                values.Add(GetValue(str[1], level));
                break;
            case EMCombatBuffType.IgnoreAttractToPosition:
                values.Add(GetValue(str[1], level));
                for (int i = 2; i < str.Length; i++)
                {
                    targets.Add(GetTarget(str[i]));
                }
                break;
            case EMCombatBuffType.AddDamageByTick:
                values.Add(GetValue(str[1], level));
                break;
        }
    }

    public string GetBuffDescription()
    {
        switch(buff)
        {
            case EMCombatBuffType.AttractDamage:
                return string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.CHAMPION_BUFF_ATTRACTDAMAGE"), (values[0]).ToString("0%"));
            case EMCombatBuffType.OddEvenDamage:
                return string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.CHAMPION_BUFF_ODDEVENDAMAGE"), (values[0]).ToString("0%"), (Mathf.Abs(values[1])).ToString("0%"));
            case EMCombatBuffType.AddDamageToPosition:
                return string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.CHAMPION_BUFF_ADDDAMAGETOPOSITION"), GetTargetString(), (values[0]).ToString("0%"));
            case EMCombatBuffType.Protect:
                return string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.CHAMPION_BUFF_PROTECT"), (values[0]).ToString("0%"));
            case EMCombatBuffType.ProtectPosition:
                return string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.CHAMPION_BUFF_PROTECTPOSITION"), GetTargetString(), (values[0]).ToString("0%"));
            case EMCombatBuffType.AddDamage:
                if(values[0] > 0)
                    return string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.CHAMPION_BUFF_ADDDAMAGE"), (values[0]).ToString("0%"));
                else
                    return string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.CHAMPION_BUFF_REDUCEDAMAGE"), (Mathf.Abs(values[0])).ToString("0%"));
            case EMCombatBuffType.IgnoreAttractToPosition:
                return string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.CHAMPION_BUFF_IGNOREATTRACTTOPOSITION"), (values[0]).ToString("0%"), GetTargetString());
            case EMCombatBuffType.AddDamageByTick:
                return string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.CHAMPION_BUFF_ADDDAMAGEBYTICK"), (values[0]).ToString("0%"));
        }

        return buff.ToString() + " missing";
    }

    public bool TargetCheck(List<MobaCorePlayer> players)
    {
        List<MobaCorePlayer> avaliable;
        return TargetCheck(players, out avaliable);
    }

    public bool TargetCheck(List<MobaCorePlayer> players, out List<MobaCorePlayer> avaliable)
    {
        avaliable = null;

        if (targets.Count == 0)
            return true;

        foreach (var player in players)
        {
            if (targets.Contains(player._playerPosition))
            {
                if(null == avaliable)
                    avaliable = new List<MobaCorePlayer>();

                avaliable.Add(player);
            }
        }

        if (avaliable != null)
            return true;

        return false;
    }

    float GetValue(string str, int level)
    {
        return float.Parse(str) * level;
    }

    MobaPlayerPosition GetTarget(string str)
    {
        return (MobaPlayerPosition)Enum.Parse(typeof(MobaPlayerPosition), str);
    }

    string GetTargetString()
    {
        string str = "";
        foreach (var item in targets)
        {
            str += Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + item.ToString()) + ",";
        }

        return str.Substring(0, str.Length - 1);
    }
}