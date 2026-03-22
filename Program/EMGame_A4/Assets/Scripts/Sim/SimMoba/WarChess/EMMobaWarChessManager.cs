using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EMMobaWarChessManager : SingletonMonoBehaviour<EMMobaWarChessManager>
{
    //行动值区间
    public const float MAX_ACTVALUE = 100;
    public const float MIN_ACTVALUE = -25;
    //撤退最低无伤回合数
    public const int ESCAPE_REQUIRE_ROUNDS = 2;

    public enum Mode
    {
        Sim,
        Battle,
        Debug
    }

    public bool _isTest;

    public EMMobaWarChessRender _render;

    [HideInInspector]
    public List<EMMobaWarChessRole> _roles;

    [HideInInspector]
    public EMMobaWarChessMap _map;

    [HideInInspector]
    public EMMobaWarChessRole _currentPlayer;
    [HideInInspector]
    public uint _currentSkill;

    public System.Random _random;
    public MobaEvent MobaEvent
    {
        private set;
        get;
    }

    private EMCareerGame _careerGameData;
    public EMCareerGame _careerGame
    {
        get
        {
            return _careerGameData;
        }

        set
        {
            _careerGameData = value;
        }
    }

    public bool _teamControll = true;

    public Mode _mode = Mode.Sim;
    public bool _useAssetBundle;
    public EMMobaWarChessTestData _testData;

    public float _actValueSpeed = 5;

    protected EMMobaWarChessTower _tower;
    protected bool _showTower;
    public float _towerAttackRange = 2.5f;
    public float _towerActSpeed = 100;
    public float _towerPower = 100;

    //记录经验数,金币数,精神变化,压力变化
    protected List<List<List<float>>> _expAndGold;

    [HideInInspector]
    public bool _pause;

    protected bool _uiPause;
    public bool UIPause
    {
        set
        {
            _uiPause = value;
            _render._ui.ShowBlackBg(value);
        }
        get
        {
            return _uiPause;
        }
    }

    public bool Pause
    {
        get
        {
            return _pause || UIPause;
        }
    }

    public bool QuickPass
    {
        private set;
        get;
    }

    public bool Inited
    {
        private set;
        get;
    }

    public bool AttackerEscaped
    {
        private set;
        get;
    }

    public int _winTeam
    {
        private set;
        get;
    }

    public bool isInferiority
    {
        protected set;
        get;
    }

    public EMGameMobaWarChessState state
    {
        protected set;
        get;
    }

    protected Coroutine _proceedCO;
    protected bool _attackerCheck;

    void Start()
    {
        if (MobaGame.Exists)
            _mode = Mode.Sim;
        else
        {
            _mode = Mode.Battle;
        }

#if UNITY_EDITOR
        if (_isTest)
            _mode = Mode.Debug;
#endif

        if (_mode == Mode.Debug)
        {
            InitDebug();
        }
        else if(_mode == Mode.Battle)
        {
            InitBattle();
        }
        else
        {
            Show(false);
        }
    }

    private float _quickPlayForceEndTimer;
    void Update()
    {
#if UNITY_EDITOR
        if(Input.GetKeyDown(KeyCode.F))
        {
            if(!QuickPass)
            {
                if (null != _currentPlayer)
                    _currentPlayer.FinishAction();

                foreach (var role in _roles)
                {
                    role.IsAuto = true;
                }

                QuickPlay();
            }
        }

        if(Input.GetKey(KeyCode.P))
        {
            List<EMMobaWarChessSkillLogData> data = new List<EMMobaWarChessSkillLogData>();
            _currentPlayer.AddBuff(1, _currentPlayer._player, new CfgCareerTalent.CfgCareerTalentEffect() { _type = CfgCareerTalent.TalentEffectType.LockMove , _value = new List<CfgCareerTalent.CfgCareerTalentValue>()}, ref data);
            _currentPlayer.AddBuff(1, _currentPlayer._player, new CfgCareerTalent.CfgCareerTalentEffect() { _type = CfgCareerTalent.TalentEffectType.LockAct, _value = new List<CfgCareerTalent.CfgCareerTalentValue>() }, ref data);
            _currentPlayer.AddBuff(1, _currentPlayer._player, new CfgCareerTalent.CfgCareerTalentEffect() { _type = CfgCareerTalent.TalentEffectType.LockSkill, _value = new List<CfgCareerTalent.CfgCareerTalentValue>() }, ref data);
            _currentPlayer.AddBuff(1, _currentPlayer._player, new CfgCareerTalent.CfgCareerTalentEffect() { _type = CfgCareerTalent.TalentEffectType.LockAttack, _value = new List<CfgCareerTalent.CfgCareerTalentValue>() }, ref data);
        }
#endif

        //快速模拟时 若超过两分钟未模拟完则强制结束
        if(QuickPass && !_render._ui._result.gameObject.activeSelf)
        {
            _quickPlayForceEndTimer += Time.deltaTime;
            if(_quickPlayForceEndTimer / 100 >= 120)
            {
                QuickPass = false;
                EscapeFromBattle();
            }
        }
    }

    public int _x1, _y1, _x2, _y2;
    [ContextMenu("FindWay")]
    void FindWay()
    {
        Debug.Log("___________________________________");
        foreach (var item in FindPath(_x1, _y1, _x2, _y2))
        {
            Debug.Log(item.position.Vector2);
        }
    }

    public void Show(bool show)
    {
        if (MobaGame.Exists)
        {
            MobaGame.Instance._bPlay = !show;
            MobaGame.Instance._camera.enabled = !show;
        }

        if (!show)
        {
            if(null != _proceedCO)
                StopCoroutine(_proceedCO);

            Inited = false;

            if (null != _roles)
            {
                foreach (var role in _roles)
                {
                    role._player.SetRole(null);
                }
            }

            if (null != MobaEvent)
            {
                MobaEvent._state = MobaEvent.State.Finish;
            }

            if (MobaGame.Exists)
            {
                MobaUIController.Instance.gameObject.SetActive(true);
                MobaUIMain.Instance.gameObject.SetActive(true);
                MobaGame.Instance._bPlay = true;
                MobaGame.Instance.ShowBlurEffect(false);
            }
        }

        gameObject.SetActive(show);
    }

    public void Init(System.Random random, List<MobaCorePlayer> selfPlayers, List<MobaCorePlayer> opPlayers, MobaEvent mobaEvent, bool quickPlay = false)
    {
        Inited = true;
        _pause = UIPause = false;
        AttackerEscaped = false;
        _attackerCheck = false;
        QuickPass = false;
        _winTeam = 0;
        _quickPlayForceEndTimer = 0;

        this._random = random;
        MobaEvent = mobaEvent;

        Show(true);

        if(quickPlay)
            QuickPlay();

        //TODO 确定地图障碍
        CfgChampionObstacle cfgObstacle = ModChampionObstacleManager.Instance.ChampionObstacles[Utility.Random( this._random, 0, ModChampionObstacleManager.Instance.ChampionObstacles.Count)];

        _map = new EMMobaWarChessMap(cfgObstacle);

        _showTower = false;
        //单杀和Gank时 防守路拥有防御塔的话，防御塔参战
        if (mobaEvent._type != MobaEventController.EventType.Combat)
        {
            _tower = new EMMobaWarChessTower();

            int defenseTeam = 1 - mobaEvent._team;
            if (_mode == Mode.Sim)
            {
                MobaCorePlayer player = MobaGame.Instance.GetCoreGame()._teams[defenseTeam]._players[(int)mobaEvent._membersDefence[0]];
                foreach (var tower in MobaGame.Instance.GetCoreGame()._map._towers[defenseTeam])
                {
                    if (!tower.Value.IsDead() && MobaCoreMap.Distance(tower.Value, player) <= 5)
                    {
                        _showTower = true;
                        break;
                    }
                }
            }
            else if (_mode == Mode.Debug)
            {
                if (_testData._haveTower)
                {
                    _showTower = true;
                }
            }
            else
            {
                _showTower = true;
            }

            if(_showTower)
            {
                _tower.Init(defenseTeam, _towerActSpeed, _towerAttackRange, _towerPower);
            }
        }

        if (_showTower)
        {
            _render._towerRender.Init(_tower, mobaEvent);
        }

        _roles = new List<EMMobaWarChessRole>();

        List<MobaCorePlayer> self = selfPlayers;
        List<MobaCorePlayer> op = opPlayers;

#region Position

        List<CfgChampionDistributionItem> selfPositions, opPositions;

        if (MobaEvent._type == MobaEventController.EventType.Combat)
        {
            //两队的开战值
            float selfPower = GetTeamBattlePower(self, op);
            float opPower = GetTeamBattlePower(op, self);

            //中B期开战值受线上态度影响
            if(MobaGame.Exists && MobaGame.Instance.EventController.period == MobaEventController.Period.Late)
            {
                float value = 2 *(1 + MobaGame.Instance.GetCoreGame()._teams[0]._team._data.Attitude_Defense);
                selfPower += Utility.Random(_random, -value, value);
                value = 2 * (1 + MobaGame.Instance.GetCoreGame()._teams[1]._team._data.Attitude_Defense);
                opPower += Utility.Random(_random, -value, value);
            }

            //开战站位值影响站位分布
            state = EMGameMobaWarChessState.Balance;
            isInferiority = false;
            //均势
            if (selfPower - opPower <= 5 && selfPower - opPower >= -5)
            {
                state = EMGameMobaWarChessState.Balance;
            }
            //大优
            else if (selfPower - opPower > 15)
            {
                state = EMGameMobaWarChessState.BigAdvantage;
            }
            else if(selfPower - opPower > 10)
            {
                state = EMGameMobaWarChessState.Advantage;
            }
            //小优
            else if (selfPower - opPower > 5)
            {
                state = EMGameMobaWarChessState.SmallAdvantage;
            }
            //大劣
            else if (selfPower - opPower < -15)
            {
                isInferiority = true;
                state = EMGameMobaWarChessState.BigAdvantage;
            }
            else if(selfPower - opPower < -10)
            {
                isInferiority = true;
                state = EMGameMobaWarChessState.Advantage;
            }
            //小劣
            else if (selfPower - opPower < -5)
            {
                isInferiority = true;
                state = EMGameMobaWarChessState.SmallAdvantage;
            }

            List<CfgChampionDistribution> distributions = ModChampionDistributionManager.Instance.GetAvaliableDis(state);
            CfgChampionDistribution distribution = distributions[Utility.Random(this._random, 0, distributions.Count)];
            if (!isInferiority)
            {
                selfPositions = GetTeamPositions(self, distribution._team1);
                opPositions = GetTeamPositions(op, distribution._team2);
            }
            else
            {
                selfPositions = GetTeamPositions(self, distribution._team2);
                opPositions = GetTeamPositions(op, distribution._team1);

                for (int i = 0; i < selfPositions.Count; i++)
                {
                    selfPositions[i]._position.x = _map._width - 1 - selfPositions[i]._position.x;
                }
                for (int i = 0; i < opPositions.Count; i++)
                {
                    opPositions[i]._position.x = _map._width - 1 - opPositions[i]._position.x;
                }
            }
        }
        else
        {
            selfPositions = new List<CfgChampionDistributionItem>();
            opPositions = new List<CfgChampionDistributionItem>();

            if(mobaEvent._team == 0)    //team1是攻击方
            {
                SetTeamPositionsGank(0, self, op, ref selfPositions, ref opPositions);
            }
            else  //team2是攻击方
            {
                SetTeamPositionsGank(1, op, self, ref opPositions, ref selfPositions);
            }
        }

        //处理重复站位和障碍物占用站位的情况
        CheckPositionValidity(selfPositions, opPositions, _map);

#endregion

        for (int i = 0; i < self.Count; i++)
        {
            EMMobaWarChessRole role = new EMMobaWarChessRole();
            role.Init(self[i], selfPositions[i]);
            _roles.Add(role);
        }
        for (int i = 0; i < op.Count; i++)
        {
            EMMobaWarChessRole role = new EMMobaWarChessRole();
            role.Init(op[i], opPositions[i]);
            _roles.Add(role);
        }

        foreach (var role in _roles)
        {
            role.RefreshCollocation();
        }

        //Gank时行动值修正
        if (mobaEvent._type == MobaEventController.EventType.Gank)
        {
            //参战选手按意识排序赋予初始行动值
            List<EMMobaWarChessRole> roles = new List<EMMobaWarChessRole>();
            roles.AddRange(_roles);
            roles.Sort((y, x) => (x._player.GetPlayerAttribute(EMGameAblilityMoba.consciousness).CompareTo(y._player.GetPlayerAttribute(EMGameAblilityMoba.consciousness))));
            if (roles.Count > 0) //第1名 70-80
                roles[0].ChangeActValue(Utility.Random(_random, 70f, 80f) - roles[0].actValue);
            if (roles.Count > 1) //第2名 60-70
                roles[1].ChangeActValue(Utility.Random(_random, 60f, 70f) - roles[1].actValue);
            if (roles.Count > 2) //第3名 50-60
                roles[2].ChangeActValue(Utility.Random(_random, 50f, 60f) - roles[2].actValue);
            if (roles.Count > 3) //第4名 30-40
                roles[3].ChangeActValue(Utility.Random(_random, 30f, 40f) - roles[3].actValue);
            if (roles.Count > 4) //第5名 25-30
                roles[4].ChangeActValue(Utility.Random(_random, 25f, 30f) - roles[4].actValue);
            //其他 20-25
            for(int i = 5; i < roles.Count; i ++)
                roles[i].ChangeActValue(Utility.Random(_random, 20f, 25f) - roles[i].actValue);

            float valueAttacker = 0, valueDefender = 0;
            int numAttacker = 0, numDefender = 0;
            foreach (var role in roles)
            {
                if (role._player._side == MobaEvent._team)
                {
                    valueAttacker += role._player.GetPlayerAttribute(EMGameAblilityMoba.consciousness);
                    numAttacker++;
                }
                else
                {
                    valueDefender += role._player.GetPlayerAttribute(EMGameAblilityMoba.consciousness);
                    numDefender++;
                }
            }
            valueAttacker = valueAttacker / numAttacker;
            valueDefender = valueDefender / numDefender;

            //进攻方获得一回合的初始行动值buff 重置行动条=A，A= (攻击方的参与人中的平均意识 - 防守方的参与人中的平均意识)*5+20 。A取值范围[0,70]
            foreach (var role in roles)
            {
                if(role._player._side == MobaEvent._team)
                {
                    float value = Mathf.Clamp((valueAttacker - valueDefender) * 5 + 20, 0, 70);
                    if (value > 0)
                    {
                        List<EMMobaWarChessSkillLogData> log = null;
                        role.AddBuff(1, role._player, new CfgCareerTalent.CfgCareerTalentEffect()
                        {
                            _type = CfgCareerTalent.TalentEffectType.LimitSelfActValue,
                            _value = new List<CfgCareerTalent.CfgCareerTalentValue>()
                            { new CfgCareerTalent.CfgCareerTalentValue() { _type = CfgCareerTalent.TalentFormulaType.Value, _value = value} }
                                }, ref log);
                    }
                }
            }
        }

        _render.Init(_roles, _tower, _map._width, _map._height, _map);
        _render._towerRender.Show(_showTower);
        UIPause = false;

        _expAndGold = new List<List<List<float>>>();
        for (int i = 0; i < 2; i++)
        {
            List<List<float>> data = new List<List<float>>();
            for (int j = 0; j < 5; j++)
            {
                data.Add(new List<float>() { 0, 0, 0, 0});
            }
            _expAndGold.Add(data);
        }

        if(!QuickPass && GameManager.Instance._careerGame != null && !GameManager.Instance.GetTutorialManager().CheckTutorial("CareerBattle"))
        {
            _render.ShowBlurEffect(true);
            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerTutorialBattle, UIManager.CanvasType.moba_warchess_top, new Action(()=>
            {
                _render.ShowBlurEffect(false);
                GameManager.Instance.GetTutorialManager().CloseTutorial("CareerBattle");
                _proceedCO = StartCoroutine(Process());
            }));
        }
        else
            _proceedCO = StartCoroutine(Process());
    }

    public void QuickPlay()
    {
        QuickPass = true;
        _render._ui._deepBlackBg.SetActive(true);

        if(MobaGame.Exists)
        {
            _render._ui._deepBlackBg.transform.Find("Content/Warning").gameObject.SetActive(true);
        }

        Time.timeScale = 100;
    }

