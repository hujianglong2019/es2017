using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UICommunicationNewTrade : UIBase
{
    public RectTransform _scrollContent;
    public UICommunicationNewTradeDetail _tradeDetail;
    public Button _btnCancel;

    protected UICenter _center;

    protected EMCommunication.CommunicationTrade _tradeData;

    protected override void Awake()
    {
        base.Awake();

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Close);
        _center._title.ShowText("STRINGS.UI.COMMUNICATION.TRADE_DETAIL");
        _center.ShowTime(false);

        _btnCancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Close);
    }

    void Close()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.CommunicationNewTrade, UIManager.CanvasType.normal);
    }

    void OnTradeChange()
    {
        Close();
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _tradeData = null;

        if (argument.Length > 0)
            _tradeData = argument[0] as EMCommunication.CommunicationTrade;

        if(null == _tradeData)
        {
            Debug.LogError("EMCommunication.CommunicationTrade data missing");
            return;
        }

        if (!_tradeData._beRead)
        {
            _tradeData._beRead = true;
            UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal).GetComponent<UIGameMain>().UpdateUnreadCount();
        }

        _scrollContent.anchoredPosition = Vector2.zero;

        _tradeDetail.Show(_tradeData, OnTradeChange);
    }

    public override void Reopen()
    {
        base.Reopen();

        if(null != _tradeData)
            _tradeDetail.Show(_tradeData, OnTradeChange);
    }
}
