using UnityEngine;
using System;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using Hashtable = ExitGames.Client.Photon.Hashtable;


public class MobaEventControllerCareer : MobaEventController
{
    public MobaEventControllerCareer(MobaCoreGame coreGame) : base(coreGame)
    {
        _rand = coreGame._random;

        _eventChoice = new List<int>();

        _allEvents = new List<MobaEvent>();

        _coreGame = coreGame;

        for (int i = 0; i < 2; i++)
        {
            if (_coreGame._teams[i]._team._data.mobaLineupData.teamInstruction.Length < 8)
                Array.Resize(ref _coreGame._teams[i]._team._data.mobaLineupData.teamInstruction, 8);
        }

        ChangePeriod(Period.Early);
    }

    public override void Tick(int tickCount)
    {
        _tickCount = tickCount;

        #region 中B期杀兵buff的交替(已取消)

        //if (!DeepLate)
        //{
        //    if (_earlyLateCreepBuffTimer > 0)
        //    {
        //        _earlyLateCreepBuffTimer--;
        //        if (_earlyLateCreepBuffTimer <= 0)
        //        {
        //            _earlyLateCreepBuffTeam = 1 - _earlyLateCreepBuffTeam;
        //            _earlyLateCreepBuffTimer = MobaDataConfig._attackCreepTimeInEarlyLate / _coreGame._perTickTime;
        //        }
        //    }
        //}
        #endregion

        #region 劣势方的补线行为
        //劣势方在中B期有补线行为
        if (InLate && !DeepLate)
        {
            //劣势方无人线上的兵线被推至最外存活塔的外面一个塔的位置时 会尝试从人数最多的线路上抽调1人去补线
            for (int i = 0; i < 3; i++)
            {
                if (_coreGame._teams[inferiority].GetPlayersOnLane((MobaCoreLane)i).Count == 0 && _coreGame._map._creepManager.IsLaneCreepDanger(inferiority, (MobaCoreLane)i))
                {
                    AutoSaveLane(inferiority, i);
                }

                //如果把兵线带至当前存活的外塔之外1格,结束补线 返回对线
                List<MobaCorePlayer> defenders = _coreGame._teams[inferiority].GetPlayersOnLane((MobaCoreLane)i);
                if (defenders.Count > 0 && _coreGame._teams[1 - inferiority].GetPlayersOnLane((MobaCoreLane)i).Count == 0)
                {
                    Vector2 targetPos = Vector2.zero;
                    MobaCoreTower tower = _coreGame._map.GetLaneFirstLiveTower(inferiority, (MobaCoreLane)i);
                    if (tower._towType == MobaCoreTowerType.OuterTowerBot || tower._towType == MobaCoreTowerType.OuterTowerMid || tower._towType == MobaCoreTowerType.OuterTowerTop)
                    {
                        targetPos = tower.Position;
                    }
                    else
                    {
                        if (i == 0)
                            targetPos = _coreGame._map._towers[inferiority][MobaCoreTowerType.InnerTowerTop].GetDistanceFromTowerAtLane(1);
                        else if (i == 2)
                            targetPos = _coreGame._map._towers[inferiority][MobaCoreTowerType.InnerTowerBot].GetDistanceFromTowerAtLane(1);
                        else
                            targetPos = _coreGame._map._towers[inferiority][MobaCoreTowerType.InnerTowerMid].GetDistanceFromTowerAtLane(1);
                    }
                    //if (!_coreGame._map._creepManager.IsPointInCreepLine(targetPos, inferiority, (MobaCoreLane)i))
                    //    targetPos = tower.Position;

                    if (_coreGame._map._creepManager.GetLaneCreepPosition(inferiority, (MobaCoreLane)i) == targetPos)
                    {
                        foreach (var player in defenders)
                        {
                            if (null != player.CurrentRealTask && null != _coreGame._teams[1 - inferiority]._players[(int)player._playerPosition].CurrentRealTask)
                                player.CurrentRealTask._taskData._targetIndex = _coreGame._teams[1 - inferiority]._players[(int)player._playerPosition].CurrentRealTask._taskData._targetIndex;
                        }
                    }
                }
            }
        }

        #endregion

        #region 优势方的补线行为
        if (period == Period.Late)
        {
            //后期时 如果劣势方有人存活并且劣势方有路线上的小兵有绝对优势或有超级兵进入高地，则优势方进入防御状态，优先分路清兵而非推线或团战
            bool enable = false;
            foreach (var player in _coreGame._teams[inferiority]._players)
            {
                if (!player.IsDead())
                {
                    enable = true;
                    break;
                }
            }
            if (enable)
            {
                List<int> lanes = new List<int>();
                for (int i = 0; i < 3; i++)
                {
                    MobaCoreLane lane = (MobaCoreLane)i;
                    if ((!_coreGame._map.IsAtArea(inferiority, _coreGame._map._creepManager.GetLaneCreepPosition(inferiority, lane)) && _coreGame._map._creepManager.GetLaneCreepCountAtPosition(inferiority, lane) > 3) || (_coreGame._map._creepManager.HaveSuperInLaneCreep(inferiority, lane) && _coreGame._map.IsOnInhib(1 - inferiority, _coreGame._map._creepManager.GetLaneCreepPosition(inferiority, lane))))
                    {
                        lanes.Add(i);
                    }
                }

                if (lanes.Count > 0)
                {
                    //从人最多的线上抽调1个去补线
                    AutoSaveLane(1 - inferiority, lanes[0]);
                    period = Period.AdvantageDefence;
                }
            }
        }

        if (period == Period.AdvantageDefence)
        {
            //优势方防御阶段时 如果劣势方兵线被推至对面河道后，优势方重新抱团推优势路
            bool enable = true;
            for (int i = 0; i < 3; i++)
            {
                MobaCoreLane lane = (MobaCoreLane)i;
                //if (_coreGame._map._creepManager.HaveSuperInLaneCreep(inferiority, lane))
                {
                    if (!_coreGame._map.IsAtArea(inferiority, _coreGame._map._creepManager.GetLaneCreepPosition(inferiority, lane)))
                    {
                        enable = false;
                        bool assign = false;
                        foreach (var player in _coreGame._teams[1 - inferiority]._players)
                        {
                            if (null != player.CurrentRealTask && player.CurrentRealTask._taskData._targetIndex == i)
                            {
                                assign = true;
                                break;
                            }
                        }
                        if (!assign)
                        {
                            AutoSaveLane(1 - inferiority, i);
                        }
                        break;
                    }
                }
            }

            if (enable)
            {
                period = Period.Late;
                ChangeStrategy();
            }
            else
            {
                //否则进行防御性推线 而且不会进入事件
                return;
            }
        }
        #endregion

        if (null != _currentEvent)
        {
            if (MobaGame.Instance._skipBattle)
            {
                if (DeepLate)
                {
                    _currentEvent._state = MobaEvent.State.Ready;
                    foreach (var player in _coreGame._teams[inferiority]._players)
                    {
                        player.Damage(_coreGame._teams[1 - inferiority]._players[2], player.MaxHp() + 1);
                    }
                }

                EndEvent();
            }
            else
            {
                if (_currentEvent._state == MobaEvent.State.Finish)
                {
                    EndEvent();
                }
                else
                {
                    _currentEvent.Tick(_coreGame);
                    return;
                }
            }
        }
        /**else
        {
            //后期优势方攻入水晶并且人数比劣势方存活人数多2个以上时 劣势方强制开启一次没有初次选择的团战
            if (period == Period.Late || period == Period.AdvantageDefence)
            {
                Vector2 pos = _coreGame._map._towers[inferiority][MobaCoreTowerType.Nexus].Position;
                List<MobaCorePlayer> attacker = _coreGame._map.GetAroundPlayers(pos, 1, 1 - inferiority);
                if (attacker.Count > 0)
                {
                    int defenseNum = 5 - _coreGame._teams[inferiority].GetDeadCount();
                    if(defenseNum > 0 && attacker.Count - defenseNum >= 2)
                    {
                        _currentEvent = new MobaEvent(_rand, EventType.Combat, inferiority);
                        _currentEvent._twiceComtatChoice = false;
                        _currentEvent._lane = (MobaCoreLane)attacker[0].CurrentRealTask._taskData._targetIndex;
                        foreach (var item in _coreGame._teams[inferiority]._players)
                        {
                            if(!item.IsDead())
                            {
                                _currentEvent._membersAttack.Add(item._playerPosition);
                            }
                        }
                        foreach (var item in attacker)
                        {
                            _currentEvent._membersDefence.Add(item._playerPosition);
                        }

                        Tick(_tickCount);
                        return;
                    }
                }
            }
        }**/

        if (period == Period.Early)
        {
            if (tickCount * _coreGame._perTickTime >= 900)
            {
                ChangePeriod(Period.Middle);

                //生涯模式不打初次团战，直接改变战斗局势
                ChangeStrategy();
                return;
            }
            else
            {
                MobaCoreTower tower = _coreGame._map.GetDestoriedOuterTower(0);
                if (null == tower)
                    tower = _coreGame._map.GetDestoriedOuterTower(1);

                if (null != tower)
                {
                    ChangePeriod(Period.Middle);

                    //生涯模式不打初次团战，直接改变战斗局势
                    ChangeStrategy();
                    return;
                }
            }
        }
        else if (period == Period.Middle)
        {
            if (tickCount * _coreGame._perTickTime >= 1200)
            {
                ChangePeriod(Period.Late);
                return;
            }
            //else
            //{
            //    MobaCoreTower tower = _coreGame._map.GetDestoriedInhibTower(0);
            //    if (null == tower)
            //        tower = _coreGame._map.GetDestoriedInhibTower(1);

            //    if(null != tower)
            //    {
            //        ChangePeriod(Period.Late);
            //        return;
            //    }
            //}
        }
        else if (period == Period.Late)
        {
            if (!DeepLate)
            {
                if (tickCount * _coreGame._perTickTime >= 1920)
                {
                    _enterDeepLateByTime = true;
                    DeepLate = true;
                    //AI强制进入攻势，持续到下次团战
                    //foreach (var player in _coreGame._teams[0]._players)
                    //{
                    //    player._strategyDefence = true;
                    //}

                    //foreach (var player in _coreGame._teams[1]._players)
                    //{
                    //    player._strategyDefence = false;
                    //}
                }

                /**
                else
                {
                    if (tickCount >= _lateCombatTick)
                    {
                        bool isCombat = true;
                        if (_lateEventNum % 2 == 0)
                        {
                            //后期的单杀只会发生在1v1的线上
                            {
                                List<int> avaliableLanes = new List<int>();
                                for (int i = 0; i < 3; i++)
                                {
                                    if (_coreGame._teams[0].GetPlayersOnLane((MobaCoreLane)i).Count == 1 && _coreGame._teams[1].GetPlayersOnLane((MobaCoreLane)i).Count == 1)
                                    {
                                        avaliableLanes.Add(i);
                                    }
                                }

                                if (avaliableLanes.Count > 0)
                                {
                                    isCombat = false;
                                    int attacker = 1 - inferiority;
                                    //劣势方在非保守策略下概率发起单杀
                                    if (_coreGame._teams[inferiority]._team._data.Attitude_Defense > 0 && Utility.RandomValid(_rand, 0f, 1f, 0.5f))
                                        attacker = inferiority;
                                    _currentEvent = new MobaEvent(_rand, EventType.Kill, inferiority);
                                    _currentEvent._lane = (MobaCoreLane)avaliableLanes[Utility.Random(_rand, 0, avaliableLanes.Count)];
                                    foreach (var player in _coreGame._teams[_currentEvent._team].GetPlayersOnLane(_currentEvent._lane))
                                    {
                                        _currentEvent._membersAttack.Add(player._playerPosition);
                                    }
                                    foreach (var player in _coreGame._teams[1 - _currentEvent._team].GetPlayersOnLane(_currentEvent._lane))
                                    {
                                        _currentEvent._membersDefence.Add(player._playerPosition);
                                    }
                                }
                            }
                        }

                        //发动后期团战
                        if (isCombat)
                        {
                            //确定进攻方
                            int attacker = 1 - inferiority;
                            //劣势方选择非保守防御策略时有概率主动攻击
                            if (_coreGame._teams[inferiority]._team._data.Attitude_Defense > 0 && Utility.RandomValid(_rand, 0f, 1f, 0.5f))
                            {
                                attacker = inferiority;
                            }

                            //确定团战线路，进攻方人数最多的一条线
                            MobaCoreLane lane = MobaCoreLane.MidLane;
                            List<int> avaliable = new List<int>();
                            for (int i = 0; i < 3; i++)
                            {
                                int count = _coreGame._teams[attacker].GetPlayersOnLane((MobaCoreLane)i).Count;
                                if (avaliable.Count == 0 || avaliable[0] == count)
                                {
                                    avaliable.Add(i);
                                }
                                else if (count > avaliable[0])
                                {
                                    avaliable.Clear();
                                    avaliable.Add(i);
                                }
                            }
                            if (avaliable.Count == 1)
                                lane = (MobaCoreLane)avaliable[0];
                            else if (avaliable.Count > 1)
                                lane = (MobaCoreLane)avaliable[Utility.Random(_rand, 0, avaliable.Count)];

                            _currentEvent = new MobaEvent(_rand, EventType.Combat, attacker);
                            _currentEvent._lane = lane;

                            //先确定优势方参战人员
                            List<MobaCorePlayer> advantagePlayer = _coreGame._teams[1 - inferiority].GetPlayersOnLane(lane);
                            int joinNumer = Utility.Random(_rand, Mathf.Max(2, advantagePlayer.Count), 6);
                            List<MobaPlayerPosition> advantagePos = new List<MobaPlayerPosition>();
                            List<MobaPlayerPosition> avalibalePos = new List<MobaPlayerPosition>() { MobaPlayerPosition.top, MobaPlayerPosition.jungle, MobaPlayerPosition.mid, MobaPlayerPosition.adc, MobaPlayerPosition.support };
                            foreach (var item in advantagePlayer)
                            {
                                advantagePos.Add(item._playerPosition);
                                avalibalePos.Remove(item._playerPosition);
                            }
                            if (joinNumer - advantagePlayer.Count > 0)
                                advantagePos.AddRange(GetRandomMember(joinNumer - advantagePlayer.Count, avalibalePos));

                            //劣势方参战人员,劣势方防御态度 为激进时参战人数会强制5人 为普通时会比优势方至少多1人（最多5人）
                            List<MobaCorePlayer> inferiorityPlayer = _coreGame._teams[inferiority].GetPlayersOnLane(lane);
                            joinNumer = _coreGame._teams[inferiority]._team._data.Attitude_Defense == 2 ? 5 : Mathf.Min(5, Utility.Random(_rand, Mathf.Max(2, advantagePlayer.Count + 1), 6));
                            avalibalePos = new List<MobaPlayerPosition>() { MobaPlayerPosition.top, MobaPlayerPosition.jungle, MobaPlayerPosition.mid, MobaPlayerPosition.adc, MobaPlayerPosition.support };
                            List<MobaPlayerPosition> inferiorityPos;
                            if (joinNumer == 5)
                            {
                                inferiorityPos = avalibalePos;
                            }
                            else
                            {
                                inferiorityPos = new List<MobaPlayerPosition>();
                                foreach (var item in inferiorityPlayer)
                                {
                                    inferiorityPos.Add(item._playerPosition);
                                    avalibalePos.Remove(item._playerPosition);
                                }
                                if (joinNumer - advantagePlayer.Count > 0)
                                    inferiorityPos.AddRange(GetRandomMember(joinNumer - inferiorityPlayer.Count, avalibalePos));
                            }

                            if (attacker == inferiority)
                            {
                                _currentEvent._membersAttack = inferiorityPos;
                                _currentEvent._membersDefence = advantagePos;
                            }
                            else
                            {
                                _currentEvent._membersAttack = advantagePos;
                                _currentEvent._membersDefence = inferiorityPos;
                            }
                        }

                        _lateEventNum++;

                        StartEvent();
                    }
                }
            **/
            }

            if (DeepLate)
            {
                if (tickCount >= _lateCombatTick)
                {
                    _currentEvent = new MobaEvent(_rand, EventType.Combat, _enterDeepLateByTime && _lateCombatNum == 0 ? 1 : 1 - inferiority);
                    _currentEvent._lane = GetDominantLane(1 - inferiority);
                    List<MobaPlayerPosition> avalibalePos = new List<MobaPlayerPosition>() { MobaPlayerPosition.top, MobaPlayerPosition.jungle, MobaPlayerPosition.mid, MobaPlayerPosition.adc, MobaPlayerPosition.support };
                    _currentEvent._membersAttack.AddRange(avalibalePos);
                    _currentEvent._membersDefence.AddRange(avalibalePos);

                    StartEvent();
                }
            }
        }

        if (_allEvents.Count > 0)
        {
            if (tickCount * _coreGame._perTickTime >= _allEvents[0]._time)
            {
                _currentEvent = Utility.Clone(_allEvents[0]);
                StartEvent();
                _allEvents.RemoveAt(0);
            }
        }
    }

