using UnityEngine;
using System;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using Hashtable = ExitGames.Client.Photon.Hashtable;


public class MobaEventController
{
    public enum Period
    {
        Early,
        Middle,
        Late,
        AdvantageDefence, //优势方防御阶段
    }

    public enum EventType
    {
        Kill,
        Gank,
        Combat,
        None,
    }

    public Period period
    {
        protected set;
        get;
    }

    public int inferiority //劣势方
    {
        protected set;
        get;
    }

    public int PeriodIndex
    {
        get
        {
            if (DeepLate)
                return 3;

            if (period == Period.AdvantageDefence)
                return 2;

            return (int)period;
        }
    }

    public List<int> _eventChoice;
    public int _eventChoiceIndex;

    protected System.Random _rand;
    protected MobaCoreGame _coreGame;

    public MobaEvent _currentEvent;
    protected List<MobaEvent> _allEvents;

    //protected int _earlyLateCreepBuffTeam;
    //protected int _earlyLateCreepBuffTimer;

    protected int _tickCount;
    protected int _lateCombatTick;
    protected int _lateEventNum, _lateCombatNum;

    protected bool _enterDeepLateByTime;

    protected bool _deepLate; //大后期标识,进入大后期后将分路设置无效化，开始抱团强推
    public bool DeepLate
    {
        set
        {
            _deepLate = value;
            if(value)
            {
                _lateCombatTick = _tickCount + Utility.Random(_rand, 0, 60) / _coreGame._perTickTime;
                ChangeStrategy();
                if (null != _currentEvent)
                    EndEvent();
                _allEvents.Clear();
                DebugManager.Log("进入大后期");
            }
        }
        get
        {
            return _deepLate;
        }
    }

    public bool InLate
    {
        get
        {
            return period == Period.Late || period == Period.AdvantageDefence;
        }
    }

    //Init
    public MobaEventController(MobaCoreGame coreGame)
    {
        _rand = coreGame._random;

        _eventChoice = new List<int>();

        _allEvents = new List<MobaEvent>();

        _coreGame = coreGame;
        //foreach (var team in _coreGame._teams)
        //{
        //    foreach (var player in team._players)
        //    {
        //        player.OnDestoryed = (Action<MobaCoreActor>)Action.Combine(player.OnDestoryed, new Action<MobaCoreActor>(OnPlayerDestory));
        //    }
        //}

        for (int i = 0; i < 2; i++)
        {
            if (_coreGame._teams[i]._team._data.mobaLineupData.teamInstruction.Length < 8)
                Array.Resize(ref _coreGame._teams[i]._team._data.mobaLineupData.teamInstruction, 8);
        }

        ChangePeriod(Period.Early);
    }

    public virtual void Tick(int tickCount)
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
                if(_coreGame._teams[inferiority].GetPlayersOnLane((MobaCoreLane)i).Count == 0 && _coreGame._map._creepManager.IsLaneCreepDanger(inferiority, (MobaCoreLane)i))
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

                    if(_coreGame._map._creepManager.GetLaneCreepPosition(inferiority, (MobaCoreLane)i) == targetPos)
                    {
                        foreach (var player in defenders)
                        {
                            if(null!= player.CurrentRealTask && null != _coreGame._teams[1 - inferiority]._players[(int)player._playerPosition].CurrentRealTask)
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
                if(!player.IsDead())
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

                if(lanes.Count > 0)
                {
                    //从人最多的线上抽调1个去补线
                    AutoSaveLane(1 - inferiority, lanes[0]);
                    period = Period.AdvantageDefence;
                }
            }
        }

        if(period == Period.AdvantageDefence)
        {
            //优势方防御阶段时 如果劣势方兵线被推至对面河道后，优势方重新抱团推优势路
            bool enable = true;
            for (int i = 0; i < 3; i++)
            {
                MobaCoreLane lane = (MobaCoreLane)i;
                //if (_coreGame._map._creepManager.HaveSuperInLaneCreep(inferiority, lane))
                {
                    if(!_coreGame._map.IsAtArea(inferiority, _coreGame._map._creepManager.GetLaneCreepPosition(inferiority, lane)))
                    {
                        enable = false;
                        bool assign = false;
                        foreach (var player in _coreGame._teams[1 - inferiority]._players)
                        {
                            if(null != player.CurrentRealTask && player.CurrentRealTask._taskData._targetIndex == i)
                            {
                                assign = true;
                                break;
                            }
                        }
                        if(!assign)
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

                //当模拟推进到结束前期，开始中期时，必然触发团战
                _currentEvent = new MobaEvent(_rand, EventType.Combat);
                //分配线路、参与者（每方4 - 5人）
                _currentEvent._lane = GetRandomLane();
                _currentEvent._membersAttack.AddRange(GetRandomMember(Utility.Random(_rand, 4, 6)));
                _currentEvent._membersDefence.AddRange(GetRandomMember(Utility.Random(_rand, 4, 6)));

                StartEvent();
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

                    _currentEvent = new MobaEvent(_rand, EventType.Combat, 1 - tower._side);
                    _currentEvent._lane = tower._lane;
                    _currentEvent._membersAttack.AddRange(GetRandomMember(Utility.Random(_rand, 4, 6)));
                    _currentEvent._membersDefence.AddRange(GetRandomMember(Utility.Random(_rand, 4, 6)));

                    StartEvent();
                    return;
                }
            }
        }
        else if(period == Period.Middle)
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
        else if(period == Period.Late)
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

            if(DeepLate)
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

        if(_allEvents.Count > 0)
        {
            if(tickCount * _coreGame._perTickTime >= _allEvents[0]._time)
            {
                _currentEvent = Utility.Clone(_allEvents[0]);
                StartEvent();
                _allEvents.RemoveAt(0);
            }
        }
    }

