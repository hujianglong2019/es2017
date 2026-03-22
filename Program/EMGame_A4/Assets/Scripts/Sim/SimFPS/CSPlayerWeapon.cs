using UnityEngine;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;


public partial class CSPlayer
{
    private EMWeapon _primaryWeapon;
    public EMWeapon PrimaryWeapon
    {
        get
        {
            return _primaryWeapon;
        }
        set
        {
            _primaryWeapon = value;

            if(null != _weaponChange)
            {
                _weaponChange();
            }
        }
    }
    private EMWeapon _secondaryWeapon;
    public EMWeapon SecondaryWeapon
    {
        get
        {
            return _secondaryWeapon;
        }
        set
        {
            _secondaryWeapon = value;
            if (null != _weaponChange)
            {
                _weaponChange();
            }
        }
    }

    public EMWeapon CurrentUseWeapon
    {
        get
        {
            if(PrimaryWeapon!= EMWeapon.NONE)
            {
                return PrimaryWeapon;
            }
            else if(SecondaryWeapon != EMWeapon.NONE)
            {
                return SecondaryWeapon;
            }
            return EMWeapon.NONE;
        }

    }

    public Dictionary<EMWeapon, int> _gearAndGrenade;

    public void AddWeaponItem(EMWeapon item, int count)
    {
        if (_gearAndGrenade.ContainsKey(item))
        {
            _gearAndGrenade[item]++;
        }
        else
        {
            _gearAndGrenade.Add(item, 1);
        }

        if(item == EMWeapon.KevlarVest || item == EMWeapon.KevlarVestHelmet)
        {
            this.ResetArmor();
        }

        if (null != _itemChange)
        {
            _itemChange();
        }
    }

    public float AllWeaponCost()
    {
        float allCost = 0;
        if(PrimaryWeapon!= EMWeapon.NONE)
        {
            CSWeapon.CSWeaponData weaponData = CSWeapon.GetWeaponData(PrimaryWeapon);
            allCost += weaponData.Price;
        }

        if (SecondaryWeapon != EMWeapon.NONE)
        {
            CSWeapon.CSWeaponData weaponData = CSWeapon.GetWeaponData(SecondaryWeapon);
            allCost += weaponData.Price;
        }

        foreach(var item in _gearAndGrenade)
        {
            CSWeapon.CSWeaponData weaponData = CSWeapon.GetWeaponData(item.Key);
            allCost += weaponData.Price*item.Value;
        }

        return allCost;
    }

    void ResetArmor()
    {
        _playerGameStat.armor = CSGameCfg._baseArmor;
        if (null != _armorChangeEvent)
        {
            _armorChangeEvent();
        }
    }

    public void RemoveKevlarVest()
    {
        RemoveWeaponItem(EMWeapon.KevlarVestHelmet);
        RemoveWeaponItem(EMWeapon.KevlarVest);
    }

    public bool RemoveWeaponItem(EMWeapon grenade)
    {
        if (_gearAndGrenade.ContainsKey(grenade) && _gearAndGrenade[grenade] > 0)
        {
            _gearAndGrenade[grenade]--;
            if (null != _itemChange)
            {
                _itemChange();
            }
            return true;
        }
        return false;
    }

    public void GameInitWeapon()
    {
        PrimaryWeapon = EMWeapon.NONE;
        SecondaryWeapon = EMWeapon.NONE;

        ResetDefaultPistol();

        _gearAndGrenade = new Dictionary<EMWeapon, int>();
        if (null != _itemChange)
        {
            _itemChange();
        }
    }

    public void RoundInitWeapon()
    {
        _buyOrder = new List<WeaponOrder>();
        this._playerGameStat.spendMoney = 0;

        if (SecondaryWeapon == EMWeapon.NONE)
            ResetDefaultPistol();

        switch (this._team._roundEcoType)
        {
            case CSRoundEcoType.eco:
                GetEcoBuyOrderDefault(this._team._side, this.IngamePosition);
                break;
            case CSRoundEcoType.pistol:
                GetPistolOrderDefault(this._team._side, this.IngamePosition);
                break;
            case CSRoundEcoType.halfForceBuy:
                GetHalfForceBuyOrderDefault(this._team._side, this.IngamePosition);
                break;
            case CSRoundEcoType.forceBuy:
                GetForceBuyOrderDefault(this._team._side, this.IngamePosition);
                break;
            case CSRoundEcoType.fullBuy:
                GetFullBuyOrderDefault(this._team._side, this.IngamePosition);
                break;
        }
    }


