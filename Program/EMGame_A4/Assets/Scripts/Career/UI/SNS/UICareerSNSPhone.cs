using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class UICareerSNSPhone : UICareerBase
{
    public UICareerSNSInfo _info;
    public RectTransform _content;
    public float _tweenTime = 1f;
    public UIScrollViewLayoutGroup _notices;
    public RectTransform _btnClose;

    protected List<EMCareerSNSNotice> _noticeData;
    protected bool _isUIWindow;
    private bool _dialogCanNext;

    bool OnNoticeItemUpdate(int index, GameObject item)
    {
        if (index >= _noticeData.Count)
            return false;

        item.GetComponent<UICareerSNSNotice>().Show(_noticeData[index]);
        return true;
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _isUIWindow = true;
        _dialogCanNext = true;
        if (argument.Length > 0)
        {
            _isUIWindow = (bool)argument[0];
            _dialogCanNext = _isUIWindow;
        }

        _btnClose.anchoredPosition = new Vector2(300, _btnClose.anchoredPosition.y);
        if(_isUIWindow)
        {
            _btnClose.DOAnchorPosX(0, _tweenTime);
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerMain, UIManager.CanvasType.normal);
        }

        _info.Show();
        _noticeData = GameManager.Instance._careerGame.GetSNSNotices();
        _notices.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnNoticeItemUpdate), _noticeData.Count);

        _content.anchoredPosition = new Vector2(-285, -14);
        _content.DOAnchorPosX(307, _tweenTime).OnComplete(delegate { _dialogCanNext = true; });
    }

    public bool DialogCanNext()
    {
        return _dialogCanNext;
    }

    protected override void ShowBottomBar()
    {
    }

    protected override void ShowExtroBottomButtons()
    {
    }

    protected override bool UpdateHotKey()
    {
        if(!base.UpdateHotKey())
        {
            return false;
        }

        if(Input.GetKeyDown(KeyCode.Escape) && _isUIWindow)
        {
            OnBackClick();
        }

        return true;
    }

    public void OnBackClick()
    {
        UIManager.Instance.Command(UIOperation.Hide, this._modleName, this._canvasType);
        if(_isUIWindow)
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerMain, UIManager.CanvasType.normal, true);
        }
    }
}
