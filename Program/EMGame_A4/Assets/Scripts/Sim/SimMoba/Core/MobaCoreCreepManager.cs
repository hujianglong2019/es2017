using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// 一波兵
/// </summary>
[Serializable]
public class MobaCoreCreepWave : MobaCoreActor
{
    private List<MobaCoreCreep> _creeps;

    /// <summary>
    /// 线路
    /// </summary>
    public MobaCoreLane _lane;

    /// <summary>
    /// 经验
    /// </summary>
    public float _exp;

    /// <summary>
    /// 移动相关
    /// </summary>
    private Vector2 _position;
    private Vector2 _nextPosition;
    private Vector2 _targetPosition;

    /// <summary>
    /// 所在Game
    /// </summary>
    private MobaCoreGame _game;

    private int _lockedTick; //锁血的tick数

    public MobaCoreCreepWave _targetWave;

    /// <summary>
    /// 初始化事件
    /// </summary>
    public Action OnInit;

    /// <summary>
    /// 有超级兵
    /// </summary>
    public bool HaveSuper
    {
        get
        {
            foreach (var creep in _creeps)
            {
                if (creep._creepType == MobaCoreCreepType.SuperMinion)
                    return true;
            }
            return false;
        }
    }

    /// <summary>
    /// 初始化
    /// </summary>
    public void Init(MobaCoreGame game,int side,MobaCoreLane lane, int time ,int waveCount)
    {
        _side = side;
        _lane = lane;
        _game = game;
        _posX = _game._map._towers[_side][MobaCoreTowerType.Nexus]._posX;
        _posY = _game._map._towers[_side][MobaCoreTowerType.Nexus]._posY;
        _position = new Vector2(_posX, _posY);
        _nextPosition = _position;
        _targetPosition = _position;
        _targetWave = null;
        _creeps = new List<MobaCoreCreep>();
        _lockedTick = -1;

        //1超级兵
        //if (_game._map._towers[this._sideD][MobaCoreTowerType.InhibTowerTop].IsDead()
        //      && _game._map._towers[this._sideD][MobaCoreTowerType.InhibTowerMid].IsDead()
        //      && _game._map._towers[this._sideD][MobaCoreTowerType.InhibTowerBot].IsDead())
        //{
        //    _creeps.Add(new MobaCoreCreep(MobaCoreCreepType.SuperMinion));
        //}

        //if (this._lane == MobaCoreLane.TopLane)
        //{
        //    if (_game._map._towers[this._sideD][MobaCoreTowerType.InhibTowerTop].IsDead())
        //    {
        //        _creeps.Add(new MobaCoreCreep(MobaCoreCreepType.SuperMinion));
        //    }
        //}
        //else if (this._lane == MobaCoreLane.MidLane)
        //{
        //    if (_game._map._towers[this._sideD][MobaCoreTowerType.InhibTowerMid].IsDead())
        //    {
        //        _creeps.Add(new MobaCoreCreep(MobaCoreCreepType.SuperMinion));
        //    }
        //}
        //else if (this._lane == MobaCoreLane.BotLane)
        //{
        //    if (_game._map._towers[this._sideD][MobaCoreTowerType.InhibTowerBot].IsDead())
        //    {
        //        _creeps.Add(new MobaCoreCreep(MobaCoreCreepType.SuperMinion));
        //    }
        //}
        ////2 攻城兵
        //else
        //{
        //    if (waveCount > 0)
        //    {
        //        if (waveCount % 3 == 0)
        //        {
        //            _creeps.Add(new MobaCoreCreep(MobaCoreCreepType.SiegeMinion));
        //        }
        //    }
        //}
   
        //3 近战 远程兵
        _creeps.Add(new MobaCoreCreep(MobaCoreCreepType.MeleeMinion));
        _creeps.Add(new MobaCoreCreep(MobaCoreCreepType.MeleeMinion));
        _creeps.Add(new MobaCoreCreep(MobaCoreCreepType.MeleeMinion));

        _creeps.Add(new MobaCoreCreep(MobaCoreCreepType.CasterMinion));
        _creeps.Add(new MobaCoreCreep(MobaCoreCreepType.CasterMinion));
        _creeps.Add(new MobaCoreCreep(MobaCoreCreepType.CasterMinion));

        foreach (var creep in _creeps)
        {
            creep.Init(time, waveCount);
        }

        _hp = 0;
        foreach (var creep in _creeps)
        {
            _hp += creep.MaxHp();
        }

        _atk = 0;
        foreach (var creep in _creeps)
        {
            _atk += creep._atk;
        }
        _atk *= (float)_game._perTickTime/2;

        _exp = 0;
        foreach (var creep in _creeps)
        {
            _exp += creep._exp;
        }

        ResetHp();

        if (OnInit != null)
            OnInit();
    }