    /// <summary>
    /// 每次团战后根据局势改变战略态度
    /// </summary>
    public void ChangeStrategy(bool refreshInferiority = true)
    {
        if (refreshInferiority)
        {
            inferiority = 1; //劣势方

            if(DeepLate)
            {
                //后期时 赢了团战后 若处于劣势方则强制转为优势
                if(_coreGame._teams[0].GetDeadCount() == 5)
                {
                    _extroDeath = _coreGame._teams[0]._statistics._kills - _coreGame._teams[1]._statistics._kills + 1;
                }
                else if(_coreGame._teams[1].GetDeadCount() == 5)
                {
                    _extroDeath = _coreGame._teams[0]._statistics._kills - _coreGame._teams[1]._statistics._kills - 1;
                }
            }

            //1.根据人头判断
            if (_coreGame._teams[0]._statistics._kills - _extroDeath != _coreGame._teams[1]._statistics._kills)
            {
                if (_coreGame._teams[0]._statistics._kills - _extroDeath < _coreGame._teams[1]._statistics._kills)
                    inferiority = 0;
            }
            //2.根据经济判断
            else if (_coreGame._teams[0].GetTeamMoney() < _coreGame._teams[1].GetTeamMoney())
            {
                inferiority = 0;
            }

            //劣势方进入守势，不再越过线路最外的塔
            foreach (var player in _coreGame._teams[inferiority]._players)
            {
                player._strategyDefence = true;
            }

            foreach (var player in _coreGame._teams[1 - inferiority]._players)
            {
                player._strategyDefence = false;
            }

            DebugManager.Log(inferiority + "进入守势");
        }

        //后期时战略
        if(InLate)
        {
            //优势方会获得推线buff
            float buff = _lateCombatNum >= 1 ? 10 : 2; //打过两次团战后获得胜利buff，否则获得推线buff
            if (!DeepLate)
                buff = 1;
            else
                DebugManager.Log((1 - inferiority) + "获得" + buff + "倍推线buff");

            //根据玩家订制的推线线路推线
            List<int> lanes = _coreGame._teams[1 - inferiority]._team._data.CustomLane;
            int dominant = (int)GetDominantLane(1 - inferiority);

            if(DeepLate)
            {
                for(int i = 0; i < lanes.Count; i ++)
                {
                    lanes[i] = dominant;
                }
            }

            for (int i = 0; i < _coreGame._teams[1 - inferiority]._players.Length; i ++)
            {
                MobaCorePlayer player = _coreGame._teams[1 - inferiority]._players[i];

                player._combatBuff = buff;

                if (null == player.CurrentRealTask)
                {
                    DynamicTaskPushLane task = new DynamicTaskPushLane(player.Team);
                    task._taskData._excutePlayers.Add(player);
                    task._taskData._mannerType = MOBATaskExecuteMannerType.VeryHigh;
                    task._taskData._targetIndex = (int)MobaCoreLane.MidLane;
                    player.AssignTask(task);
                }

                player.CurrentRealTask._taskData._targetIndex = lanes[i] < 0 ? dominant : lanes[i];

                player._move._bMove = true;
            }

            //防止因补线导致的刷新策略时的频繁换线
            //for (int i = 0; i < 3; i++)
            //{
            //    if (_coreGame._teams[1 - inferiority].GetPlayersOnLane((MobaCoreLane)i).Count == 0)
            //    {
            //        List<MobaCorePlayer> players = _coreGame._teams[inferiority].GetPlayersOnLane((MobaCoreLane)i);
            //        if(players.Count == 1)
            //        {
            //            lanes[(int)players[0]._playerPosition] = i;
            //        }
            //    }
            //}

            for (int i = 0; i < _coreGame._teams[inferiority]._players.Length; i++)
            {
                MobaCorePlayer player = _coreGame._teams[inferiority]._players[i];

                player._combatBuff = 1;

                if (null == player.CurrentRealTask)
                {
                    DynamicTaskPushLane task = new DynamicTaskPushLane(player.Team);
                    task._taskData._excutePlayers.Add(player);
                    task._taskData._mannerType = MOBATaskExecuteMannerType.VeryHigh;
                    task._taskData._targetIndex = (int)MobaCoreLane.MidLane;
                    player.AssignTask(task);
                }

                if(!DeepLate)
                    player.CurrentRealTask._taskData._targetIndex = lanes[i];
                else
                {
                    if(player._playerPosition == MobaPlayerPosition.top)
                    {
                        if (dominant == 0)
                            player.CurrentRealTask._taskData._targetIndex = 2;
                        else
                            player.CurrentRealTask._taskData._targetIndex = 0;
                    }
                    else if(player._playerPosition == MobaPlayerPosition.mid)
                    {
                        if (dominant == 1)
                            player.CurrentRealTask._taskData._targetIndex = 2;
                        else
                            player.CurrentRealTask._taskData._targetIndex = 1;
                    }
                    else
                    {
                        player.CurrentRealTask._taskData._targetIndex = dominant;
                    }
                }

                player._move._bMove = true;
            }
        }

        //改变地图通过性
        _coreGame._map.UpdateAStarMap();
    }

