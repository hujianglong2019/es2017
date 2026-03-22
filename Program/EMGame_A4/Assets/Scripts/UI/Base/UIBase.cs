using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

public class UIBase : MonoBehaviour {

    public UIModelName _modleName;
    public object[] _argument;

    [HideInInspector]
    public UIManager.CanvasType _canvasType;
    [HideInInspector]
    public RectTransform _canvas;


    protected virtual void Awake()
    {
       
    }

    protected virtual void Update()
    {

    }

    public bool IsSameUI(UIModelName uiName)
    {
        if (uiName == this._modleName && this.gameObject.activeSelf)
            return true;
        return false;
    }

    public void SetCanvas(UIManager.CanvasType canvasType, RectTransform canvas)
    {
        _canvasType = canvasType;
        _canvas = canvas;
    }

    public virtual void Open(params object[] argument)
    {
        Utility.SetActive(this.gameObject, true);
        this.GetComponent<RectTransform>().SetParent(_canvas, false);
        this.GetComponent<RectTransform>().SetAsLastSibling();
    }

    public virtual void Reopen()
    {
        Utility.SetActive(this.gameObject, true);
        this.GetComponent<RectTransform>().SetParent(_canvas, false);
        this.GetComponent<RectTransform>().SetAsLastSibling();
    }

    public virtual void Close(params object[] argument)
    {
        Utility.SetActive(this.gameObject,false);
    }

    public virtual void Hide()
    {

    }

}
