using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using XL.Game.Language;
using Photon.Pun;
using Photon.Realtime;
using GameNet;

public class UIGameNetCockpit : UIBase 
{
    public PunCockpit _cockpit;

    protected override void Awake()
    {
        base.Awake();
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);
        _cockpit.Open(argument);
    }

    public override void Reopen()
    {
        base.Reopen();
    }
}
