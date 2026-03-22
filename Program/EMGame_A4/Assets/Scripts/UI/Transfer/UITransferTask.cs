using UnityEngine;
using System.Collections.Generic;

public class UITransferTask : MonoBehaviour
{
    public UIScrollView2 _scrollSeek, _scrollInvestigate;
    public GameObject _seekEmpty, _investigateEmpty;

    private List<EMStaffObserver> _seekObservers, _investigateObservers;

    private bool _init;

    void Init()
    {
        if(!_init)
        {
            _scrollSeek.Init(new UIScrollView2.ItemUpdateDeleget(OnScrollSeekUpdate));
            _scrollInvestigate.Init(new UIScrollView2.ItemUpdateDeleget(OnScrollInvestigateUpdate));
            _init = true;
        }
    }

    bool OnScrollSeekUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _seekObservers.Count)
            return false;

        item.GetComponent<UITransferTaskItem>().Show(_seekObservers[index]);

        return true;
    }

    bool OnScrollInvestigateUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _investigateObservers.Count)
            return false;

        item.GetComponent<UITransferTaskItem>().Show(_investigateObservers[index]);

        return true;
    }

    public void Show()
    {
        Init();

        _seekObservers = new List<EMStaffObserver>();
        _investigateObservers = new List<EMStaffObserver>();

        for (int i = 0; i < GameManager.Instance._game._staffManager.observers.Count; i++)
        {
            EMStaff staff = GameManager.Instance._game.GetStaff(GameManager.Instance._game._staffManager.observers[i]);
            if(null == staff)
            {
                continue;
            }

            EMStaffObserver observer = staff as EMStaffObserver;
            if (observer.IsSeeking)
                _seekObservers.Add(observer);
            if (observer.IsInvestigating)
                _investigateObservers.Add(observer);
        }

        _scrollSeek.Reload(_seekObservers.Count);
        _scrollInvestigate.Reload(_investigateObservers.Count);

        _seekEmpty.SetActive(_seekObservers.Count == 0);
        _investigateEmpty.SetActive(_investigateObservers.Count == 0);
    }
}
