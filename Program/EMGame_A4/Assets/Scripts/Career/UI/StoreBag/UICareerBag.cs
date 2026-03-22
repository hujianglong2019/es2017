using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class UICareerBag : UICareerBase
{
    protected UICareerBagPanel _bagPanel;
    private Action _callback;

    protected override void Awake()
    {
        base.Awake();
        _bagPanel = Instantiate(Resources.Load<UICareerBagPanel>("UIPrefabs/Career/StoreBag/UICareerBagPanel"));
        _bagPanel.transform.SetParent(transform);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);
        _bagPanel.Show();

        if(argument.Length>0)
            _callback = argument[0] as Action;
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);

        if (_callback != null)
            _callback();
    }

    public override void Reopen()
    {
        base.Reopen();
        _bagPanel.Show();
    }
}