    /// <summary>
    /// 团战时撤退,会被强制增加一些失败标记，影响局势判断
    /// </summary>
    protected int _extroDeath = 0;
    public void EscapeCombat(int count)
    {
        count = Mathf.Clamp(count, 2, count - 1);
        _extroDeath += count;
    }

    public void OnTowerDestory(MobaCoreTower tower)
    {
        if(tower._towType == MobaCoreTowerType.InhibTowerBot || tower._towType == MobaCoreTowerType.InhibTowerMid || tower._towType == MobaCoreTowerType.InhibTowerTop)
        {
            if(!DeepLate)
            {
                DeepLate = true;
            }
        }
        //内塔被破时进入中B期
        else if(tower._towType == MobaCoreTowerType.InnerTowerBot || tower._towType == MobaCoreTowerType.InnerTowerMid || tower._towType == MobaCoreTowerType.InnerTowerTop)
        {
            if (!InLate)
                ChangePeriod(Period.Late);
        }
        else
        {
            //2个外塔被破进入中B期
            if(!InLate)
            {
                if(_coreGame._map.GetDestoriedTowerCount(tower._side) >= 2)
                {
                    ChangePeriod(Period.Late);
                }
            }
            else
            {
                //中路外塔破时打野放弃打野前往劣势路
                if (tower._towType == MobaCoreTowerType.OuterTowerMid)
                {
                    MobaCorePlayer jungle = _coreGame._teams[tower._side]._players[(int)MobaPlayerPosition.jungle];
                    if (jungle.CurrentRealTask == null)
                    {
                        DynamicTaskPushLane task = new DynamicTaskPushLane(jungle.Team);
                        task._taskData._excutePlayers.Add(jungle);
                        task._taskData._mannerType = MOBATaskExecuteMannerType.VeryHigh;
                        task._taskData._targetIndex = (int)tower._lane;
                        jungle.AssignTask(task);
                    }

                    jungle = _coreGame._teams[tower._sideD]._players[(int)MobaPlayerPosition.jungle];
                    if (jungle.CurrentRealTask == null)
                    {
                        DynamicTaskPushLane task = new DynamicTaskPushLane(jungle.Team);
                        task._taskData._excutePlayers.Add(jungle);
                        task._taskData._mannerType = MOBATaskExecuteMannerType.VeryHigh;
                        task._taskData._targetIndex = (int)tower._lane;
                        jungle.AssignTask(task);
                    }
                }
            }
        }
    }

    public void AddEventChoice(int choice)
    {
        _eventChoice.Add(choice);
        _eventChoiceIndex++;
    }

    /// <summary>
    /// 获取player在中B期的清兵buff
    /// </summary>
    /// <param name="player"></param>
    /// <returns></returns>
    public float GetPlayerEarlyLateCreepAttackBuff(MobaCorePlayer player)
    {
        //if(InLate && !DeepLate)
        //{
        //    if(player._side == _earlyLateCreepBuffTeam)
        //    {
        //        if (player._side != inferiority)
        //            return MobaDataConfig._attackCreepBuffInEarlyLate[0];
        //        else
        //            return MobaDataConfig._attackCreepBuffInEarlyLate[1];
        //    }
        //}

        return 1;
    }

    protected virtual void ChangePeriod(Period period)
    {
        if (null != _currentEvent)
            EndEvent();
        _allEvents.Clear();

        DebugManager.Log("进入" + period);

        this.period = period;

        _allEvents.Clear();

        switch (period)
        {
            case Period.Early:
                CreateEarlyEvent();
                break;
            case Period.Middle:
                CreateMiddleEvent();
                break;
            case Period.Late:
                //改变策略
                ChangeStrategy();

                //进入中B期 会随着时间，双方轮流获得推线Buff，对小兵伤害*A 。优势方A = 1.3, 劣势方A = 1.2。转换时间为B，B = 120秒
                //_earlyLateCreepBuffTeam = inferiority;
                //_earlyLateCreepBuffTimer = MobaDataConfig._attackCreepTimeInEarlyLate / _coreGame._perTickTime;

                CreateLateEvent();
                break;
        }

        foreach (var team in _coreGame._teams)
        {
            team.ChangePeriod(period);
        }
    }