    /// <summary>
    /// 更新位置
    /// </summary>
    public void TickMove()
    {
        if (_game._map._creepManager.MeetEnemy(this._sideD, _lane, this.Position))
        {
            return;
        }

        _position = _nextPosition;
        this._posX = (int)_position.x;
        this._posY = (int)_position.y;

        Vector2[] pathLane = _game._map._lanePath[this._lane];
        for (int i = 0; i < pathLane.Length; i++)
        {
            if (pathLane[i] == _position)
            {
                if (this._side == 0 && i < pathLane.Length - 1)
                {
                    _nextPosition = pathLane[i + 1];
                }
                else if (this._side == 1 && i > 0)
                {
                    _nextPosition = pathLane[i - 1];
                }
            }
        }
    }

    /// <summary>
    /// 更新战斗,返回击杀的wave
    /// </summary>
    public MobaCoreCreepWave TickCombat()
    {
        MobaCoreCreepWave kill = null;

        if (_targetWave == null)
        {
            if (MobaGame.Instance.EventController.period != MobaEventController.Period.Early)
            {
                _targetWave = _game._map._creepManager.FindCreepWaveToAttack(this._sideD, _lane, this.Position, 0);
            }
        }

        if (_targetWave != null && _targetWave.Position == this.Position)
        {
            _targetWave.Damage(this, this.GetATK());

            if(_targetWave.IsDead())
            {
                kill = _targetWave;
            }

            return kill;
        }

        MobaCoreTower tower = _game._map.GetTower(this._posX, this._posY);
        if(tower != null && tower._side == this._sideD && !tower.IsDead() && tower._towType != MobaCoreTowerType.Nexus) //小兵现在无法伤害水晶
        {
            tower.Damage(this, this.GetATK()/100);
        }

        return kill;
    }

    public override float Damage(MobaCoreActor attackActor, float damage)
    {
        if (IsDead())
        {
            return 0;
        }

        //前期、中期时兵线规则：小兵附近有英雄并且是最后一个兵时，该兵无敌
        if (!MobaGame.Instance.EventController.InLate)
        {
            if (_game._map.GetAroundPlayers(Position, 1, _side).Count > 0 && _game._map._creepManager.GetLaneCreepCountAtPosition(_side, _lane) == 1)
                return 0;
        }
        //中B、后期时兵线规则：小兵附加有英雄并且是最后一个兵时，比较双方英雄战斗力，较低一方的小兵可以被3tick击杀
        else
        {
            List<MobaCorePlayer> self = _game._map.GetAroundPlayers(Position, 1, _side);
            if (self.Count > 0 && _game._map._creepManager.GetLaneCreepCountAtPosition(_side, _lane) == 1)
            {
                //比较双方英雄战斗力
                List<MobaCorePlayer> op = _game._map.GetAroundPlayers(Position, 1, _sideD);
                float selfPower = 0, opPower = 0;
                foreach (var player in self)
                {
                    selfPower += player.BattlePower;
                }
                foreach (var player in op)
                {
                    opPower += player.BattlePower;
                }
                if (selfPower > opPower)
                    return 0;
                else
                {
                    if (CurrentHp > 1)
                    {
                        if (CurrentHp - damage < 1)
                        {
                            damage = CurrentHp - 1;
                            _lockedTick = _game._tickCount;
                        }
                    }
                    else
                    {
                        if (_game._tickCount == _lockedTick || _game._tickCount == _lockedTick + 1)
                            damage = 0;
                    }
                }
            }
        }

        //小兵周围存在己方英雄时 会锁1个tick的底血
        //if (_game._map.GetAroundPlayers(Position, 1, _side).Count > 0)
        //{
        //    if (CurrentHp > 1)
        //    {
        //        if (CurrentHp - damage < 1)
        //        {
        //            damage = CurrentHp - 1;
        //            _lockedTick = _game._tickCount;
        //        }
        //    }
        //    else
        //    {
        //        if (_game._tickCount == _lockedTick || _game._tickCount == _lockedTick + 1)
        //            damage = 0;
        //    }
        //}

        base.Damage(attackActor, damage);

        if(IsDead())
        {
            CreateResource();
        }

        return damage;
    }

