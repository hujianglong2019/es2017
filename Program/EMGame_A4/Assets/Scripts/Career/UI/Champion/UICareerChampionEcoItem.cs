using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerChampionEcoItem : MonoBehaviour
{
    public Text _buff;

    public void Show(CfgChampionNew.KeyValueBuff kvBuff, int eco = -1)
    {
        _buff.text = string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.CHAMPION.ATECO"), kvBuff._key.ToString()) +
            " " + EMCareerUtility.GetTalentEffectDescription(kvBuff._buff._effect);

        if (eco >= kvBuff._key)
            _buff.transform.Find("Enable").gameObject.SetActive(true);
        else
            _buff.transform.Find("Enable").gameObject.SetActive(false);
    }
}
