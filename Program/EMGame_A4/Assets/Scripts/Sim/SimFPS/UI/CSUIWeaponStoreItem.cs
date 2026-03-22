using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System;
using XL.Game.Language;

public class CSUIWeaponStoreItem : MonoBehaviour, IDragHandler, IEndDragHandler, IBeginDragHandler {

    static Color _normal = new Color(0.3098f, 0.3333f, 0.443f, 0.18f), _red = new Color(0.788f, 0.18f, 0.137f, 0.302f);

    public Image _bg;
    public RectTransform _imageRect;
    public Image _image;
    public Text _name, _price;
    public MyTween _redTween;

    private bool _dragged, _avaliable;

    private EMWeapon _weapon;
    private Sprite _weaponSprite;
    private int _size;

    public void Show(EMWeapon weapon)
    {
        _weapon = weapon;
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
        _imageRect.sizeDelta = new Vector2(CSUIBuyWeapon.WeaponWidth[_size], CSUIBuyWeapon.WeaponHeight);

        _weaponSprite = ResourceManager.FindSprite("UI/fps", data.name.ToString());
        _image.sprite = _weaponSprite;

        //_name.text = data.name.ToString();
        _name.ShowText(Language.Instance.GetText("STRINGS.CONFIG.WEAPON_FPS." + data.name.ToString().ToUpper()));
        _price.text = "$" + data.Price.ToString();

        _redTween.enabled = false;

        if(weapon == EMWeapon.KevlarVestHelmet && CSUIBuyWeapon.Instance.CurrentPlayer.armor == EMWeapon.KevlarVest && CSUIBuyWeapon.Instance.CurrentPlayer.armorHp >=100)
        {
            _avaliable = (data.Price - CSWeapon.GetWeaponData(EMWeapon.KevlarVest).Price) <= CSUIBuyWeapon.Instance.CurrentPlayer.currentMoney;
        }
        else
        {
            _avaliable = data.Price <= CSUIBuyWeapon.Instance.CurrentPlayer.currentMoney;
        }

        if (!_avaliable)
            _bg.color = _red;
        else
            _bg.color = _normal;

        if (_dragged)
            _image.color = CSUIBuyWeapon.WeaponGray;
        else
            _image.color = CSUIBuyWeapon.WeaponNormal;

        //_avaliable = data.Side == CSGameManager.Instance._teams[0]._side;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!_avaliable)
        {
            return;
        }

        _dragged = false;
        _image.color = CSUIBuyWeapon.WeaponNormal;
        CSUIBuyWeapon.Instance.EndDrag(_weapon, CSUIBuyWeapon.DragType.Store, 0);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!_avaliable)
        {
            _redTween.enabled = true;
            return;
        }

        _dragged = true;
        _image.color = CSUIBuyWeapon.WeaponGray;
        CSUIBuyWeapon.Instance.StartDrag(_weaponSprite, _size);
    }

    public void OnDrag(PointerEventData eventData)
    {
    }

    //public bool IsAvaliable { get { return _avaliable; } }
}
