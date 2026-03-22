using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.Events;

public class UICareerTeamMemberSelect : MonoBehaviour
{
    public GridLayoutGroup _grid;

    public UIScrollViewLayoutGroup _scroll;
    public UnityAction<uint> OnSelect;

    private int _fixedRowCount  = 6;
    private int _currentIndex;
    public UICareerTeamMemberSelectItem _currentItem;

    public void ShowTeamMember()
    {
        this.gameObject.SetActive(true);
        this.GetComponent<CanvasGroup>().alpha = 0F;
        this.GetComponent<CanvasGroup>().DOFade(1, 0.2F);
        int count = GameManager.Instance._careerGame._playerTeamMembers.Count;
        if (count< _fixedRowCount)
        {
            _grid.constraint = GridLayoutGroup.Constraint.FixedRowCount;
            _grid.constraintCount = count;
        }
        else
        {
            _grid.constraint = GridLayoutGroup.Constraint.FixedRowCount;
            _grid.constraintCount = _fixedRowCount;
        }
        _scroll.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnUpdateItem), count);
    }

    bool OnUpdateItem(int index, GameObject item)
    {
        if (index >= GameManager.Instance._careerGame._playerTeamMembers.Count)
            return false;
        item.GetComponent<UICareerTeamMemberSelectItem>().OnSelect = SelectIndex;
        item.GetComponent<UICareerTeamMemberSelectItem>().Show(index,GameManager.Instance._careerGame._playerTeamMembers[index]);
        return true;
    }

    void SelectIndex(int index)
    {
        _currentIndex = index;
        _scroll.Refresh();
        RectTransform item = _scroll.GetItem(index);
        if (item != null)
        {
            _currentItem = item.gameObject.GetComponent<UICareerTeamMemberSelectItem>();
            _currentItem.Select(true);
            if (OnSelect != null)
                OnSelect(_currentItem._ID);
        }
    }

    public void Hide()
    {
        this.gameObject.SetActive(false);
    }
}
