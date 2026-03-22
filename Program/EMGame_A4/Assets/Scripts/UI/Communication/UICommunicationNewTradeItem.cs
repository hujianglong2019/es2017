using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System;

public class UICommunicationNewTradeItem : MonoBehaviour
{
    public UIClubIcon _club;
    public Text _contentText, _timeText;
    public Button _detailButton;

    public GameObject _red;

    private EMCommunication.CommunicationTrade _tradeData;

    void Awake()
    {
        _detailButton.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, ShowDetail);
    }

    void ShowDetail()
    {
        if(null != _tradeData)
        {
            UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.CommunicationNewTrade, UIManager.CanvasType.normal, _tradeData);
        }
    }

    public void Show(EMCommunication.CommunicationTrade tradeData)
    {
        _tradeData = tradeData;

        EMClub club = GameManager.Instance._game.GetClub(tradeData._club);
        _club.ShowIcon(club);
        _contentText.text = string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.COMMUNICATION.TRADE_TITLE"), club._data.name);
        switch (tradeData._state)
        {
            case EMCommunication.CommunicationTradeState.Waiting:
                _timeText.text = string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.COMMUNICATION.TERM_OF_VALIDITY"), tradeData._time);
                break;
            case EMCommunication.CommunicationTradeState.Agreed:
                _timeText.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.EMAIL.TRADE.AGREED");
                break;
            case EMCommunication.CommunicationTradeState.Refused:
                _timeText.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.EMAIL.TRADE.REFUSED");
                break;
        }
    }

    public void ShowRed(bool show)
    {
        if (null != _red)
            Utility.SetActive(_red, show);
    }
}
