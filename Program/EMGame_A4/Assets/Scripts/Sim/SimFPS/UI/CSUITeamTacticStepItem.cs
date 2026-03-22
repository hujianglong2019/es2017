using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using System.Collections;
using System.Collections.Generic;

public class CSUITeamTacticStepItem: UIScrollViewLayoutGroupItem, IPointerDownHandler, IPointerUpHandler,IDragHandler
{
    public GameObject _moveItem, _actionItem;

    public Text _stepIndex;
    public Text _targetPosition;
    public Button _btnMoveDelete;
    public Button _btnAddAction;
    public InputField _time;

    public Button[] _actions;
    public Text _actionTargetPosition;
    public Button _btnRemoveAction;

    private int _index;
    private UIFpsMapTacticEditorSetting _tacticEdit;
    private UIScrollViewLayoutGroup _scrollView;
    private TacticsAction _actionData;

    void Awake()
    {
        _btnMoveDelete.onClick.AddListener(Delete);
        _btnAddAction.onClick.AddListener(AddAction);
        _btnRemoveAction.onClick.AddListener(Delete);
    }

    public void OnClickItem()
    {
        _scrollView.SelectedIndex = _index;
    }

    public override void Selected(bool value)
    {
        base.Selected(value);

        if (_tacticEdit != null && value)
            _tacticEdit.ShowPlayerStep(_tacticEdit.CurrentPlayerIndex, _index);
    }

    public void Show(UIFpsMapTacticEditorSetting tacticEdit,UIScrollViewLayoutGroup scrollView, int index, TacticsAction action)
    {
        _index = index;
        _actionData = action;
        _tacticEdit = tacticEdit;
        _scrollView = scrollView;

        Utility.SetActive(_moveItem.gameObject, false);
        Utility.SetActive(_actionItem.gameObject, false);

        if (action._action == TacticsAction.ActionType.none)
        {
            Utility.SetActive(_moveItem.gameObject, true);
            _stepIndex.text = (action.GetLastMoveActionIndex()+2).ToString();
            _targetPosition.text = "(" + action._targetPositionX + "," + action._targetPositionY + ")";

            _time.onValueChanged.RemoveAllListeners();
            _time.text = action._waitTickTime.ToString();
            _time.onValueChanged.AddListener(OnTimeValueChanged);
        }
        else
        {
            Utility.SetActive(_actionItem.gameObject, true);

            foreach(var t in _actions)
            {
                t.interactable = true;
            }

            if(action._action == TacticsAction.ActionType.aim)
            {
                _actions[0].interactable = false;
            }
            else if (action._action == TacticsAction.ActionType.throwFlash)
            {
                _actions[1].interactable = false;
            }
            else if (action._action == TacticsAction.ActionType.throwSmoke)
            {
                _actions[2].interactable = false;
            }
            else if (action._action == TacticsAction.ActionType.throwGrenade)
            {
                _actions[3].interactable = false;
            }

            _actionTargetPosition.text = "(" + (int)action._params[0] + "," + (int)action._params[1] + ")";
        }
    }

    void Delete()
    {
        _tacticEdit.RemoveStep(_tacticEdit.CurrentPlayerIndex, _index);
    }

    void AddAction()
    {
        _tacticEdit.AddActionStep(_actionData);
    }

    public void OnClickAction_Aim()
    {
        foreach (var t in _actions)
        {
            t.interactable = true;
        }

        _actions[0].interactable = false;
        _actionData._action = TacticsAction.ActionType.aim;
        OnClickItem();
    }

    public void OnClickAction_Flash()
    {
        foreach (var t in _actions)
        {
            t.interactable = true;
        }

        _actions[1].interactable = false;
        _actionData._action = TacticsAction.ActionType.throwFlash;
        OnClickItem();
    }

    public void OnClickAction_Smoke()
    {
        foreach (var t in _actions)
        {
            t.interactable = true;
        }

        _actions[2].interactable = false;
        _actionData._action = TacticsAction.ActionType.throwSmoke;
        OnClickItem();
    }

    public void OnClickAction_Explore()
    {
        foreach (var t in _actions)
        {
            t.interactable = true;
        }

        _actions[3].interactable = false;
        _actionData._action = TacticsAction.ActionType.throwGrenade;
        OnClickItem();
    }

    public void OnPointerDown(PointerEventData eventData)
    {

    }

    public void OnPointerUp(PointerEventData eventData)
    {

    }

    public void OnDrag(PointerEventData eventData)  
    {
        
    }

    void OnTimeValueChanged(string value)
    {
        int t = 0;
        int.TryParse(value, out t);

        if (t < 0)
            t = 0;

        _actionData._waitTickTime = t;
    }
}