    protected virtual void CreateEarlyEvent()
    {
        List<MobaEvent> events = new List<MobaEvent>();

        //单杀事件
        int num = Utility.Random(_rand, 0, 4);
        for (int i = 0; i < num; i++)
        {
            MobaEvent me = new MobaEvent(_rand, EventType.Kill);
            me._lane = GetRandomLane();
            List<MobaPlayerPosition> member = new List<MobaPlayerPosition>();
            switch (me._lane)
            {
                case MobaCoreLane.TopLane:
                    member.Add(MobaPlayerPosition.top);
                    break;
                case MobaCoreLane.MidLane:
                    member.Add(MobaPlayerPosition.mid);
                    break;
                case MobaCoreLane.BotLane:
                    member.Add(MobaPlayerPosition.adc);
                    member.Add(MobaPlayerPosition.support);
                    break;
            }
            me._membersAttack.AddRange(member);
            me._membersDefence.AddRange(member);

            events.Add(me);
        }

        //因为线上态度改为动态调节，所以事件的分配改为只分配时间和发起方，具体的能否发生和参与者、线路则由触发时的态度选择决定
        //GANK事件
        for (int i = 0; i < 2; i++)
        {
            //Middle
            num = Utility.Random(_rand, 1, 3);
            for (int j = 0; j < num; j++)
            {
                MobaEvent me = new MobaEvent(_rand, EventType.Gank, i);
                me._membersAttack.Add(MobaPlayerPosition.mid);
                events.Add(me);
            }

            //Jungle
            num = Utility.Random(_rand, 1, 3);
            for (int j = 0; j < num; j++)
            {
                MobaEvent me = new MobaEvent(_rand, EventType.Gank, i);
                me._membersAttack.Add(MobaPlayerPosition.jungle);
                events.Add(me);
            }
        }

        //打乱事件顺序
        Utility.Shuffle(_rand, ref events);
        _allEvents.AddRange(events);

        //分配事件时间
        if (_allEvents.Count > 0)
        {
            _allEvents[0]._time = Utility.Random(_rand, 120, 180);
            int deltaTime = 720 / events.Count;
            for (int i = 1; i < _allEvents.Count; i++)
            {
                _allEvents[i]._time = _allEvents[i - 1]._time + Utility.Random(_rand, deltaTime - 30, deltaTime + 30);
            }
        }
        _allEvents.Sort((x, y) => (x._time.CompareTo(y._time)));

        DebugManager.Log("Early events count " + _allEvents.Count);
    }

    protected virtual void CreateMiddleEvent()
    {
        //决定了总共有多少团战事件 最少1个，最多3个
        int num = Utility.Random(_rand, 1, 4);
        for (int i = 0; i < num; i++)
        {
            //当模拟推进到结束前期，开始中期时，必然触发团战
            MobaEvent me = new MobaEvent(_rand, EventType.Combat);

            if(i == 0)
                me._time = _tickCount * _coreGame._perTickTime + Utility.Random(_rand, 120, 180);
            else
                me._time = _allEvents[_allEvents.Count - 1]._time + Utility.Random(_rand, 180, 240);

            //分配线路、参与者（每方3 - 5人）
            me._lane = GetRandomLane();
            me._membersAttack.AddRange(GetRandomMember(Utility.Random(_rand, 3, 6)));
            me._membersDefence.AddRange(GetRandomMember(Utility.Random(_rand, 3, 6)));

            _allEvents.Add(me);
        }
    }

