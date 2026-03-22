using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerChampionLevelItem : MonoBehaviour
{
    public Text _buff;

    public void Show(List<CfgChampionNew.KeyValueBuff> kvBuff, int level = 0)
    {
        if (kvBuff.Count <= 0)
            return;

        _buff.text = string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.CHAMPION.ATLEVEL"), kvBuff[0]._key.ToString()) + " ";
        for(int i = 0; i < kvBuff.Count; i ++)
        {
            _buff.text += EMCareerUtility.GetTalentEffectDescription(kvBuff[i]._buff._effect);

            if (i != kvBuff.Count - 1)
                _buff.text += " ";
        }

        if (level >= kvBuff[0]._key)
            _buff.transform.Find("Enable").gameObject.SetActive(true);
        else
            _buff.transform.Find("Enable").gameObject.SetActive(false);
    }
}
