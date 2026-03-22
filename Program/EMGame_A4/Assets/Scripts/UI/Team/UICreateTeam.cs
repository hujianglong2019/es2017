using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class UICreateTeam : UIBase
{
    public Button _btnCancel;
    public Button _btnConfirm;

    protected override void Awake()
    {
        base.Awake();

        _btnCancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickCancel);
        _btnConfirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickConfirm);
    }

    void OnClickCancel()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CreateTeam, UIManager.CanvasType.normal);
    }

    void OnClickConfirm()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CreateTeam, UIManager.CanvasType.normal);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);
    }
}
