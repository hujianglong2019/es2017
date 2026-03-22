using UnityEngine;
using System;
using System.Collections;
using XL.Game.Language;

public class UIMobaTacticSettingsWindow : UIBase
{
    public UIMobaTacticSetting _settingsPrefab;
    private UIMobaTacticSetting _settings;

    protected UICenter _center;

    protected override void Awake()
    {
        base.Awake();

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _center._title.ShowText("STRINGS.UI.SIM_MOBA.TACTICSETTING.TACTICSETTINGS");
        _center.ShowTime(false);
    }

    public void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.MobaTacticSettings, UIManager.CanvasType.normal);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if(null == _settings)
        {
            _settings = Instantiate(_settingsPrefab);
            _settings.transform.SetParent(transform);
            _settings.transform.localScale = Vector3.one;
            _settings.transform.localPosition = Vector3.zero;
        }

        _settings.Show();
    }
}
