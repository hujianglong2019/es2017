using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System;

public class UIMobaSimBattleBuff : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image _icon;
    public string _buffType;
    public string _content;

    protected Action<UIMobaSimBattleBuff> _onEnter;
    protected Action _onExit;

    public MobaCorePlayer _player
    {
        private set;
        get;
    }

    public int _buffIndex
    {
        private set;
        get;
    }

    public void Show(MobaCorePlayer player, string type, string content, Action<UIMobaSimBattleBuff> onEnter, Action onExit)
    {
        _player = player;
        _buffType = type;
        _content = content;

        _icon.sprite = ResourceManager.FindSprite("UI/common2", "icon_buff_" + type);

        _onEnter = onEnter;
        _onExit = onExit;

        gameObject.SetActive(true);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (null != _onEnter)
            _onEnter(this);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (null != _onExit)
            _onExit();
    }
}
