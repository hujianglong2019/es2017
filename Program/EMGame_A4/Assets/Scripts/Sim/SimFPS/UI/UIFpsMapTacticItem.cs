using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using System.Collections;
using System.Collections.Generic;

public class UIFpsMapTacticItem : UIScrollView2Item, IPointerDownHandler
{
    public Text _tacticName;
    public Text _id;
    public Button _delete;
    public Button _edit;
    public Button _copy;

    private int _index;
    private CSTeamTactic _tactic;
    private UIFpsMapTacticEditor _uiTactic;
    private UIScrollView2 _scrollView;

    void Awake()
    {
        _delete.onClick.AddListener(DeleteTactic);
        _edit.onClick.AddListener(EditTactic);
        _copy.onClick.AddListener(CopyTactic);
    }

    public void Show(UIScrollView2 view, int index , CSTeamTactic tactic, UIFpsMapTacticEditor uiTactic)
    {
        _index = index;
        _tactic = tactic;
        _uiTactic = uiTactic;
        _tacticName.text = tactic._name;
        
        tactic._id = (index + 1);
        if (tactic._tacticType == CSTeamSide.CT.ToString())
            tactic._id += 10000;

        _id.text = tactic._id.ToString();
        _scrollView = view;

        if (index == view.SelectedIndex)
            OnPointerDown(null);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _uiTactic.ShowTactic(_index);
        _scrollView.SelectedIndex = _index;
    }

    public void EditTactic()
    {
        _uiTactic.EditTactic(_index);
    }

    public void CopyTactic()
    {
        _uiTactic.CopyTactic(_index);
    }

    public void DeleteTactic()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "UITeamTacticFPSNew.DeleteTactic", UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(OnClickDeleteCallback));
    }

    void OnClickDeleteCallback(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            _uiTactic._currentTactics.RemoveAt(_index);
            _uiTactic.Reload();
        }
    }

}
