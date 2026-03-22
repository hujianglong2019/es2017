using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public enum MobaCoreTowerType
{
    OuterTowerTop,
    OuterTowerMid,
    OuterTowerBot,

    InnerTowerTop,
    InnerTowerMid,
    InnerTowerBot,

    InhibTowerTop,
    InhibTowerMid,
    InhibTowerBot,

    Nexus,
    Any,
}

public enum MobaCoreLane
{
    TopLane,
    MidLane,
    BotLane,
    Base,
    None
}

public class CfgMobaCoreTower
{
    public MobaCoreTowerType id;
    public MobaCoreLane      lane;
    public int               posX1;
    public int               posY1;
    public int               posX2;
    public int               posY2;
    public float             baseHp;
    public float             atk;
    public float             gold;
    public float             teamGold;
    public float             exp;
    public float             teamExp;

    public CfgMobaCoreTower(MobaCoreTowerType type)
    {
        id = type;
        switch (id)
        {
            case MobaCoreTowerType.OuterTowerTop:
                OuterTowerTop();
                break;
            case MobaCoreTowerType.OuterTowerMid:
                OuterTowerMid();
                break;
            case MobaCoreTowerType.OuterTowerBot:
                OuterTowerBot();
                break;
            case MobaCoreTowerType.InnerTowerTop:
                InnerTowerTop();
                break;
            case MobaCoreTowerType.InnerTowerMid:
                InnerTowerMid();
                break;
            case MobaCoreTowerType.InnerTowerBot:
                InnerTowerBot();
                break;
            case MobaCoreTowerType.InhibTowerTop:
                InhibTowerTop();
                break;
            case MobaCoreTowerType.InhibTowerMid:
                InhibTowerMid();
                break;
            case MobaCoreTowerType.InhibTowerBot:
                InhibTowerBot();
                break;
            case MobaCoreTowerType.Nexus:
                Nexus();
                break;
        }
    }

    void OuterTowerTop()
    {
        lane = MobaCoreLane.TopLane;
        posX1 = 1;
        posY1 = 12;
        posX2 = 5;
        posY2 = 16;
        baseHp = 3500;
        atk = 185;
        gold = 250;
        teamGold = 100;
        exp = 0;
        teamExp = 0;
    }

    void OuterTowerMid()
    {
        lane = MobaCoreLane.MidLane;
        posX1 = 7;
        posY1 = 7;
        posX2 = 10;
        posY2 = 10;
        baseHp = 3500;
        atk = 185;
        gold = 250;
        teamGold = 100;
        exp = 0;
        teamExp = 0;
    }

    void OuterTowerBot()
    {
        lane = MobaCoreLane.BotLane;
        posX1 = 12;
        posY1 = 1;
        posX2 = 16;
        posY2 = 5;
        baseHp = 3500;
        atk = 185;
        gold = 250;
        teamGold = 100;
        exp = 0;
        teamExp = 0;
    }

    void InnerTowerTop()
    {
        lane = MobaCoreLane.TopLane;
        posX1 = 1;
        posY1 = 8;
        posX2 = 9;
        posY2 = 16;
        baseHp = 3300;
        atk = 205;
        gold = 175;
        teamGold = 125;
        exp = 0;
        teamExp = 0;
    }

    void InnerTowerMid()
    {
        lane = MobaCoreLane.MidLane;
        posX1 = 5;
        posY1 = 5;
        posX2 = 12;
        posY2 = 12;
        baseHp = 3300;
        atk = 205;
        gold = 175;
        teamGold = 125;
        exp = 0;
        teamExp = 0;
    }

    void InnerTowerBot()
    {
        lane = MobaCoreLane.BotLane;
        posX1 = 8;
        posY1 = 1;
        posX2 = 16;
        posY2 = 9;
        baseHp = 3300;
        atk = 205;
        gold = 175;
        teamGold = 125;
        exp = 0;
        teamExp = 0;
    }

    void InhibTowerTop()
    {
        lane = MobaCoreLane.TopLane;
        posX1 = 1;
        posY1 = 4;
        posX2 = 13;
        posY2 = 16;
        baseHp = 3300;
        atk = 205;
        gold = 50;
        teamGold = 150;
        exp = 0;
        teamExp = 100;
    }

