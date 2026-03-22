using UnityEngine;
using UnityEngine.UI;
using XL.Game.Language;
using System;

public class UIPerGameCupSponsorItem : MonoBehaviour
{
    public Image _bg, _btnBg;
    public Button _btn;
    public GameObject _mark;

    public Color _normal, _select;
    public Color _btnNormal, _btnSelect;

    public UITeamCupSponserItem _sponsorItem;

    public void Show(EMCup cup, EMSponsorManager.CupSponsorData CupSponsorData, bool selected)
    {
        LuaManager.CfgCupSponser sponsor = LuaManager.Instance._cupSponser[CupSponsorData.id];

        _bg.color = selected ? _select : _normal;
        _mark.SetActive(selected);
        //_btn.interactable = !selected;

        _sponsorItem.ShowItem(CupSponsorData, (int)cup.Const.type);
    }

    public void Show(bool selected)
    {
        _bg.color = selected ? _select : _normal;
        _btnBg.color = selected ? _btnSelect : _btnNormal;
        _mark.SetActive(selected);
        //_btn.interactable = !selected;
    }

    public bool Select { get { return _bg.color == _select; } }
}
