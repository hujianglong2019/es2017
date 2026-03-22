using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIGameAdvisePlayer : MonoBehaviour
{
    public UITeamMemberItemBaseinfo _memberInfo;
    public Image _tipImage;
    public Text _tipText;
    public Button _btnClick;
    public Animation _warning;
    public UIHintCustom _hint;

    private EMGameAdvise.PlayerAdvise _advise;
    private EMTeamMember _member;

    public EMTeamMember Member
    {
        get
        {
            return _member;
        }
    }

    public EMGameAdvise.PlayerAdvise Advise
    {
        get
        {
            return _advise;
        }
    }

    private void Awake()
    {
        _btnClick.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickAdvise);
    }

    public void Show(EMTeamMember member, List<EMGameAdvise.PlayerAdvise> playerAdvises)
    {

        if (playerAdvises.Count <= 0 || member == null)
        {
            Utility.SetActive(this.gameObject, false);
            return;
        }
          
        Utility.SetActive(this.gameObject, true);
        _member = member;
        _advise = null;
        _memberInfo.Show(member);
        _memberInfo._position._bShowHint = false;

        if (_hint != null)
            _hint._content = "";

        if (playerAdvises.Count > 1)
        {
            playerAdvises.Sort((y, x) => { return ((int)x._adviseType).CompareTo((int)y._adviseType); });
        }

        EMGameAdvise.PlayerAdvise advise = playerAdvises[playerAdvises.Count-1];
        _advise = advise;
        if (advise._adviseType == EMGameAdvise.AdviseType.PlayerNoTraining)
        {
            Utility.SetActive(_tipText.transform.parent.gameObject, false);
            Utility.SetActive(_tipImage.gameObject, true);
            _tipImage.sprite = ResourceManager.FindSprite("UI/common", "icon_training");
            _tipImage.color = new Color(45F/255F,1,1,1);
            _hint._content = "STRINGS.HINT.GAMEADVISE.PLAYERNOTRAINING";
        }
        else if (advise._adviseType == EMGameAdvise.AdviseType.PlayerDialog)
        {
            Utility.SetActive(_tipText.transform.parent.gameObject, false);
            Utility.SetActive(_tipImage.gameObject, true);
            _tipImage.sprite = ResourceManager.FindSprite("UI/common2", "icon_communication");
            _tipImage.color = new Color(45F / 255F, 1, 1, 1);
            _hint._content = "STRINGS.HINT.GAMEADVISE.PLAYERDIALOG";
        }
        else if (advise._adviseType == EMGameAdvise.AdviseType.PlayerWaitToSee)
        {
            Utility.SetActive(_tipText.transform.parent.gameObject, true);
            Utility.SetActive(_tipImage.gameObject, true);
            _tipImage.sprite = ResourceManager.FindSprite("UI/common", "face_2");
            _tipImage.color = new Color(1, 1, 1, 1);

            foreach (var item in _member._eventEmotion)
            {
                if (item.waitAndSee)
                {
                    if (null != _tipText)
                        _tipText.text = item.waitTime.ToString() + Language.Instance.GetText("STRINGS.UI.BUSINESS.DAYS");
                    break;
                }
            }
            _hint._content = "STRINGS.HINT.GAMEADVISE.PLAYERWAITTOSEE";
        }
        else if (advise._adviseType == EMGameAdvise.AdviseType.PlayerUpgrading)
        {
            Utility.SetActive(_tipText.transform.parent.gameObject, true);
            Utility.SetActive(_tipImage.gameObject, false);
            _tipText.text =Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.BREAKTHROUGHING");
            _hint._content = "STRINGS.HINT.GAMEADVISE.PLAYERUPGRADING";
        }
        else if (advise._adviseType == EMGameAdvise.AdviseType.PlayerCanResearchSkill)
        {
            Utility.SetActive(_tipText.transform.parent.gameObject, false);
            Utility.SetActive(_tipImage.gameObject, true);
            _tipImage.sprite = ResourceManager.FindSprite("UI/common", "icon_artifice");
            _tipImage.color = new Color(45F / 255F, 1, 1, 1);
            _hint._content = "STRINGS.HINT.GAMEADVISE.PLAYERCANRESEARCHSKILL";
        }
        //else if (advise._adviseType == EMGameAdvise.AdviseType.PlayerCanResearchKnowledge)
        //{
        //    Utility.SetActive(_tipText.transform.parent.gameObject, false);
        //    Utility.SetActive(_tipImage.gameObject, true);
        //    _tipImage.sprite = ResourceManager.FindSprite("UI/common", "icon_artifice");
        //    _tipImage.color = new Color(45F / 255F, 1, 1, 1);
        //    _hint._content = "STRINGS.HINT.GAMEADVISE.CLUBFACILITYBUILD";
        //}

    }

    public void ShowWarning()
    {
        _warning.Play();
    }

    void OnClickAdvise()
    {
        if(_advise!=null)
        {
            if(_advise._adviseType == EMGameAdvise.AdviseType.PlayerNoTraining)
            {
                UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, _member._data.id);
                UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.TrainingPlan, UIManager.CanvasType.normal, _member._data.id);
            }
            else if(_advise._adviseType == EMGameAdvise.AdviseType.PlayerDialog)
            {
                for (int i = GameManager.Instance._game._dialogEventManager._dialogEvents.Count - 1; i >= 0; i--)
                {
                    EMTeamMember sender = GameManager.Instance._game.GetTeamMember(GameManager.Instance._game._dialogEventManager._dialogEvents[i].senderID);
                    if (sender != null && sender._data.id == _member._data.id)
                    {
                        UIManager.Instance.Command(UIOperation.Show, UIModelName.DialogSystem, UIManager.CanvasType.top, GameManager.Instance._game._dialogEventManager._dialogEvents[i]);
                    }
                }

                UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, _member._data.id);
            }
            else if (_advise._adviseType == EMGameAdvise.AdviseType.PlayerWaitToSee)
            {
                UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.TeamRelationManager, UIManager.CanvasType.normal, _member.GetTeam()._data.id, _member);

                UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, _member._data.id);
            }
            else if (_advise._adviseType == EMGameAdvise.AdviseType.PlayerUpgrading)
            { 
                UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, _member._data.id);
            }
            else if (_advise._adviseType == EMGameAdvise.AdviseType.PlayerCanResearchSkill)
            {
                UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, _member._data.id);
                UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.HeroSkillResearch, UIManager.CanvasType.normal, _member._data.id, "AutoSelectResearchSkill");
            }
        }
    }
}