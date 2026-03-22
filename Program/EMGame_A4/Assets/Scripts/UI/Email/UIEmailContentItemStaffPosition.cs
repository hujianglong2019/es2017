using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentItemStaffPosition : UIEmailContentItem
{
    public Text _content;

    public UITeamCoach _coach;
    public UITransferObserver _observer;

    protected EmailData.StaffPositionUnlockData _staffPositionData;

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent, data);

        _staffPositionData = (EmailData.StaffPositionUnlockData)_data.data;

        _confirm = baseContent.GetButton(0);
        _confirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickBtn);

        _content.text = string.Format(Language.Instance.GetText("STRINGS.UI.EMAIL.STAFF.CANRECRUITMORE"), Language.Instance.GetText("STRINGS.UI.STAFF." + _staffPositionData._type.ToString().ToUpper()));
        
        if(_staffPositionData._type== EMStaffType.Observer)
        {
            _content.text += "\n";
            _content.text += Language.Instance.GetText("STRINGS.UI.EMAIL.STAFF.RECRUITANALYST");
        }
        else if(_staffPositionData._type == EMStaffType.Coach)
        {
            _content.text += "\n";
            _content.text += Language.Instance.GetText("STRINGS.UI.EMAIL.STAFF.RECRUITCOACH");
        }

        switch(_staffPositionData._type)
        {
            case EMStaffType.Coach:
                _coach.gameObject.SetActive(true);
                _observer.gameObject.SetActive(false);
                _coach.ShowUnlock(_staffPositionData._param);
                break;
            case EMStaffType.Observer:
                _observer.gameObject.SetActive(true);
                _coach.gameObject.SetActive(false);
                _observer.ShowUnlock(_staffPositionData._param);
                break;
            default:
                _observer.gameObject.SetActive(false);
                _coach.gameObject.SetActive(false);
                break;
        }

        _confirm.interactable = !_data.Responed;

        _baseContent._sender.Show(_data.GetTitle(), _data.sender);
    }

    public void OnClickBtn()
    {
        _data.Responed = true;
        _confirm.interactable = false;
    }
}

