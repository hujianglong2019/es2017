using System;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// 中立野怪
/// </summary>
public enum MobaCoreMonsterType
{
    BaronNashor,//纳什男爵
    RiftHerald,//峡谷先锋
    Dragon,//小龙
    BlueSentinel,//蓝buffer
    RedBrambleback,//红buffer
    Krugs,//石头人
    Gromp,//沼泽蛙
    CrimsonRaptor,//F6
    Wolf//3狼
}

/// <summary>
/// 中立野怪配置信息，用硬编码，可以提高移植性，如果性能跟不上考虑用c++来重写
/// </summary>
public class CfgMobaCoreMonster
{
    public MobaCoreMonsterType id;
    public int posX1;
    public int posY1;
    public int posX2;
    public int posY2;

    public float hpBase;
    public float hpAdd;
    public float hpMax;
    /// <summary>
    ///  非战斗状态，血量恢复
    /// </summary>
    public int  hpRecover;

    public float atkBase;
    public float atkAdd;
    public float atkMax;


    public float gold;
    public float teamGold;
    public float exp;
    public float teamExp;

    public int initialTime;
    public int respawnTime;
    public int disappearTime;
    public int disappearForceTime;

    /// <summary>
    ///  击杀后 获得buffer
    /// </summary>
    public MobaCoreMonsterBuffer buffer;

    public CfgMobaCoreMonster(MobaCoreMonsterType type)
    {
        id = type;
        switch (id)
        {
            case MobaCoreMonsterType.BaronNashor:
                InitBaronNashor();
                break;
            case MobaCoreMonsterType.RiftHerald:
                InitRiftHerald();
                break;
            case MobaCoreMonsterType.Dragon:
                InitDragon();
                break;
            case MobaCoreMonsterType.RedBrambleback:
                InitRedBrambleback();
                break;
            case MobaCoreMonsterType.BlueSentinel:
                InitBlueSentinel();
                break;
            case MobaCoreMonsterType.Krugs:
                InitKrugs();
                break;
            case MobaCoreMonsterType.Gromp:
                InitGromp();
                break;
            case MobaCoreMonsterType.Wolf:
                InitWolf();
                break;
            case MobaCoreMonsterType.CrimsonRaptor:
                InitCrimsonRaptor();
                break;
        }
    }

    void InitBaronNashor()
    {
        id = MobaCoreMonsterType.BaronNashor ;
        posX1 = 6;
        posY1 = 12;
        posX2 = 6;
        posY2 = 12;

        hpBase = 6400;
        hpAdd = 180;
        hpMax = 10000;
        hpRecover = 1000;

        atkBase = 240;
        atkAdd = 10;
        atkMax = 310;

        gold = 25;
        teamGold = 300;
        exp = 300;
        teamExp = 800;

        initialTime = 9991200; //TODO fix me later
        respawnTime = 420;
        disappearTime = 0;
        disappearForceTime = 0;
        buffer = new  MobaCoreMonsterBuffer(0.15f,0.15f,240);
    }

    void InitRiftHerald()
    {
        id = MobaCoreMonsterType.RiftHerald;
        posX1 = 6;
        posY1 = 12;
        posX2 = 6;
        posY2 = 12;

        hpBase = 10000;
        hpAdd = 500;
        hpMax = 16000;
        hpRecover = 1000;

        atkBase = 100;
        atkAdd = 20;
        atkMax = 250;

        gold = 100;
        teamGold = 0;
        exp = 200;
        teamExp = 0;

        initialTime = 9999600; //TODO fix me later
        respawnTime = 300;
        disappearTime = 1185;
        disappearForceTime = 1195;
        buffer = new MobaCoreMonsterBuffer(0, 0.15f, 1200);
    }

    void InitDragon()
    {
        id = MobaCoreMonsterType.Dragon;
        posX1 = 11;
        posY1 = 5;
        posX2 = 11;
        posY2 = 5;

        hpBase = 3500;
        hpAdd = 240;
        hpMax = 16000;
        hpRecover = 1000;

        atkBase = 50;
        atkAdd = 0;
        atkMax = 50;

        gold = 25;
        teamGold = 0;
        exp = 200;
        teamExp = 0;

        initialTime = 9999150;//TODO fix me later
        respawnTime = 360;
        disappearTime = 0;
        disappearForceTime = 0;
        buffer = new MobaCoreMonsterBuffer(0.15f, 0, 180);
    }

    void InitBlueSentinel()
    {
        id = MobaCoreMonsterType.BlueSentinel;
        posX1 = 5;
        posY1 = 9;
        posX2 = 12;
        posY2 = 8;

        hpBase = 2100;
        hpAdd = 150;
        hpMax = 3675;
        hpRecover = 1000;

        atkBase = 80;
        atkAdd = 30;
        atkMax = 300;

        gold = 100;
        teamGold = 0;
        exp = 200;
        teamExp = 0;

        initialTime = 100;
        respawnTime = 300;
        disappearTime = 0;
        disappearForceTime = 0;
        buffer = null;
    }

