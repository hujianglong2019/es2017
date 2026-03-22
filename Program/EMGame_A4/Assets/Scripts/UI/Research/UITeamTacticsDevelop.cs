using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;

public class UITeamTacticsDevelop : MonoBehaviour
{
    public Button _btnSkill;

    public UITeamTacticsDevelopInfo _panelInfo;
    public UITeamTacticsDevelopExp _panelExp;
    public UITeamTacticsDevelopSkill _panelSkill;
    public UITeamTacticsDevelopResearch _panelResearch;

    public UIScrollView2 _playerScroll;
    protected bool _init;

    void Init()
    {
        _btnSkill.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OpenPanelSkill);
        _playerScroll.Init(new UIScrollView2.ItemUpdateDeleget(OnHeadItemUpdate));
        _init = true;
    }

    public void Show()
    {
        if (!_init)
            Init();

        _panelInfo.Show();
        _panelResearch.Show();

        EMTeam team = GameManager.Instance._game.GetPlayerTeam();
        _playerScroll.Reload(team._data.members.Count);

        if (team._data.members.Count > 0)
        {
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(team._data.members[0]);
            _panelExp.OnClick(member);
            _panelSkill.OnClick(member);

            OpenPanelSkill();

            _playerScroll.SelectedIndex = 0;
        }
        else
        {
            //_btnExp.interactable = false;
            _btnSkill.interactable = false;
            _panelExp.gameObject.SetActive(false);
            _panelSkill.gameObject.SetActive(false);
        }
    }

    public void Reopen()
    {
 
        int select = _playerScroll.SelectedIndex;

        _panelInfo.Show();
        _panelResearch.Show();

        EMTeam team = GameManager.Instance._game.GetPlayerTeam();
        _playerScroll.Reload(team._data.members.Count);

        if (team._data.members.Count > 0)
        {
            if (select >= team._data.members.Count)
                select = 0;

            EMTeamMember member = GameManager.Instance._game.GetTeamMember(team._data.members[select]);
            _panelExp.OnClick(member);
            _panelSkill.OnClick(member);

            _playerScroll.SelectedIndex = select;
        }
        else
        {
            //_btnExp.interactable = false;
            _btnSkill.interactable = false;
            _panelExp.gameObject.SetActive(false);
            _panelSkill.gameObject.SetActive(false);
        }
    }

    public bool OnHeadItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
        {
            return false;
        }
        if (index >= GameManager.Instance._game.GetPlayerTeam().GetAllTeamMember().Count)
        {
            return false;
        }
        item.gameObject.name = index.ToString();
        item.GetComponent<UITeamMemberHead>().gameObject.SetActive(true);
        item.GetComponent<UITeamMemberHead>().Show(GameManager.Instance._game.GetPlayerTeam().GetAllTeamMember()[index]);
        return true;
    }

    public void OnMemberClick(UITeamMemberHead member)
    {
        _panelExp.OnClick(member);
        _panelSkill.OnClick(member);

        _playerScroll.SelectedIndex = int.Parse(member.gameObject.name);
    }

    //public void OpenPanelExp()
    //{
    //    _btnExp.interactable = false;
    //    _btnSkill.interactable = true;
    //    _panelExp.gameObject.SetActive(true);
    //    _panelSkill.gameObject.SetActive(false);
    //}
    public void OpenPanelSkill()
    {
        //_btnExp.interactable = true;
        _btnSkill.interactable = false;
        _panelExp.gameObject.SetActive(false);
        _panelSkill.gameObject.SetActive(true);
    }

    public void OpenForgetPanel()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.HeroSkillForget, UIManager.CanvasType.normal, GameManager.Instance._game.GetPlayerTeam()._data.members[_playerScroll.SelectedIndex]);
    }
}
