using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System;
using XL.Game.Language;

public class CSUIBuyWeaponItem : MonoBehaviour, IDragHandler, IEndDragHandler, IBeginDragHandler
{
    public RectTransform _imageRect;
    public Image _image;
    public Text _text;
    public GameObject _owner;
    public Text _textOwner;

    private bool _dragged = false;
    private EMWeapon _weapon;
    private Sprite _weaponSprite;
    private int _size, _index;

    public void Show(CSUIBuyWeapon.BuyWeaponItemData weapon, int index)
    {
        _index = index;
        CSWeapon.CSWeaponData data = CSWeapon.GetWeaponData(weapon.weapon);
        _weapon = weapon.weapon;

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
        _imageRect.sizeDelta = new Vector2(CSUIBuyWeapon.WeaponWidth[_size], CSUIBuyWeapon.WeaponHeight);

        _weaponSprite = ResourceManager.FindSprite("UI/fps", data.name.ToString());
        _image.sprite = _weaponSprite;

        //if (string.IsNullOrEmpty(weapon.owner))
        //{
        //    _owner.SetActive(false);
        //}
        //else
        //{
        //    _textOwner.text = weapon.owner;
        //    _owner.SetActive(true);
        //}

        _textOwner.ShowText(Language.Instance.GetText("STRINGS.CONFIG.WEAPON_FPS." + data.name.ToString().ToUpper()));
        _owner.SetActive(true);

        _text.text = weapon.owner;

        //if(weapon.buyType == CSUIBuyWeapon.BuyType.Buy)
        //{
        //    _text.text = string.Format(Language.Instance.GetText("word.csfrombuy"), weapon.fromParam);
        //}
        //else
        //{
        //    _text.text = string.Format(Language.Instance.GetText("word.csfromown"), weapon.fromParam);
        //}

        if (_dragged)
            _image.color = CSUIBuyWeapon.WeaponGray;
        else
            _image.color = CSUIBuyWeapon.WeaponNormal;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _dragged = false;
        _image.color = CSUIBuyWeapon.WeaponNormal;
        CSUIBuyWeapon.Instance.EndDrag(_weapon, CSUIBuyWeapon.DragType.Inventory, _index);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _dragged = true;
        _image.color = CSUIBuyWeapon.WeaponGray;
        CSUIBuyWeapon.Instance.StartDrag(_weaponSprite, _size);
    }

    public void OnDrag(PointerEventData eventData)
    {
    }
}
