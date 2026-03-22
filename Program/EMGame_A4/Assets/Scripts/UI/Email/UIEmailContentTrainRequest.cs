using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentTrainRequest : UIEmailContentItem
{
    public UIClubIcon _club;
    public Text _trainText;
    public Text _timeText;
    public Button _btnDetail;

    public GameObject _requestGO;
    public Text _content;

    private EMCommunication.CommunicationTrain _trainData;
    private Button _btnRefuse;

    void Awake()
    {
        _btnDetail.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickDetail);
    }

    void OnClickDetail()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.CommunicationTrain, UIManager.CanvasType.normal, _trainData);
    }

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent, data);

        if (null == data.data)
        {
            Utility.SetActive(_requestGO, false);

            _content.ShowText("STRINGS.UI.EMAIL.TRADE.CONTENT_INVALID");

            OnClickConfirm();
            return;
        }
        else
        {
            Utility.SetActive(_requestGO, true);

            _content.ShowText("STRINGS.UI.EMAIL.TRAIN.CONTENT");


            _trainData = data.data as EMCommunication.CommunicationTrain;

            _club.ShowIcon(GameManager.Instance._game.GetClub(_trainData._club));
            if (GameManager.Instance._game.gameType == EMGameType.MOBA)
                _trainText.text = string.Format(Language.Instance.GetText("STRINGS.UI.COMMUNICATION.TRAIN_POSITION"), Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + ((EMGamePositionMoba)_trainData._trainPosition).ToString())) + "    " +
                                  string.Format(Language.Instance.GetText("STRINGS.UI.COMMUNICATION.HERO_TRAIN"), Language.Instance.GetText("STRINGS.UI.MOBA_BP.MCM_" + _trainData._trainHero.ToString()));
            switch(_trainData._state)
            {
                case EMCommunication.CommunicationTrainState.Waiting:
                    _timeText.text = string.Format(Language.Instance.GetText("STRINGS.UI.COMMUNICATION.TERM_OF_VALIDITY"), _trainData._time);
                    break;
                case EMCommunication.CommunicationTrainState.Doing:
                    _timeText.text = Language.Instance.GetText("STRINGS.UI.EMAIL.TRADE.AGREED");
                    break;
                case EMCommunication.CommunicationTrainState.Refused:
                    _timeText.text = Language.Instance.GetText("STRINGS.UI.EMAIL.TRADE.REFUSED");
                    break;
            }
        }

        _confirm.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.UI.EMAIL.TRADE.LATER");
        _confirm.onClick.RemoveAllListeners();
        _confirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickLater);
        _btnRefuse = baseContent.GetButton(1, UIEmailContent.ButtonColor.Red);
        _btnRefuse.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.UI.EMAIL.TRADE.REFUSE");
        _btnRefuse.onClick.RemoveAllListeners();
        _btnRefuse.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickRefuse);

        if (_trainData._state != EMCommunication.CommunicationTrainState.Waiting)
            _data.Responed = true;

        _btnDetail.interactable = true;
        if (_data.Responed)
        {
            _confirm.interactable = _btnRefuse.interactable = false;
            if (null != data.data)
            {
                switch (_trainData._state)
                {
                    case EMCommunication.CommunicationTrainState.Doing:
                        _btnDetail.interactable = false;
                        break;
                    case EMCommunication.CommunicationTrainState.Refused:
                        _btnDetail.interactable = false;
                        _btnRefuse.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.UI.EMAIL.TRADE.REFUSED");
                        break;
                    case EMCommunication.CommunicationTrainState.Waiting:
                        _btnDetail.interactable = true;
                        break;
                }
            }
        }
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
        _trainData._beRead = true;
        _trainData._state = EMCommunication.CommunicationTrainState.Refused;
        _btnDetail.interactable = false;
        _timeText.text = Language.Instance.GetText("STRINGS.UI.EMAIL.TRADE.REFUSED");
        UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal).GetComponent<UIGameMain>().UpdateUnreadCount();

        _data.Responed = true;
        _btnRefuse.interactable = _confirm.interactable = false;
        _btnRefuse.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.UI.EMAIL.TRADE.REFUSED");
        _confirmShineBG.SetActive(false);


    }
}