    /// <summary>
    /// 主武器掉落到地上
    /// </summary>
    public void DropPrimaryWeapon()
    {
        if (PrimaryWeapon != EMWeapon.NONE) 
            this._game._map._mapTiles[(int)this._position.x, (int)this._position.y].AddWeapon(PrimaryWeapon);

        PrimaryWeapon = EMWeapon.NONE;
    }

    /// <summary>
    /// 副武器掉落到地上
    /// </summary>
    public void DropSecondaryWeapon()
    {
        if(SecondaryWeapon != EMWeapon.NONE)
            this._game._map._mapTiles[(int)this._position.x, (int)this._position.y].AddWeapon(SecondaryWeapon);

        SecondaryWeapon = EMWeapon.NONE;
    }

    /// <summary>
    /// 重置默认武器
    /// </summary>
    public void ResetDefaultPistol()
    {
        if (this._team._side == CSTeamSide.T)
            SecondaryWeapon = EMWeapon.Glock18;
        else
            SecondaryWeapon = EMWeapon.USP;
    }

    /// <summary>
    /// 掉落所有武器
    /// </summary>
    public void DropAllWeapon()
    {
        DropPrimaryWeapon();
        DropSecondaryWeapon();
        _gearAndGrenade = new Dictionary<EMWeapon, int>();
    }


    public bool HaveDefuseKit()
    {
        if (_gearAndGrenade.ContainsKey(EMWeapon.DefuseKit))
        {
            return true;
        }
        return false;
    }

    public bool HaveKevlarVest()
    {
        if (_gearAndGrenade.ContainsKey(EMWeapon.KevlarVest) && _gearAndGrenade[EMWeapon.KevlarVest] > 0)
        {
            return true;
        }

        if (_gearAndGrenade.ContainsKey(EMWeapon.KevlarVestHelmet) && _gearAndGrenade[EMWeapon.KevlarVestHelmet] > 0)
        {
            return true;
        }

        return false;
    }

    public bool HaveKevlarVestHelmet()
    {
        return _gearAndGrenade.ContainsKey(EMWeapon.KevlarVestHelmet) && _gearAndGrenade[EMWeapon.KevlarVestHelmet] > 0;
    }


    #region Buy List

    public enum WeaponOrder
    {
        Primary,
        Secondary,
        KevlarVest,
        KevlarVestHelmet,
        DefuseKit,
        Grenade,
        Upgrade,
    }

    public List<EMWeapon> PrimaryWeaponOrder;
    public List<EMWeapon> SecondaryWeaponOrder;
    public List<EMWeapon> GrenadeOrder;

    private List<WeaponOrder> _buyOrder;


    /// <summary>
    /// 买武器
    /// </summary>
    /// <returns></returns>
    public bool BuyAllWeapon()
    {
        List<CSPlayer.WeaponOrder> order = _buyOrder;
        for (int i = 0; i < order.Count; i++)
        {
            PickWeapon(order[i]);
        }

        //记录花费
        _playerStatistics._allSpend += _playerGameStat.spendMoney;
        return true;
    }

