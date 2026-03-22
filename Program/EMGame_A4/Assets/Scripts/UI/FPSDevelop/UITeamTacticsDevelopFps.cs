using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;

public class UITeamTacticsDevelopFps : UIBase
{
    public UITeamTacticsDevelopInfoFps _panelLevelInfo;
    public UITeamTacticsDevelopKnowlegdeFps _panelKnowlegde;
    public UITeamTacticsDevelopSkillFps _panelSkill;
    public UITeamTacticsDevelopResearchFps _panelResearch;
    public UIScrollView2 _playerScroll;

    public Button _btnKnowlegde;
    public Button _btnSkill;
    public Button _btnForget;

    protected UICenter _center;

    protected override void Awake()
    {
        base.Awake();

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;
        _center._title.text = "word.heroskill";
        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _center.ShowTime(false);


        _btnKnowlegde.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OpenPanelKnowlegde);
        _btnSkill.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OpenPanelSkill);
        _btnForget.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OpenForget);
        _playerScroll.Init(new UIScrollView2.ItemUpdateDeleget(OnHeadItemUpdate));
    }
 

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        EMTeam team = GameManager.Instance._game.GetPlayerTeam();

        _panelLevelInfo.Show(team);
        _panelResearch.Show();

      
        _playerScroll.Reload(team._data.members.Count);

        if (team._data.members.Count > 0)
        {
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(team._data.members[0]);
            _panelKnowlegde.OnClick(member);
            _panelSkill.OnClick(member);

            OpenPanelKnowlegde();

            _playerScroll.SelectedIndex = 0;
        }
        else
        {
            _btnKnowlegde.interactable = false;
            _btnSkill.interactable = false;
            _panelKnowlegde.gameObject.SetActive(false);
            _panelSkill.gameObject.SetActive(false);
        }
    }

    public override void Reopen()
    {
        base.Reopen();

        EMTeam team = GameManager.Instance._game.GetPlayerTeam();

        int select = _playerScroll.SelectedIndex;

        _panelLevelInfo.Show(team);
        _panelResearch.Show();

        _playerScroll.Reload(team._data.members.Count);

        if (team._data.members.Count > 0)
        {
            if (select >= team._data.members.Count)
                select = 0;

            EMTeamMember member = GameManager.Instance._game.GetTeamMember(team._data.members[select]);
            _panelKnowlegde.OnClick(member);
            _panelSkill.OnClick(member);

            _playerScroll.SelectedIndex = select;
        }
        else
        {
            _btnKnowlegde.interactable = false;
            _btnSkill.interactable = false;
            _panelKnowlegde.gameObject.SetActive(false);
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
        _panelKnowlegde.OnClick(member);
        _panelSkill.OnClick(member);
        _playerScroll.SelectedIndex = int.Parse(member.gameObject.name);
    }


    void OpenPanelKnowlegde()
    {
        _btnKnowlegde.interactable = false;
        _btnSkill.interactable = true;
        _panelKnowlegde.gameObject.SetActive(true);
        _panelSkill.gameObject.SetActive(false);
    }

    void OpenPanelSkill()
    {
        _btnKnowlegde.interactable = true;
        _btnSkill.interactable = false;
        _panelKnowlegde.gameObject.SetActive(false);
        _panelSkill.gameObject.SetActive(true);
    }

    void OpenForget()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.FPSMapSkillForget, UIManager.CanvasType.normal);
    }

    void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.TacticsDevelopFPS, UIManager.CanvasType.normal);
    }

}
