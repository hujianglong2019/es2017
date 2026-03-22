using System;
using System.Collections.Generic;
using UnityEngine;

public class UICareerTutorialBattle : UICareerBase
{
    public List<GameObject> _panels;

    protected int _panelIndex;

    protected Action _callback;

    void ShowPanel()
    {
        for (int i = 0; i < _panels.Count; i++)
        {
            Utility.SetActive(_panels[i], i == _panelIndex);
        }
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _callback = null;
        if (argument.Length > 0)
        {
            _callback = (Action)argument[0];
        }

        _panelIndex = 0;
        ShowPanel();
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);

        if (null != _callback)
            _callback();
    }

    protected override void ShowBottomBar()
    {
    }

    public void OnButtonClick()
    {
        _panelIndex++;
        if(_panelIndex >= _panels.Count)
        {
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerTutorialBattle, _canvasType);
        }
        else
        {
            ShowPanel();
        }
    }

    protected override bool UpdateHotKey()
    {
        if(! base.UpdateHotKey())
        {
            return false;
        }

        if(Input.GetKeyDown(KeyCode.Return))
        {
            OnButtonClick();
        }

        return true;
    }
}