    /// <summary>
    /// 选武器
    /// </summary>
    /// <param name="order"></param>
    public void PickWeapon(WeaponOrder order)
    {
        switch (order)
        {
            case WeaponOrder.DefuseKit:
                if (!_gearAndGrenade.ContainsKey(EMWeapon.DefuseKit))
                    BuyWeapon(EMWeapon.DefuseKit);
                break;
            case WeaponOrder.KevlarVest:
                if (NeedToBuyKevlarVest())
                    BuyWeapon(EMWeapon.KevlarVest);
                break;
            case WeaponOrder.KevlarVestHelmet:
                if (NeedToBuyKevlarVestHelmet())
                    BuyWeapon(EMWeapon.KevlarVestHelmet);
                break;
            case WeaponOrder.Upgrade:
                switch (this.IngamePosition)
                {
                    case EMGamePositionFPS.Sniper:
                        if (PrimaryWeapon == EMWeapon.AWP)
                            break;
                        if (BuyWeapon(EMWeapon.AWP))
                            break;
                        break;
                    default:
                        if (PrimaryWeapon == EMWeapon.AWP || PrimaryWeapon == EMWeapon.AK47 || PrimaryWeapon == EMWeapon.M4A1)
                            break;
                        if (this._team._side == CSTeamSide.CT)
                        {
                            if (BuyWeapon(EMWeapon.M4A1))
                                break;
                        }
                        else
                        {
                            if (BuyWeapon(EMWeapon.AK47))
                                break;
                        }
                        break;
                }
                break;
            case WeaponOrder.Grenade:
                for (int j = 0; j < GrenadeOrder.Count; j++)
                {
                    //闪光弹可以买俩
                    if (!_gearAndGrenade.ContainsKey(GrenadeOrder[j]) || _gearAndGrenade[GrenadeOrder[j]] == 0 || (GrenadeOrder[j] == EMWeapon.Flashbang && _gearAndGrenade[GrenadeOrder[j]] == 1))
                        BuyWeapon(GrenadeOrder[j]);
                }
                break;
            case WeaponOrder.Primary:
                if (PrimaryWeapon != EMWeapon.NONE) //手里已有主武器 优先起全道具 不优先升级
                {
                    break;
                }
                for (int j = 0; j < PrimaryWeaponOrder.Count; j++)
                {
                    if (PrimaryWeapon == PrimaryWeaponOrder[j])//最优主武器已经有了
                        break;
                    if (BuyWeapon(PrimaryWeaponOrder[j]))
                        break;
                }

                break;

            case WeaponOrder.Secondary:

                for (int j = 0; j < SecondaryWeaponOrder.Count; j++)
                {
                    if (SecondaryWeapon == SecondaryWeaponOrder[j])//最优副武器已经有了
                        break;

                    if (BuyWeapon(SecondaryWeaponOrder[j]))
                        break;
                }
                break;
        }
    }

    /// <summary>
    /// 购买武器
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    public bool BuyWeapon(EMWeapon name)
    {
        if (null == CSWeapon.GetWeaponData(name))
        {
            DebugManager.DebugError("CSWeapon not have this weapon data:" + name.ToString());
            return false;
        }

        CSWeapon.CSWeaponData weaponData = CSWeapon.GetWeaponData(name);

        if (weaponData.Side != CSTeamSide.ALL && weaponData.Side != this._team._side)
            return false;

        int cost = weaponData.Price;

        //买大甲的话，看有没有买小甲
        if (name == EMWeapon.KevlarVestHelmet)
        {
            if (_gearAndGrenade.ContainsKey(EMWeapon.KevlarVest))
            {
                cost -= CSWeapon.GetWeaponData(EMWeapon.KevlarVestHelmet).Price - CSWeapon.GetWeaponData(EMWeapon.KevlarVest).Price;
                _gearAndGrenade.Remove(EMWeapon.KevlarVest);
                if (null != _itemChange)
                {
                    _itemChange();
                }
            }
        }

        if (this.GetCanUseMoney() > cost)
        {
            if (weaponData.type == EMWeaponType.Pistol)
            {
                SecondaryWeapon = weaponData.name;
            }
            else if (weaponData.type == EMWeaponType.Item || weaponData.type == EMWeaponType.Grenade)
            {
                AddWeaponItem(weaponData.name, 1);
            }
            else
            {
                DropPrimaryWeapon();
                PrimaryWeapon = weaponData.name;
            }

            this._playerGameStat.money -= cost;
            this._playerGameStat.spendMoney += cost;

            if (CSGameManager.Instance._roundTickTime == CSGameManager._roundTickTimeDefault)
            {
                EMWeaponType type = weaponData.type;
                if (type == EMWeaponType.Sniper)
                {
                    CSGameManager.Instance.PlaySound(CSGameManager.CSSoundType.Reload1, null);
                }

                else if (type == EMWeaponType.Rifle || type == EMWeaponType.SMG)
                {
                    CSGameManager.Instance.PlaySound(CSGameManager.CSSoundType.Reload2, null);
                }

                else if (type == EMWeaponType.Pistol)
                {
                    CSGameManager.Instance.PlaySound(CSGameManager.CSSoundType.Reload3, null);
                }
            }

            return true;
        }

        return false;
    }

