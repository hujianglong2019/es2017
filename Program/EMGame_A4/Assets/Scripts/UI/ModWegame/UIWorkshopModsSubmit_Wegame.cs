using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;


public class UIWorkshopModsSubmit_Wegame : UIBase
{
    public Button _btnClose;
    public ToggleGroup _toggleGroup;
    public Toggle[] _tabSelect;
    public UIWorkshopModsSubmitTest_Wegame _testView;
    public UIWorkshopModsSubmitUpdate_Wegame _updateView;
    public UIWorkshopModsSubmitCreate_Wegame _createView;

    protected override void Awake()
    {
        base.Awake();
        this._btnClose.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, new UnityAction(this.BtnClose));
    }

    void OnTabChanged(bool value)
    {
        Utility.SetActive(_testView.gameObject, false);
        Utility.SetActive(_updateView.gameObject, false);
        Utility.SetActive(_createView.gameObject, false);
        if (_tabSelect[0].isOn)
        {
            _testView.Show();
        }
        else if (_tabSelect[1].isOn)
        {
            _updateView.Show();
        }
        else if (_tabSelect[2].isOn)
        {
            _createView.Show();
        }
    }

    void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.Hide, this._modleName, this._canvasType);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        WeGameManager.Instance.ModManager.ModPublisher.Init();
        _toggleGroup.allowSwitchOff = true;
        foreach (var item in _tabSelect)
        {
            item.onValueChanged.RemoveAllListeners();
            item.isOn = false;
            item.onValueChanged.AddListener(OnTabChanged);
        }
        _tabSelect[0].isOn = true;
        OnTabChanged(true);
        _toggleGroup.allowSwitchOff = false;
    }
}
