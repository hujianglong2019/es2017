using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIObserverTaskPanel : UIBase
{
    public enum TaskType
    {
        Seek,
        Investigate,
        SelectCoach,
    }

    public Text _title;
    public string _seekTitle, _investigateTitle,_selectCoachTitle;
    public UITransferObserverSeekPlayer _seek;
    public UITransferObserverInvestigatePlayer _investigate;
    //public UITrainingChooseCoach _coach;

    public Button _close, _cancelSeek, _cancelInvestigate;

    private int _teammemberId;

    protected override void Awake()
    {
        base.Awake();

        _close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _cancelSeek.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _cancelInvestigate.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
    }

    public void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.ObserverTaskPanel, UIManager.CanvasType.normal);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if ((TaskType)argument[0] == TaskType.Seek)
        {
            int observerIndex = -1;
            if (argument.Length > 1)
                observerIndex = (int)argument[1];
            else
            {
                for (int i = 0; i < GameManager.Instance._game._staffManager.observers.Count; i++)
                {
                    if (!(GameManager.Instance._game.GetStaff(GameManager.Instance._game._staffManager.observers[i]) as EMStaffObserver).IsSeeking)
                    {
                        observerIndex = i;
                        break;
                    }
                }
            }
            _seek.gameObject.SetActive(true);
            //_coach.gameObject.SetActive(false);
            _investigate.gameObject.SetActive(false);
            _seek.Show();
            if (observerIndex >= 0)
                _seek._scroll.SelectedIndex = observerIndex;

            _title.ShowText(_seekTitle);
        }
        else if ((TaskType)argument[0] == TaskType.Investigate)
        {
            _teammemberId = (int)argument[1];
            _seek.gameObject.SetActive(false);
            //_coach.gameObject.SetActive(false);
            _investigate.gameObject.SetActive(true);
            _investigate.Show(_teammemberId);

            for (int i = 0; i < GameManager.Instance._game._staffManager.observers.Count; i++)
            {
                if((GameManager.Instance._game.GetStaff(GameManager.Instance._game._staffManager.observers[i]) as EMStaffObserver).CanInvestigate)
                {
                    _investigate._scroll.SelectedIndex = i;
                    break;
                }
            }

            _title.ShowText(_investigateTitle);
        }
        else if ((TaskType)argument[0] == TaskType.SelectCoach)
        {
            //_teammemberId = (int)argument[1];
            //_seek.gameObject.SetActive(false);
            //_investigate.gameObject.SetActive(false);
            //_coach.gameObject.SetActive(true);
            //_coach.Show(_teammemberId);
            //_title.ShowText(_selectCoachTitle);
        }
    }

    public override void Reopen()
    {
        base.Reopen();

        if (_seek.gameObject.activeSelf)
            _seek.Show();
        else if (_investigate.gameObject.activeSelf)
            _investigate.Show(_teammemberId);
    }
}
