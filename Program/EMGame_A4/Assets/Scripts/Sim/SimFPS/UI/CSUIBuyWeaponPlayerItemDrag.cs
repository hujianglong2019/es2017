using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System;

public class CSUIBuyWeaponPlayerItemDrag : MonoBehaviour, IDragHandler, IEndDragHandler, IBeginDragHandler
{
    public GameObject _bg;
    private Image _bgImage;

    private bool _avaliable;
    private EMWeapon _weapon;
    private Sprite _weaponSprite;
    private int _size, _player;

    void Awake()
    {
        if (null == _bgImage)
            Init();
    }

    void Init()
    {
        _bgImage = _bg.GetComponent<Image>();
    }

    public void Ready(EMWeapon weapon, Sprite sp, int playerIndex)
    {
        if (null == _bgImage)
            Init();

        _avaliable = true;

        _weapon = weapon;
        _weaponSprite = sp;
        _player = playerIndex;

        _bgImage.sprite = sp;

        CSWeapon.CSWeaponData data = CSWeapon.GetWeaponData(weapon);

        switch (data.type)
        {
            case EMWeaponType.Grenade:
            case EMWeaponType.Item:
                _size = 2;
                break;
            case EMWeaponType.Pistol:
                _size = 1;
                break;
            default:
                _size = 0;
                break;
        }

        _bg.SetActive(false);
    }

    public void Cancel()
    {
        _avaliable = false;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (_avaliable)
        {
            _bg.SetActive(false);
            CSUIBuyWeapon.Instance.EndDrag(_weapon, CSUIBuyWeapon.DragType.Equipment, _player);
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (_avaliable)
        {
            _bg.SetActive(true);
            CSUIBuyWeapon.Instance.StartDrag(_weaponSprite, _size);
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
    }
}