    public void ForceClear()
    {
        if (IsDead())
            return;

        base.Damage(null, CurrentHp);

        CreateResource();
    }

    void CreateResource()
    {
        //exp 经验2个距离内单位平分
        List<MobaCorePlayer> players = _game._map.GetAroundPlayers(this.Position, 2, this._sideD);
        if (players.Count > 0)
        {
            float e = this._exp / players.Count;
            foreach (var p in players)
            {
                p.AddExprienceCreep(e, this._exp / this._creeps.Count);
            }
        }

        //glod and last hit to do，考虑属性影响?????  补刀平分，support 给 adc
        List<MobaCorePlayer> allies = _game._map.GetAroundPlayers(this.Position, 0, this._sideD);
        if (allies.Count <= 0)
            return;

        List<MobaCorePlayer> enemys = _game._map.GetAroundPlayers(this.Position, 0, this._sideD);

        int creepCount = this._creeps.Count;//creep count
        int perAlliesHitCount = this._creeps.Count / allies.Count;

        List<int> alliesLastHit = new List<int>();
        for (int i = 0; i < allies.Count; i++)
        {
            alliesLastHit.Add(perAlliesHitCount);
            creepCount -= perAlliesHitCount;

            if (i == alliesLastHit.Count - 1)
            {
                alliesLastHit[i] += creepCount;
            }
        }

        if (allies.Count > 0)
        {
            for (int i = 0; i < allies.Count; i++)
            {
                MobaCorePlayer p1 = allies[i];
                if (p1._playerPosition == MobaPlayerPosition.support)
                {
                    foreach (var adc in allies)
                    {
                        if (adc._playerPosition == MobaPlayerPosition.adc)
                        {
                            p1 = adc;
                            break;
                        }
                    }
                }

                List<MobaCoreCreep> hits = new List<MobaCoreCreep>();
                int startIndex = i * perAlliesHitCount;
                for (int j = 0; j < alliesLastHit[i]; j++)
                {
                    hits.Add(this._creeps[startIndex + j]);
                }
                p1.AddGoldHaveCreep(hits);
            }
        }
    }

    public override float GetATK()
    {
        if (MobaGame.Instance.EventController.DeepLate && _side != MobaGame.Instance.EventController.inferiority)
            return base.GetATK() * 2;
        return base.GetATK();
    }
}

public class MobaCoreCreepManager
{
    public Action<MobaCoreCreepWave> OnCreepWavePoolAddNew;
    private List<MobaCoreCreepWave> _creepWavePool = new List<MobaCoreCreepWave>();
    private int _waveTimes;
    private MobaCoreGame _game;

    public static int _creepStartTime = 75;
    public static int _refreshTime = 30;

    public void Init(MobaCoreGame game)
    {
        _game = game;
        _waveTimes = 0;
        foreach (var wave in _creepWavePool)
        {
           wave.CurrentHp = 0;
        }
    }

    public void Tick(int tickCount)
    {
        int realTime =this._game.RealTime;
        if (realTime >= _creepStartTime)
        {
            if ((realTime- _creepStartTime) % _refreshTime == 0)
            {
                _waveTimes++;

                MobaCoreCreepWave creepWave1 = GetNewCreepWave();
                creepWave1.Init(_game, 0, MobaCoreLane.TopLane,realTime, _waveTimes);

                MobaCoreCreepWave creepWave2 = GetNewCreepWave();
                creepWave2.Init(_game, 0, MobaCoreLane.MidLane, realTime, _waveTimes);

                MobaCoreCreepWave creepWave3 = GetNewCreepWave();
                creepWave3.Init(_game, 0, MobaCoreLane.BotLane, realTime, _waveTimes);

                MobaCoreCreepWave creepWave4 = GetNewCreepWave();
                creepWave4.Init(_game, 1, MobaCoreLane.TopLane, realTime, _waveTimes);

                MobaCoreCreepWave creepWave5 = GetNewCreepWave();
                creepWave5.Init(_game, 1, MobaCoreLane.MidLane, realTime, _waveTimes);

                MobaCoreCreepWave creepWave6 = GetNewCreepWave();
                creepWave6.Init(_game, 1, MobaCoreLane.BotLane, realTime, _waveTimes);

                creepWave1._targetWave = creepWave4;
                creepWave2._targetWave = creepWave5;
                creepWave3._targetWave = creepWave6;
                creepWave4._targetWave = creepWave1;
                creepWave5._targetWave = creepWave2;
                creepWave6._targetWave = creepWave3;
            }
        }

        List<MobaCoreCreepWave> tickCombatWaves = new List<MobaCoreCreepWave>();
        foreach (var wave in _creepWavePool)
        {
            if (wave.CurrentHp > 0)
            {
                tickCombatWaves.Add(wave);
            }
        }

        foreach (var wave in tickCombatWaves)
        {
            wave.TickMove();
        }

        foreach(var wave in tickCombatWaves)
        {
            MobaCoreCreepWave kill = wave.TickCombat();
            if(null != kill)
            {
                foreach (var item in tickCombatWaves)
                {
                    if (item._targetWave == kill)
                        item._targetWave = null;
                }
            }
        }
    }

