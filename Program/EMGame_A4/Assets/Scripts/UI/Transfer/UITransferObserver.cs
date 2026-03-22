using UnityEngine;
using UnityEngine.UI;
using XL.Game.Language;
using System.Collections.Generic;

public class UITransferObserver : MonoBehaviour
{
    public UITransferObserverItem[] _observers;

    public GameObject _recruiting;
    public Text _recruitTime;
    public RectTransform _recruitProgress;

    public void ShowUnlock(List<int> position)
    {
        for (int i = 0; i < _observers.Length; i++)
        {
            _observers[i].Show(position.Contains(i));
        }
    }

    public void Show()
    {
        foreach (var o in _observers)
        {
            o.Show();
        }

        if (null != _recruiting)
        {
            int time = GameManager.Instance._game._staffManager.ObserverRecruitTime;
            if (time > 0)
            {
                _recruiting.SetActive(true);
                _recruitTime.text = string.Format(Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.LEFTDAYS"), time.ToString());
                int recruitTime = LuaManager.Instance.GetStaffRecruit(GameManager.Instance._game._staffManager.ObserverRecruitID).time;
                _recruitProgress.localScale = new Vector3((float)(recruitTime - time) / recruitTime, 1, 1);
            }
            else
            {
                _recruiting.SetActive(false);
            }
        }
    }

    public void OpenStaffCenter()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.StaffCenter, UIManager.CanvasType.normal);
    }

    public void SeekPlayer()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        if(GameManager.Instance._game._staffManager.observers.Count < 1)
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "STRINGS.UI.TRANSFER.TRANSFER_FREE_MARKET.NEEDOBSERVER", UIDialogBtnStat.ok, null);
            return;
        }

        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.ObserverTaskPanel, UIManager.CanvasType.normal, UIObserverTaskPanel.TaskType.Seek);
    }

    public void SeekObserver()
    {
        if (GameManager.Instance._game._staffManager.ObserverRecruitTime > 0)
            return;

        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.StaffRecruit, UIManager.CanvasType.normal, EMStaffType.Observer);
    }
}
