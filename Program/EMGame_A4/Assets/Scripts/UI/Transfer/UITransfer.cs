using UnityEngine;
using System.Collections;
using XL.Game.Language;

public class UITransfer : UIBase
{
    protected UICenter _center;

    public UITransferFreeMarket _freeMarket;
    public UITransferTask _task;
    public UITransferMarket _market;
    public UITransferHistory _transferHistory;

    protected override void Awake()
    {
        base.Awake();

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _center._title.ShowText("STRINGS.UI.TRANSFER.COMMON.TRANSFER");

        _center._tabsName = new string[4];
        _center._tabsName[0] = "STRINGS.UI.TRANSFER.COMMON.FREE_MARKET";
        _center._tabsName[1] = "STRINGS.UI.TRANSFER.COMMON.ANALYST_TASK";
        _center._tabsName[2] = "STRINGS.UI.TRANSFER.COMMON.TRANSFER_MARKET";
        _center._tabsName[3] = "STRINGS.UI.TRANSFER.COMMON.TRANSFER_HISTORY";

        _center._tabsView = new RectTransform[4];
        _center._tabsView[0] = _freeMarket.GetComponent<RectTransform>();
        _center._tabsView[1] = _task.GetComponent<RectTransform>();
        _center._tabsView[2] = _market.GetComponent<RectTransform>();
        _center._tabsView[3] = _transferHistory.GetComponent<RectTransform>();
        _center.ShowTime(false);

        _center._tabs[0].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnFreeMarket);
        _center._tabs[1].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnTask);
        _center._tabs[2].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnMarket);
        _center._tabs[3].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnTransferHistory);

    }
 
    void OnFreeMarket()
    {
        _center.ShowView(0);
        _freeMarket.Show();
    }

    void OnTask()
    {
        _center.ShowView(1);
        _task.Show();
    }

    void OnMarket()
    {
        _center.ShowView(2);
        _market.Show(true);
    }

    void OnTransferHistory()
    {
        _center.ShowView(3);
        _transferHistory.Show();
    }

    public void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.Transfer, UIManager.CanvasType.normal);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);
        OnFreeMarket();
    }

    public override void Reopen()
    {
        base.Reopen();

        if(_freeMarket.gameObject.activeSelf)
            _freeMarket.Show();
        if (_task.gameObject.activeSelf)
            _task.Show();
        if (_market.gameObject.activeSelf)
            _market.Show(false);
        if (_transferHistory.gameObject.activeSelf)
            _transferHistory.Show();
    }
 
}
