using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentTradeRequest : UIEmailContentItem
{
    //public GameObject _timeGO;

    public Text _content;
    //public UICommunicationNewTradeDetail _tradeDetail;
    public UICommunicationNewTradeItem _trade;

    private EMCommunication.CommunicationTrade _tradeData;

    private Button _btnLater, _btnRefuse;

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent, data);

        if (null == data.data)
        {
            //Utility.SetActive(_timeGO, false);
            Utility.SetActive(_trade.gameObject, false);
            //Utility.SetActive(_tradeDetail._out.gameObject, false);

            _content.ShowText("STRINGS.UI.EMAIL.TRADE.CONTENT_INVALID");

            OnClickConfirm();
            return;
        }
        else
        {
            //Utility.SetActive(_timeGO, true);
            Utility.SetActive(_trade.gameObject, true);
            //Utility.SetActive(_tradeDetail._in.gameObject, true);
            //Utility.SetActive(_tradeDetail._out.gameObject, true);

            _content.ShowText("STRINGS.UI.EMAIL.TRADE.CONTENT");

            _tradeData = data.data as EMCommunication.CommunicationTrade;

            _trade.Show(_tradeData);
        }

        //Button
        //_confirm.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.UI.EMAIL.TRADE.AGREE");
        //_confirm.onClick.RemoveAllListeners();
        //_confirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickAgree);
        //_btnLater = baseContent.GetButton(1);
        //_btnLater.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.UI.EMAIL.TRADE.LATER");
        //_btnLater.onClick.RemoveAllListeners();
        //_btnLater.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickLater);
        _confirm.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.UI.EMAIL.TRADE.LATER");
        _confirm.onClick.RemoveAllListeners();
        _confirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickLater);
        _btnRefuse = baseContent.GetButton(1, UIEmailContent.ButtonColor.Red);
        _btnRefuse.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.UI.EMAIL.TRADE.REFUSE");
        _btnRefuse.onClick.RemoveAllListeners();
        _btnRefuse.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickRefuse);

        _trade._detailButton.interactable = true;

        if(_tradeData._state != EMCommunication.CommunicationTradeState.Waiting)
        {
            _data.Responed = true;
        }

        if (_data.Responed)
        {
            //_confirm.interactable = _btnLater.interactable = _btnRefuse.interactable = false;
            _confirm.interactable = _btnRefuse.interactable = false;

            if (null != data.data)
            {
                switch (_tradeData._state)
                {
                    case EMCommunication.CommunicationTradeState.Agreed:
                        _confirm.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.UI.EMAIL.TRADE.AGREED");
                        _trade._detailButton.interactable = false;
                        break;
                    case EMCommunication.CommunicationTradeState.Refused:
                        _btnRefuse.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.UI.EMAIL.TRADE.REFUSED");
                        _trade._detailButton.interactable = false;
                        break;
                }
            }
        }
    }

    void OnClickAgree()
    {
        //_tradeDetail.AgreeTrade();

        _data.Responed = true;
        _confirm.interactable = _btnLater.interactable = _btnRefuse.interactable = false;
        _confirm.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.UI.EMAIL.TRADE.AGREED");
        _confirmShineBG.SetActive(false);
    }

    public void OnClickLater()
    {
        _data.Responed = true;
        _btnRefuse.interactable = _confirm.interactable = false;
        //_btnLater.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.UI.EMAIL.TRADE.AGREED");
        _confirmShineBG.SetActive(false);
    }

    void OnClickRefuse()
    {
        //_tradeDetail.RefuesTrade();
        _trade._detailButton.interactable = false;
        _trade.Show(_tradeData);
        _tradeData._beRead = true;
        _tradeData._state = EMCommunication.CommunicationTradeState.Refused;
        UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal).GetComponent<UIGameMain>().UpdateUnreadCount();

        _data.Responed = true;
        _btnRefuse.interactable = _confirm.interactable = false;
        _btnRefuse.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.UI.EMAIL.TRADE.REFUSED");
        _confirmShineBG.SetActive(false);
    } 


}