    protected override void CreateMiddleEvent()
    {
        //生涯模式中期只有1次团战发生在5分钟之后 双方随机2~3人参与(player必参与）
        MobaEvent me = new MobaEvent(_rand, EventType.Combat);

        me._time = _tickCount * _coreGame._perTickTime + Utility.Random(_rand, 120, 600);

        me._lane = GetRandomLane();
        if (inferiority == 0)
        {
            me._membersAttack.AddRange(GetRandomMember(Utility.Random(_rand, 2, 3)));
            List<MobaPlayerPosition> positions = new List<MobaPlayerPosition>() { MobaPlayerPosition.top, MobaPlayerPosition.jungle, MobaPlayerPosition.mid, MobaPlayerPosition.adc, MobaPlayerPosition.support };
            for (int i = 0; i < 5; i++)
            {
                if(_coreGame._teams[0]._players[i]._teamMember._data.id == 0)
                {
                    me._membersDefence.Add((MobaPlayerPosition)i);
                    positions.RemoveAt(i);
                    break;
                }
            }
            me._membersDefence.AddRange(GetRandomMember(Utility.Random(_rand, positions.Count - 3, positions.Count - 2), positions));
        }
        else
        {
            me._membersDefence.AddRange(GetRandomMember(Utility.Random(_rand, 2, 3)));
            List<MobaPlayerPosition> positions = new List<MobaPlayerPosition>() { MobaPlayerPosition.top, MobaPlayerPosition.jungle, MobaPlayerPosition.mid, MobaPlayerPosition.adc, MobaPlayerPosition.support };
            for (int i = 0; i < 5; i++)
            {
                if (_coreGame._teams[0]._players[i]._teamMember._data.id == 0)
                {
                    me._membersAttack.Add((MobaPlayerPosition)i);
                    positions.RemoveAt(i);
                    break;
                }
            }
            me._membersAttack.AddRange(GetRandomMember(Utility.Random(_rand, positions.Count - 3, positions.Count - 2), positions));
        }
        
        _allEvents.Add(me);
    }

