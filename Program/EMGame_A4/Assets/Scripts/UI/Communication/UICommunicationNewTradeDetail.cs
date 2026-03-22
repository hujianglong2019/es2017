using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UICommunicationNewTradeDetail : MonoBehaviour
{
    public UIClubIcon _their, _mine;
    public Text _theirClubText, _timeText;
    public List<UIEmailContentTradeRequestItem> _items;
    public LayoutElement _in, _out;

    public Button _btnAgree, _btnRefuse;

    private EMCommunication.CommunicationTrade _tradeData;
    private Action _callback;

    void Awake()
    {
        if (null != _btnAgree)
            _btnAgree.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, AgreeTrade);
        if(null != _btnRefuse)
            _btnRefuse.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, RefuesTrade);
    }

    public void AgreeTrade()
    {
        foreach (var data in _tradeData._AIData)
        {
            data.GiveOut();
        }

        foreach (var data in _tradeData._playerData)
        {
            data.GetIn();
        }

        _tradeData._state = EMCommunication.CommunicationTradeState.Agreed;

        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "STRINGS.UI.COMMUNICATION.TRADE_SUCCESS", UIDialogBtnStat.ok, null);

        if (null != _callback)
            _callback();
    }

    public void RefuesTrade()
    {
        _tradeData._state = EMCommunication.CommunicationTradeState.Refused;

        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "STRINGS.UI.COMMUNICATION.TRADE_REFUSE", UIDialogBtnStat.ok, null);

        if (null != _callback)
            _callback();
    }

    public void Show(EMCommunication.CommunicationTrade tradeData, Action callback = null)
    {
        _tradeData = tradeData;
        _callback = callback;

        EMClub club = GameManager.Instance._game.GetClub(tradeData._club);
        _their.ShowIcon(club);
        _mine.ShowIcon(GameManager.Instance._game.GetPlayerClub());
        _theirClubText.text = string.Format(Language.Instance.GetText("STRINGS.UI.COMMUNICATION.TRADE_GIVEOUT"), club._data.name);
        _timeText.text = string.Format(Language.Instance.GetText("STRINGS.UI.COMMUNICATION.TERM_OF_VALIDITY"), tradeData._time);

        foreach (var item in _items)
        {
            Utility.SetActive(item.gameObject, false);
        }

        bool invalid = false;

        //out
        for (int i = 0; i < tradeData._AIData.Count; i++)
        {
            UIEmailContentTradeRequestItem item = GetItem();
            Utility.SetActive(item.gameObject, true);
            item.transform.SetParent(_out.transform);
            item.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -64 - i * 128);
            item.Show(tradeData, tradeData._AIData[i], true);

            if (item.Invalid)
                invalid = true;
        }
        _out.minHeight = 64 + tradeData._AIData.Count * 128;

        //in
        for (int i = 0; i < tradeData._playerData.Count; i++)
        {
            UIEmailContentTradeRequestItem item = GetItem();
            Utility.SetActive(item.gameObject, true);
            item.transform.SetParent(_in.transform);
            item.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -64 - i * 128);
            item.Show(tradeData, tradeData._playerData[i], false);
        }
        _in.minHeight = 64 + tradeData._playerData.Count * 128;

        if (null != _btnAgree)
            _btnAgree.interactable = !invalid;
    }

    UIEmailContentTradeRequestItem GetItem()
    {
        foreach (var item in _items)
        {
            if (!item.gameObject.activeSelf)
                return item;
        }

        UIEmailContentTradeRequestItem newItem = Instantiate(_items[0]);
        newItem.transform.SetParent(_items[0].transform.parent);
        newItem.transform.localScale = Vector3.one;
        newItem.transform.localPosition = Vector3.zero;
        _items.Add(newItem);
        return newItem;
    }

}
