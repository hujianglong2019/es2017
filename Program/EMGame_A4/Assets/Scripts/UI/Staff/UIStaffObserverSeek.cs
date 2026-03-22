using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UIStaffObserverSeek : MonoBehaviour
{
    public GameObject _task, _empty;
    public Text _leftTime;
    public RectTransform _progress;

    private EMStaffObserver _observer;

    public void Show(EMStaff staff)
    {
        EMStaffObserver observer = (EMStaffObserver)staff;
        _observer = observer;

        if (observer._seekTask.time > 0)
        {
            _task.SetActive(true);
            if(null != _empty)
                _empty.SetActive(false);

            _progress.localScale = new Vector3(1 - (float)observer._seekTask.time / LuaManager.Instance.GetSeekCostTime(), 1, 1);
            _leftTime.text = string.Format(Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.LEFTDAYS"), observer._seekTask.time.ToString());
        }
        else
        {
            _task.SetActive(false);
            if (null != _empty)
                _empty.SetActive(true);
        }
    }
	
    public void CancelSeek()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "STRINGS.UI.STAFF_DETAIL.DETERMINETOCANCELSEEK", UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(DoCancelSeek));
    }

    void DoCancelSeek(UIDialogBtnStat stat)
    {
        if(stat == UIDialogBtnStat.ok)
        {
            _observer.CancelSeek();
            UIManager.Instance.RefreshActiveUI();
        }
    }

    public void StartSeek()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.ObserverTaskPanel, UIManager.CanvasType.normal, UIObserverTaskPanel.TaskType.Seek, GameManager.Instance._game._staffManager.GetObserverIndex(_observer));
    }
}
