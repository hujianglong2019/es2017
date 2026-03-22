using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

 
public class UIDialogEvent :  MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public UIScrollView2 _eventView;
    [HideInInspector]
    public bool _isOpened;

    private List<EMDialogEvent> _dialogEvent;
 
    void Awake()
    {
        _eventView.Init(new UIScrollView2.ItemUpdateDeleget(OnEventItemUpdate));
    }

    bool OnEventItemUpdate(bool init,int index, GameObject obj )
    {
        if (init)
            return false;

        if (_dialogEvent == null)
            return false;

        if (index >= _dialogEvent.Count)
            return false;

        obj.GetComponent<UIDialogEventItem>().Show(_dialogEvent[index]);
        return true;
    }

    public void Open()
    {
        _dialogEvent = GameManager.Instance._game._dialogEventManager._dialogEvents;
        if (_dialogEvent.Count <= 0)
            return;

        CancelInvoke("Hide");
        Utility.SetActive(this.gameObject, true);
        _eventView.Reload(_dialogEvent.Count);

        UIManager.Instance.Command(UIOperation.Show, UIModelName.GameMain, UIManager.CanvasType.top);

    }

    public void Close()
    {
        CancelInvoke("Hide");
        Invoke("Hide", 0.5f);
    }

    void Hide()
    {
        if (_isOpened)
            return;

        Utility.SetActive(this.gameObject, false);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.GameMain, UIManager.CanvasType.top);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.GameMain, UIManager.CanvasType.normal);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _isOpened = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _isOpened = false;
        Close();
    }
}
