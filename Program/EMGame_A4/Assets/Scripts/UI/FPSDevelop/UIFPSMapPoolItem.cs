using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections;
using System;

public class UIFPSMapPoolItem : MonoBehaviour, IPointerClickHandler
{
    public Image _icon;
    public Text _name, _level;
    public Image _bg, _bgKuang;

    public GameObject _select;

    private UnityAction<int> _clickCallback;

    public void Select(bool select)
    {
        if (null != _select)
            Utility.SetActive(_select, select);
    }

    public void Show(EMTeamMember.FpsMapProficiency mapProficiency)
    {
        _bg.color = _bgKuang.color = GetColorByLevel(mapProficiency.level);

        if(GameManager.Instance._game._fpsMapDatas.ContainsKey(mapProficiency.mapId))
        {
            UIFpsMapEditorSelect.CfgFpsMap map =  GameManager.Instance._game._fpsMapDatas[mapProficiency.mapId];
            _icon.sprite = map.mapSprite;
            _name.ShowText(map.mapName);
            _level.ShowText("FpsMapProficiency.fpsmaplevel" + mapProficiency.level);
        }

        Utility.SetActive(this.gameObject, true);
    }

    public static Color GetColorByLevel(int level)
    {
        Color c = Color.white;
        switch(level)
        {
            case 0: //新手
                c = new Color(94f / 255, 94f / 255, 94f / 255, 1);
                break;
            case 1: //路人王
                c = new Color(77f / 255, 156f / 255, 54f / 255, 1);
                break;
            case 2: //职业级
                c = new Color(40f / 255, 160f / 255, 147f / 255, 1);
                break;
            case 3: //顶尖级
                c = new Color(33f / 255, 125f / 255, 192f / 255, 1);
                break;
            case 4: //王者级
                c = new Color(130f / 255, 44f / 255, 201f / 255, 1);
                break;
            case 5: //传奇级
                c = new Color(201f / 255, 113f / 255, 45f / 255, 1);
                break;
        }
        return c;
    }

    public void RegisterClickCallback(UnityAction<int> callback)
    {
        _clickCallback = callback;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        int index = 0;
        if(null != _clickCallback && int.TryParse(gameObject.name, out index))
        {
            _clickCallback(index);
        }
    }
}