#region Player Command

#region Attack

    protected uint _skillSelected;

    public void UseSkill(int x, int y)
    {
        if (null != _currentPlayer)
        {
            //检查目标的有效性
            CfgCareerTalent cfgTalent = GetCfgTalent(_skillSelected);
            if (null == cfgTalent)
                return;

            if (cfgTalent._targetCount == CfgCareerTalent.TalentTargetCount.Single)
            {
                if (cfgTalent._target == CfgCareerTalent.TalentTarget.Enemy)
                {
                    EMMobaWarChessRole target = GetTargetRoleByMapPosition(x, y);
                    if (target == null || target._player._side == _currentPlayer._player._side)
                        return;
                }
                else if (cfgTalent._target == CfgCareerTalent.TalentTarget.Friend)
                {
                    EMMobaWarChessRole target = GetTargetRoleByMapPosition(x, y);
                    if (target == null || target._player._side != _currentPlayer._player._side)
                        return;
                }
            }

            EMMobaWarChessActionAttack action = new EMMobaWarChessActionAttack(_currentPlayer);
            action._target = new Position2Int(x, y);
            action._skill = _skillSelected;
            _currentPlayer.SetAction(action);
        }
    }

    public void ShowSkill(uint skillID)
    {
        if (null == _currentPlayer)
            return;

        if (_currentPlayer.IsAuto)
            return;

        CfgCareerTalent cfgTalent = null;

        if (skillID == 0)
        {
            //英雄技巧自带技能
            skillID = _currentPlayer._player._mobaPlayerChampionNew._skillAttack;
        }

        _currentSkill = skillID;

        cfgTalent = GetCfgTalent(skillID);
        _skillSelected = skillID;

        if (null == cfgTalent)
            return;

        //if (cfgTalent._target == CfgCareerTalent.TalentTarget.Self || cfgTalent._range == -1)
        //{
        //    skillRange.Add(_currentPlayer.position);
        //}
        //else
        //{
        //    int range = cfgTalent._range;
        //    if (range == 0)
        //    {
        //        range = (int)_currentPlayer._player._mobaPlayerChampionNew.GetBaseAbility(EMMobaChampionAbility.AtkRange);
        //    }

        //    //这是可以攻击的格子
        //    //skillRange = GetAttackRange(_currentPlayer._x, _currentPlayer._y, range, cfgTalent._cross);
        //    //这是全部范围格子
        //    skillRange = GetAttackableRange(_currentPlayer._x, _currentPlayer._y, range, cfgTalent._cross);
        //}

        float range = cfgTalent._range;
        if (range == 0)
        {
            range = _currentPlayer._player._mobaPlayerChampionNew.GetBaseAbility(EMMobaChampionAbility.AtkRange);
        }


        List<EMMobaWarChessRole> targets = new List<EMMobaWarChessRole>();
        if (cfgTalent._target == CfgCareerTalent.TalentTarget.Enemy)
            targets.AddRange(GetEnemyInMoveRange(_currentPlayer._player._sideD, _currentPlayer._x, _currentPlayer._y, range));
        else if (cfgTalent._target == CfgCareerTalent.TalentTarget.Self)
            targets.Add(GetTargetRoleByMapPosition(_currentPlayer._x, _currentPlayer._y));
        else if(cfgTalent._target == CfgCareerTalent.TalentTarget.Friend)
            targets.AddRange(GetEnemyInMoveRange(_currentPlayer._player._side, _currentPlayer._x, _currentPlayer._y, range));
        else
        {
            targets.AddRange(GetEnemyInMoveRange(_currentPlayer._player._sideD, _currentPlayer._x, _currentPlayer._y, range));
            targets.AddRange(GetEnemyInMoveRange(_currentPlayer._player._side, _currentPlayer._x, _currentPlayer._y, range));
        }

        _render._mapRender.ShowSkillRange(_currentPlayer.position, range, targets);
    }

