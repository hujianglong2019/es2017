using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentItemRecruitStyle : UIEmailContentItem
{
    public Text _content;

    public Button _itemBtn;

    public GameObject _recruiting;
    public Text _recruitTitle;
    public Text _recruitTime;
    public RectTransform _recruitProgress;

    public UITransferObserverRecruitItem _recruitItem;

    protected LuaManager.CfgStaffRecruit _staffREcruit;

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent, data);

        _staffREcruit = LuaManager.Instance.GetStaffRecruit((int)_data.data);

        _confirm = baseContent.GetButton(0);
        _confirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickBtn);
        _itemBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OpenRecruitPanel);

        _content.text = string.Format(Language.Instance.GetText("STRINGS.UI.EMAIL.STAFF.MORERECRUITWAY"), Language.Instance.GetText("STRINGS.UI.STAFF." + _staffREcruit.type.ToString().ToUpper()));

        if (_staffREcruit.type == EMStaffType.Observer)
        {
            _content.text += "\n";
            _content.text += Language.Instance.GetText("STRINGS.UI.EMAIL.STAFF.RECRUITANALYST");

            if (null != _recruiting)
            {
                int time = GameManager.Instance._game._staffManager.ObserverRecruitTime;
                if (time > 0)
                {
                    _recruiting.SetActive(true);
                    _recruitTime.text = time.ToString() + " " + Language.Instance.GetText("STRINGS.UI.BUSINESS.DAYS");
                    int recruitTime = LuaManager.Instance.GetStaffRecruit(GameManager.Instance._game._staffManager.ObserverRecruitID).time;
                    _recruitProgress.localScale = new Vector3((float)(recruitTime - time) / recruitTime, 1, 1);
                    _recruitTitle.ShowText("STRINGS.UI.STAFF.SEEKOBSERVERING");
                    _itemBtn.interactable = false;
                }
                else
                {
                    _recruiting.SetActive(false);
                    _itemBtn.interactable = true;
                }
            }
        }
        else if (_staffREcruit.type == EMStaffType.Coach)
        {
            _content.text += "\n";
            _content.text += Language.Instance.GetText("STRINGS.UI.EMAIL.STAFF.RECRUITANALYST");

            if (null != _recruiting)
            {
                int time = GameManager.Instance._game._staffManager.CoachRecruitTime;
                if (time > 0)
                {
                    _recruiting.SetActive(true);
                    _recruitTime.text = time.ToString() + " " + Language.Instance.GetText("STRINGS.UI.BUSINESS.DAYS");
                    int recruitTime = LuaManager.Instance.GetStaffRecruit(GameManager.Instance._game._staffManager.CoachRecruitID).time;
                    _recruitProgress.localScale = new Vector3((float)(recruitTime - time) / recruitTime, 1, 1);
                    _recruitTitle.ShowText("STRINGS.UI.STAFF.SEEKCOACHING");
                    _itemBtn.interactable = false;
                }
                else
                {
                    _recruiting.SetActive(false);
                    _itemBtn.interactable = true;
                }
            }
        }

        _recruitItem.Show(_staffREcruit);

        _confirm.interactable = !_data.Responed;

        _baseContent._sender.Show(_data.GetTitle(), _data.sender);

   

    }

    public void OpenRecruitPanel()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.StaffRecruit, UIManager.CanvasType.normal, _staffREcruit.type);
    }

    public void OnClickBtn()
    {
        _data.Responed = true;
        _confirm.interactable = false;
    }
}

