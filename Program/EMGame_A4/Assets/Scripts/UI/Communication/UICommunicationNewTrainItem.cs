using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UICommunicationNewTrainItem : MonoBehaviour
{
    public UIClubIcon _club;
    public Text _contentText;
    public GameObject _doing, _request;
    public Text _timeText;
    public Button _detailButton;
    public RectTransform _progress;
    public Text _progressTime;
    public List<UITeamMemberHead> _members;

    public GameObject _red;

    private EMCommunication.CommunicationTrain _trainData;

    void Awake()
    {
        _detailButton.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, ShowDetail);
    }

    void ShowDetail()
    {
        if (null != _trainData)
        {
            UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.CommunicationTrain, UIManager.CanvasType.normal, _trainData);
        }
    }

    public void Show(EMCommunication.CommunicationTrain trainData)
    {
        _trainData = trainData;

        _club.ShowIcon(GameManager.Instance._game.GetClub(trainData._club));

        if(GameManager.Instance._game.gameType == EMGameType.MOBA)
            _contentText.text = string.Format(Language.Instance.GetText("STRINGS.UI.COMMUNICATION.TRAIN_POSITION"), Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + ((EMGamePositionMoba)trainData._trainPosition).ToString())) + "\n" +
                                string.Format(Language.Instance.GetText("STRINGS.UI.COMMUNICATION.HERO_TRAIN"), Language.Instance.GetText("STRINGS.UI.MOBA_BP.MCM_" + trainData._trainHero.ToString()));

        if (trainData._state == EMCommunication.CommunicationTrainState.Waiting)
        {
            Utility.SetActive(_request, true);
            Utility.SetActive(_doing, false);

            _timeText.text = string.Format(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.COMMUNICATION.TERM_OF_VALIDITY"), trainData._time);

        }
        else
        {
            Utility.SetActive(_request, false);
            Utility.SetActive(_doing, true);

            int allDays = 10;
            foreach (var item in GameManager.Instance._game._trainingManager._quickTrainingPlanData)
            {
                if(trainData._members.Contains(item.Key))
                {
                    allDays = item.Value.totalTime;
                    break;
                }
            }

            _progress.localScale = new Vector3((allDays - _trainData._time) / (float)allDays, 1, 1);
            _progressTime.text = string.Format(Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.LEFTDAYS"), _trainData._time.ToString());

            int count = null == trainData._members ? 0 : trainData._members.Count;
            for (int i = 0; i < count; i++)
            {
                if(i >= _members.Count)
                {
                    UITeamMemberHead member = Instantiate(_members[0]);
                    RectTransform template = _members[0].GetComponent<RectTransform>();
                    member.transform.SetParent(template.parent);
                    member.transform.localScale = Vector3.one;
                    member.transform.localPosition = Vector3.zero;
                    member.GetComponent<RectTransform>().anchoredPosition = new Vector2(template.anchoredPosition.x + i * (template.sizeDelta.x + 10), template.anchoredPosition.y);
                    _members.Add(member);
                }

                Utility.SetActive(_members[i].gameObject, true);
                _members[i].Show(GameManager.Instance._game.GetTeamMember(trainData._members[i]));
            }

            for (int i = count; i < _members.Count; i++)
            {
                Utility.SetActive(_members[i].gameObject, false);
            }
        }
    }

    public void ShowRed(bool show)
    {
        if (null != _red)
            Utility.SetActive(_red, show);
    }
}
