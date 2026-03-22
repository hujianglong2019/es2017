using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using XL.Game.Language;

public class UIBusiness : UIBase
{
    protected UITabView _tabView;
    protected UICenter _center;

    public UITeamSponsers _sponser;
    public UIBusinessPeripheral _peripheral;
    public UIBusinessPublicity _publicity;

    public UITutorialSequence _tutorialSequence;

    protected override void Awake()
    {
        base.Awake();

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _center._title.ShowText("STRINGS.UI.BUSINESS.BUSINESS");

        _center._tabsName = new string[3];
        _center._tabsName[0] = "STRINGS.UI.BUSINESS.TITLE_SPONSER";
        _center._tabsName[1] = "STRINGS.UI.BUSINESS.TITLE_INVESTENDORSEMENT";
        _center._tabsName[2] = "STRINGS.UI.BUSINESS.TITLE_PUBLICRELATIONS";

        _center._tabsView = new RectTransform[3];
        _center._tabsView[0] = _sponser.GetComponent<RectTransform>();
        _center._tabsView[1] = _peripheral.GetComponent<RectTransform>();
        _center._tabsView[2] = _publicity.GetComponent<RectTransform>();

        _center.ShowTime(false);

        _center._tabs[0].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Sponser);
        _center._tabs[1].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Peripheral);
        _center._tabs[2].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Publicity);
    }

    void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.Business, UIManager.CanvasType.normal);
    }

    void Peripheral()
    {
        _center.ShowView(1);
        _peripheral.Show();
    }

    void Publicity()
    {
        _center.ShowView(2);
        _publicity.Show();
    }

    void Sponser()
    {
        _center.ShowView(0);
        _sponser.Show();
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);
        Sponser();
        TestTuturial();
    }


    void TestTuturial()
    {
        if (GameManager.Instance._game._sponsorManager._refreshCupsponsors1.Count == 0 && GameManager.Instance._game._sponsorManager._refreshCupsponsors2.Count == 0)
        {
            return;
        }

        if (GameManager.Instance._game._sponsorManager._sponsorContractId == 0)
        {
            return;
        }

        if (_tutorialSequence == null)
        {
            Transform tutorial = this.transform.Find("Tutorial");
            if (tutorial != null)
            {
                _tutorialSequence = tutorial.GetComponent<UITutorialSequence>();
            }
        }

        if (_tutorialSequence != null)
            _tutorialSequence.StartTutorial(this.gameObject, this._canvasType);
    }

    public override void Reopen()
    {
        base.Reopen();

        _peripheral.Show();
        _publicity.Show();
        _sponser.Show();
    }
}
