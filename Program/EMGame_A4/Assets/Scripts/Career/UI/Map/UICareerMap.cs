using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerMap : UICareerBase
{
    public UICareerMainMap _map;

    protected Action _callback;
    protected uint _openSceneID;

    protected override void Awake()
    {
        base.Awake();
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _callback = null;
        _openSceneID = 0;

        if (argument.Length > 1)
        {
            _openSceneID = uint.Parse(argument[0].ToString());
            _callback = argument[1] as Action;
        }

        if (_openSceneID > 0)
        {
            _map.ShowSingle(_openSceneID);
        }
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);
        if (_callback != null)
            _callback();
    }

    protected override void ShowBottomBar()
    {
    }

    protected override void HideBottomBar()
    {
    }

    protected override void ShowExtroBottomButtons()
    {
    }
}
