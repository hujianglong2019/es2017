using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIBanPick : UIBase
{
    public List<int> TotleBan;
    public List<int> BlueBan;
    public List<int> RedBan;
    public Dictionary<int, int> BluePickDic;//memberid,heroid;
    public Dictionary<int, int> RedPickDic;


    protected override void Awake()
    {
        base.Awake();
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);
        Show();
    }

    void Show()
    {


    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);
    }

}