using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using TMPro;

public class UITeamTacticFPSNewMapItem : UIScrollViewLayoutGroupItem
{
    public Image _mapIcon;
    public Text _name;
    public TextMeshProUGUI _namePro;

    private UIFpsMapEditorSelect.CfgFpsMap _mapData;

    public UnityAction<UIFpsMapEditorSelect.CfgFpsMap> OnSelect;

    public void Show(int index, UIFpsMapEditorSelect.CfgFpsMap map)
    {
        _mapData = map;

        if (_name != null)
            _name.ShowText(map.mapName);

        if (_mapIcon != null)
            _mapIcon.sprite = map.mapSprite;

        if (_namePro != null)
            _namePro.ShowTextMesh(map.mapName);
    }

    public override void Selected(bool value)
    {
        base.Selected(value);

        if(value)
        {
            if (OnSelect != null)
                OnSelect(_mapData);
        }
    }
}