    void InhibTowerMid()
    {
        lane = MobaCoreLane.MidLane;
        posX1 = 3;
        posY1 = 3;
        posX2 = 14;
        posY2 = 14;
        baseHp = 3300;
        atk = 205;
        gold = 50;
        teamGold = 150;
        exp = 0;
        teamExp = 100;
    }

    void InhibTowerBot()
    {
        lane = MobaCoreLane.BotLane;
        posX1 = 4;
        posY1 = 1;
        posX2 = 16;
        posY2 = 13;
        baseHp = 3300;
        atk = 205;
        gold = 50;
        teamGold = 150;
        exp = 0;
        teamExp = 100;
    }

    void Nexus()
    {
        lane = MobaCoreLane.Base;
        posX1 = 1;
        posY1 = 1;
        posX2 = 16;
        posY2 = 16;
        baseHp = 5500;
        atk = 0;
        gold = 0;
        teamGold = 50;
        exp = 0;
        teamExp = 0;
    }

}

public class MobaCoreTower : MobaCoreActor
{
    public static Dictionary<MobaCoreTowerType, CfgMobaCoreTower> sCfgMobaCoreTower;
    static MobaCoreTower()
    {
        sCfgMobaCoreTower = new Dictionary<MobaCoreTowerType, CfgMobaCoreTower>();
        foreach (var i in Enum.GetValues(typeof(MobaCoreTowerType)))
        {
            sCfgMobaCoreTower.Add((MobaCoreTowerType)i, new CfgMobaCoreTower((MobaCoreTowerType)i));
        }
    }

    public MobaCoreTowerType _towType;
    public MobaCoreLane _lane;

    /// <summary>
    /// 所在Game
    /// </summary>
    private MobaCoreGame _game;

    /// <summary>
    /// 最后攻击者
    /// </summary>
    public MobaCorePlayer _lastAttacker;

    /// <summary>
    /// 初始化数据
    /// </summary>
    public void Init(MobaCoreGame game,int side, MobaCoreTowerType type)
    {
        this._lastAttacker = null;
        this._game = game;
        this._towType = type;
        this._lane = GetTowerLane(this._towType);
        this._side = side;
        this._hp = sCfgMobaCoreTower[_towType].baseHp;
        this._atk = sCfgMobaCoreTower[_towType].atk;

        if(side == 0)
        {
            this._posX = sCfgMobaCoreTower[_towType].posX1;
            this._posY = sCfgMobaCoreTower[_towType].posY1;
        }
        else
        {
            this._posX = sCfgMobaCoreTower[_towType].posX2;
            this._posY = sCfgMobaCoreTower[_towType].posY2;
        }

        ResetHp();
    }

    /// <summary>
    /// 更新战斗
    /// </summary>
    public void Tick(int tickCount)
    {
        if (IsDead())
            return;

        //List<MobaCorePlayer> allies =   _game._map.GetAroundPlayers(this.Position, 0, this._side);
        List<MobaCorePlayer> enemys = _game._map.GetAroundPlayers(this.Position, 0, this._sideD);

        //if(allies.Count>0 && enemys.Count > 0)
        if (enemys.Count > 0)
        {
            foreach(var e in  enemys)
            {
                if(e.mobaEvent == null)
                    e.Damage(this,this.GetATK() / enemys.Count / 5);
            }
        }

        MobaCoreCreepWave creepWave = _game._map._creepManager.FindCreepWaveToAttack(this._sideD, _lane, this.Position, 0);
        if (creepWave != null)
        {
            creepWave.Damage(this, this.GetATK());
        }
    }


    public override float Damage(MobaCoreActor attackActor, float damage)
    {
        if(attackActor is MobaCorePlayer)
            _lastAttacker = attackActor as MobaCorePlayer;

        //有团战时塔会锁血
        if(damage >= _currentHp && _game._teams[_side].InEvent() == MobaEventController.EventType.Combat)
        {
            damage = _currentHp - 1;
        }
        //水晶周围有己方英雄时会锁血
        if(_towType == MobaCoreTowerType.Nexus)
        {
            if (_game._map.GetAroundPlayers(Position, 0, _side).Count > 0)
                return 0;
        }

        base.Damage(attackActor, damage);

        if(IsDead())
        {
            _game._map.UpdateAStarMap();

            if(null != MobaGame.Instance.EventController)
                MobaGame.Instance.EventController.OnTowerDestory(this);

            _game._teams[attackActor._side]._statistics._towers += 1;

            if(attackActor is MobaCorePlayer)
            {
                MobaCorePlayer player = attackActor as MobaCorePlayer;
                player.AddGoldHave(GetMoney());
                player.AddExprience(GetExp());
                foreach (var p in _game._teams[player._side]._players)
                {
                    player.AddGoldHave(GetTeamMoney());
                    player.AddExprience(GetTeamExp());
                }
            }
        }

        return damage;
    }

