using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UIMobaSimBattleOptionDetail : MonoBehaviour
{
    public Text _optionName;
    public Text _optionDetail;
    public GameObject _info;
    public Text _infoTitle, _infoContent;

    public Text _escapeChanceText;
    public Text _escapeCounter;

    public void Show(UIMobaSimBattle battle, LuaManager.CfgMobaBattleOption optionData, int index)
    {
        if(index >= optionData.effect.Length)
        {
            Debug.LogError("Cannot find " + index + " in " + optionData.period + " " + optionData.type + " " + optionData.side);
            return;
        }

        string[] param = optionData.effect[index].Split('_');
        EMMobaBattleOptionEffect effect = (EMMobaBattleOptionEffect)Enum.Parse(typeof(EMMobaBattleOptionEffect), param[0]);

        if (null != _escapeCounter)
            _escapeCounter.text = "";

        if (null != _info)
            Utility.SetActive(_info, false);

        if(null != _optionName)
            _optionName.ShowText(optionData.option[index]);

        if(null != _optionDetail)
        {
            if(effect == EMMobaBattleOptionEffect.FightAndEscape)
            {
                _optionDetail.ShowText("STRINGS.UI.SIM_MOBA.SIMBATTLE.ESCAPETIME");
                if (null != _escapeCounter)
                    _escapeCounter.text = battle._fightAndEscapeRounds.ToString();
            }
            else
            {
                _optionDetail.ShowText(optionData.option[index]);
            }
        }

        if(null != _infoTitle)
            _infoTitle.ShowText(optionData.option[index]);

        switch (effect)
        {
            case EMMobaBattleOptionEffect.Escape:
                if (null != _info)
                    Utility.SetActive(_info, true);
                if(null != _escapeChanceText)
                    _escapeChanceText.text = battle._escapeChance.ToString("0%");
                _infoContent.text = battle._escapeChanceDetail;
                break;
            case EMMobaBattleOptionEffect.FightAndEscape:
                if (null != _info)
                    Utility.SetActive(_info, true);

                float feBuff = float.Parse(param[1]);
                _infoContent.text = string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.FIGHTANDESCAPE_DESC"), feBuff.ToString("0%"), battle._fightAndEscapeRounds.ToString());
                break;
            case EMMobaBattleOptionEffect.FullOutput:
                if (null != _info)
                    Utility.SetActive(_info, true);

                float foBuff1 = float.Parse(param[1]);
                int foBuff2 = int.Parse(param[2]);
                float foBuff3 = float.Parse(param[3]);
                _infoContent.text = string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.FULLOUTPUT_DESC"), Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA.MID"),
                    Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA.ADC"), foBuff1.ToString("0%"), foBuff2.ToString(), foBuff3.ToString("0%"));
                break;
            case EMMobaBattleOptionEffect.CounterAttack:
                if (null != _info)
                    Utility.SetActive(_info, true);

                float caBuff1 = float.Parse(param[1]);
                int caBuff2 = int.Parse(param[2]);
                float caBuff3 = float.Parse(param[3]);
                int caBuff4 = int.Parse(param[4]);
                _infoContent.text = string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.COUNTERATTACK_DESC"), Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA.TOP"),
                    Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA.JUNGLE"), caBuff1.ToString("0%"), caBuff2.ToString(), caBuff3.ToString("0%"), caBuff4.ToString());
                break;
        }
    }
}
