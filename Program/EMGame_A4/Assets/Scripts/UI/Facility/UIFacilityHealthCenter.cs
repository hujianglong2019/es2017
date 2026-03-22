using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UIFacilityHealthCenter : UIFacilityInfoBase {

    public RectTransform _tabInfo, _tabList;

    public UIScrollView2 _hurtScroll;
    public GameObject _nohurtMember;

    protected List<EMTeamMember> _hurtMembers;

    protected override void Init()
    {
        base.Init();
        _hurtScroll.Init(OnHurtItemUpdate);
    }

    void ShowInfo()
    {
        //_tabInfo.gameObject.SetActive(true);
    }

    void ShowList()
    {
        if(_hurtMembers.Count <= 0)
        {
            _nohurtMember.SetActive(true);
            _hurtScroll.gameObject.SetActive(false);
        }
        else
        {
            _nohurtMember.SetActive(false);
            _hurtScroll.gameObject.SetActive(true);
            _hurtScroll.Reload(_hurtMembers.Count);
        }
    }

    bool OnHurtItemUpdate(bool init, int index, GameObject item)
    {
        if(init)
        {
            item.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickPlayerItem(item); });
            return false;
        }

        if (null == _hurtMembers || index >= _hurtMembers.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<UITeamMemberItem>().Show(_hurtMembers[index]);

        return true;
    }

    void OnClickPlayerItem(GameObject g)
    {
        int index = int.Parse(g.name);
        _hurtScroll.SelectedIndex = index;
        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, _hurtMembers[index]._data.id);
    }

    public override void Show()
    {
        base.Show();
    }

    public override void Refresh()
    {
        base.Refresh();

        if (null != _func)
        {
            if (_level == 0)
            {
                _func.text = "-";
            }
            else
            {
                LuaManager.CfgRoomFuncData _funcData = LuaManager.Instance.GetFacilityRoomFuncData(_id, _level);
                string _funcStr = Language.Instance.GetText("STRINGS.UI.FACILITY." + _funcData.func.ToString().ToUpper());
                _funcStr = string.Format(_funcStr, _funcData.value, _funcData.chance);
                _func.text = _funcStr;
            }
        }

        //获取伤病列表
        _hurtMembers = new List<EMTeamMember>();
        EMTeam team = GameManager.Instance._game.GetPlayerTeam();
        for (int i = 0; i < team._data.members.Count; i++)
        {
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(team._data.members[i]);
            if(member.mentalInjuredId != 0 || member.bodyInjuredId != 0)
            {
                _hurtMembers.Add(member);
            }
        }
        ShowList();
    }
}