    /// <summary>
    /// 在池中拿到一个新的一波小兵
    /// </summary>
    /// <returns>新的小兵</returns>
    MobaCoreCreepWave GetNewCreepWave()
    {
        MobaCoreCreepWave c = null;
        foreach (var wave in _creepWavePool)
        {
            if (wave.CurrentHp<=0)
            {
                c = wave;
                break;
            }
        }

        if (c == null)
        {
            //CreateCreep
            c = new MobaCoreCreepWave();
            _creepWavePool.Add(c);

            if (OnCreepWavePoolAddNew != null)
                OnCreepWavePoolAddNew(c);
        }

        return c;
    }

    #region Utlity
    /// <summary>
    /// 兵线的位置
    /// </summary>
    /// <returns></returns>
    public Vector2 GetLaneCreepPosition(int side, MobaCoreLane lan)
    {
        float farestdistance = float.MinValue;
        MobaCoreCreepWave farestCreep = null;
        foreach (var wave in _creepWavePool)
        {
            if (wave.CurrentHp>0 && wave._side == side && wave._lane == lan)
            {
                float dis = Vector2.Distance(wave.Position, this._game._map._fountains[side].Position);
                if (farestdistance < dis)
                {
                    farestdistance = dis;
                    farestCreep = wave;
                }
            }
        }

        //get creep position or retrun the tower position
        MobaCoreTower firstLiveTower = this._game._map.GetLaneFirstLiveTower(side, lan);
        float towerdis = Vector2.Distance(firstLiveTower.Position, this._game._map._fountains[side].Position);
        if (towerdis > farestdistance || farestCreep == null)
            return firstLiveTower.Position;

        return farestCreep.Position;
    }

    /// <summary>
    /// 获取兵线上兵的数量
    /// </summary>
    /// <returns></returns>
    public int GetLaneCreepCountAtPosition(int side, MobaCoreLane lane)
    {
        int count = 0;
        Vector2 position = GetLaneCreepPosition(side, lane);
        foreach (var wave in _creepWavePool)
        {
            if(wave.CurrentHp > 0 && wave._side == side && wave._lane == lane && MobaCoreMap.Distance(wave.Position, position) <= 1)
            {
                count++;
            }
        }
        return count;
    }