    /// <summary>
    /// 是否需要重新购买小甲
    /// </summary>
    /// <returns></returns>
    public bool NeedToBuyKevlarVest()
    {
        if ((HaveKevlarVest() || HaveKevlarVestHelmet()) && this._playerGameStat.armor >= 50)
            return false;
        return true;
    }

    /// <summary>
    /// 是否需要重新购买大甲
    /// </summary>
    /// <returns></returns>
    public bool NeedToBuyKevlarVestHelmet()
    {
        if (HaveKevlarVestHelmet() && this._playerGameStat.armor >= 50)
            return false;
        return true;
    }

    /// <summary>
    /// 手枪局 购买优先级
    /// </summary>
    /// <param name="side"></param>
    /// <param name="position"></param>
    /// <returns></returns>
    List<WeaponOrder> GetPistolOrderDefault(CSTeamSide side, EMGamePositionFPS position)
    {
        if(position == EMGamePositionFPS.Support)
        {
            ///Support
            //CT 必出拆弹（400），概率派手枪P250（300），概率出闪（200），概率出烟（300）
            if (side == CSTeamSide.CT)
            {
                _buyOrder.Add(WeaponOrder.DefuseKit);
                float random = Utility.Random(this._game._random,0f, 1f);
                if(random < 0.6f)
                {
                    _buyOrder.Add(WeaponOrder.Grenade);
                    GrenadeOrder = new List<EMWeapon>();
                    GrenadeOrder.Add(EMWeapon.Flashbang);
                    GrenadeOrder.Add(EMWeapon.Flashbang);
                }
                else
                {
                    _buyOrder.Add(WeaponOrder.Grenade);
                    GrenadeOrder = new List<EMWeapon>();
                    GrenadeOrder.Add(EMWeapon.SmokeGrenade);
                }
            }
            //T 大概率出投掷物（闪200，烟300）大概率派手枪（300-700）
            else
            {
                float random = Utility.Random(this._game._random,0f, 1f);

                _buyOrder.Add(WeaponOrder.Grenade);
                DefaultGeneradeOrder(position);
            }
        }
        else
        {
            //极大概率出半甲（650）/**[，小概率出诱雷（暂无），较小概率出其他手枪（300 - 700）,较小概率出投掷物（闪200，烟300）]**/，极小概率裸装出门。
            float random = Utility.Random(this._game._random,0f, 1f);
            if(random < 0.99f) //极大概率出半甲
            {
                _buyOrder.Add(WeaponOrder.KevlarVest);
            }
        }

        return _buyOrder;
    }

    /// <summary>
    /// 经济局 购买优先级
    /// </summary>
    /// <param name="side"></param>
    /// <param name="position"></param>
    /// <returns></returns>
    List<WeaponOrder> GetEcoBuyOrderDefault(CSTeamSide side, EMGamePositionFPS position)
    {
        int avaliableMoney = this.GetCanUseMoney();

        if (avaliableMoney >= 300) //jl.hu 关闭下局保底收益足够全起，则视可用部分经济选择性强起
        {
            //if (avaliableMoney >= this._team._pistolAverageMoney[(int)this._team._side]) //检查是否购买步枪
            //{
            //    _buyOrder.Add(WeaponOrder.Primary);
            //    DefaultRifleOrder(side, position);
            //}
            //else
            {
                _buyOrder.Add(WeaponOrder.Secondary);
                DefaultPistolOrder(side);
            }
            _buyOrder.Add(WeaponOrder.KevlarVest);
            _buyOrder.Add(WeaponOrder.Grenade);
            DefaultGeneradeOrder(position);
        }

        return _buyOrder;
    }