#endregion

#region Move
    public void Move(int x, int y)
    {
        if (null != _currentPlayer)
        {
            EMMobaWarChessActionMove action = new EMMobaWarChessActionMove(_currentPlayer);
            action._target = new Position2Int(x, y);
            _currentPlayer.SetAction(action);

            //int cost = GetDistance(new Position2Int(x, y), _currentPlayer.position);

            //TODO render move 动画播放完后再执行data的finish
            //_render.Move(x, y);

            //_currentPlayer.FinishMove(cost, x, y);

            //_render._ui.ShowOperate(true, _currentPlayer, _currentPlayer.IsAuto);
        }
    }

    public void ShowMovePath(int x, int y)
    {
        if (null != _currentPlayer)
        {
            if (_currentPlayer.IsAuto)
                return;

            List<EMMobaWarChessTile> pathTiles = EMMobaWarChessManager.Instance.FindPathBySide(_currentPlayer._x, _currentPlayer._y, x, y, _currentPlayer._player._side);
            if (pathTiles.Count >= 2) //不可达
            {
                List<Vector2> path = new List<Vector2>();
                for (int i = pathTiles.Count - 1; i >= 0; i--)
                {
                    path.Add(new Vector2(pathTiles[i]._x, pathTiles[i]._y));
                }
                EMMobaWarChessManager.Instance._render._mapRender.ShowMovePath(path);
            }
        }
    }

    public void ShowMove(int range)
    {
        if (null == _currentPlayer)
            return;

        if (_currentPlayer.IsAuto)
            return;

        List<Position2Int> movePos = GetMoveRange(_currentPlayer._x, _currentPlayer._y, range, _currentPlayer._player._side);
        List<Position2Int> cantPos = GetMoveRangeCantMove(_currentPlayer._x, _currentPlayer._y, range);
        for (int i = movePos.Count - 1; i >= 0; i--)
        {
            if (cantPos.Contains(movePos[i]))
                movePos.RemoveAt(i);
        }

        _render._mapRender.ShowMoveRange(_currentPlayer.position, movePos, cantPos);
    }

