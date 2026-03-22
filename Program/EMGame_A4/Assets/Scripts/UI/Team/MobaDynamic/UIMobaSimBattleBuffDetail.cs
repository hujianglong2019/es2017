using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System;

public class UIMobaSimBattleBuffDetail : UIAnchoredPanel
{
    public Text _title, _content;
    
    public void Show(UIMobaSimBattleBuff data)
    {
        _title.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE." + data._buffType);
        _content.text = data._content;

        _target = data.GetComponent<RectTransform>();

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