    protected override void CreateLateEvent()
    {
        List<MobaEvent> events = new List<MobaEvent>();

        int num = 0;

        /**
        //中B期发生线路数量-1到线路数量次事件，每条线路上最多1次
        for (int i = 0; i < 3; i++)
        {
            List<MobaCorePlayer> inferPlayers = _coreGame._teams[inferiority].GetPlayersOnLane((MobaCoreLane)i);
            List<MobaCorePlayer> dominantPlayers = _coreGame._teams[1 - inferiority].GetPlayersOnLane((MobaCoreLane)i);
            if (inferPlayers.Count > 0 && dominantPlayers.Count > 0)
            {
                for (int j = 0; j < 1; j++)
                {
                    MobaEvent newEvent = new MobaEvent(_rand, EventType.Kill, 1 - inferiority);
                    newEvent._lane = (MobaCoreLane)i;
                    if (inferPlayers.Count + dominantPlayers.Count >= 6)
                        newEvent._type = EventType.Combat;
                    if (_coreGame._teams[inferiority]._team._data.Attitude_Defense == 1 && Utility.RandomValid(_rand, 0f, 1f, 0.5f))
                        newEvent._team = inferiority;
                    else if (_coreGame._teams[inferiority]._team._data.Attitude_Defense == 2 && Utility.RandomValid(_rand, 0f, 1f, 0.75f))
                        newEvent._team = inferiority;

                    if (newEvent._team == inferiority)
                    {
                        foreach (var player in inferPlayers)
                        {
                            newEvent._membersAttack.Add(player._playerPosition);
                        }
                        foreach (var player in dominantPlayers)
                        {
                            newEvent._membersDefence.Add(player._playerPosition);
                        }
                    }
                    else
                    {
                        foreach (var player in inferPlayers)
                        {
                            newEvent._membersDefence.Add(player._playerPosition);
                        }
                        foreach (var player in dominantPlayers)
                        {
                            newEvent._membersAttack.Add(player._playerPosition);
                        }
                    }
                    events.Add(newEvent);
                }
            }
        }
        if (Utility.RandomValid(_rand, 0f, 1f, 0.5f))
            events.RemoveAt(Utility.Random(_rand, 0, events.Count));
    **/

        //发生1-1次团战事件
        num = 1;// Utility.Random(_rand, 1, 2);
        for (int i = 0; i < num; i++)
        {
            MobaEvent newEvent = new MobaEvent(_rand, EventType.Combat, 1 - inferiority);
            MobaCoreLane lane = MobaCoreLane.MidLane;
            int maxPlayer = 0;
            for (int j = 0; j < 3; j++)
            {
                int playerCount = _coreGame._teams[1 - inferiority].GetPlayersOnLane((MobaCoreLane)j).Count;
                if (maxPlayer < playerCount)
                {
                    maxPlayer = playerCount;
                    lane = (MobaCoreLane)j;
                }
            }
            newEvent._lane = lane;

            //参战人为该路双方所有选手
            foreach (var player in _coreGame._teams[1 - inferiority].GetPlayersOnLane(lane))
            {
                newEvent._membersAttack.Add(player._playerPosition);
            }
            foreach (var player in _coreGame._teams[inferiority].GetPlayersOnLane(lane))
            {
                newEvent._membersDefence.Add(player._playerPosition);
            }

            events.Add(newEvent);
        }

        if (events.Count == 0)
            return;

        //打乱事件顺序
        Utility.Shuffle(_rand, ref events);
        _allEvents.AddRange(events);

        //分配事件时间
        if (_allEvents.Count > 0)
        {
            _allEvents[0]._time = _tickCount * _coreGame._perTickTime + Utility.Random(_rand, 30, 120);
            int deltaTime = 660 / events.Count;
            for (int i = 1; i < _allEvents.Count; i++)
            {
                _allEvents[i]._time = _allEvents[i - 1]._time + Utility.Random(_rand, deltaTime - 30, deltaTime + 30);
            }
        }
        _allEvents.Sort((x, y) => (x._time.CompareTo(y._time)));
    }
}
