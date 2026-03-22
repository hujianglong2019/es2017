using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CSUIBuyWeaponPlayerItem : MonoBehaviour {

    public Button _button;

    public Text _name, _money;
    public Image _primary, _secondary, _armor, _highExplosiveGrenade, _flashBang1, _flashBang2, _smoke, _defuseKit;

    private CSUIBuyWeaponPlayerItemDrag _primaryDrag, _secondaryDrag, _highExplosiveGrenadeDrag, _flashBang1Drag, _flashBang2Drag, _smokeDrag, _defuseKitDrag;

    void Awake()
    {
        if (null == _primaryDrag)
            Init();
    }

    void Init()
    {
        _primaryDrag = _primary.GetComponent<CSUIBuyWeaponPlayerItemDrag>();
        _secondaryDrag = _secondary.GetComponent<CSUIBuyWeaponPlayerItemDrag>();
        _highExplosiveGrenadeDrag = _highExplosiveGrenade.GetComponent<CSUIBuyWeaponPlayerItemDrag>();
        _flashBang1Drag = _flashBang1.GetComponent<CSUIBuyWeaponPlayerItemDrag>();
        _flashBang2Drag = _flashBang2.GetComponent<CSUIBuyWeaponPlayerItemDrag>();
        _smokeDrag = _smoke.GetComponent<CSUIBuyWeaponPlayerItemDrag>();
        _defuseKitDrag = _defuseKit.GetComponent<CSUIBuyWeaponPlayerItemDrag>();
    }

    public void Show(CSUIBuyWeapon.BuyWeaponPlayerData data, int index)
    {
        _name.text = data.name;
        _money.text = "$" + data.currentMoney;

        if (null == _primaryDrag)
            Init();

        bool isCT = data.side == CSTeamSide.CT;

        if(data.primary != EMWeapon.NONE)
        {
            _primary.sprite = ResourceManager.FindSprite("UI/fps", data.primary.ToString());
            _primary.color = CSUIBuyWeapon.WeaponNormal;
            _primaryDrag.Ready(data.primary, _primary.sprite, index);
        }
        else
        {
            if(data.position == EMGamePositionFPS.Sniper)
            {
                _primary.sprite = ResourceManager.FindSprite("UI/fps", EMWeapon.AWP.ToString());
            }
            else
            {
                if(isCT)
                    _primary.sprite = ResourceManager.FindSprite("UI/fps", EMWeapon.M4A1.ToString());
                else
                    _primary.sprite = ResourceManager.FindSprite("UI/fps", EMWeapon.AK47.ToString());
            }
            _primary.color = CSUIBuyWeapon.WeaponGray;
            _primaryDrag.Cancel();
        }

        if(data.secondary != EMWeapon.NONE)
        {
            _secondary.sprite = ResourceManager.FindSprite("UI/fps", data.secondary.ToString());
            _secondary.color = CSUIBuyWeapon.WeaponNormal;
            _secondaryDrag.Ready(data.secondary, _secondary.sprite, index);
        }
        else
        {
            if (isCT)
                _secondary.sprite = ResourceManager.FindSprite("UI/fps", EMWeapon.USP.ToString());
            else
                _secondary.sprite = ResourceManager.FindSprite("UI/fps", EMWeapon.Glock18.ToString());
            _secondary.color = CSUIBuyWeapon.WeaponGray;
            _secondaryDrag.Cancel();
        }

        if (data.armor != EMWeapon.NONE)
        {
            _armor.sprite = ResourceManager.FindSprite("UI/fps", data.armor.ToString());
            if (data.armorHp >= 100)
                _armor.color = CSUIBuyWeapon.WeaponNormal;
            else if(data.armorHp >= 50)
                _armor.color = CSUIBuyWeapon.WeaponRed1;
            else
                _armor.color = CSUIBuyWeapon.WeaponRed2;
        }
        else
        {
            _armor.sprite = ResourceManager.FindSprite("UI/fps", EMWeapon.KevlarVestHelmet.ToString());
            _armor.color = CSUIBuyWeapon.WeaponGray;
        }

        if (data.highExplosiveGrenade != EMWeapon.NONE)
        {
            _highExplosiveGrenade.color = CSUIBuyWeapon.WeaponNormal;
            _highExplosiveGrenadeDrag.Ready(data.highExplosiveGrenade, _highExplosiveGrenade.sprite, index);
        }
        else
        {
            _highExplosiveGrenade.color = CSUIBuyWeapon.WeaponGray;
            _highExplosiveGrenadeDrag.Cancel();
        }

        if (data.smoke != EMWeapon.NONE)
        {
            _smoke.color = CSUIBuyWeapon.WeaponNormal;
            _smokeDrag.Ready(data.smoke, _smoke.sprite, index);
        }
        else
        {
            _smoke.color = CSUIBuyWeapon.WeaponGray;
            _smokeDrag.Cancel();
        }

        if (data.flashBang1 != EMWeapon.NONE)
        {
            _flashBang1.color = CSUIBuyWeapon.WeaponNormal;
            _flashBang1Drag.Ready(data.flashBang1, _flashBang1.sprite, index);
        }
        else
        {
            _flashBang1.color = CSUIBuyWeapon.WeaponGray;
            _flashBang1Drag.Cancel();
        }

        if (data.flashBang2 != EMWeapon.NONE)
        {
            _flashBang2.color = CSUIBuyWeapon.WeaponNormal;
            _flashBang2Drag.Ready(data.flashBang2, _flashBang2.sprite, index);
        }
        else
        {
            _flashBang2.color = CSUIBuyWeapon.WeaponGray;
            _flashBang2Drag.Cancel();
        }

        if (isCT)
        {
            _defuseKit.gameObject.SetActive(true);
            if (data.defuseKit != EMWeapon.NONE)
            {
                _defuseKit.color = CSUIBuyWeapon.WeaponNormal;
                _defuseKitDrag.Ready(data.defuseKit, _defuseKit.sprite, index);
            }
            else
            {
                _defuseKit.color = CSUIBuyWeapon.WeaponGray;
                _defuseKitDrag.Cancel();
            }
        }
        else
            _defuseKit.gameObject.SetActive(false);
    }
}
