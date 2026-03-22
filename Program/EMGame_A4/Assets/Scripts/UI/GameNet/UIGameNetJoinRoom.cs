using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using XL.Game.Language;
using GameNet;

public class UIGameNetJoinRoom : UIBase
{
    public PunJoinRoom _joinRoom;

    protected override void Awake()
    {
        base.Awake();
    }
 
    public override void Open(params object[] argument)
    {
        base.Open(argument);
        _joinRoom.Open(argument);
    }

    public override void Reopen()
    {
        base.Reopen();
    }
}