    /// <summary>
    /// 半强起 购买优先级
    /// </summary>
    /// <param name="side"></param>
    /// <param name="position"></param>
    /// <returns></returns>
    List<WeaponOrder> GetHalfForceBuyOrderDefault(CSTeamSide side, EMGamePositionFPS position)
    {
        float random1 = Utility.Random(this._game._random,0f, 1f);
        if(random1 < 0.6f) //概率出手枪
        {
            _buyOrder.Add(WeaponOrder.Secondary);
            DefaultPistolOrder(side);
        }

        float random2 = Utility.Random(this._game._random,0f, 1f);
        if(random2 < 0.6f) //概率出半甲
        {
            _buyOrder.Add(WeaponOrder.KevlarVest);
        }
        else if(random2 < 0.3f) //概率出全甲
        {
            _buyOrder.Add(WeaponOrder.KevlarVestHelmet);
            _buyOrder.Add(WeaponOrder.KevlarVest);
        }

        float random3 = Utility.Random(this._game._random,0f, 1f);
        if(random3 < 0.3f) //小概率出投掷
        {
            _buyOrder.Add(WeaponOrder.Grenade);
            DefaultGeneradeOrder(position);
        }

        return _buyOrder;
    }

    /// <summary>
    /// 钢枪局 购买优先级
    /// </summary>
    /// <param name="side"></param>
    /// <param name="position"></param>
    /// <returns></returns>
    List<WeaponOrder> GetForceBuyOrderDefault(CSTeamSide side, EMGamePositionFPS position)
    {
        if (this._playerGameStat.money >= this._team._pistolAverageMoney[(int)this._team._side])
        {
            _buyOrder.Add(WeaponOrder.Primary);
            DefaultRifleOrder(side, position);
        }
        else
        {
            _buyOrder.Add(WeaponOrder.Secondary);
            DefaultPistolOrder(side);
        }

        _buyOrder.Add(WeaponOrder.KevlarVest);
        if (side == CSTeamSide.CT)
            _buyOrder.Add(WeaponOrder.DefuseKit);

        _buyOrder.Add(WeaponOrder.Grenade);
        DefaultGeneradeOrder(position);

        return _buyOrder;
    }

    /// <summary>
    /// 长枪局 购买优先级
    /// </summary>
    /// <param name="side"></param>
    /// <param name="position"></param>
    /// <returns></returns>
    List<WeaponOrder> GetFullBuyOrderDefault(CSTeamSide side, EMGamePositionFPS position)
    {
        _buyOrder.Add(WeaponOrder.Primary);
        DefaultRifleOrder(side, position);

        _buyOrder.Add(WeaponOrder.KevlarVestHelmet);
        _buyOrder.Add(WeaponOrder.KevlarVest);

        if (side == CSTeamSide.CT && position == EMGamePositionFPS.Support)
            _buyOrder.Add(WeaponOrder.DefuseKit);

        _buyOrder.Add(WeaponOrder.Grenade);
        DefaultGeneradeOrder(position);

        _buyOrder.Add(WeaponOrder.Upgrade);

        if (side == CSTeamSide.CT && position != EMGamePositionFPS.Support)
            _buyOrder.Add(WeaponOrder.DefuseKit);

        return _buyOrder;
    }

    
    /// <summary>
    /// 手枪 购买优先级
    /// </summary>
    /// <param name="side"></param>
    void DefaultPistolOrder(CSTeamSide side)
    {
        SecondaryWeaponOrder = new List<EMWeapon>();

        //考虑手枪风格
        if(this._goodAtPistol != EMWeapon.NONE)
        {
            SecondaryWeaponOrder.Add(this._goodAtPistol);
        }

        SecondaryWeaponOrder.Add(EMWeapon.DesertEagle);
        if(side == CSTeamSide.T)
        {
            SecondaryWeaponOrder.Add(EMWeapon.Tec9);
        }
        else
        {
            SecondaryWeaponOrder.Add(EMWeapon.FN57);
        }

        SecondaryWeaponOrder.Add(EMWeapon.P250);
        if (side == CSTeamSide.T)
        {
            SecondaryWeaponOrder.Add(EMWeapon.Glock18);
        }
        else
        {
            SecondaryWeaponOrder.Add(EMWeapon.USP);
        }
    }

