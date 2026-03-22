using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIGameSetting : UIBase
{
    public Toggle[] _btnTab;
    public RectTransform[] _tabContent;

    public Button _btnOK;
    public Button _btnReset;

    protected override void Awake()
    {
        base.Awake();

        _btnOK.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnApply);
        _btnReset.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnReset);

        for(int i=0;i< _btnTab.Length;i++)
        {
            _btnTab[i].name = i.ToString();
            _btnTab[i].onValueChanged.RemoveAllListeners();
            _btnTab[i].onValueChanged.AddListener(OnSelectTabChanged);
        }
    }

    void OnSelectTabChanged(bool value)
    {
        int index = 0;
        for (int i = 0; i < _btnTab.Length; i++)
        {
            if (_btnTab[i].isOn)
            {
                index = i;
                break;
            }
               
        }
        OnSelectTab(index);
    }

    void OnSelectTab(int index)
    {
        foreach(var item in _tabContent)
        {
            Utility.SetActive(item.gameObject, false);
        }

        if(index>=0 && index < _tabContent.Length)
            Utility.SetActive(_tabContent[index].gameObject, true);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _btnTab[0].isOn = true;
        OnSelectTab(0);
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);
    }

    void BtnApply()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.GameSetting, this._canvasType);
        UIManager.Instance.RefreshActiveUI();

        foreach (var item in _tabContent)
        {
            if(item.gameObject.GetComponent<UIGameSettingEmailEnable>()!=null)
            {
                UIGameSettingEmailEnable emailEnables = item.gameObject.GetComponent<UIGameSettingEmailEnable>();
                if(emailEnables._isInit)
                {
                    foreach (var emailEnable in emailEnables._emailEnableItems)
                    {
                        EmailType type = (EmailType)Enum.Parse(typeof(EmailType), emailEnable.name);
                        GameManager.Instance._game.GameSetting.SetEmailEnable(type, !emailEnable.transform.GetChild(0).GetComponent<Toggle>().isOn);
                    }
                }
            }

            if (item.gameObject.GetComponent<UIGameSettingEmailAuto>() != null)
            {
                UIGameSettingEmailAuto emailAutos = item.gameObject.GetComponent<UIGameSettingEmailAuto>();
                if(emailAutos._isInit)
                {
                    foreach (var emailAuto in emailAutos._emailEnableItems)
                    {
                        EmailType type = (EmailType)Enum.Parse(typeof(EmailType), emailAuto.name);
                        GameManager.Instance._game.GameSetting.SetEmailAuto(type, emailAuto.transform.GetChild(0).GetComponent<Toggle>().isOn);
                    }
                }

            }
        }
    }

    void BtnReset()
    {
        foreach (var item in _tabContent)
        {
            if (!item.gameObject.activeSelf)
                continue;

            if (item.gameObject.GetComponent<UIGameSettingEmailEnable>() != null)
            {
                UIGameSettingEmailEnable emailEnables = item.gameObject.GetComponent<UIGameSettingEmailEnable>();
                emailEnables.BtnReset();
            }

            if (item.gameObject.GetComponent<UIGameSettingEmailAuto>() != null)
            {
                UIGameSettingEmailAuto emailAutos = item.gameObject.GetComponent<UIGameSettingEmailAuto>();
                emailAutos.BtnReset();
            }
        }
    }

}
