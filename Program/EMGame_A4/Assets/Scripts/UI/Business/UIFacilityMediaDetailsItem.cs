using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using System.Linq;
using XL.Game.Language;

public class UIFacilityMediaDetailsItem : MonoBehaviour
{
    public Text[] _valueName;
    public Image[] _value;
    public Image _icon;
    public Text _name;
    public Text _mediaDesc;

    protected LuaManager.CfgMediaPublicity Data;

    public void Show(int MediaId)
    {
        Data = LuaManager.Instance.GetPubulicityData(MediaId);
        _name.text = Language.Instance.GetText(Data.name.ToString());
        for (int i = 0; i < _valueName.Length; i++)
        {
            _valueName[i].text = Language.Instance.GetText("STRINGS.UI.BUSINESS." + ((EMMediaAudience)(i + 1)).ToString().ToUpper());
            _value[i].GetComponent<RectTransform>().localScale = new Vector3(1, (float)Data.userFactor[i] / 1, 1);
        }
        _icon.sprite = ResourceManager.FindSprite("UI/UIMediaLogo/UIMediaLogo", Data.icon);
        _mediaDesc.text = Language.Instance.GetText(Data.description);
    }
}