    /// <summary>
    /// 步枪 购买优先级
    /// </summary>
    /// <param name="side"></param>
    /// <param name="position"></param>
    void DefaultRifleOrder(CSTeamSide side, EMGamePositionFPS position)
    {
        PrimaryWeaponOrder = new List<EMWeapon>();
        if (position == EMGamePositionFPS.Sniper)
        {
            PrimaryWeaponOrder.Add(EMWeapon.AWP);
            PrimaryWeaponOrder.Add(EMWeapon.SSG);
        }
        else
        {
            if (side == CSTeamSide.CT)
            {
                PrimaryWeaponOrder.Add(EMWeapon.M4A1);
                PrimaryWeaponOrder.Add(EMWeapon.FAMAS);
            }
            else
            {
                PrimaryWeaponOrder.Add(EMWeapon.AK47);
                PrimaryWeaponOrder.Add(EMWeapon.GALILAR);
            }
            PrimaryWeaponOrder.Add(EMWeapon.UMP);
            if (side == CSTeamSide.T)
                PrimaryWeaponOrder.Add(EMWeapon.Mac10);
        }
    }

    /// <summary>
    /// 道具 购买优先级
    /// </summary>
    /// <param name="position"></param>
    void DefaultGeneradeOrder(EMGamePositionFPS position)
    {
        GrenadeOrder = new List<EMWeapon>();
        GrenadeOrder.Add(EMWeapon.Flashbang);
        if (position == EMGamePositionFPS.Support)
        {
            GrenadeOrder.Add(EMWeapon.SmokeGrenade);
            GrenadeOrder.Add(EMWeapon.Flashbang);
            GrenadeOrder.Add(EMWeapon.HighExplosiveGrenade);
        }
        else
        {
            GrenadeOrder.Add(EMWeapon.HighExplosiveGrenade);
            GrenadeOrder.Add(EMWeapon.SmokeGrenade);
            GrenadeOrder.Add(EMWeapon.Flashbang);
        }
    }


    #endregion

    #region 自动发枪

    /// <summary>
    /// 购买枪 发给对方
    /// </summary>
    /// <param name="target"></param>
    /// <param name="weapon"></param>
    public void BuyAndGiveGun(CSPlayer target, EMWeapon weapon)
    {
        if (BuyWeapon(weapon))
        {
            CSWeapon.CSWeaponData data = CSWeapon.GetWeaponData(weapon);
            if (data.type == EMWeaponType.Pistol)
            {
                target.SecondaryWeapon = weapon;
                if (this._team._side == CSTeamSide.CT)
                    SecondaryWeapon = EMWeapon.USP;
                else
                    SecondaryWeapon = EMWeapon.Glock18;
                CSGameManager.Instance.RecordGiveGun(this._team._index, this._index, target._index, data.name.ToString());
            }
        }
    }

    /// <summary>
    /// 把自己的主武器 给对方
    /// </summary>
    /// <param name="target"></param>
    public void GivePrimaryGun(CSPlayer target)
    {
        if (PrimaryWeapon != EMWeapon.NONE)
        {
            if (target.PrimaryWeapon == EMWeapon.NONE)
            {
                CSGameManager.Instance.RecordGiveGun(this._team._index, this._index, target._index, PrimaryWeapon.ToString());
                target.PrimaryWeapon = PrimaryWeapon;
                PrimaryWeapon = EMWeapon.NONE;
            }
            else
            {
                CSGameManager.Instance.RecordGiveGun(this._team._index, this._index, target._index, PrimaryWeapon.ToString());
                EMWeapon weapon = target.PrimaryWeapon;
                target.PrimaryWeapon = PrimaryWeapon;
                PrimaryWeapon = weapon;
                CSGameManager.Instance.RecordGiveGun(this._team._index, target._index, this._index, PrimaryWeapon.ToString());
            }
        }
    }

    /// <summary>
    /// 是否买得起
    /// </summary>
    /// <param name="weapon"></param>
    /// <returns></returns>
    bool CheckCanBuy(EMWeapon weapon)
    {
        CSWeapon.CSWeaponData data = CSWeapon.GetWeaponData(weapon);
        if (this._playerGameStat.money >= data.Price)
        {
            return true;
        }
        return false;
    }

    /// <summary>
    /// 检查步枪是否买得起给自己或队友
    /// </summary>
    /// <returns></returns>
    public EMWeapon CheckForRefile()
    {
        DefaultRifleOrder(this._team._side, this.IngamePosition);

        for (int i = 0; i < PrimaryWeaponOrder.Count; i++)
        {
            if (CheckCanBuy(PrimaryWeaponOrder[i]))
                return PrimaryWeaponOrder[i];
        }

        return EMWeapon.NONE;
    }

