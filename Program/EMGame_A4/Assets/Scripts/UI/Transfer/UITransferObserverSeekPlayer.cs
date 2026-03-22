using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UITransferObserverSeekPlayer : MonoBehaviour
{
    public UIScrollView3 _scroll;

    public Button _btnOk;

    private bool _init;
    private List<EMStaff> _observers;

    void Init()
    {
        if(!_init)
        {
            _scroll.Init(new UIScrollView3.ItemUpdateDeleget(OnScrollUpdate));
            _init = true;
        }
    }

    void Update()
    {
        _btnOk.interactable = _scroll.SelectedIndex >= 0;
    }

    public void Show()
    {
        Init();

        _observers = new List<EMStaff>();
        List<int> id = GameManager.Instance._game._staffManager.observers;
        for (int i = 0; i < id.Count; i++)
        {
            EMStaff staff = GameManager.Instance._game.GetStaff(id[i]);
            if(null != staff)
                _observers.Add(staff);
        }

        _scroll.Reload(_observers.Count);
        gameObject.SetActive(true);
    }

    bool OnScrollUpdate(bool init, int index, GameObject item)
    {
        if(init)
        {
            return false;
        }

        if (index >= _observers.Count)
            return false;

        item.GetComponent<UITransferObserverSeekItem>().Show(_observers[index], index, UITransferObserverSeekItem.Type.Seek);

        return true;
    }

    public void SeekPlayer()
    {
        EMStaffObserver observer = _observers[_scroll.SelectedIndex] as EMStaffObserver;
        if(observer.IsSeeking)
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "staff.observerisbusyforseeking", UIDialogBtnStat.ok, null);
            return;
        }

        observer.StartSeek();
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.ObserverTaskPanel, UIManager.CanvasType.normal);
        UIManager.Instance.RefreshActiveUI();
    }
}
