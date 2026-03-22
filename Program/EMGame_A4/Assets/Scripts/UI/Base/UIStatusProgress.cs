using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UIStatusProgress : MonoBehaviour {

    public UIMultilayerTag _physicalTag;
    public Text _physicalAdvise;
    public RectTransform _physicalRect;
    public RectTransform _physicalcover;
    public MyTween _physicalTween;
    public TextScript _physicalInjury;

    public UIMultilayerTag _mentalTag;
    public RectTransform _mentalRect;
    public RectTransform _mentalcover;
    public MyTween _mentalTween;
    public Text _mentalAdvise;
    public TextScript _mentalInjury;

    public void Show(EMTeamMember _member)
    {
        //LuaManager.CfgMentalPhysical mentalData = LuaManager.Instance.GetMentalCfg(_member.MentalFitness);
        ////_mental.color = mentalData.GetColor();
        //if (_member.MentalFitness > 20)
        //{
        //    _mentalTween.SetEnable(false);
        //    _mentalTween.ResetToDefault();
        //}
        //else
        //{
        //    _mentalTween.SetEnable(true);
        //}
        //float progress = _member.MentalFitness / 100;
        //_mentalcover.sizeDelta = new Vector2(_mentalRect.sizeDelta.x * (1 - progress), _mentalRect.sizeDelta.y);
        //_mentalRect.GetComponent<Image>().color = progress >= 0.5f ? new Color((166f + (2 - progress * 2) * 89)/ 255, 240f/255, 101f/255) : new Color(1, (progress * 2) * (progress * 2), 0);

        //string injuryName = "";
        //if (_member.mentalInjuredId != 0)
        //{
        //    injuryName = LuaManager.Instance.GetMentalInjure(_member.mentalInjuredId).name;
        //    _mentalInjury.ShowText(injuryName);
        //}
        //else
        //{
        //    _mentalInjury.ShowText("");
        //}

        //if (_mentalAdvise != null)
        //{
        //    string result = "";
        //    if (_member.mentalInjuredId != 0)
        //    {
        //        result = Language.Instance.GetText("sent.getinjured{0:S}{1:S}");
        //        result = string.Format(result, _member._data.nickName, Language.Instance.GetText(injuryName));
        //    }
        //    else
        //        result = mentalData.GetAdvise(_member._data.id);
        //    _mentalAdvise.ShowText(result);
        //    _mentalTag.hint[0] = _mentalAdvise.text;
        //}

        //LuaManager.CfgMentalPhysical physicalData = LuaManager.Instance.GetPhysicalCfg(_member.BodyFitness);
        ////_physical.color = physicalData.GetColor();
        //if (_member.BodyFitness > 20)
        //{
        //    _physicalTween.SetEnable(false);
        //    _physicalTween.ResetToDefault();
        //}
        //else
        //{
        //    _physicalTween.SetEnable(true);
        //}
        //progress = _member.BodyFitness / 100;
        //_physicalcover.sizeDelta = new Vector2(_physicalRect.sizeDelta.x * (1 - progress), _physicalRect.sizeDelta.y);
        //_physicalRect.GetComponent<Image>().color = progress >= 0.5f ? new Color((166f + (2 - progress * 2) * 89) / 255, 240f / 255, 101f / 255) : new Color(1, (progress * 2) * (progress * 2), 0);

        //if (_member.bodyInjuredId != 0)
        //{
        //    injuryName = LuaManager.Instance.GetPhysicalInjure(_member.bodyInjuredId).name;
        //    _physicalInjury.ShowText(injuryName);
        //}
        //else
        //{
        //    _physicalInjury.ShowText("");
        //}

        //if (_physicalAdvise != null)
        //{
        //    string result = "";
        //    if (_member.bodyInjuredId != 0)
        //    {
        //        result = Language.Instance.GetText("sent.getinjured{0:S}{1:S}");
        //        result = string.Format(result, _member._data.nickName, Language.Instance.GetText(injuryName));
        //    }
        //    else
        //        result = physicalData.GetAdvise(_member._data.id);
        //    _physicalAdvise.ShowText(result);
        //    _physicalTag.hint[0] = _physicalAdvise.text;
        //}
    }
}
