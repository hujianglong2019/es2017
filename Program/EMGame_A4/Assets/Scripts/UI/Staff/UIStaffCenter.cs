using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIStaffCenter : UIBase
{
    public UIStaffHead _secretary;

    public UITeamCoach _coachPanel;
    public UITransferObserver _observerPanel;
    public UITutorialSequence _tutorialSequence;
    public override void Open(params object[] argument)
    {
        base.Open(argument);

        Show();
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

        Show();
    }

    public void OnClose()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.StaffCenter, UIManager.CanvasType.normal);
    }

    void Show()
    {
        _secretary.Show(GameManager.Instance._game.Secretary);
        _coachPanel.Show();
        _observerPanel.Show();
    }

    public void ShowStaffEditPanel()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.UIStaffMemberEdit, UIManager.CanvasType.top, -1);
    }
}
