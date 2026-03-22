using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIGameAdviseStaff : MonoBehaviour
{
    public UIStaffHead _staffInfo;
    public Image _tipImage;
    public Text _tipText;
    public UIHintCustom _hint;
    public Button _btnClick;

    private EMGameAdvise.StaffAdvise _advise;
    private EMStaff _staff;

    private void Awake()
    {
        _btnClick.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickAdvise);
    }

    public void Show(EMStaff staff, List<EMGameAdvise.StaffAdvise> staffAdvise)
    {
        _advise = null;
        _staff = null;

        if (staff == null || staffAdvise == null || staffAdvise.Count <=0)
        {
            Utility.SetActive(this.gameObject, false);
            return;
        }
          
        Utility.SetActive(this.gameObject, true);
        _staff = staff;
        _advise = staffAdvise[staffAdvise.Count-1];
        _staffInfo.Show(staff);

        if (_hint != null)
            _hint._content = "";

        if (_advise._adviseType == EMGameAdvise.AdviseType.StaffSearchPlayers)
        {
            Utility.SetActive(_tipText.transform.parent.gameObject, false);
            Utility.SetActive(_tipImage.gameObject, true);
            _tipImage.sprite = ResourceManager.FindSprite("UI/common", "icon_scouting");
            _hint._content = "STRINGS.HINT.GAMEADVISE.STAFFSEARCHPLAYERS";
        }
    }

    void OnClickAdvise()
    {
        if(_advise!=null)
        {
            if(_advise._adviseType == EMGameAdvise.AdviseType.StaffSearchPlayers)
            {
                UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.ObserverTaskPanel, UIManager.CanvasType.normal, UIObserverTaskPanel.TaskType.Seek);

                UIManager.Instance.Command(UIOperation.Show, UIModelName.StaffDetail, UIManager.CanvasType.normal, _staff._data.id,1);

                UIManager.Instance.Command(UIOperation.Hide, UIModelName.TeamMember, UIManager.CanvasType.normal);
            }
        }
    }
}