#endregion

    public void EndRound()
    {
        if(null != _currentPlayer)
        {
            _currentPlayer.Wait();
        }
    }

    public void RoleDie(EMMobaWarChessRole role)
    {
        if (null == role)
            return;

        if(role.Destory())
        {
            _render.Destory(_render.GetRoleByData(role));

            //处理经验和经济
            float expTotal = MobaDataConfig._expHaveKill;

            int count = 0;
            foreach (var r in _roles)
            {
                if(!r._player.IsDead() && r._player._side != role._player._side)
                {
                    count++;
                }
            }

            //平分经验
            foreach (var r in _roles)
            {
                if (!r._player.IsDead() && r._player._side != role._player._side)
                {
                    float exp = expTotal / count;
                    r._player.AddExprience(exp);
                    _expAndGold[role._player._sideD][(int)r._player._playerPosition][0] += exp;
                }
            }

            //击杀者金钱
            if(null != role._player._lastAttacker)
            {
                foreach (var r in _roles)
                {
                    if(r._player._side == role._player._lastAttacker._side && r._player._playerPosition == role._player._lastAttacker._playerPosition)
                    {
                        r._killAmount++; //记录击杀
                        r._player.AddGoldHave(MobaDataConfig._goldHaveKill);
                        _expAndGold[role._player._sideD][(int)r._player._playerPosition][1] += MobaDataConfig._goldHaveKill;
                    }
                }
            }
            //助攻者金钱
            foreach (var a in role._player._attacksDamage)
            {
                if(a.Key is MobaCorePlayer)
                {
                    EMMobaWarChessRole r = (a.Key as MobaCorePlayer).GetRole();
                    if(r != null)
                    {
                        r._player.AddGoldHave(MobaDataConfig._goldHaveAssist);
                        _expAndGold[role._player._sideD][(int)r._player._playerPosition][1] += MobaDataConfig._goldHaveAssist;
                    }
                }
            }

            _render._ui.RefreshPlayerDeatil();
            if (BattleCheck())
            {
                if(MobaEvent._type != MobaEventController.EventType.Combat && !QuickPass && _winTeam == MobaEvent._team && !AttackerCheck())
                {
                    //进攻方全体都不在塔下时才可结束战斗
                    _attackerCheck = true;
                }
                else
                {
                    StopCoroutine(_proceedCO);
                    StartCoroutine(DelayToEnd());
                }
            }
        }
    }


    /// <summary>
    /// 两点间距
    /// </summary>
    /// <param name="from"></param>
    /// <param name="to"></param>
    /// <returns></returns>
    public int GetDistance(Position2Int from, Position2Int to)
    {
        int pathCount = FindPath(from.x, from.y, to.x, to.y).Count;

        if (pathCount == 0)
            return int.MaxValue;

        return pathCount - 1;
    }

    /// <summary>
    /// 两点间距(考虑穿透)
    /// </summary>
    /// <param name="from"></param>
    /// <param name="to"></param>
    /// <returns></returns>
    public int GetDistance(Position2Int from, Position2Int to, int side)
    {
        int pathCount = FindPathBySide(from.x, from.y, to.x, to.y, side).Count;

        if (pathCount == 0)
            return int.MaxValue;

        return pathCount - 1;
    }

    /// <summary>
    /// 两个英雄间距
    /// </summary>
    /// <param name="r1"></param>
    /// <param name="r2"></param>
    /// <returns></returns>
    public int GetDistance(EMMobaWarChessRole r1, EMMobaWarChessRole r2)
    {
        return GetDistance(r1.position, r2.position);
    }

    public List<Position2Int> GetMoveRange(int x, int y, int moveRange, int side)
    {
        List<Position2Int> result = new List<Position2Int>();

        if (moveRange > 0)
        {
            for (int i = 0; i < _map._width; i++)
            {
                for (int j = 0; j < _map._height; j++)
                {
                    if (Mathf.Abs(i - x) + Mathf.Abs(j - y) <= moveRange)
                    {
                        if (!_map.GetTile(i, j).CannotPass)
                        {
                            if (GetDistance(new Position2Int(x, y), new Position2Int(i, j), side) <= moveRange)
                            {
                                result.Add(new Position2Int(i, j));
                            }
                        }
                    }
                }
            }
        }

        return result;
    }

    public List<Position2Int> GetMoveRangeCantMove(int x, int y, int moveRange)
    {
        List<Position2Int> result = new List<Position2Int>();

        if (moveRange > 0)
        {
            for (int i = 0; i < _map._width; i++)
            {
                for (int j = 0; j < _map._height; j++)
                {
                    if (Mathf.Abs(i - x) + Mathf.Abs(j - y) <= moveRange)
                    {
                        if (_map.GetTile(i, j).CannotPass)
                        {
                            if (GetDistance(new Position2Int(x, y), new Position2Int(i, j)) <= moveRange)
                            {
                                result.Add(new Position2Int(i, j));
                            }
                        }
                    }
                }
            }
        }

        return result;
    }

    public List<Position2Int> GetAttackableRange(int x, int y, int range, bool isCross)
    {
        List<Position2Int> result = new List<Position2Int>();
        if (isCross)
        {
            for (int i = x + 1; i <= x + range; i++)
            {
                if (i < _map._width)
                    result.Add(new Position2Int(i, y));
            }
            for (int i = x - 1; i >= x - range; i--)
            {
                if (i >= 0)
                    result.Add(new Position2Int(i, y));
            }
            for (int i = y + 1; i <= y + range; i++)
            {
                if (i < _map._height)
                    result.Add(new Position2Int(x, i));
            }
            for (int i = y - 1; i >= y - range; i--)
            {
                if (i >= 0)
                    result.Add(new Position2Int(x, i));
            }
        }
        else
        {
            for (int i = 0; i < _map._width; i++)
            {
                for (int j = 0; j < _map._height; j++)
                {
                    if (Mathf.Abs(i - x) + Mathf.Abs(j - y) <= range)
                    {
                        result.Add(new Position2Int(i, j));
                    }
                }
            }
        }

        int side = _currentPlayer._player._side;
        for (int i = result.Count - 1; i >= 0; i--)
        {
            bool invalid = false;
            foreach (var position in Utility.GetPathPositionInSquare(new Position2Int(x, y), result[i]))
            {
                EMMobaWarChessRole role = GetTargetRoleByMapPosition(position.x, position.y);
                if (null != role && role._player._side != side)
                {
                    invalid = true;
                    break;
                }
            }

            if (invalid)
                result.RemoveAt(i);
        }

        return result;
    }

    /// <summary>
    /// 范围内可攻击位置
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="atkRange"></param>
    /// <returns></returns>
    public List<Position2Int> GetAttackRange(int x, int y, float atkRange, bool isCross, bool blocking = true)
    {
        List<Position2Int> result = new List<Position2Int>();

        if (atkRange > 0)
        {
            int side = _currentPlayer._player._side;

            foreach (var item in _roles)
            {
                if (item._player._side == side || item._player.IsDead())
                    continue;

                Position2Int from = new Position2Int(x, y);
                Position2Int to = item.position;

                bool inRange = false;
                if(isCross)
                {
                    inRange = ((x == item._x && Mathf.Abs(from.y - to.y) <= atkRange) || (y == item._y && Mathf.Abs(from.x - to.x) <= atkRange));
                }
                else
                {
                    //inRange = Mathf.Abs(from.x - to.x) + Mathf.Abs(from.y - to.y) <= atkRange;
                    inRange = Vector2.Distance(from.Vector2, to.Vector2) <= atkRange;
                }

                if (inRange)
                {
                    //不考虑阻挡
                    //if (blocking)//考虑阻挡时 检查两格连线的路径格子中是否存在对方英雄，有的话则无法攻击
                    //{ 
                    //    bool invalid = false;
                    //    foreach (var position in Utility.GetPathPositionInSquare(new Position2Int(x, y), item.position))
                    //    {
                    //        EMMobaWarChessRole role = GetTargetRoleByMapPosition(position.x, position.y);
                    //        if (null != role && role._player._side != side)
                    //        {
                    //            invalid = true;
                    //            break;
                    //        }
                    //    }

                    //    if (invalid)
                    //        continue;
                    //}

                    result.Add(item.position);
                }
            }
        }

        return result;
    }

    public List<EMMobaWarChessRole> GetEnemyInMoveRange(int sideD, int x, int y, float range)
    {
        List<EMMobaWarChessRole> result = new List<EMMobaWarChessRole>();
        foreach (var role in _roles)
        {
           float distance = role.position.Distance(new Position2Int(x, y));
            if (!role._player.IsDead() && role._player._side == sideD && range >= distance)
                result.Add(role);
        }
        return result;
    }

