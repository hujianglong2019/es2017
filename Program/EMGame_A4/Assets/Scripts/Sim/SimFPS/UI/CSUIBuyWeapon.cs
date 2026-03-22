using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class CSUIBuyWeapon : SingletonMonoBehaviour<CSUIBuyWeapon> {

    #region Define
    public enum DragType
    {
        Inventory,
        Store,
        Equipment,
    }

    public enum BuyType
    {
        Own,
        Buy,
    }

    public enum WeaponType
    {
        Primary,
        Secondary,
        Items,
    }

    public enum BuyWeaponType
    {
        Sniper,
        Rifle,
        SMG,
        Pistol,
        ShotGun,
        LMG,
        Item,
        Grenade
    }

    [System.Serializable]
    public class BuyWeaponPlayerData
    {
        public string name;
        public EMGamePositionFPS position;
        public CSTeamSide side;
        public int money;
        public int currentMoney;
        public EMWeapon primary;
        public EMWeapon secondary;
        public EMWeapon armor;
        public float armorHp;
        public EMWeapon highExplosiveGrenade;
        public EMWeapon flashBang1;
        public EMWeapon flashBang2;
        public EMWeapon smoke;
        public EMWeapon defuseKit;
    }

    [System.Serializable]
    public class BuyWeaponItemData
    {
        public EMWeapon weapon;
        public WeaponType type;
        public BuyType buyType;
        public int fromIndex;
        public string fromParam;
        public int ownerIndex;
        public string owner;
        public BuyWeaponItemData(EMWeapon weapon, WeaponType type, BuyType buyType, int ownerIndex, string owner, int fromIndex, string param)
        {
            this.weapon = weapon;
            this.type = type;
            this.buyType = buyType;
            this.ownerIndex = ownerIndex;
            this.owner = owner;
            this.fromIndex = fromIndex;
            this.fromParam = param;
        }
    }

    //[System.Serializable]
    //public class BuyListItem
    //{
    //    public EMWeapon weapon;
    //    public int playerIndex;
    //    public BuyListItem(EMWeapon weapon, int playerIndex)
    //    {
    //        this.weapon = weapon;
    //        this.playerIndex = playerIndex;
    //    }
    //}
    #endregion

    public static Color WeaponNormal = new Color(1, 1, 1, 0.349f), WeaponGray = new Color(0, 0, 0, 0.349f), WeaponRed1 = new Color(1, 0.6f, 0.6f, 1), WeaponRed2 = new Color(1, 0.3f, 0.3f, 1);
    public static float[] WeaponWidth = new float[] { 246, 61, 33 };
    public static float WeaponHeight = 46;
    public static float ActiveDistance = 6.5f;

    [HideInInspector]
    public bool _init;

    public CSUIBuyWeaponPlayerItem[] _players;
    public Button[] _weaponTypes;
    public UIScrollView3 _weaponInventoryScroll;
    public UIScrollView3 _storeScroll;

    public Button[] _storeTypes;

    public CSUIWeaponDragItem _dragItem;

    public GameObject _inventoryPanel, _storePanel;
    public Button _inventoryBtn, _storeBtn;

    public Text _storeTitle;

    protected List<BuyWeaponPlayerData> _playerDataDefault;
    protected List<BuyWeaponPlayerData> _playerDataCurrent;

    protected List<BuyWeaponItemData> _weaponDataDefault;
    protected List<BuyWeaponItemData> _weaponDataCurrent;
    protected List<BuyWeaponItemData> _weaponDataShow;
    protected List<EMWeapon> _storeDataShow;

    protected int _wepaonInventoryIndex;
    protected int _playerIndex; //当前选定的选手序号
    public BuyWeaponPlayerData CurrentPlayer { get { return _playerDataCurrent[_playerIndex]; } }

    public UnityAction OnClose;

    protected override void Awake()
    {
        base.Awake();
        _weaponInventoryScroll.Init(OnWeaponScrollUpdate);
        _storeScroll.Init(OnStoreScrollUpdate);
        gameObject.SetActive(false);
    }

    public void Show()
    {
        if (!_init)
        {
            InitData();
            ResetContent();
            SelectPlayer(0);
        }

        gameObject.SetActive(true);
        CSUIFpsSimMain.Instance.UpdateCameraState();
    }

    public void Apply(ref List<List<CSUITacticSetting.BuyWeapon>> ownList, ref List<List<CSUITacticSetting.BuyWeapon>> buyList)
    {
        ownList = new List<List<CSUITacticSetting.BuyWeapon>>();
        buyList = new List<List<CSUITacticSetting.BuyWeapon>>();
        for (int i = 0; i < 5; i++)
        {
            List<CSUITacticSetting.BuyWeapon> weapons1 = new List<CSUITacticSetting.BuyWeapon>();
            ownList.Add(weapons1);
            List<CSUITacticSetting.BuyWeapon> weapons2 = new List<CSUITacticSetting.BuyWeapon>();
            buyList.Add(weapons2);
        }
        foreach (var weapon in _weaponDataCurrent)
        {
            if(weapon.buyType == BuyType.Own)
            {
                ownList[weapon.fromIndex].Add(new CSUITacticSetting.BuyWeapon(weapon.weapon, weapon.ownerIndex));
            }
            else
            {
                buyList[weapon.fromIndex].Add(new CSUITacticSetting.BuyWeapon(weapon.weapon, weapon.ownerIndex));
            }
        }
    }

    void InitData()
    {
        _playerDataDefault = new List<BuyWeaponPlayerData>();
        _weaponDataDefault = new List<BuyWeaponItemData>();

        for (int i = 0; i < CSGameManager.Instance._teams[0]._players.Length; i++)
        {
            CSPlayer player = CSGameManager.Instance._teams[0]._players[i];
            BuyWeaponPlayerData data = new BuyWeaponPlayerData();
            data.name = player.GetPlayerName();
            data.position = player.IngamePosition;
            data.side = player._team._side;
            data.money = player._playerGameStat.money;
            data.currentMoney = data.money;

            data.primary = player.PrimaryWeapon;
            if(data.primary != EMWeapon.NONE)
            {
                _weaponDataDefault.Add(new BuyWeaponItemData(data.primary, WeaponType.Primary, BuyType.Own, i, data.name, i, data.name));
            }

            data.secondary = player.SecondaryWeapon;
            if (data.secondary != EMWeapon.NONE)
            {
                _weaponDataDefault.Add(new BuyWeaponItemData(data.secondary, WeaponType.Secondary, BuyType.Own, i, data.name, i, data.name));
            }

            data.armorHp = player._playerGameStat.armor;
            if (player.HaveKevlarVestHelmet())
            {
                data.armor = EMWeapon.KevlarVestHelmet;
            }
            else if (player.HaveKevlarVest())
            {
                data.armor = EMWeapon.KevlarVest;
            }
            else
                data.armor = EMWeapon.NONE;

            int count = 0;
            if (player._gearAndGrenade.TryGetValue(EMWeapon.HighExplosiveGrenade, out count))
            {
                if (count > 0)
                {
                    data.highExplosiveGrenade = EMWeapon.HighExplosiveGrenade;
                    _weaponDataDefault.Add(new BuyWeaponItemData(data.highExplosiveGrenade, WeaponType.Items, BuyType.Own, i, data.name, i, data.name));
                }
                else
                    data.highExplosiveGrenade = EMWeapon.NONE;
            }
            else
                data.highExplosiveGrenade = EMWeapon.NONE;

            if (player._gearAndGrenade.TryGetValue(EMWeapon.SmokeGrenade, out count))
            {
                if (count > 0)
                {
                    data.smoke = EMWeapon.SmokeGrenade;
                    _weaponDataDefault.Add(new BuyWeaponItemData(data.smoke, WeaponType.Items, BuyType.Own, i, data.name, i, data.name));
                }
                else
                    data.smoke = EMWeapon.NONE;
            }
            else
                data.smoke = EMWeapon.NONE;

            if (player._gearAndGrenade.TryGetValue(EMWeapon.DefuseKit, out count))
            {
                if (count > 0)
                {
                    data.defuseKit = EMWeapon.DefuseKit;
                    _weaponDataDefault.Add(new BuyWeaponItemData(data.defuseKit, WeaponType.Items, BuyType.Own, i, data.name, i, data.name));
                }
                else
                    data.defuseKit = EMWeapon.NONE;
            }
            else
                data.defuseKit = EMWeapon.NONE;

            if (player._gearAndGrenade.TryGetValue(EMWeapon.Flashbang, out count))
            {
                if (count > 1)
                {
                    data.flashBang1 = EMWeapon.Flashbang;
                    data.flashBang2 = EMWeapon.Flashbang;
                    _weaponDataDefault.Add(new BuyWeaponItemData(data.flashBang1, WeaponType.Items, BuyType.Own, i, data.name, i, data.name));
                    _weaponDataDefault.Add(new BuyWeaponItemData(data.flashBang2, WeaponType.Items, BuyType.Own, i, data.name, i, data.name));
                }
                else if (count > 0)
                {
                    data.flashBang1 = EMWeapon.Flashbang;
                    data.flashBang2 = EMWeapon.NONE;
                    _weaponDataDefault.Add(new BuyWeaponItemData(data.flashBang1, WeaponType.Items, BuyType.Own, i, data.name, i, data.name));
                }
                else
                {
                    data.flashBang1 = EMWeapon.NONE;
                    data.flashBang2 = EMWeapon.NONE;
                }
            }
            else
            {
                data.flashBang1 = EMWeapon.NONE;
                data.flashBang2 = EMWeapon.NONE;
            }

            _playerDataDefault.Add(data);
        }

        _playerDataCurrent = Utility.Clone(_playerDataDefault);
        _weaponDataCurrent = Utility.Clone(_weaponDataDefault);

        _init = true;
    }

    void ResetContent(bool showStore = false)
    {
        for (int i = 0; i < _players.Length; i++)
        {
            _players[i].Show(_playerDataCurrent[i], i);
        }
        if (CSGameManager.Instance._game._stat._currentRound == 0 || CSGameManager.Instance._game._stat._currentRound == CSGameManager.Instance._game._stat._totalRoundCount / 2)
        {
            SelectStoreInventory((int)BuyWeaponType.Pistol);
            SelectWeaponInventory((int)WeaponType.Secondary);
        }
        else
        {
            SelectStoreInventory((int)BuyWeaponType.Rifle);
            SelectWeaponInventory((int)WeaponType.Primary);
        }

        ShowStoreTitle(_playerIndex);

        if (!showStore)
            OnInventoryBtnClick();
        else
            OnStoreBtnClick();
    }

    public void ResetToDefault()
    {
        if( CSGameManager.Instance._inGameMode)
        {
            DoReset(UIDialogBtnStat.ok);
        }
        else
        {
            UIManager.Instance.Command( UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.fps_top, "", "STRINGS.UI.FPS_BUYWEAPON.CSSURETORESET", UIDialogBtnStat.ok_cancel,new UIDialog.UIDialogCallBack( DoReset));
        }
    }

    void DoReset(UIDialogBtnStat state)
    {
        if (state == UIDialogBtnStat.ok)
        {
            _playerDataCurrent = Utility.Clone(_playerDataDefault);
            _weaponDataCurrent = Utility.Clone(_weaponDataDefault);

            ResetContent(_storePanel.activeSelf);
        }
    }

    void EquipGear(int index, EMWeapon weapon, DragType dragType, int param)
    {
        BuyWeaponPlayerData player = _playerDataCurrent[index];
        CSWeapon.CSWeaponData data = CSWeapon.GetWeaponData(weapon);

        int discount = 0;

        WeaponType type = WeaponType.Items;
        switch (data.type)
        {
            case EMWeaponType.Pistol:
                if (player.secondary != EMWeapon.NONE)         //先卸下旧的
                {
                    UnEquipGear(player.secondary, index);
                }
                player.secondary = weapon;
                type = WeaponType.Secondary;
                break;
            case EMWeaponType.Item:
                if (weapon == EMWeapon.DefuseKit)
                {
                    if (player.defuseKit != EMWeapon.NONE)
                    {
                        return;
                    }
                    player.defuseKit = weapon;
                }
                else if(weapon == EMWeapon.KevlarVest)
                {
                    if(player.armor != EMWeapon.NONE && player.armorHp >= 100)
                    {
                        return;
                    }
                    player.armor = weapon;
                    player.armorHp = 100;
                }
                else if(weapon == EMWeapon.KevlarVestHelmet)
                {
                    if(player.armor == EMWeapon.KevlarVestHelmet && player.armorHp >= 100)
                    {
                        return;
                    }
                    if (player.armor == EMWeapon.KevlarVest && player.armorHp >= 100) //已有完好半甲的情况下 不用付全额价格
                        discount = CSWeapon.GetWeaponData(EMWeapon.KevlarVest).Price;
                    player.armor = weapon;
                    player.armorHp = 100;
                }
                type = WeaponType.Items;
                break;
            case EMWeaponType.Grenade:
                if (weapon == EMWeapon.HighExplosiveGrenade)
                {
                    if (player.highExplosiveGrenade != EMWeapon.NONE)
                    {
                        return;
                    }
                    player.highExplosiveGrenade = weapon;
                }
                else if (weapon == EMWeapon.SmokeGrenade)
                {
                    if (player.smoke != EMWeapon.NONE)
                    {
                        return;
                    }
                    player.smoke = weapon;
                }
                else if (weapon == EMWeapon.Flashbang)
                {
                    if (player.flashBang1 != EMWeapon.NONE && player.flashBang2 != EMWeapon.NONE)
                    {
                        return;
                    }
                    if(player.flashBang1 == EMWeapon.NONE)
                    {
                        player.flashBang1 = weapon;
                    }
                    else if(player.flashBang2 == EMWeapon.NONE)
                    {
                        player.flashBang2 = weapon;
                    }
                }
                type = WeaponType.Items;
                break;
            default: //主武器
                if (player.primary != EMWeapon.NONE)         //先卸下旧的
                {
                    UnEquipGear(player.primary, index);
                }
                player.primary = weapon;
                type = WeaponType.Primary;
                break;
        }

        if (dragType == DragType.Store)
        {
            CurrentPlayer.currentMoney -= (data.Price - discount);
            //if (weapon != EMWeapon.KevlarVest && weapon != EMWeapon.KevlarVestHelmet)
            {
                _weaponDataCurrent.Add(new BuyWeaponItemData(weapon, type, BuyType.Buy, index, player.name, _playerIndex, CurrentPlayer.name));
                SelectWeaponInventory(_wepaonInventoryIndex);
                _storeScroll.ReloadView();
            }
        }
        else if(dragType == DragType.Inventory)
        {
            int oldOwner = _weaponDataShow[param].ownerIndex;

            if (oldOwner >= 0)
            {
                UnEquipGear(weapon, oldOwner, index);
            }
            else
            {
                _weaponDataShow[param].owner = player.name;
                _weaponDataShow[param].ownerIndex = index;
            }

            SelectWeaponInventory(_wepaonInventoryIndex);
        }
        else
        {
            UnEquipGear(weapon, param, index);

            SelectWeaponInventory(_wepaonInventoryIndex);
        }

        if (index != _playerIndex)
            _players[index].Show(player, index);
        _players[_playerIndex].Show(CurrentPlayer, _playerIndex);

        ShowStoreTitle(_playerIndex);
    }

    void UnEquipGear(EMWeapon weapon, int ownerIndex, int newOwner = -1)
    {
        if (_playerDataCurrent[ownerIndex].primary == weapon)
        {
            _playerDataCurrent[ownerIndex].primary = EMWeapon.NONE;
        }
        else if (_playerDataCurrent[ownerIndex].secondary == weapon)
        {
            _playerDataCurrent[ownerIndex].secondary = EMWeapon.NONE;
        }
        else if (_playerDataCurrent[ownerIndex].highExplosiveGrenade == weapon)
        {
            _playerDataCurrent[ownerIndex].highExplosiveGrenade = EMWeapon.NONE;
        }
        else if (_playerDataCurrent[ownerIndex].flashBang1 == weapon)
        {
            _playerDataCurrent[ownerIndex].flashBang1 = EMWeapon.NONE;
        }
        else if (_playerDataCurrent[ownerIndex].flashBang2 == weapon)
        {
            _playerDataCurrent[ownerIndex].flashBang2 = EMWeapon.NONE;
        }
        else if (_playerDataCurrent[ownerIndex].smoke == weapon)
        {
            _playerDataCurrent[ownerIndex].smoke = EMWeapon.NONE;
        }
        else if (_playerDataCurrent[ownerIndex].defuseKit == weapon)
        {
            _playerDataCurrent[ownerIndex].defuseKit = EMWeapon.NONE;
        }

        _players[ownerIndex].Show(_playerDataCurrent[ownerIndex], ownerIndex);

        for (int i = 0; i < _weaponDataCurrent.Count; i++)
        {
            if(_weaponDataCurrent[i].weapon == weapon && _weaponDataCurrent[i].ownerIndex == ownerIndex)
            {
                if (newOwner == -1)
                {
                    _weaponDataCurrent[i].owner = "";
                    _weaponDataCurrent[i].ownerIndex = -1;
                }
                else
                {
                    _weaponDataCurrent[i].owner = _playerDataCurrent[newOwner].name;
                    _weaponDataCurrent[i].ownerIndex = newOwner;
                }
                break;
            }
        }

        _weaponInventoryScroll.ReloadView();
    }

    void ShowStoreTitle(int index)
    {
        _storeTitle.text = string.Format(Language.Instance.GetText("STRINGS.UI.FPS_BUYWEAPON.CSSTORETITLE"), _playerDataCurrent[index].name, "<color=#FDCE39FF>$" + _playerDataCurrent[index].money + "</color>",
            "<color=#E96667FF>$" + (_playerDataCurrent[index].money - _playerDataCurrent[index].currentMoney) + "</color>", "<color=#658E46FF>$" + _playerDataCurrent[index].currentMoney + "</color>");
    }

    public void SelectPlayer(int index)
    {
        _playerIndex = index;
        for (int i = 0; i < _players.Length; i++)
        {
            if (i == index)
                _players[i]._button.interactable = false;
            else
                _players[i]._button.interactable = true;
        }
        ShowStoreTitle(index);
        _storeScroll.ReloadView();
    }

    public void SelectWeaponInventory(int type)
    {
        _wepaonInventoryIndex = type;
        for (int i = 0; i < _weaponTypes.Length; i++)
        {
            if(i == type)
                _weaponTypes[i].interactable = false;
            else
                _weaponTypes[i].interactable = true;
        }

        WeaponType weaponType = (WeaponType)type;
        _weaponDataShow = new List<BuyWeaponItemData>();
        for (int i = 0; i < _weaponDataCurrent.Count; i++)
        {
            if(_weaponDataCurrent[i].type == weaponType && _weaponDataCurrent[i].weapon != EMWeapon.KevlarVest && _weaponDataCurrent[i].weapon != EMWeapon.KevlarVestHelmet)
            {
                _weaponDataShow.Add(_weaponDataCurrent[i]);
            }
        }

        _weaponInventoryScroll.Reload(_weaponDataShow.Count);
    }

    public void SelectStoreInventory(int type)
    {
        for (int i = 0; i < _storeTypes.Length; i++)
        {
            if (i == type)
                _storeTypes[i].interactable = false;
            else
                _storeTypes[i].interactable = true;
        }
        BuyWeaponType weaponType = (BuyWeaponType)type;
        _storeDataShow = new List<EMWeapon>();

        CSTeamSide side = CSGameManager.Instance._teams[0]._side;

        foreach (var w in CSWeapon.GetAllWeaponData())
        {
            if((w.Value.Side == side || w.Value.Side == CSTeamSide.ALL) && w.Value.type.ToString().Equals(weaponType.ToString()))
            {
                if(side == CSTeamSide.T && w.Value.name == EMWeapon.DefuseKit)
                {

                }
                else
                    _storeDataShow.Add(w.Value.name);
            }
        }

        _storeScroll.Reload(_storeDataShow.Count);
    }

    public void OnInventoryBtnClick()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        _inventoryBtn.interactable = false;
        _storeBtn.interactable = true;
        _inventoryPanel.SetActive(true);
        _storePanel.SetActive(false);
        SelectWeaponInventory(_wepaonInventoryIndex);
    }

    public void OnStoreBtnClick()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        _inventoryBtn.interactable = true;
        _storeBtn.interactable = false;
        _inventoryPanel.SetActive(false);
        _storePanel.SetActive(true);
        _storeScroll.ReloadView();
    }

    public void StartDrag(Sprite weapon, int sizeIndex)
    {
        _dragItem.StartDrag(weapon, sizeIndex);
    }

    public void EndDrag(EMWeapon weapon, DragType type, int param)
    {
        Vector3 dragPos = _dragItem.transform.position;
        float dis = float.MaxValue;
        int index = -1;

        if(type == DragType.Equipment && param >= 0)
        {
            if(dragPos.y <= 0)
            {
                UnEquipGear(weapon, param);
                _dragItem.EndDrag();
                return;
            }
        }

        for (int i = 0; i < _players.Length; i++)
        {
            float _dis = Vector3.Distance(dragPos, _players[i].transform.position);
            if (_dis < ActiveDistance && _dis < dis)
            {
                index = i;
            }
        }

        //装备到选手身上
        if(index >= 0)
        {
            if(type == DragType.Equipment && index == param)
            {
                //同一个人的装备栏拖动不再装备
            }
            else if(type == DragType.Store && index != _playerIndex && (weapon == EMWeapon.KevlarVest || weapon == EMWeapon.KevlarVestHelmet))
            {
                //护甲不能买给其他人
            }
            else
                EquipGear(index, weapon, type, param);
        }

        _dragItem.EndDrag();
    }

    bool OnWeaponScrollUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _weaponDataShow.Count)
            return false;

        item.GetComponent<CSUIBuyWeaponItem>().Show(_weaponDataShow[index], index);
        return true;
    }

    bool OnStoreScrollUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _storeDataShow.Count)
            return false;

        item.GetComponent<CSUIWeaponStoreItem>().Show(_storeDataShow[index]);
        return true;
    }

    public void Close()
    {
        foreach(var p in _playerDataCurrent)
        {
            if(p.primary == EMWeapon.NONE && p.secondary == EMWeapon.NONE)
            {
                if( CSGameManager.Instance._inGameMode)
                {
                    Debug.LogError(p.name + " doesn't have any weapons !");
                }
                else
                {
                    UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.fps_top, "", string.Format(Language.Instance.GetText("STRINGS.UI.FPS_BUYWEAPON.CSPLAYERHAVENOTWEAPON_0S"), p.name), UIDialogBtnStat.ok, new UIDialog.UIDialogCallBack(OnCloseCallback));
                }
                return;
            }
        }

        CloseHandle();
    }

    void CloseHandle()
    {
        gameObject.SetActive(false);
        CSUIFpsSimMain.Instance.UpdateCameraState();

        if (OnClose != null)
            OnClose();
    }

    public void PlayAudioEffect()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
    }

    void OnCloseCallback(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            CloseHandle();
        }
    }
}