    public float GetMoney()
    {
        return sCfgMobaCoreTower[this._towType].gold;
    }

    public float GetExp()
    {
        return sCfgMobaCoreTower[this._towType].exp;
    }

    public float GetTeamMoney()
    {
        return sCfgMobaCoreTower[this._towType].teamGold;
    }

    public float GetTeamExp()
    {
        return sCfgMobaCoreTower[this._towType].teamExp;
    }

    /// <summary>
    /// 获取距离塔一定距离的点（不过河道）
    /// </summary>
    /// <returns></returns>
    public Vector2 GetDistanceFromTowerAtLane(int distance)
    {
        Vector2 pos = Position;
        switch(_towType)
        {
            case MobaCoreTowerType.OuterTowerTop:
            case MobaCoreTowerType.InnerTowerTop:
            case MobaCoreTowerType.InhibTowerTop:
                if(_side == 0)
                {
                    pos.y += distance;
                    if (pos.y > 12) pos.y = 12;
                }
                else
                {
                    pos.x -= distance;
                    if (pos.x < 5) pos.x = 5;
                }
                break;
            case MobaCoreTowerType.OuterTowerMid:
            case MobaCoreTowerType.InnerTowerMid:
            case MobaCoreTowerType.InhibTowerMid:
                if (_side == 0)
                {
                    pos.y += distance;
                    if (pos.y > 8) pos.y = 8;
                    pos.x = pos.y;
                }
                else
                {
                    pos.x -= distance;
                    if (pos.x < 9) pos.x = 9;
                    pos.y = pos.x;
                }
                break;
            case MobaCoreTowerType.OuterTowerBot:
            case MobaCoreTowerType.InnerTowerBot:
            case MobaCoreTowerType.InhibTowerBot:
                if (_side == 0)
                {
                    pos.x += distance;
                    if (pos.x > 12) pos.x = 12;
                }
                else
                {
                    pos.y -= distance;
                    if (pos.y < 5) pos.y = 5;
                }
                break;
        }
        return pos;
    }

    /// <summary>
    /// 塔的价值
    /// </summary>
    public static float GetTowerValue(MobaCoreTowerType type)
    {
        float value = 0;
        switch (type)
        {
            case MobaCoreTowerType.OuterTowerBot:
            case MobaCoreTowerType.OuterTowerMid:
            case MobaCoreTowerType.OuterTowerTop:
                value = 100;
                break;
            case MobaCoreTowerType.InnerTowerBot:
            case MobaCoreTowerType.InnerTowerMid:
            case MobaCoreTowerType.InnerTowerTop:
                value = 200;
                break;
            case MobaCoreTowerType.InhibTowerBot:
            case MobaCoreTowerType.InhibTowerMid:
            case MobaCoreTowerType.InhibTowerTop:
                value = 300;
                break;
            case MobaCoreTowerType.Nexus:
                value = 400;
                break;
        }
        return value;
    }

    /// <summary>
    /// 塔的线路
    /// </summary>
    public static MobaCoreLane GetTowerLane(MobaCoreTowerType type)
    {
        MobaCoreLane lane = MobaCoreLane.MidLane;
        switch (type)
        {
            case MobaCoreTowerType.InhibTowerTop:
            case MobaCoreTowerType.InnerTowerTop:
            case MobaCoreTowerType.OuterTowerTop:
                lane = MobaCoreLane.TopLane;
                break;
            case MobaCoreTowerType.InhibTowerMid:
            case MobaCoreTowerType.InnerTowerMid:
            case MobaCoreTowerType.OuterTowerMid:
                lane = MobaCoreLane.MidLane;
                break;
            case MobaCoreTowerType.InhibTowerBot:
            case MobaCoreTowerType.InnerTowerBot:
            case MobaCoreTowerType.OuterTowerBot:
                lane = MobaCoreLane.BotLane;
                break;
        }
        return lane;
    }
}

