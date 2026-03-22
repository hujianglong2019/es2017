using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UITrainingChangeItem : MonoBehaviour
{
    public RectTransform _slider;
    public Text _current;
    public Text _add;
    public Text _name;
    public Color _green;
    public Color _red;
    public Color _white;

    public void ShowItem(EMTeamMember member, float current,float add,int index)
    {
        if (member._data.game == EMGameType.FPS)
        {
            string ablilityName = ((EMGameAblilityFps)(index + 1)).ToString();
            _name.GetComponent<UIHintCustom>()._content = "STRINGS.CONFIG.FPS_ABILITY_DESC." + ablilityName;
            _name.ShowText("STRINGS.CONFIG.FPS_ABILITY." + ablilityName);
        }
        else
        {
            string ablilityName = ((EMGameAblilityMoba)(index + 1)).ToString();
            _name.GetComponent<UIHintCustom>()._content = "STRINGS.CONFIG.MOBA_ABILITY_DESC." + ablilityName;
            _name.ShowText("STRINGS.CONFIG.MOBA_ABILITY." + ablilityName);
        }
 

        float sizeX = current / 100 * 245.6f;
        _slider.sizeDelta = new Vector2(sizeX,_slider.sizeDelta.y);
        _current.text = current.ToString("0.00");
        _add.text = add.ToString("0.00");

        if (add > 0)
            _add.color = _green;
        else if(add < 0)
            _add.color = _red;
        else
            _add.color = _white;
    }
}