    /// <summary>
    /// 检查手枪是否买得起给自己或队友
    /// </summary>
    /// <returns></returns>
    public EMWeapon CheckForPistol()
    {
        DefaultPistolOrder(this._team._side);

        for (int i = 0; i < SecondaryWeaponOrder.Count; i++)
        {
            if (CheckCanBuy(SecondaryWeaponOrder[i]))
                return SecondaryWeaponOrder[i];
        }

        return EMWeapon.NONE;
    }

    /// <summary>
    /// 是否需要更好的手枪 无用暂时
    /// </summary>
    /// <returns></returns>
    public bool NeedBetterPistol()
    {
        return SecondaryWeapon == EMWeapon.NONE || SecondaryWeapon == EMWeapon.USP || SecondaryWeapon == EMWeapon.Glock18;
    }

    #endregion

    #region 玩家自定义 购枪 发枪

    public void ClearAllButArmor()
    {
        PrimaryWeapon = EMWeapon.NONE;
        SecondaryWeapon = EMWeapon.NONE;

        List<EMWeapon> gears = new List<EMWeapon>();
        foreach (var item in _gearAndGrenade)
        {
            if(item.Key != EMWeapon.KevlarVest && item.Key != EMWeapon.KevlarVestHelmet)
            {
                gears.Add(item.Key);
            }
        }
        for (int i = 0; i < gears.Count; i++)
        {
            _gearAndGrenade[gears[i]] = 0;
        }
    }

    public void RefreshItemShow()
    {
        if (null != _itemChange)
            _itemChange();
    }

    /// <summary>
    /// 强制分配 不考虑武器的替换和掉落 仅适用于custom买枪情况
    /// </summary>
    /// <param name="target"></param>
    /// <param name="weapon"></param>
    public void CustomGive(CSPlayer target, EMWeapon weapon)
    {
        if (CSWeapon.IsPrimary(weapon))
        {
            //PrimaryWeapon = EMWeapon.NONE;
            target.PrimaryWeapon = weapon;
        }
        else if (CSWeapon.IsPositol(weapon))
        {
            //SecondaryWeapon = EMWeapon.NONE;
            target.SecondaryWeapon = weapon;
        }
        else
        {
            //int count = 0;
            //if (_gearAndGrenade.TryGetValue(weapon, out count) && count > 0)
            //{
            //    _gearAndGrenade[weapon]--;

                target.AddWeaponItem(weapon, 1);
            //}
            //if (null != _itemChange)
            //    _itemChange();
        }
        if(target._index != this._index)
            CSGameManager.Instance.RecordGiveGun(this._team._index, this._index, target._index, weapon.ToString());
    }

    /// <summary>
    /// 强制丢弃 不考虑武器的替换和掉落 仅适用于custom买枪情况
    /// </summary>
    /// <param name="weapon"></param>
    public void CustomDrop(EMWeapon weapon)
    {
        if (PrimaryWeapon == weapon)
        {
            PrimaryWeapon = EMWeapon.NONE;
        }
        else if (SecondaryWeapon == weapon)
        {
            SecondaryWeapon = EMWeapon.NONE;
        }
        else
        {
            int count = 0;
            if (_gearAndGrenade.TryGetValue(weapon, out count) && count > 0)
            {
                _gearAndGrenade[weapon]--;
            }
            if (null != _itemChange)
                _itemChange();
        }
    }

    /// <summary>
    /// 强制获取 仅适用于custom买枪情况
    /// </summary>
    /// <param name="weapon"></param>
    public void CustomGet(EMWeapon weapon, CSPlayer from)
    {
        CSWeapon.CSWeaponData data = CSWeapon.GetWeaponData(weapon);
        switch(data.type)
        {
            case EMWeaponType.Pistol:
                SecondaryWeapon = weapon;
                break;
            case EMWeaponType.Item:
            case EMWeaponType.Grenade:
                AddWeaponItem(weapon, 1);
                break;
            default:
                PrimaryWeapon = weapon;
                break;
        }
        if(from._index != this._index)
            CSGameManager.Instance.RecordGiveGun(this._team._index, this._index, from._index, weapon.ToString());
    }
    #endregion
}