    /// <summary>
    /// 兵线上有超级兵
    /// </summary>
    /// <param name="side"></param>
    /// <param name="lane"></param>
    /// <returns></returns>
    public bool HaveSuperInLaneCreep(int side, MobaCoreLane lane)
    {
        Vector2 position = GetLaneCreepPosition(side, lane);
        foreach (var wave in _creepWavePool)
        {
            if (wave.CurrentHp > 0 && wave._side == side && wave._lane == lane && wave.HaveSuper && MobaCoreMap.Distance(wave.Position, position) <= 1)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 兵线是否达到危险位置（最外存活塔的外面一个塔的位置）
    /// </summary>
    /// <param name="side"></param>
    /// <param name=""></param>
    /// <returns></returns>
    public bool IsLaneCreepDanger(int side, MobaCoreLane lane)
    {
        MobaCoreTower tower = _game._map.GetLaneFirstLiveTower(side, lane);
        Vector2 pos = GetLaneCreepPosition(side, lane);
        switch (tower._towType)
        {
            case MobaCoreTowerType.Nexus:
                if (side == 0)
                    return pos.x <= 3 || pos.y <= 3;
                else
                    return pos.x >= 14 || pos.y >= 14;
            case MobaCoreTowerType.InhibTowerTop:
                if (side == 0)
                    return pos.y <= 7;
                else
                    return pos.x >= 11;
            case MobaCoreTowerType.InhibTowerMid:
                if (side == 0)
                    return pos.y <= 5;
                else
                    return pos.x >= 12;
            case MobaCoreTowerType.InhibTowerBot:
                if (side == 0)
                    return pos.x <= 7;
                else
                    return pos.y >= 10;
            case MobaCoreTowerType.InnerTowerTop:
                if (side == 0)
                    return pos.y <= 10;
                else
                    return pos.x >= 7;
            case MobaCoreTowerType.InnerTowerMid:
                if (side == 0)
                    return pos.y <= 7;
                else
                    return pos.x >= 10;
            case MobaCoreTowerType.InnerTowerBot:
                if (side == 0)
                    return pos.x <= 10;
                else
                    return pos.y >= 7;
        }

        return false;
    }

    /// <summary>
    /// 某一位置是否在兵线内(不过河道)
    /// </summary>
    /// <param name="pos"></param>
    /// <returns></returns>
    public bool IsPointInCreepLine(Vector2 pos, int side, MobaCoreLane lane)
    {
        Vector2 creepPos = GetLaneCreepPosition(side, lane);

        switch(lane)
        {
            case MobaCoreLane.TopLane:
                if (side == 0 && pos.x == 1 && pos.y <= creepPos.y)
                    return true;
                if (side == 1 && pos.y == 16 && pos.x >= creepPos.x)
                    return true;
                break;
            case MobaCoreLane.MidLane:
                if (side == 0 && pos.x == pos.y && pos.x <= creepPos.x)
                    return true;
                if (side == 1 && pos.x == pos.y && pos.x >= creepPos.x)
                    return true;
                break;
            case MobaCoreLane.BotLane:
                if (side == 0 && pos.y == 1 && pos.x <= creepPos.x)
                    return true;
                if (side == 1 && pos.x == 16 && pos.y >= creepPos.y)
                    return true;
                break;
        }

        return false;
    }

    /// <summary>
    /// 兵线的位置
    /// </summary>
    /// <returns></returns>
    public MobaCoreCreepWave FindCreepWaveToAttack(int side, MobaCoreLane lan, Vector2 pos, int distance)
    {
        List<MobaCoreCreepWave> target = new List<MobaCoreCreepWave>();
        foreach (var wave in _creepWavePool)
        {
            if (wave.CurrentHp>0 && wave._side == side && (wave._lane == lan || lan == MobaCoreLane.Base))
            {
                if (MobaCoreMap.Distance(pos, wave.Position) <= distance)
                {
                    //小兵周围一个范围有己方英雄时不会被攻击
                    bool cannotAttack = false;

                    //foreach (var player in _game._teams[wave._side]._players)
                    //{
                    //    if(!player.IsDead() && MobaCoreMap.Distance(player, wave) <= 1)
                    //    {
                    //        cannotAttack = true;
                    //        break;
                    //    }
                    //}

                    if(!cannotAttack)
                        target.Add(wave);
                }
            }
        }

        if(target.Count>0)
        {
            target.Sort((x, y) =>
            {
                return x.CurrentHp.CompareTo(y.CurrentHp);
            });

            return target[0];
        }

        return null;
    }

    public bool MeetEnemy(int side, MobaCoreLane lan, Vector2 targetPos)
    {
        foreach (var wave in _creepWavePool)
        {
            if (wave.CurrentHp > 0 && wave._side == side && (wave._lane == lan || lan == MobaCoreLane.Base))
            {
                if (targetPos == wave.Position)
                    return true;
            }
        }

        MobaCoreTower tower =  _game._map.GetTower((int)targetPos.x, (int)targetPos.y);
        if(tower!=null && !tower.IsDead() && tower._side == side)
            return true;

        foreach(var p in _game._teams[side]._players)
        {
           if(p.Position == targetPos && !p.IsDead())
                return true;
        }

        return false;
    }

    public void ClearRangeCreep(Vector2 position, int range, int side)
    {
        foreach (var wave in _creepWavePool)
        {
            if (wave.CurrentHp > 0 && wave._side == side && MobaCoreMap.Distance(wave.Position, position) <= range)
            {
                wave.ForceClear();
            }
        }
    }

    #endregion
}
