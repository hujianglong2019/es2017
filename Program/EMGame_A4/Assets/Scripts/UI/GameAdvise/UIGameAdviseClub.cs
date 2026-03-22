using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIGameAdviseClub : MonoBehaviour
{
    public UIClubIcon _clubInfo;
    public Image _tipImage;
    public Text _tipText;
    public UIHintCustom _hint;
    public Button _btnClick;

    private EMGameAdvise.ClubAdvise _advise;
    private EMClub _club;

    private void Awake()
    {
        _btnClick.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickAdvise);
    }

    public void Show(EMClub club, EMGameAdvise.ClubAdvise clubAdvise)
    {
        _advise = null;
        _club = null;

        if (club == null || clubAdvise == null)
        {
            Utility.SetActive(this.gameObject, false);
            return;
        }
          
        Utility.SetActive(this.gameObject, true);
        _club = club;
        _advise = clubAdvise;
        _clubInfo.ShowIcon(club);

        if (_hint != null)
            _hint._content = "";

        if (_advise._adviseType == EMGameAdvise.AdviseType.ClubFacilityBuild)
        {
            Utility.SetActive(_tipText.transform.parent.gameObject, false);
            Utility.SetActive(_tipImage.gameObject, true);
            _tipImage.sprite = ResourceManager.FindSprite("UI/common", "icon_construction");
            _hint._content = "STRINGS.HINT.GAMEADVISE.CLUBFACILITYBUILD";
        }
        else if (_advise._adviseType == EMGameAdvise.AdviseType.ClubRecruitCoach)
        {
            List<LuaManager.CfgStaffRecruit> recruitList = LuaManager.Instance.GetStaffRecruitList(GameManager.Instance._game.GetPlayerTeam()._data.game, EMStaffType.Coach);

            LuaManager.CfgStaffRecruit recruitWay = null;
            for (int i= recruitList.Count-1; i>=0;i--)
            {
                if (EMTeamMember.IsClaimAchieve(null, GameManager.Instance._game.GetPlayerTeam(), recruitList[i].unlockWay))
                {
                    recruitWay = recruitList[i];
                    break;
                }
            }

            Utility.SetActive(_tipText.transform.parent.gameObject, false);
            Utility.SetActive(_tipImage.gameObject, true);
            _tipImage.sprite = ResourceManager.FindSprite("UI/common2", recruitWay.icon);
            _hint._content = "STRINGS.HINT.GAMEADVISE.CLUBRECRUITCOACH";
        }
        else if (_advise._adviseType == EMGameAdvise.AdviseType.ClubRecruitAnalyst)
        {
            List<LuaManager.CfgStaffRecruit> recruitList = LuaManager.Instance.GetStaffRecruitList(GameManager.Instance._game.GetPlayerTeam()._data.game, EMStaffType.Observer);


            LuaManager.CfgStaffRecruit recruitWay = null;
            for (int i = recruitList.Count - 1; i >= 0; i--)
            {
                if (EMTeamMember.IsClaimAchieve(null, GameManager.Instance._game.GetPlayerTeam(), recruitList[i].unlockWay))
                {
                    recruitWay = recruitList[i];
                    break;
                }
            }

            Utility.SetActive(_tipText.transform.parent.gameObject, false);
            Utility.SetActive(_tipImage.gameObject, true);
            _tipImage.sprite = ResourceManager.FindSprite("UI/common2", recruitWay.icon);
            _hint._content = "STRINGS.HINT.GAMEADVISE.CLUBRECRUITANALYST";
        }
    }

    void OnClickAdvise()
    {
        if(_advise!=null)
        {
            if(_advise._adviseType == EMGameAdvise.AdviseType.ClubFacilityBuild)
            {
                UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Facility, UIManager.CanvasType.normal, true);
            }
            else if (_advise._adviseType == EMGameAdvise.AdviseType.ClubRecruitCoach)
            {
                UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.StaffRecruit, UIManager.CanvasType.normal,EMStaffType.Coach);
            }
            else if (_advise._adviseType == EMGameAdvise.AdviseType.ClubRecruitAnalyst)
            {
                UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.StaffRecruit, UIManager.CanvasType.normal, EMStaffType.Observer);
            }
        }
    }
}