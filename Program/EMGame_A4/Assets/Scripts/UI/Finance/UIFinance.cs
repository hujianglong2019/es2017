using UnityEngine;
using System.Collections;
using XL.Game.Language;

public class UIFinance : UIBase
{
    protected UICenter _center;

    public UISeasonFinanceReport _season;
    public UICurrentFinance _current;

    protected override void Awake()
    {
        base.Awake();

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _center._title.ShowText("STRINGS.UI.FINANCE.FINANCE");
        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);

        _center._tabsName = new string[2];
        _center._tabsName[0] = "STRINGS.UI.FINANCE.CURRENTFINANCE";
        _center._tabsName[1] = "STRINGS.UI.FINANCE.SEASONFINANCE";
 
        _center._tabsView = new RectTransform[2];
        _center._tabsView[0] = _current.GetComponent<RectTransform>();
        _center._tabsView[1] = _season.GetComponent<RectTransform>();
        _center.ShowTime(false);

        _center._tabs[0].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnCurrent);
        _center._tabs[1].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnSeason);
    }

    void OnSeason()
    {
        _season.Open();
    }

    void OnCurrent()
    {
        _current.Show();
    }

    public void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.FinanceReport, UIManager.CanvasType.normal);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);
        _center.ShowView(0);
        OnCurrent();
    }

    public override void Reopen()
    {
        base.Reopen();
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);
    }
}