    protected virtual void CreateLateEvent()
    {
        List<MobaEvent> events = new List<MobaEvent>();

        int num = 0;

        //中B期发生线路数量-1到线路数量次事件，每条线路上最多1次
        for (int i = 0; i < 3; i++)
        {
            List<MobaCorePlayer> inferPlayers = _coreGame._teams[inferiority].GetPlayersOnLane((MobaCoreLane)i);
            List<MobaCorePlayer> dominantPlayers = _coreGame._teams[1 - inferiority].GetPlayersOnLane((MobaCoreLane)i);
            if(inferPlayers.Count > 0 && dominantPlayers.Count > 0)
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
            //优势方参与3-5人
            int attacker = Utility.Random(_rand, 3, 6);
            newEvent._membersAttack.AddRange(GetRandomMember(attacker));
            //劣势方根据防守态度决定人数
            if(_coreGame._teams[inferiority]._team._data.Attitude_Defense == 0)
                newEvent._membersDefence.AddRange(GetRandomMember(attacker));
            else if (_coreGame._teams[inferiority]._team._data.Attitude_Defense == 1)
                newEvent._membersDefence.AddRange(GetRandomMember(Utility.Random(_rand, attacker, attacker + 1)));
            else
                newEvent._membersDefence.AddRange(GetRandomMember(5));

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

    protected virtual void StartEvent()
    {
        DebugManager.Log("Start " + _currentEvent._type + " from " + _currentEvent._team);

        //基于两队的战术态度生成GANK事件
        if (_currentEvent._type == EventType.Gank)
        {
            MobaCoreLane lane = MobaCoreLane.None;
            if (_currentEvent._membersAttack.Count > 0)
            {
                if (_currentEvent._membersAttack[0] == MobaPlayerPosition.mid)
                {
                    lane = GetLaneByAttitude(_coreGame._teams[_currentEvent._team]._team._data.Gank_Mid);
                    if (lane == MobaCoreLane.MidLane)
                        lane = Utility.RandomValid(_rand, 0f, 1f, 0.5f) ? MobaCoreLane.TopLane : MobaCoreLane.BotLane;

                    //打野全面游走时 有25%几率触发双GANK
                    if(_coreGame._teams[_currentEvent._team]._team._data.Gank_Jungle == 3)
                    {
                        if(Utility.RandomValid(_rand, 0f, 1, 0.25f))
                        {
                            _currentEvent._membersAttack.Add(MobaPlayerPosition.jungle);
                        }
                    }
                    //打野游走同一路时 有75%几率触发双GANK
                    else if(_coreGame._teams[_currentEvent._team]._team._data.Gank_Mid == _coreGame._teams[_currentEvent._team]._team._data.Gank_Jungle)
                    {
                        if (Utility.RandomValid(_rand, 0f, 1, 0.75f))
                        {
                            _currentEvent._membersAttack.Add(MobaPlayerPosition.jungle);
                        }
                    }
                }
                else if (_currentEvent._membersAttack[0] == MobaPlayerPosition.jungle)
                {
                    lane = GetLaneByAttitude(_coreGame._teams[_currentEvent._team]._team._data.Gank_Jungle);
                    //中单全面游走时 有25%几率触发双GANK
                    if (_coreGame._teams[_currentEvent._team]._team._data.Gank_Mid == 3)
                    {
                        if (Utility.RandomValid(_rand, 0f, 1, 0.25f))
                        {
                            _currentEvent._membersAttack.Add(MobaPlayerPosition.mid);
                        }
                    }
                    //中单游走同一路时 有75%几率触发双GANK
                    else if (_coreGame._teams[_currentEvent._team]._team._data.Gank_Mid == _coreGame._teams[_currentEvent._team]._team._data.Gank_Jungle)
                    {
                        if (Utility.RandomValid(_rand, 0f, 1, 0.75f))
                        {
                            _currentEvent._membersAttack.Add(MobaPlayerPosition.mid);
                        }
                    }
                }
            }

            //未触发GANK
            if(lane == MobaCoreLane.None)
            {
                EndEvent();
                return;
            }
            else
            {
                _currentEvent._lane = lane;
                List<MobaPlayerPosition> member = new List<MobaPlayerPosition>();
                switch (lane)
                {
                    case MobaCoreLane.TopLane:
                        member.Add(MobaPlayerPosition.top);
                        break;
                    case MobaCoreLane.MidLane:
                        member.Add(MobaPlayerPosition.mid);
                        break;
                    case MobaCoreLane.BotLane:
                        member.Add(MobaPlayerPosition.adc);
                        member.Add(MobaPlayerPosition.support);
                        break;
                }
                foreach (var item in member)
                {
                    if (!_currentEvent._membersAttack.Contains(item))
                        _currentEvent._membersAttack.Add(item);
                }
                _currentEvent._membersDefence.AddRange(member);
            }

            /**
            for (int i = 0; i < 2; i++)
            {
                if (_coreGame._teams[i]._team._data.mobaLineupData.teamInstruction.Length < 5)
                    Array.Resize(ref _coreGame._teams[i]._team._data.mobaLineupData.teamInstruction, 5);

                int gankMin = 1, gankMax = 2;

                //中单和打野的游走路相同，则必然分配一次组队GANK
                if (_coreGame._teams[i]._team._data.mobaLineupData.teamInstruction[0] == _coreGame._teams[i]._team._data.mobaLineupData.teamInstruction[1] && _coreGame._teams[i]._team._data.mobaLineupData.teamInstruction[0] < 3)
                {
                    MobaEvent me = new MobaEvent(_rand, EventType.Gank, i);
                    me._lane = GetLaneByAttitude(_coreGame._teams[i]._team._data.mobaLineupData.teamInstruction[0]);
                    List<MobaPlayerPosition> member = new List<MobaPlayerPosition>();
                    switch (me._lane)
                    {
                        case MobaCoreLane.TopLane:
                            member.Add(MobaPlayerPosition.top);
                            break;
                        case MobaCoreLane.MidLane:
                            member.Add(MobaPlayerPosition.mid);
                            break;
                        case MobaCoreLane.BotLane:
                            member.Add(MobaPlayerPosition.adc);
                            member.Add(MobaPlayerPosition.support);
                            break;
                    }
                    me._membersAttack.AddRange(member);
                    if (!me._membersAttack.Contains(MobaPlayerPosition.mid))
                        me._membersAttack.Add(MobaPlayerPosition.mid);
                    me._membersAttack.Add(MobaPlayerPosition.jungle);
                    me._membersDefence.AddRange(member);

                    events.Add(me);

                    gankMin -= 1;
                    gankMax -= 1;

                    int jungleGankCount = Utility.Random(_rand, gankMin, gankMax + 1);
                    for (int j = 0; j < jungleGankCount; j++)
                    {
                        MobaEvent me2 = new MobaEvent(_rand, EventType.Gank, i);
                        me2._lane = me._lane;
                        List<MobaPlayerPosition> member2 = new List<MobaPlayerPosition>();
                        switch (me2._lane)
                        {
                            case MobaCoreLane.TopLane:
                                member2.Add(MobaPlayerPosition.top);
                                break;
                            case MobaCoreLane.MidLane:
                                member2.Add(MobaPlayerPosition.mid);
                                break;
                            case MobaCoreLane.BotLane:
                                member2.Add(MobaPlayerPosition.adc);
                                member2.Add(MobaPlayerPosition.support);
                                break;
                        }
                        me2._membersAttack.AddRange(member2);
                        me2._membersAttack.Add(MobaPlayerPosition.jungle);
                        me2._membersDefence.AddRange(member2);

                        events.Add(me2);
                    }
                    int middleGankCount = Utility.Random(_rand, gankMin, gankMax + 1);
                    for (int j = 0; j < middleGankCount; j++)
                    {
                        MobaEvent me2 = new MobaEvent(_rand, EventType.Gank, i);
                        me2._lane = me._lane;
                        List<MobaPlayerPosition> member2 = new List<MobaPlayerPosition>();
                        switch (me2._lane)
                        {
                            case MobaCoreLane.TopLane:
                                member2.Add(MobaPlayerPosition.top);
                                break;
                            case MobaCoreLane.MidLane:
                                member2.Add(MobaPlayerPosition.mid);
                                break;
                            case MobaCoreLane.BotLane:
                                member2.Add(MobaPlayerPosition.adc);
                                member2.Add(MobaPlayerPosition.support);
                                break;
                        }
                        me2._membersAttack.AddRange(member2);
                        if (!me2._membersAttack.Contains(MobaPlayerPosition.mid))
                            me2._membersAttack.Add(MobaPlayerPosition.mid);
                        me2._membersDefence.AddRange(member2);

                        events.Add(me2);
                    }
                }
                else
                {
                    int jungleGankCount = _coreGame._teams[i]._team._data.mobaLineupData.teamInstruction[0] == 4 ? 0 : Utility.Random(_rand, gankMin, gankMax + 1);
                    int middleGankCount = _coreGame._teams[i]._team._data.mobaLineupData.teamInstruction[1] == 4 ? 0 : Utility.Random(_rand, gankMin, gankMax + 1);
                    int count = jungleGankCount >= middleGankCount ? jungleGankCount : middleGankCount;
                    for (int j = 0; j < count; j++)
                    {
                        MobaCoreLane jungleTarget = MobaCoreLane.None;
                        if (j < jungleGankCount)
                        {
                            jungleTarget = GetLaneByAttitude(_coreGame._teams[i]._team._data.mobaLineupData.teamInstruction[0]);
                        }

                        MobaCoreLane midTarget = MobaCoreLane.None;
                        if (j < middleGankCount)
                        {
                            midTarget = GetLaneByAttitude(_coreGame._teams[i]._team._data.mobaLineupData.teamInstruction[1]);
                            if (midTarget == MobaCoreLane.MidLane)
                                midTarget = GetLaneByAttitude(Utility.Random(_rand, 1, 3));
                        }

                        if (jungleTarget != midTarget)
                        {
                            if (jungleTarget != MobaCoreLane.None)
                            {
                                MobaEvent me = new MobaEvent(_rand, EventType.Gank, i);
                                me._lane = jungleTarget;
                                List<MobaPlayerPosition> member = new List<MobaPlayerPosition>();
                                switch (me._lane)
                                {
                                    case MobaCoreLane.TopLane:
                                        member.Add(MobaPlayerPosition.top);
                                        break;
                                    case MobaCoreLane.MidLane:
                                        member.Add(MobaPlayerPosition.mid);
                                        break;
                                    case MobaCoreLane.BotLane:
                                        member.Add(MobaPlayerPosition.adc);
                                        member.Add(MobaPlayerPosition.support);
                                        break;
                                }
                                me._membersAttack.AddRange(member);
                                me._membersAttack.Add(MobaPlayerPosition.jungle);
                                me._membersDefence.AddRange(member);

                                events.Add(me);
                            }

                            if (midTarget != MobaCoreLane.None)
                            {
                                MobaEvent me = new MobaEvent(_rand, EventType.Gank, i);
                                me._lane = midTarget;
                                List<MobaPlayerPosition> member = new List<MobaPlayerPosition>();
                                switch (me._lane)
                                {
                                    case MobaCoreLane.TopLane:
                                        member.Add(MobaPlayerPosition.top);
                                        break;
                                    case MobaCoreLane.MidLane:
                                        member.Add(MobaPlayerPosition.mid);
                                        break;
                                    case MobaCoreLane.BotLane:
                                        member.Add(MobaPlayerPosition.adc);
                                        member.Add(MobaPlayerPosition.support);
                                        break;
                                }
                                me._membersAttack.AddRange(member);
                                if (!me._membersAttack.Contains(MobaPlayerPosition.mid))
                                    me._membersAttack.Add(MobaPlayerPosition.mid);
                                me._membersDefence.AddRange(member);

                                events.Add(me);
                            }
                        }
                        else
                        {
                            if (jungleTarget != MobaCoreLane.None)
                            {
                                MobaEvent me = new MobaEvent(_rand, EventType.Gank, i);
                                me._lane = jungleTarget;
                                List<MobaPlayerPosition> member = new List<MobaPlayerPosition>();
                                switch (me._lane)
                                {
                                    case MobaCoreLane.TopLane:
                                        member.Add(MobaPlayerPosition.top);
                                        break;
                                    case MobaCoreLane.MidLane:
                                        member.Add(MobaPlayerPosition.mid);
                                        break;
                                    case MobaCoreLane.BotLane:
                                        member.Add(MobaPlayerPosition.adc);
                                        member.Add(MobaPlayerPosition.support);
                                        break;
                                }
                                me._membersAttack.AddRange(member);
                                if (!me._membersAttack.Contains(MobaPlayerPosition.mid))
                                    me._membersAttack.Add(MobaPlayerPosition.mid);
                                me._membersAttack.Add(MobaPlayerPosition.jungle);
                                me._membersDefence.AddRange(member);

                                events.Add(me);
                            }
                        }
                    }
                }
            }
            **/
        }

        _currentEvent._state = MobaEvent.State.Prepare;

        foreach (var member in _currentEvent._membersAttack)
        {
            _coreGame._teams[_currentEvent._team]._players[(int)member].mobaEvent = _currentEvent;
        }

        foreach (var member in _currentEvent._membersDefence)
        {
            _coreGame._teams[1 - _currentEvent._team]._players[(int)member].mobaEvent = _currentEvent;
        }
    }

    protected virtual void EndEvent()
    {
        DebugManager.Log("End " + _currentEvent._type + " from " + _currentEvent._team);

        if(DeepLate)
        {
            if(_currentEvent._type == EventType.Combat)
                _lateCombatNum++;

            if (_lateEventNum <= 2)
                _lateCombatTick = _tickCount + Utility.Random(_rand, 120, 240) / _coreGame._perTickTime;
            else
                _lateCombatTick = _tickCount + Utility.Random(_rand, 180, 300) / _coreGame._perTickTime;
        }

        foreach (var member in _currentEvent._membersAttack)
        {
            _coreGame._teams[_currentEvent._team]._players[(int)member].mobaEvent = null;
        }

        foreach (var member in _currentEvent._membersDefence)
        {
            _coreGame._teams[1 - _currentEvent._team]._players[(int)member].mobaEvent = null;
        }

        _currentEvent = null;

    }

    //void OnPlayerDestory(MobaCoreActor actor)
    //{
    //    if(null != _currentEvent)
    //    {
    //        MobaCorePlayer player = (MobaCorePlayer)actor;
    //        if (null != player)
    //        {
    //            if (player._side == _currentEvent._team && _currentEvent._membersAttack.Contains(player._playerPosition))
    //            {
    //                player.mobaEvent = null;
    //                _currentEvent._membersAttack.Remove(player._playerPosition);
    //            }
    //            else if (player._sideD == _currentEvent._team && _currentEvent._membersDefence.Contains(player._playerPosition))
    //            {
    //                player.mobaEvent = null;
    //                _currentEvent._membersDefence.Remove(player._playerPosition);
    //            }

    //            if(_currentEvent._membersAttack.Count == 0 || _currentEvent._membersDefence.Count == 0)
    //            {
    //                EndEvent();
    //            }
    //        }
    //    }
    //}

    /// <summary>
    /// 本方优势路
    /// </summary>
    /// <param name="team"></param>
    /// <returns></returns>
    protected MobaCoreLane GetDominantLane(int team)
    {
        int teamD = 1 - team;

        MobaCoreLane lane = MobaCoreLane.MidLane;
        MobaCoreTower tower = _coreGame._map.GetDestoriedInhibTower(teamD);
        if (null != tower)
        {
            lane = tower._lane;
        }
        else
        {
            tower = _coreGame._map.GetDestoriedInnerTower(teamD);
            if (null != tower)
            {
                lane = tower._lane;
            }
            else
            {
                tower = _coreGame._map.GetDestoriedOuterTower(teamD);
                if (null != tower)
                {
                    lane = tower._lane;
                }
            }
        }

        return lane;
    }

    protected MobaCoreLane GetRandomLane()
    {
        return (MobaCoreLane)Utility.Random(_rand, 0, 3);
    }

    protected MobaCoreLane GetLaneByAttitude(int attitude)
    {
        MobaCoreLane lane = MobaCoreLane.None;
        switch (attitude)
        {
            case 0: //GANK中路
                lane = MobaCoreLane.MidLane;
                break;
            case 1: //GANK上路
                lane = MobaCoreLane.TopLane;
                break;
            case 2: //GANK下路
                lane = MobaCoreLane.BotLane;
                break;
            case 3: //全面游走
                lane = (MobaCoreLane)Utility.Random(_rand, 0, 3);
                break;
            case 4: //不游走
                break;
        }

        return lane;
    }

    protected List<MobaPlayerPosition> GetRandomMember(int count, List<MobaPlayerPosition> members = null)
    {
        if(null == members)
            members = new List<MobaPlayerPosition>() { MobaPlayerPosition.top, MobaPlayerPosition.jungle, MobaPlayerPosition.mid, MobaPlayerPosition.adc, MobaPlayerPosition.support };
        count = members.Count - count;
        for (int i = 0; i < count; i++)
        {
            members.RemoveAt(Utility.Random(_rand, 0, members.Count));
        }

        return members;
    }

    //从人最多的线上抽调1个去补线
    protected void AutoSaveLane(int team, int lane)
    {
        for (int i = 0; i < 3; i++)
        {
            List<MobaCorePlayer> players = _coreGame._teams[team].GetPlayersOnLane((MobaCoreLane)i);
            if (players.Count >= 3)
            {
                for (int j = 0; j < players.Count; j++)
                {
                    if (!players[j].IsDead())
                    {
                        if(null == players[j].CurrentRealTask)
                        {
                            DynamicTaskPushLane task = new DynamicTaskPushLane(players[j].Team);
                            task._taskData._excutePlayers.Add(players[j]);
                            task._taskData._mannerType = MOBATaskExecuteMannerType.VeryHigh;
                            players[j].AssignTask(task);
                        }
                        players[j].CurrentRealTask._taskData._targetIndex = lane;
                        return;
                    }
                }
            }
        }
    }

    /// <summary>
    /// 处理当前事件
    /// </summary>
    /// <param name="choosed"></param>
    public void HandleEvent(int[] choosed)
    {
        _currentEvent._teamChoosed = choosed;
        Debug.Log("HandleEvent:" + choosed[0].ToString() + choosed[1].ToString());
    }
}

[Serializable]
public class MobaEvent
{
    public enum State
    {
        None,
        Prepare,
        Ready,
        Finish
    }

    public MobaEventController.EventType _type;

    public State _state;

    //事件触发时间（秒）
    public int _time;

    //事件发起方
    public int _team;

    //事件发生线路
    public MobaCoreLane _lane;

    //攻方成员
    public List<MobaPlayerPosition> _membersAttack;
    //守方成员
    public List<MobaPlayerPosition> _membersDefence;

    public int[] _teamChoosed;

    //团战两次选项开关
    public bool _twiceComtatChoice;

    public MobaEvent(System.Random random, MobaEventController.EventType type, int initiator = -1)
    {
        _type = type;
        _state = State.None;

        if (initiator < 0)
            initiator = Utility.Random(random, 0, 2);

        _team = initiator;

        _membersAttack = new List<MobaPlayerPosition>();
        _membersDefence = new List<MobaPlayerPosition>();
        _teamChoosed = new int[2]{-1,-1};
        _twiceComtatChoice = true;
    }

    public void Tick(MobaCoreGame coreGame)
    {

        List<MobaCorePlayer> attacker = new List<MobaCorePlayer>();
        List<MobaCorePlayer> defencer = new List<MobaCorePlayer>();

        foreach (var member in _membersAttack)
        {
            MobaCorePlayer player = coreGame._teams[_team]._players[(int)member];
            attacker.Add(player);
        }

        foreach (var member in _membersDefence)
        {
            MobaCorePlayer player = coreGame._teams[1 - _team]._players[(int)member];
            defencer.Add(player);
        }

        switch (_state)
        {
            case State.Prepare:
                //if(_type == MobaEventController.EventType.Combat && _twiceComtatChoice)
                //{
                //    _twiceComtatChoice = false;
                //    if (_team == 0 && !MobaGame.Instance.EventController.DeepLate) //后期不在询问是否集结
                //    {
                //        UITeamDetailsDynamicManager.Instance.ShowBattleChoice(coreGame, this);
                //        return;
                //    }
                //}

                bool ready = true;
                foreach (var player in attacker)
                {
                    if(!player._eventReady)
                    {
                        ready = false;
                        break;
                    }
                }

                if(ready)
                {
                    foreach (var player in defencer)
                    {
                        if (!player._eventReady)
                        {
                            ready = false;
                            break;
                        }
                    }
                }

                if(ready)
                {
                    _state = State.Ready;

                    //如果是AI方进攻则先判断AI是否发起该次进攻，若未发起则直接结束事件
                    if (_team == 1)
                    {
                        //GANK时 AI方所有参战英雄的总战力大于等于玩家方的总战力*0.5时攻击，否则放弃
                        if (_type == MobaEventController.EventType.Gank)
                        {
                            if (GetTotalPower(attacker) < GetTotalPower(defencer) * 0.5f)
                            {
                                _state = State.Finish;
                                return;
                            }
                        }
                        //单杀时 AI方所有参战英雄的总战力大于等于玩家方的总战力*0.7时攻击，否则放弃
                        else if (_type == MobaEventController.EventType.Kill)
                        {
                            if (GetTotalPower(attacker) < GetTotalPower(defencer) * 0.7f)
                            {
                                _state = State.Finish;
                                return;
                            }
                        }
                    }

                    if (MobaGame.Exists)
                    {
                        MobaGame.Instance._bPlay = false;
                    }

                    //暂停模拟弹出UI TODO聚焦动画 不然太突兀
                    if (GameManager.Instance._gameMode == GameMode.Club)
                        UITeamDetailsDynamicManager.Instance.ShowBattle(coreGame, this);
                    else if(GameManager.Instance._gameMode == GameMode.Career)
                    {
                        UITeamDetailsDynamicManager.Instance.ShowBattleNew(coreGame, this);
                        //List<MobaCorePlayer> self = new List<MobaCorePlayer>();
                        //List<MobaCorePlayer> op = new List<MobaCorePlayer>();

                        //if (this._team == coreGame._myTeamIndex)
                        //{
                        //    foreach (var member in this._membersAttack)
                        //    {
                        //        self.Add(coreGame._teams[0]._players[(int)member]);
                        //    }
                        //    foreach (var member in this._membersDefence)
                        //    {
                        //        op.Add(coreGame._teams[1]._players[(int)member]);
                        //    }
                        //}
                        //else
                        //{
                        //    foreach (var member in this._membersDefence)
                        //    {
                        //        self.Add(coreGame._teams[0]._players[(int)member]);
                        //    }
                        //    foreach (var member in this._membersAttack)
                        //    {
                        //        op.Add(coreGame._teams[1]._players[(int)member]);
                        //    }
                        //}

                        //EMMobaWarChessManager.Instance.Init(coreGame._random, self, op ,this);
                    }
                       
                }

                break;
        }
    }

    float GetTotalPower(List<MobaCorePlayer> players)
    {
        float power = 0;

        foreach (var player in players)
        {
            power += player.BattlePower;
        }

        return power;
    }

    public void SetTeamChoosed(int choosed)
    {
        _teamChoosed[MobaGame.Instance.GetCoreGame()._myTeamIndex] = choosed;

        Hashtable playerProp = new Hashtable();
        playerProp["MobaGame_EventID" + MobaGame.Instance.GetCoreGame()._tickCount.ToString()] = _teamChoosed;
        PhotonNetwork.LocalPlayer.SetCustomProperties(playerProp);
    }
}