    void InitRedBrambleback()
    {
        id = MobaCoreMonsterType.RedBrambleback;
        posX1 = 8;
        posY1 = 4;
        posX2 = 9;
        posY2 = 13;

        hpBase = 2100;
        hpAdd = 150;
        hpMax = 3675;
        hpRecover = 1000;

        atkBase = 80;
        atkAdd = 30;
        atkMax = 300;

        gold = 100;
        teamGold = 0;
        exp = 200;
        teamExp = 0;

        initialTime = 100;
        respawnTime = 300;
        disappearTime = 0;
        disappearForceTime = 0;
        buffer = null;
    }

    void InitWolf()
    {
        id = MobaCoreMonsterType.Wolf;
        posX1 = 4;
        posY1 = 7;
        posX2 = 13;
        posY2 = 10;

        hpBase = 1000;
        hpAdd = 80;
        hpMax = 2000;
        hpRecover = 200;

        atkBase = 40;
        atkAdd = 15;
        atkMax = 150;

        gold = 100;
        teamGold = 0;
        exp = 100;
        teamExp = 0;

        initialTime = 100;
        respawnTime = 100;
        disappearTime = 0;
        disappearForceTime = 0;
        buffer = null;
    }

    void InitCrimsonRaptor()
    {
        id = MobaCoreMonsterType.CrimsonRaptor;
        posX1 = 8;
        posY1 = 6;
        posX2 = 9;
        posY2 = 11;

        hpBase = 1000;
        hpAdd = 80;
        hpMax = 2000;
        hpRecover = 200;

        atkBase = 40;
        atkAdd = 15;
        atkMax = 150;

        gold = 100;
        teamGold = 0;
        exp = 100;
        teamExp = 0;

        initialTime = 100;
        respawnTime = 100;
        disappearTime = 0;
        disappearForceTime = 0;
        buffer = null;
    }

    void InitGromp()
    {
        id = MobaCoreMonsterType.Gromp;
        posX1 = 3;
        posY1 = 10;
        posX2 = 14;
        posY2 = 7;

        hpBase = 1200;
        hpAdd = 80;
        hpMax = 2400;
        hpRecover = 200;

        atkBase = 60;
        atkAdd = 20;
        atkMax = 200;

        gold = 100;
        teamGold = 0;
        exp = 150;
        teamExp = 0;

        initialTime = 110;
        respawnTime = 100;
        disappearTime = 0;
        disappearForceTime = 0;
        buffer = null;
    }

    void InitKrugs()
    {
        id = MobaCoreMonsterType.Krugs;
        posX1 = 10;
        posY1 = 3;
        posX2 = 7;
        posY2 = 14;

        hpBase = 1200;
        hpAdd = 80;
        hpMax = 2400;
        hpRecover = 200;

        atkBase = 60;
        atkAdd = 20;
        atkMax = 200;

        gold = 100;
        teamGold = 0;
        exp = 150;
        teamExp = 0;

        initialTime = 110;
        respawnTime = 100;
        disappearTime = 0;
        disappearForceTime = 0;
        buffer = null;
    }
}

[Serializable]
public class MobaCoreMonsterBuffer
{
    public float _bufferaddHPLevel;
    public float _bufferAddAtk;
    public int _bufferTime;
    public int _bufferCoolDown;

    public MobaCoreMonsterBuffer(float hp, float atk, int time)
    {
        _bufferaddHPLevel = hp;
        _bufferAddAtk = atk;
        _bufferTime = time;
        _bufferCoolDown = _bufferTime;
    }
}

[Serializable]
public class MobaCoreMonster : MobaCoreActor
{
    public static Dictionary<MobaCoreMonsterType, CfgMobaCoreMonster> sCfgMobaCoreMonster;
    static MobaCoreMonster()
    {
        sCfgMobaCoreMonster = new Dictionary<MobaCoreMonsterType, CfgMobaCoreMonster>();
        
        foreach(var i in Enum.GetValues(typeof( MobaCoreMonsterType)))
        {
            sCfgMobaCoreMonster.Add((MobaCoreMonsterType)i, new CfgMobaCoreMonster((MobaCoreMonsterType)i));
        }
    }

    /// <summary>
    /// 怪物类型
    /// </summary>
    public MobaCoreMonsterType _monsterType;

    /// <summary>
    /// 怪物等级
    /// </summary>
    public int _level;

    /// <summary>
    /// 刷新时间倒计时
    /// </summary>
    [NonSerialized]
    public int _respawnTimeCountdown;

  
    /// <summary>
    ///  战斗状态
    /// </summary>
    [NonSerialized]
    public bool bCombat;

    /// <summary>
    ///  是否死亡
    /// </summary>
    private bool _isDead;

    /// <summary>
    ///  是否出现
    /// </summary>
    private bool _isInit;

    /// <summary>
    /// 所在Game
    /// </summary>
    public MobaCoreGame _game;

    /// <summary>
    /// 事件注册,怪物刷新
    /// </summary>
    public Action OnRefresh;

    public MobaCoreMonster()
    {

    }

