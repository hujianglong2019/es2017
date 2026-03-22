using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;


 

public partial class CSPlayer
{
    //UI Events
    private Action _hpChangeEvent, _rebornEvent, _armorChangeEvent;

    public Action _weaponChange, _itemChange, _skillUpdate;

    public Action<Vector2> OnThrowBombFlash;
    public Action<Vector2> OnThrowBombGrenade;
    public Action<Vector2> OnThrowBombSmoke;

    void RoundInitEvent()
    {
        if (null != _rebornEvent)
        {
            _rebornEvent();
        }
    }

    public void SetUIEvent(Action hpChange, Action reborn, Action weaponChange, Action itemChange, Action statChange, Action armorChange,Action skillUpdate)
    {
        _hpChangeEvent -= hpChange;
        _hpChangeEvent += hpChange;
        _rebornEvent -= reborn;
        _rebornEvent += reborn;
        _armorChangeEvent -= armorChange;
        _armorChangeEvent += armorChange;
        _weaponChange -= weaponChange;
        _weaponChange += weaponChange;
        _itemChange -= itemChange;
        _itemChange += itemChange;
        _playerGameStat._statChangeEvent -= statChange;
        _playerGameStat._statChangeEvent += statChange;

        _skillUpdate = skillUpdate;
    }
}