#endregion

    public void EscapeFromBattle()
    {
        _winTeam = 1 - MobaEvent._team;

        AttackerEscaped = true;

        foreach (var role in _roles)
        {
            if(!role._player.IsDead() && role._player._side == 1 - _winTeam)
            {
                EMMobaWarChessRoleRender roleRender = _render.GetRoleByData(role);
                if(null != roleRender)
                {
                    _render._ui.PopText(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.RETREAT"), 1, _render._mapRender.GetPosition(role._x, role._y));
                    roleRender.Escape();
                }
            }
        }

        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_BattleEscape, false, 0);

        StopCoroutine(_proceedCO);
        StartCoroutine(DelayToEnd());
    }

    IEnumerator Process()
    {
        yield return null;

        while (true)
        {
            while (Pause)
            {
                yield return null;
            }

            if (_showTower)
            {
                while(_tower.Tick())
                {
                    while(Pause)
                    {
                        yield return null;
                    }

                    yield return null;
                }
            }

            foreach (var role in _roles)
            {
                if (role.Tick())
                {
                    _currentPlayer = role;
                    _render._gameCamera.GetComponent<EMMobaWarChessCameraControl>().FollowTarget(_currentPlayer);
                    if(!_attackerCheck || QuickPass)
                        _render._ui.ShowOperate(role);
                    else
                    {
                        List<UICareerDialogueCustom.DialogData> data = new List<UICareerDialogueCustom.DialogData>();
                        data.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.RETREAT_WARNING") });
                        UICareerDialogueCustom.Show(data, new UICareerDialogueCustom.OnDialogComplete((b) => { _render._ui.ShowOperate(role); }), UIManager.CanvasType.moba_warchess_top)._single = true;
                    }

                    while(Pause)
                    {
                        yield return null;
                    }

                    while (role._state != EMMobaWarChessRole.State.Waiting)
                    {
                        while (Pause)
                        {
                            yield return null;
                        }

                        role.ProceedAction();
                        yield return null;
                    }
                    _render._ui.HideOperate();
                }

                if(_attackerCheck && AttackerCheck())
                {
                    StopCoroutine(_proceedCO);
                    StartCoroutine(DelayToEnd());
                }
            }

            yield return null;
        }
    }

    IEnumerator DelayToEnd()
    {
        yield return new WaitForSeconds(1.5f);
        BattleSettlement();
    }

    bool BattleCheck()
    {
        int selfAlive = 0, opAlive = 0;
        foreach (var item in _roles)
        {
            if (!item._player.IsDead())
            {
                if (item._player._side == 0)
                {
                    selfAlive++;
                }
                else
                {
                    opAlive++;
                }
            }
        }

        if (opAlive == 0)
        {
            _winTeam = 0;
            return true;
        }
        else if (selfAlive == 0)
        {
            _winTeam = 1;
            return true;
        }

        return false;
    }

    bool AttackerCheck()
    {
        foreach (var role in _roles)
        {
            if (!role._player.IsDead() && role._player._side == MobaEvent._team && (role.InOpSafeArea() || _tower.GetArea().Contains(role.position)))
                return false;
        }

        return true;
    }

    /// <summary>
    /// 战斗结算
    /// </summary>
    void BattleSettlement()
    {
        if(_render._ui._deepBlackBg.activeSelf)
        {
            _render._ui._deepBlackBg.SetActive(false);
            Time.timeScale = 1;
        }

        if (_mode == Mode.Sim)
        {
            switch (MobaEvent._type)
            {
                case MobaEventController.EventType.Combat:
                    //团战胜利方精神+20
                    foreach (var role in _roles)
                    {
                        if (role._player._side == _winTeam)
                        {
                            _expAndGold[role._player._side][(int)role._player._playerPosition][2] += 20;
                            role._player.ChangeSpirit(20);
                        }
                    }
                    break;
                case MobaEventController.EventType.Kill:
                    if (_winTeam == MobaEvent._team)
                    {
                        //单杀发起方成功时 发起方精神+30 防守方压力+20
                        foreach (var role in _roles)
                        {
                            if (role._player._side == _winTeam)
                            {
                                role._player.ChangeSpirit(30);
                                _expAndGold[role._player._side][(int)role._player._playerPosition][2] += 30;
                            }
                            else
                            {
                                role._player.ChangeStress(20);
                                _expAndGold[role._player._side][(int)role._player._playerPosition][3] += 20;
                            }
                        }
                    }
                    else
                    {
                        //单杀发起方被击杀时 防守方精神+50
                        if (!AttackerEscaped)
                        {
                            foreach (var role in _roles)
                            {
                                if (role._player._sideD == _winTeam)
                                {
                                    role._player.ChangeSpirit(50);
                                    _expAndGold[role._player._side][(int)role._player._playerPosition][2] += 50;
                                }
                            }
                        }
                    }
                    break;
                case MobaEventController.EventType.Gank:
                    foreach (var role in _roles)
                    {
                        //进攻方每击杀一人精神+20, 防守方每击杀一人精神+30
                        for (int i = 0; i < role._killAmount; i++)
                        {
                            role._player.ChangeSpirit(role._player._side == MobaEvent._team ? 20 : 30);
                            _expAndGold[role._player._side][(int)role._player._playerPosition][2] += role._player._side == MobaEvent._team ? 20 : 30;
                        }

                        //被击杀的防守方压力+10
                        if (role._player.IsDead() && role._player._sideD == MobaEvent._team)
                        {
                            role._player.ChangeStress(10);
                            _expAndGold[role._player._side][(int)role._player._playerPosition][3] += 10;
                        }
                    }

                    if (_winTeam != MobaEvent._team)
                    {
                        //GANK发起方撤退时 进攻方压力+20 防守方精神+20
                        if (AttackerEscaped)
                        {
                            foreach (var role in _roles)
                            {
                                if (role._player._side == _winTeam)
                                {
                                    role._player.ChangeSpirit(20);
                                    _expAndGold[role._player._side][(int)role._player._playerPosition][2] += 20;
                                }
                                else
                                {
                                    role._player.ChangeStress(20);
                                    _expAndGold[role._player._side][(int)role._player._playerPosition][3] += 20;
                                }
                            }
                        }
                    }
                    break;
            }

            //重置HP
            foreach (var role in _roles)
            {
                role._player._hp = role._player.GetBaseHP();
                if (role._player._currentHp > role._player._hp)
                    role._player._currentHp = role._player._hp;
            }

            //团战结束后重置场上局势
            if(MobaEvent._type == MobaEventController.EventType.Combat)
            {
                MobaGame.Instance.EventController.ChangeStrategy();
            }
        }

        _render._ui.ShowResult();
    }

    /// <summary>
    /// 计算队伍开战值
    /// </summary>
    /// <param name="self"></param>
    /// <param name="op"></param>
    /// <returns></returns>
    float GetTeamBattlePower(List<MobaCorePlayer> self, List<MobaCorePlayer> op)
    {
        //队伍的开战值 = 比对方多的参战人数 * A + 参战选手熟练度等级和 * B + 人头数 * 1.7 + random(0, 3)。 A = 3， B = 3
        float skillLevel = 0, kills = 0;
        foreach (var item in self)
        {
            skillLevel += item._mobaPlayerChampionNew._skillStarLevel;
            kills += item._playerStatistics.kill;
        }

        float power = (self.Count - op.Count) * 3 + skillLevel * 3 + kills * 1.7f + Utility.Random(_random, 0, 3);

        return power;
    }

    /// <summary>
    /// 计算Gank或单杀时队伍开战值
    /// </summary>
    /// <param name="self"></param>
    /// <param name="op"></param>
    /// <returns></returns>
    int GetTeamBattlePowerGank(List<MobaCorePlayer> attacker, List<MobaCorePlayer> defender)
    {
        //队伍的开战值 = (攻击方平均意识 - 防守方平均意识) / A。 A = 5
        float valueAttacker = 0, valueDefender = 0;
        foreach (var item in attacker)
        {
            valueAttacker += item.GetPlayerAttribute(EMGameAblilityMoba.consciousness);
        }
        foreach (var item in defender)
        {
            valueDefender += item.GetPlayerAttribute(EMGameAblilityMoba.consciousness);
        }

        int power = Mathf.FloorToInt((valueAttacker / attacker.Count - valueDefender / defender.Count) / 5);

        return power;
    }

    /// <summary>
    /// 确定位置
    /// </summary>
    /// <param name="players"></param>
    /// <param name="distributions"></param>
    /// <returns></returns>
    List<CfgChampionDistributionItem> GetTeamPositions(List<MobaCorePlayer> players, List<CfgChampionDistributionItem> distributions)
    {
        List<CfgChampionDistributionItem> positions = new List<CfgChampionDistributionItem>();
        List<int> indexs = new List<int>();
        List<List<int>> dutyValues = new List<List<int>>();

        for (int i = 0; i < players.Count; i++)
        {
            positions.Add(null);
            indexs.Add(i);
            dutyValues.Add(players[i].GetDutyValue);
        }

        for(int i = 0; i < distributions.Count; i ++)
        {
            if (indexs.Count <= 0)
                break;

            int index = -1;
            if (distributions[i]._type == EMGameMobaWarChessPosition.None)
            {
                index = indexs[Utility.Random(this._random, 0, indexs.Count)];
            }
            else
            {
                int max = int.MinValue;
                foreach (var item in indexs)
                {
                    int duty = dutyValues[item][(int)distributions[i]._type];
                    if (duty > max)
                    {
                        max = duty;
                        index = item;
                    }
                }
            }

            if(index >= 0)
            {
                positions[index] = Utility.Clone(distributions[i]);
                indexs.Remove(index);
            }
        }

        return positions;
    }

    void SetTeamPositionsGank(int teamAttack, List<MobaCorePlayer> attackers, List<MobaCorePlayer> defenders, ref List<CfgChampionDistributionItem> selfPositions, ref List<CfgChampionDistributionItem> opPositions)
    {
        selfPositions = new List<CfgChampionDistributionItem>();
        opPositions = new List<CfgChampionDistributionItem>();

        //被攻击方根据线上态度确定站位
        int attitude = 0;
        if (_mode == Mode.Sim)
        {
            if (MobaEvent._lane == MobaCoreLane.TopLane)
                attitude = MobaGame.Instance.GetTeam(1 - teamAttack)._team._data.Attitude_Top;
            else if (MobaEvent._lane == MobaCoreLane.BotLane)
                attitude = MobaGame.Instance.GetTeam(1 - teamAttack)._team._data.Attitude_Bot;
            else
                attitude = MobaGame.Instance.GetTeam(1 - teamAttack)._team._data.Attitude_Mid;
        }
        else if(_mode == Mode.Debug)
        {
            if (MobaEvent._lane == MobaCoreLane.TopLane)
                attitude = _testData._topAttitude[1-teamAttack];
            else if (MobaEvent._lane == MobaCoreLane.BotLane)
                attitude = _testData._botAttitude[1 - teamAttack];
            else
                attitude = _testData._midAttitude[1 - teamAttack];
        }
        else
        {
            attitude = Utility.Random(_random, 0, 3);
        }

        //保守时分配在A列的2-6 普通时分配在C列的2-6 激进时分配在A列的2-6
        List<int> pos = new List<int>() { 2, 3, 4, 5, 6 };
        foreach (var item in defenders)
        {
            int index = Utility.Random(_random, 0, pos.Count);
            if(teamAttack == 0)
                opPositions.Add(new CfgChampionDistributionItem(new Position2Int(5 - attitude * 2, pos[index] - 1)));
            else
                opPositions.Add(new CfgChampionDistributionItem(new Position2Int(Mathf.CeilToInt(_map._width / 2f) + attitude * 2, pos[index] - 1)));
            pos.RemoveAt(index);
        }

        int front = teamAttack == 0 ? 1 : -1;

        //攻击方根据开战值确定站位
        int power = GetTeamBattlePowerGank(attackers, defenders);
        if (power < -1)
        {
            //-2时攻击方所有人比被击方落后2条线，1-6随机分配， -1时攻击方所有人比被击方落后1条线，1-6随机分配
            pos = new List<int>() { 1, 2, 3, 4, 5, 6 };
            foreach (var item in attackers)
            {
                int index = Utility.Random(_random, 0, pos.Count);
                Position2Int position = new Position2Int(opPositions[0]._position.x - (power < -2 ? 2 : 1) * front, pos[index] - 1);
                if (position.x < 0) position.x = 0;
                if (position.x > 11) position.x = 11;
                selfPositions.Add(new CfgChampionDistributionItem(position));
                pos.RemoveAt(index);
            }
        }
        else
        {
            List<int> playerIndexs = new List<int>();
            int playerCount = attackers.Count;
            int playerIndex = 0;
            foreach (var player in attackers)
            {
                selfPositions.Add(new CfgChampionDistributionItem(new Position2Int(0, 0)));
                playerIndexs.Add(playerIndex);
                playerIndex++;
            }

            int frontNum = 0, sameNum = 0;
            if (power > 2)
            {
                frontNum = 2;
                sameNum = 1;
            }
            else if (power > 1)
            {
                frontNum = 1;
                sameNum = 1;
            }
            else
            {
                frontNum = 0;
                sameNum = 2;
            }

            //包抄 攻击方有人（优先中单或打野）站在被攻击方前一格
            for (int i = 0; i < frontNum; i++)
            {
                if (playerCount <= 0)
                    break;

                int index = -1;
                for (int j = 0; j < attackers.Count; j++)
                {
                    if (playerIndexs.Contains(j))
                    {
                        if (attackers[j]._playerPosition == MobaPlayerPosition.jungle || attackers[j]._playerPosition == MobaPlayerPosition.mid)
                        {
                            index = j;
                            break;
                        }
                    }
                }

                if (index < 0) index = playerIndexs[Utility.Random(_random, 0, playerIndexs.Count)];

                selfPositions[index]._position = opPositions[Utility.Random(_random, 0, opPositions.Count)]._position + new Position2Int(front, 0);
                playerIndexs.Remove(index);
                playerCount--;
            }
            //同列 攻击方有人（优先中单或打野）站在被攻击方同一列
            for (int i = 0; i < sameNum; i++)
            {
                if (playerCount <= 0)
                    break;

                int index = -1;
                for (int j = 0; j < attackers.Count; j++)
                {
                    if (playerIndexs.Contains(j))
                    {
                        if (attackers[j]._playerPosition == MobaPlayerPosition.jungle || attackers[j]._playerPosition == MobaPlayerPosition.mid)
                        {
                            index = j;
                            break;
                        }
                    }
                }

                if (index < 0) index = playerIndexs[Utility.Random(_random, 0, playerIndexs.Count)];

                int x = opPositions[0]._position.x;
                List<int> avalibleY = new List<int>();
                for (int j = 0; j < 7; j++)
                {
                    if (opPositions.Find((n) => (n._position.y == j)) != null)
                        continue;

                    if (selfPositions.Find((n) => (n._position.x == x && n._position.y == j)) != null)
                        continue;

                    avalibleY.Add(j);
                }

                selfPositions[index]._position = new Position2Int(x, avalibleY.Count == 0 ? 0 : avalibleY[Utility.Random(_random, 0, avalibleY.Count)]);
                playerIndexs.Remove(index);
                playerCount--;
            }
            //其他 站在被攻击方后一格
            for (int i = 0; i < playerIndexs.Count; i++)
            {
                int index = playerIndexs[i];
                selfPositions[index]._position = opPositions[Utility.Random(_random, 0, opPositions.Count)]._position + new Position2Int(-front, 0);
            }
        }
    }

    /// <summary>
    /// 检查位置有效性
    /// </summary>
    /// <param name="selfPositions">我方站位</param>
    /// <param name="opPositions">对方站位</param>
    /// <param name="cfgObstacle">障碍配置</param>
    void CheckPositionValidity(List<CfgChampionDistributionItem> selfPositions, List<CfgChampionDistributionItem> opPositions, EMMobaWarChessMap map)
    {
        List<CfgChampionDistributionItem> positions = new List<CfgChampionDistributionItem>();
        positions.AddRange(selfPositions);
        positions.AddRange(opPositions);

        for (int i = positions.Count - 1; i >= 0 ; i--)
        {
            bool change = false;

            //重复检查
            for (int j = 0; j < positions.Count; j++)
            {
                if(j != i && positions[i]._position == positions[j]._position)
                {
                    change = true;
                    break;
                }
            }

            //障碍检查
            if(!change)
            {
                EMMobaWarChessTile tile = map.GetTile(positions[i]._position.x, positions[i]._position.y);
                if (tile == null || tile.CannotPass)
                {
                      change = true;
                }
            }

            //需要移动位置,从当前位置遍历周围格子 直到找到空的格作为新位置
            if(change)
            {
                List<Position2Int> arounds = Utility.GetAroundPositionInSquare(positions[i]._position, 3);
                foreach (var item in arounds)
                {
                    bool invalid = false;
                    for (int j = 0; j < positions.Count; j++)
                    {
                        if (j != i && positions[j]._position == item)
                        {
                            invalid = true;
                            break;
                        }
                    }

                    if(!invalid)
                    {
                        EMMobaWarChessTile tile = map.GetTile(item.x, item.y);
                        if (tile == null || tile.CannotPass)
                        {
                            invalid = true;
                        }
                    }

                    if(!invalid)
                    {
                        positions[i]._position = item;
                        break;
                    }
                }
            }
        }
    }

    #region public method

    /// <summary>
    /// 是否可以撤退 0可撤退 1团战不可撤退 2防守方不可撤退 3有存活角色无伤回合不足时不可撤退
    /// </summary>
    /// <returns></returns>
    public int CanEscape(int team, bool isAI = false)
    {
        //团战不可撤退
        if (MobaEvent._type == MobaEventController.EventType.Combat)
            return 1;

        //防守方不可撤退
        if (team != MobaEvent._team)
            return 2;

        if (!isAI)
        {
            foreach (var role in _roles)
            {
                //有存活角色无伤回合不足时 不可撤退
                if (!role._player.IsDead() && role._player._side == team && role.SafeRounds < ESCAPE_REQUIRE_ROUNDS)
                    return 3;
            }
        }
        else
        {
            //AI会多等一回合以让全部选手尝试击杀
            foreach (var role in _roles)
            {
                //有存活角色无伤回合不足时 不可撤退
                if (!role._player.IsDead() && role._player._side == team && (role.SafeRounds < ESCAPE_REQUIRE_ROUNDS || !role.WannaEscape))
                    return 3;
            }
        }

        return 0;
    }

    /// <summary>
    /// 对方角色是否全部处在安全区
    /// </summary>
    /// <param name="team"></param>
    /// <returns></returns>
    public bool IsOpAllInSafe(int team)
    {
        foreach (var role in _roles)
        {
            //没死，没在安全区域，没在塔下
            if(!role._player.IsDead() && role._player._side != team && !role.IsInSafeArea() && !_tower.GetArea().Contains(role.position))
            {
                return false;
            }
        }

        return true;
    }

    public EMMobaWarChessRole GetTargetRoleByMapPosition(int x, int y)
    {
        foreach (var role in _roles)
        {
            if (role._x == x && role._y == y && !role._player.IsDead())
                return role;
        }

        return null;
    }

    /// <summary>
    /// 默认地图路径(不可穿任何人)
    /// </summary>
    /// <param name="fromX"></param>
    /// <param name="fromY"></param>
    /// <param name="toX"></param>
    /// <param name="toY"></param>
    /// <returns></returns>
    public List<EMMobaWarChessTile> FindPath(int fromX, int fromY, int toX, int toY)
    {
        return _map.FindPath(fromX, fromY, toX, toY);
    }

    /// <summary>
    /// 考虑队伍的路径(可穿队友不可穿敌人)
    /// </summary>
    /// <param name="fromX"></param>
    /// <param name="fromY"></param>
    /// <param name="toX"></param>
    /// <param name="toY"></param>
    /// <returns></returns>
    public List<EMMobaWarChessTile> FindPathBySide(int fromX, int fromY, int toX, int toY, int side)
    {
        List<EMMobaWarChessTile> tempChangedTile = new List<EMMobaWarChessTile>();

        //先把地图上所有己方player占据的格子标为可通过
        foreach (var role in _roles)
        {
            if(!role._player.IsDead() && role._player._side == side)
            {
                EMMobaWarChessTile tile = _map.GetTile(role._x, role._y);
                tile._isBlock = false;
                tempChangedTile.Add(tile);
            }
        }

        List<EMMobaWarChessTile> result = FindPath(fromX, fromY, toX, toY);
        foreach (var tile in tempChangedTile)
        {
            tile._isBlock = true;
        }

        return result;
    }

    public CfgCareerTalent GetCfgTalent(uint id)
    {
        CfgCareerTalent cfg = null;
        cfg = ModTalentManager.Instance.GetTalent(id);
        if (null != cfg)
            return cfg;

        if(ModTalentSkillManager.Instance._valuesDic.TryGetValue(id, out cfg))
        {
            return cfg;
        }

        if(ModTalentSkillEffectManager.Instance._valuesDic.TryGetValue(id, out cfg))
        {
            return cfg;
        }

        return null;
    }

    public float GetTargetPlayerExp(EMMobaWarChessRole role)
    {
        return _expAndGold[role._player._side][(int)role._player._playerPosition][0];
    }

    public float GetTargetPlayerEco(EMMobaWarChessRole role)
    {
        return _expAndGold[role._player._side][(int)role._player._playerPosition][1];
    }

    public int GetTargetPlayerSpiritChange(EMMobaWarChessRole role)
    {
        return (int)_expAndGold[role._player._side][(int)role._player._playerPosition][2];
    }

    public int GetTargetPlayerStressChange(EMMobaWarChessRole role)
    {
        return (int)_expAndGold[role._player._side][(int)role._player._playerPosition][3];
    }

    #endregion

    #region Debug Init
    void InitDebug()
    {
        _random = new System.Random(0);

        _careerGameData = new EMCareerGame();
        _careerGameData.InitWarChessTest(_useAssetBundle);

        MobaEvent mobaEvent = new MobaEvent(_random, _testData._battleTpye);
        mobaEvent._state = MobaEvent.State.Ready;
        mobaEvent._team = _testData._isPlayerAttack ? 0 : 1;

        List<MobaCorePlayer> selfPlayers = new List<MobaCorePlayer>();
        for (int i = 0; i < _testData.selfPlayers.Count; i++)
        {
            MobaCorePlayer p = new MobaCorePlayer();
            EMTeamMember member = new EMTeamMember();
            member._data = new TeamMemberData();
            member._data.abilityNew = _testData.selfPlayers[i].ability;
            member._data.position = new string[1] { _testData.selfPlayers[i].position.ToString() };
            member.mobaWarchessPosition = (int)_testData.selfPlayers[i].duty;
            EMTeamMember.MemberSkill skill = new EMTeamMember.MemberSkill(_testData.selfPlayers[i].skillType, _testData.selfPlayers[i].skillLevel, 0, 0, EMCharacter.Assassin);
            //if (null == _testData.selfPlayers[i].skillAttack)
            //{
            //    skill.attack = 1001;
            //    Debug.LogError("Missing skill attack data!!!");
            //}
            //else
            {
                skill.attack = _testData.selfPlayers[i].skillAttack;
            }

            //if (null != _testData.selfPlayers[i].skillEffect)
            {
                skill.effect = _testData.selfPlayers[i].skillEffect;
            }

            member.AddSkill(skill);
            member.mobaGameUseHero = _testData.selfPlayers[i].hero;
            member.mobaGameUseHeroSkillIndex = 1;

            member._activedTalents = new List<uint>();
            foreach (var item in _testData.selfPlayers[i].talents)
            {
                member._activedTalents.Add(item.ID);
            }

            p.InitChessMode(_random, 0, member, _testData.selfPlayers[i].position, _testData.selfPlayers[i].heroLevel);
            p.mobaEvent = mobaEvent;
            selfPlayers.Add(p);
        }

        List<MobaCorePlayer> opPlayers = new List<MobaCorePlayer>();
        for (int i = 0; i < _testData.opPlayers.Count; i++)
        {
            MobaCorePlayer p = new MobaCorePlayer();
            EMTeamMember member = new EMTeamMember();
            member._data = new TeamMemberData();
            member._data.abilityNew = _testData.opPlayers[i].ability;
            member._data.position = new string[1] { _testData.opPlayers[i].position.ToString() };
            member.mobaWarchessPosition = (int)_testData.opPlayers[i].duty;
            EMTeamMember.MemberSkill skill = new EMTeamMember.MemberSkill(_testData.opPlayers[i].skillType, _testData.opPlayers[i].skillLevel, 0, 0, EMCharacter.Assassin);
            //if (null == _testData.opPlayers[i].skillAttack)
            //{
            //    skill.attack = 1001;
            //    Debug.LogError("Missing skill attack data!!!");
            //}
            //else
                skill.attack = _testData.opPlayers[i].skillAttack;

            //if (null != _testData.opPlayers[i].skillEffect)
            {
                skill.effect = _testData.opPlayers[i].skillEffect;
            }

            member.AddSkill(skill);
            member.mobaGameUseHero = _testData.opPlayers[i].hero;
            member.mobaGameUseHeroSkillIndex = 1;

            member._activedTalents = new List<uint>();
            foreach (var item in _testData.opPlayers[i].talents)
            {
                member._activedTalents.Add(item.ID);
            }

            p.InitChessMode(_random, 1, member, _testData.opPlayers[i].position, _testData.opPlayers[i].heroLevel);
            p.mobaEvent = mobaEvent;
            opPlayers.Add(p);
        }

        Init(_random, selfPlayers, opPlayers, mobaEvent);
    }
    #endregion

    #region BattleInit

    //public void StartBattle(Action callback)
    //{
    //    _mode = Mode.Battle;

    //    _battleCallback = callback;

    //    InitBattle();
    //}

    public void EndBattle()
    {
        if (_mode == Mode.Battle)
        {
            //if (null != _battleCallback)
            //    _battleCallback();

            //结算
            GameManager.Instance._careerGame._player._ladderBattleIndex++;

            int score;
            int understand;
            float exp = 0;

            if(_winTeam == 0)
            {
                score = Utility.Random(_random, GameManager.Instance._careerGame._playerManager._ladderWinPoint[0], GameManager.Instance._careerGame._playerManager._ladderWinPoint[1]);
            }
            else
            {
                score = Utility.Random(_random, GameManager.Instance._careerGame._playerManager._ladderLosePoint[0], GameManager.Instance._careerGame._playerManager._ladderLosePoint[1]);
            }

            EMCareerPlayer.GetLadderOutput(_winTeam == 0, out exp, out understand);

            GameManager.Instance._careerGame._player._ladderBattleScore += score;
            GameManager.Instance._careerGame._player._ladderBattleUnderstand += understand;
            GameManager.Instance._careerGame._player._ladderBattleExp += exp;

            AudioManager.Instance.PlayerMusicBg(false, AudioNameEnum.bg1, true);

            UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync("SimMOBABattle");
            UnityEngine.SceneManagement.SceneManager.sceneUnloaded += OnSceneUnloaded;
        }
    }

    void OnSceneUnloaded(UnityEngine.SceneManagement.Scene scene)
    {
        UIManager.Instance._eventSystem.gameObject.SetActive(true);
        UnityEngine.SceneManagement.SceneManager.sceneUnloaded -= OnSceneUnloaded;

        //结算
        if (GameManager.Instance._careerGame._player._ladderBattleIndex >= GameManager.Instance._careerGame._playerManager._ladderBattleCount)
        {
            GameManager.Instance._careerGame._player.StressChange(GameManager.Instance._careerGame._playerManager._ladderBattleStress);
            GameManager.Instance._careerGame._player.StaminaChange(-GameManager.Instance._careerGame._playerManager._ladderBattleStamina);
            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerLadderResult, UIManager.CanvasType.top);
        }
        //继续下一场战斗
        else
        {
            UICareerLadder.StartLadderBattle();
        }
    }

    void InitBattle()
    {
        _random = new System.Random(GameManager.Instance._random.Next());

        _battlePositions = new List<List<int>>() { new List<int>() { 0, 1, 2, 3, 4 }, new List<int>() { 0, 1, 2, 3, 4 } };
        _battleHeroes = new List<uint>();
        foreach (var hero in GameManager.Instance._careerGame._championManager._Champions)
        {
            _battleHeroes.Add(hero.ID);
        }

        int battleLevel = Utility.Random(_random, 5, 17);

        List<MobaCorePlayer> selfPlayers = new List<MobaCorePlayer>();
        List<MobaCorePlayer> opPlayers = new List<MobaCorePlayer>();

        //随机战斗类型
        MobaEvent mobaEvent = new MobaEvent(_random, MobaEventController.EventType.Combat);
        mobaEvent._state = MobaEvent.State.Ready;

        try
        {
            EMTeamMember playerMember = GameManager.Instance._careerGame._player.GetTeamMember();
            _battlePlayerOverallStar = playerMember.OverallStar;
            selfPlayers.Add(GenerateMobaPlayer(playerMember, 0, (int)playerMember.MobaPosition, battleLevel, mobaEvent));

            switch (GameManager.Instance._careerGame._player._ladderBattleType)
            {
                case 1: //被Gank
                    mobaEvent._team = 1;
                    mobaEvent._type = MobaEventController.EventType.Gank;

                    opPlayers.Add(GenerateMobaPlayer(null, 1, -1, battleLevel, mobaEvent));
                    opPlayers.Add(GenerateMobaPlayer(null, 1, -1, battleLevel, mobaEvent));

                    break;
                case 2: //Gank
                    mobaEvent._team = 0;
                    mobaEvent._type = MobaEventController.EventType.Gank;

                    selfPlayers.Add(GenerateMobaPlayer(null, 0, -1, battleLevel, mobaEvent));
                    opPlayers.Add(GenerateMobaPlayer(null, 1, -1, battleLevel, mobaEvent));

                    break;
                case 3: //小团战(每边2-3人)

                    for (int i = 1; i < Utility.Random(_random, 2, 4); i++)
                    {
                        selfPlayers.Add(GenerateMobaPlayer(null, 0, -1, battleLevel, mobaEvent));
                    }

                    for (int i = 0; i < Utility.Random(_random, 2, 4); i++)
                    {
                        opPlayers.Add(GenerateMobaPlayer(null, 1, -1, battleLevel, mobaEvent));
                    }

                    break;
                case 4: //大团战(每边4-5人)
                    for (int i = 1; i < Utility.Random(_random, 4, 6); i++)
                    {
                        selfPlayers.Add(GenerateMobaPlayer(null, 0, -1, battleLevel, mobaEvent));
                    }

                    for (int i = 0; i < Utility.Random(_random, 4, 6); i++)
                    {
                        opPlayers.Add(GenerateMobaPlayer(null, 1, -1, battleLevel, mobaEvent));
                    }
                    break;
            }

            _teamControll = GameManager.Instance._careerGame._player._ladderTeamControl;
            Init(_random, selfPlayers, opPlayers, mobaEvent, GameManager.Instance._careerGame._player._ladderPass);
            AudioManager.Instance.PlayerMusicBg(false, AudioNameEnum.Career_UI_BattleBg, true);
        }
        catch(Exception e)
        {
            EMLogManager.Instance.Log(e.Message);
            EndBattle();
        }
    }

    //protected Action _battleCallback;
    protected List<uint> _battleHeroes;
    protected List<List<int>> _battlePositions;
    protected float _battlePlayerOverallStar;
    MobaCorePlayer GenerateMobaPlayer(EMTeamMember member, int side, int index, int baseLevel, MobaEvent mobaEvent)
    {
        MobaCorePlayer p = new MobaCorePlayer();

        if(index < 0)
        {
            index = _battlePositions[side][Utility.Random(_random, 0, _battlePositions[side].Count)];
        }

        if (null == member)
        {
            //从对手选手里挑选member
            List<CfgCareerRole> players = GameManager.Instance._careerGame.GetAvaliableOpPlayers(index);
            if (players.Count > 0)
            {
                EMCareerOpponent role = new EMCareerOpponent();
                role.Init(players[Utility.Random(_random, 0, players.Count)]);
                member = role.GetTeamMember();
            }
            else
            {
                foreach (var npc in GameManager.Instance._careerGame._npcs)
                {
                    if((int)npc.Value._position == index)
                    {
                        member = npc.Value.GetTeamMember();
                        break;
                    }
                }
            }
        }

        uint hero = 0;
        int deltaLevel = 0;
        if (member._data.id != 0)
        {
            List<uint> heroes = new List<uint>();
            int level = 0;
            foreach (var h in member.GetHeroListSortedByLevel())
            {
                if (_battleHeroes.Contains((uint)h.hero))
                {
                    if (h.level > level)
                        level = h.level;

                    if (h.level < level && heroes.Count > 0)
                        break;

                    heroes.Add((uint)h.hero);
                }

                if (heroes.Count >= 3)
                    break;
            }

            hero = heroes[Utility.Random(_random, 0, heroes.Count)];

            member._data.SetName("?", "??", "???");

            //修正AI能力
            int fixedLevel = EMCareerPlayer.GetLadderMateLevel(side == 1);
            deltaLevel = fixedLevel - member._role._level;
            CfgCareerRole cfgRole = GameManager.Instance._careerGame._roleManager.GetRole((uint)Mathf.Abs(member._data.id));
            //float coef = _battlePlayerOverallStar * Utility.Random(_random, 0.8f, 0.9f) / member.OverallStar;
            if (null != cfgRole)
            {
                for (int i = 0; i < member._data.abilityNew.Length; i++)
                {
                    member._data.abilityNew[i] = cfgRole._baseAbility[i] + (deltaLevel - 1) * cfgRole._addAbilityPerLevel[i];
                }
            }
        }
        else
        {
            hero = uint.Parse(member._role._mobaGameUseHero);
        }

        List<EMTeamMember.MemberSkill> skills = member.GetHeroSkill((int)hero);
        skills.Sort((y, x) => (x.star.CompareTo(y.star)));

        member.mobaGameUseHero = (int)hero;
        if (skills.Count > 0)
        {
            member.mobaGameUseHeroSkillIndex = skills[Utility.Random(_random, 0, skills.Count)].index;
        }
        else
            member.mobaGameUseHeroSkillIndex = 0;

        List<uint> talents = new List<uint>();
        CfgChampionNew cfgHero = GameManager.Instance._careerGame._championManager.GetChampion((uint)member.mobaGameUseHero);
        foreach (var talentID in member._role._talents)
        {
            CfgCareerTalent t = GetCfgTalent(talentID);

            if (null != t && t.HeroRequireCheck(cfgHero))
                talents.Add(t.ID);
        }

        List<uint> activedTalent = new List<uint>();
        int count = EMCareerRole.HERO_TALENT_LIMIT[member.GetHeroSkillLevel(member.mobaGameUseHero)];
        for (int j = 0; j < count; j++)
        {
            if (talents.Count > 0)
            {
                uint talent = talents[Utility.Random(GameManager.Instance._random, 0, talents.Count)];
                activedTalent.Add(talent);
                talents.Remove(talent);
            }
        }

        member._activedTalents = new List<uint>(activedTalent);

        _battleHeroes.Remove(hero);
        _battlePositions[side].Remove(index);

        p.InitChessMode(_random, side, member, (MobaPlayerPosition)index, baseLevel + Utility.Random(_random, -1, 2));
        p.mobaEvent = mobaEvent;
        if (p.warChessPosition == EMGameMobaWarChessPosition.Support)
            p.SetWarChessPosition(EMGameMobaWarChessPosition.Disturb);
        //p._mobaPlayerChampionNew.GoldHave = 

        p._roleLevel += deltaLevel;

        return p;
    }

    #endregion
}