    public void Init(MobaCoreGame game,MobaCoreMonsterType type,int side,int level)
    {
        _game = game;
        _monsterType = type;
        _side = side;
        _level = level;
        _isInit = false;

        ResetHp();
        bCombat = false;
        _isDead = false;

        if (_side == 0)
        {
            this._posX = sCfgMobaCoreMonster[this._monsterType].posX1;
            this._posY = sCfgMobaCoreMonster[this._monsterType].posY1;
        }
        else
        {
            this._posX = sCfgMobaCoreMonster[this._monsterType].posX2;
            this._posY = sCfgMobaCoreMonster[this._monsterType].posY2;
        }
    }

    void Respawn()
    {
        this._hp = sCfgMobaCoreMonster[this._monsterType].hpBase + sCfgMobaCoreMonster[this._monsterType].hpAdd * _level;
        this._atk = sCfgMobaCoreMonster[this._monsterType].atkBase + sCfgMobaCoreMonster[this._monsterType].atkAdd * _level;
        this._atk = 0f;
        ResetHp();
    }

    public void Tick(int tickCount)
    {
        int realTime = this._game.RealTime;

        //4.上路小龙消失，大龙要出来了
        if (_monsterType == MobaCoreMonsterType.RiftHerald)
        {
            if (realTime >= sCfgMobaCoreMonster[this._monsterType].disappearTime && !bCombat)
            {
                CurrentHp = 0;
                return;
            }

            if (realTime >= sCfgMobaCoreMonster[this._monsterType].disappearForceTime)
            {
                CurrentHp = 0;
                return;
            }
        }


        //1.出现
        if (!_isInit && realTime >= sCfgMobaCoreMonster[this._monsterType].initialTime)
        {
            _isInit = true;
            Respawn();
        }

        //2.重生
        if (_isDead)
        {
            _respawnTimeCountdown -= this._game._perTickTime;
            if (_respawnTimeCountdown <= 0)
            {
                _isDead = false;
                Respawn();
            }
        }

        //3.非战斗状态 血量恢复
        if (!bCombat && CurrentHp < MaxHp() && !_isDead)
        {
            CurrentHp += sCfgMobaCoreMonster[this._monsterType].hpRecover;
            if (CurrentHp > MaxHp())
                CurrentHp = MaxHp();
        }

     

        if (bCombat)
        {
            Attack();
        }
    }

    public override float Damage(MobaCoreActor attackActor, float value)
    {
        if (CurrentHp <= 0)
            return 0;

        base.Damage(attackActor, value);

        bCombat = true;

        if (CurrentHp <= 0)
        {
            //死亡
            _isDead = true;
            _respawnTimeCountdown = sCfgMobaCoreMonster[this._monsterType].respawnTime;

            if(attackActor is MobaCorePlayer)
            {
                MobaCorePlayer player = attackActor as MobaCorePlayer;

                //加buffer
                if (this._monsterType == MobaCoreMonsterType.Dragon || this._monsterType == MobaCoreMonsterType.RiftHerald || this._monsterType == MobaCoreMonsterType.BaronNashor)
                {
                    player.AddGoldHave(GetMoney());
                    player.AddExprience(GetExp());

                    foreach (var p in _game._teams[player._side]._players)
                    {
                        p.AddBuffer(this._monsterType, sCfgMobaCoreMonster[this._monsterType].buffer);
                        player.AddGoldHave(GetTeamMoney() * (1 + player.GetFarmAdd(_game._map.GetAroundPlayers(player.Position, 1, player._side))));
                        player.AddExprience(GetTeamExp());
                    }
                }
                else
                {
                    player.AddBuffer(this._monsterType, sCfgMobaCoreMonster[this._monsterType].buffer);

                    player.AddGoldHave(GetMoney() * (1 + player.GetFarmAdd(_game._map.GetAroundPlayers(player.Position, 1, player._side))));
                    player.AddExprience(GetExp());
                }

                //杀龙统计
                if (this._monsterType == MobaCoreMonsterType.Dragon)
                {
                    _game._teams[player._side]._statistics._dragons += 1;
                }
            }
        }

        return value;
    }


    public float GetMoney()
    {
        return sCfgMobaCoreMonster[this._monsterType].gold;
    }

    public float GetExp()
    {
        return sCfgMobaCoreMonster[this._monsterType].exp;
    }

    public float GetTeamMoney()
    {
        return sCfgMobaCoreMonster[this._monsterType].teamGold;
    }

    public float GetTeamExp()
    {
        return sCfgMobaCoreMonster[this._monsterType].teamExp;
    }

    /// <summary>
    /// 攻击
    /// </summary>
    /// <returns</returns>
    void Attack()
    {
        List<MobaCorePlayer> attackTargets = new List<MobaCorePlayer>();

        foreach (var team in this._game._teams)
        {
            foreach (var player in team._players)
            {
                if (player.Position == this.Position)
                    attackTargets.Add(player);
            }
        }

        if (attackTargets.Count == 0)
            bCombat = false;

        foreach (var p in attackTargets)
        {
            p.Damage(this, _atk);
        }
    }

}
