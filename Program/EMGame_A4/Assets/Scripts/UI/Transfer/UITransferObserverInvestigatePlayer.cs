using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UITransferObserverInvestigatePlayer : MonoBehaviour
{
    public UIScrollView3 _scroll;
    public UITeamMemberItemBaseinfo _teammemberInfo;

    public Button _btnOk; 

    private bool _init;
    private List<EMStaff> _observers;
    private int _teammemberId;

    void Init()
    {
        if (!_init)
        {
            _scroll.Init(new UIScrollView3.ItemUpdateDeleget(OnScrollUpdate));
            _init = true;
        }
    }

    void Update()
    {
        _btnOk.interactable = _scroll.SelectedIndex >= 0;
    }

    public void Show(int teammemberId)
    {
        Init();

        _teammemberId = teammemberId;
        _teammemberInfo.Show(GameManager.Instance._game.GetTeamMember(teammemberId));

        _observers = new List<EMStaff>();
        List<int> id = GameManager.Instance._game._staffManager.observers;
        for (int i = 0; i < id.Count; i++)
        {
            EMStaff staff = GameManager.Instance._game.GetStaff(id[i]);
            if (staff != null)
                _observers.Add(staff);
        }

        _scroll.Reload(_observers.Count);
        gameObject.SetActive(true);
    }

    bool OnScrollUpdate(bool init, int index, GameObject item)
    {
        if (init)
        {
            return false;
        }

        if (index >= _observers.Count)
            return false;

        item.GetComponent<UITransferObserverSeekItem>().Show(_observers[index], index, UITransferObserverSeekItem.Type.Investiage);

        return true;
    }

    public void ShowTeammember()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, _teammemberId);
    }

    public void InvestigatePlayer()
    {
        if(_scroll.SelectedIndex >= 0 && _scroll.SelectedIndex < _observers.Count)
        {
            EMStaffObserver observer = _observers[_scroll.SelectedIndex] as EMStaffObserver;
            if (!observer.CanInvestigate)
            {
                UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "staff.observerisbusyforinvestigating", UIDialogBtnStat.ok, null);
                return;
            }
            observer.StartInvestigate(_teammemberId);
        }
      
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.ObserverTaskPanel, UIManager.CanvasType.normal);
        UIManager.Instance.RefreshActiveUI();
    }
}