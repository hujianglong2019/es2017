using System;
using System.Collections.Generic;
using UnityEngine;

public partial class EMMobaWarChessRole
{
    public enum State
    {
        Waiting,
        Preparing,
        Acting,
        Operating,
    }

    public MobaCorePlayer _player;

    public State _state
    {
        get;
        private set;
    }

    public int _moveStep;

    public Action<float> OnActValueSet;
    public Action<float> OnActValueReset;

    protected float _actValue;
    public float actValue
    {
        get
        {
            return _actValue;
        }
        private set
        {
            _actValue = value;
        }
    }
    protected float _actSpeed;

    public int _x, _y;
    public Position2Int position
    {
        get
        {
            return new Position2Int(_x, _y);
        }
        set
        {
            EMMobaWarChessManager.Instance._map.GetTile(_x, _y)._isBlock = false;

            _x = value.x;
            _y = value.y;

            EMMobaWarChessManager.Instance._map.GetTile(_x, _y)._isBlock = true;
        }
    }

    /// <summary>
    /// 回合初始位置
    /// </summary>
    protected Position2Int roundPosition;
    protected int _roundAvaliableMoveStep;

    public bool IsPlayer
    {
        get
        {
            if (EMMobaWarChessManager.Instance.QuickPass)
                return false;
            if(EMMobaWarChessManager.Instance._teamControll)
                return _player._side == 0;
            return _player._side == 0 && _player._teamMember._data.id == 0;
        }
    }
    protected bool _isAuto;
    public bool IsAuto { get { return _isAuto; }  set { _isAuto = value; } }

    public bool LockMove
    {
        private set;
        get;
    }
    public bool LockAct
    {
        private set;
        get;
    }
    private float _lockActTimer;
    public bool LockAttack
    {
        private set;
        get;
    }
    public bool LockSkill
    {
        private set;
        get;
    }

    public bool WannaEscape
    {
        private set;
        get;
    }

    public bool Burst;

    //可爆发
    public bool IsBurst { get { return BurstCD <= 0; } }
    public int BurstTime;
    //爆发CD
    public int BurstCD;

    //行动次数
    public int ActionCount
    {
        private set;
        get;
    }

    //无伤回合数
    public int SafeRounds
    {
        private set;
        get;
    }

    public int _killAmount; //击杀数量

    protected bool _die;

    public Action<float> OnDamage;
    public Action OnDead;
    public Action OnRoundStart;
    public Action OnRoundEnd;

    protected Queue<EMMobaWarChessAction> _actions;
    protected EMMobaWarChessAction _currentAction;

    protected float AITimer;

    public void Init(MobaCorePlayer player, CfgChampionDistributionItem position)
    {
        _player = player;
        _player.SetRole(this);

        if (_player.CurrentHp > _player.MaxHp())
            _player.CurrentHp = _player.MaxHp();

        this.position = position._position;
        roundPosition = this.position;
        _roundAvaliableMoveStep = (int)_player._mobaPlayerChampionNew.GetBaseAbility(EMMobaChampionAbility.MoveRange);

        _buffs = new List<Buff>();

        _die = false;
        WannaEscape = false;

        BurstCD = ActionCount = _killAmount = 0;

        SafeRounds = 2;

        _actValue = Utility.Random(EMMobaWarChessManager.Instance._random, position._initActValueMin, position._initActValueMax + 10f);

        if(null != position._bonusActValue && position._bonusActValue.Count > 0)
        {
            List<EMMobaWarChessSkillLogData> logData = null;
            AddBuff(position._bonusActValue.Count, _player, new CfgCareerTalent.CfgCareerTalentEffect()
            {
                _type = CfgCareerTalent.TalentEffectType.LimitSelfActValue,
                _value = new List<CfgCareerTalent.CfgCareerTalentValue>() { new CfgCareerTalent.CfgCareerTalentValue() { _type = CfgCareerTalent.TalentFormulaType.Value, _value = position._bonusActValue [0]} }
            },ref logData);
        }

        //行动条速度
        _actSpeed = _player.ActSpeed;

        //_attackRange = 1;
        //for(int i = 0; i < player._mobaPlayerChampion._champion.role.Length; i ++ ) //拥有5能力及以上的法师或射手定位时攻击距离变为2
        //{
        //    if(player._mobaPlayerChampion._champion.role[i] == "Master" || player._mobaPlayerChampion._champion.role[i] == "Shooter")
        //    {
        //        if (player._mobaPlayerChampion._champion.roleAbility[i] >= 5)
        //            _attackRange = 2;
        //    }
        //}

        //初始化效果
        _player._mobaPlayerChampionNew._skillEffect.CheckBattleRound(this);

        _isAuto = !IsPlayer;
    }

    public bool Destory()
    {
        float revive = Revive();
        if(revive > 0)
        {
            //TODO 复活动画 特效

            _player.Recover(revive);
        }
        else
        {
            _die = true;

            EMMobaWarChessManager.Instance._map.GetTile(_x, _y)._isBlock = false;

            if (OnDead != null)
                OnDead();

            foreach (var role in EMMobaWarChessManager.Instance._roles)
            {
                if (!role._player.IsDead())
                    role.RefreshCollocation();
            }
        }
         
        return _die;
    }

    public bool Tick()
    {
        if (_die)
            return false;

        if(LockAct)
        {
            _lockActTimer -= Time.deltaTime;
            if (_lockActTimer <= 0)
            {
                LockAct = false;
            }
            else
                return false;
        }

        //TODO 基于player或champion增加行动值
        actValue += _actSpeed * Time.deltaTime * EMMobaWarChessManager.Instance._actValueSpeed;

        if (null != OnActValueSet)
            OnActValueSet(actValue);

        if (actValue >= EMMobaWarChessManager.MAX_ACTVALUE)
        {
            StartAction();
            return true;
        }

        _state = State.Waiting;
        return false;
    }

    void StartAction()
    {
        roundPosition = position;

        TickPreBuff();

        //刷新效果
        _player._mobaPlayerChampionNew._skillEffect.CheckBattleRound(this);

        _moveStep = (int)GetChampionAbility(EMMobaChampionAbility.MoveRange);
        _roundAvaliableMoveStep = _moveStep;

        _state = State.Preparing;
        EMMobaWarChessManager.Instance._pause = true;

        SafeRounds++;
        AITimer = 0;

        if (null != OnRoundStart)
        {
            OnRoundStart();
        }
    }

    public void ProceedAction()
    {
        if (_die)
        {
            FinishAction();
        }

        switch(_state)
        {
            case State.Preparing:

                if (IsAuto)
                {
                    AutoAction();
                    //AI未能完成行动时 强制结束回合
                    if(_state == State.Preparing)
                    {
                        FinishAction();
                    }
                }
                else
                    _state = State.Operating;

                break;
            case State.Acting:

                if(null == _currentAction)
                {
                    if(_actions.Count == 0)
                    {
                        _state = State.Operating;
                        break;
                    }

                    _currentAction = _actions.Dequeue();
                    _currentAction.OnStart();
                }

                if(_currentAction.OnExecute())
                {
                    _currentAction.OnEnd();
                    _currentAction = null;
                }

                break;
            case State.Operating:

                break;
            case State.Waiting:
                break;
        }
    }

    public void SetAction(EMMobaWarChessAction action)
    {
        SetAction(new List<EMMobaWarChessAction>() { action });
    }

    public void SetAction(List<EMMobaWarChessAction> actions)
    {
        _actions = new Queue<EMMobaWarChessAction>();
        foreach (var item in actions)
        {
            _actions.Enqueue(item);
        }

        _state = State.Acting;
    }

    /// <summary>
    /// 待机
    /// </summary>
    public void Wait()
    {
        //待机，重置行动条到A，A = B + f1（选手属性-判断）, B = 65, f1（选手属性 - 判断） = 选手属性 - 判断 / 5
        FinishAction(0 + GetPlayerAbility(EMGameAblilityMoba.judgement) / 5); //TODO Buff
    }

    public void EndMoving()
    {
        //移动后(未攻击)，重置行动条到A，A = B + f1（选手属性-判断）, B = 65, f1（选手属性 - 判断） = 选手属性 - 判断 / 5
        //FinishAction(65 + _player.GetPlayerAttribute(EMGameAblilityMoba.judgement) / 5); //TODO Buff
        if(!IsAuto)
        {
            _moveStep = 0; //只能移动一次
            //EMMobaWarChessManager.Instance.ShowMove(_moveStep);
            EMMobaWarChessManager.Instance._render._ui.OnAttackClick();

            EMMobaWarChessManager.Instance._render._ui.ActiveUndo();
        }
    }

    public void FinishMove(int cost, int x, int y)
    {
        position = new Position2Int(x, y);
        _moveStep -= cost;

        if(!IsAuto)
            _state = State.Preparing;
    }

    public void FinishAction(float act = 0)
    {
        ActionCount++;

        if(Burst)
            BurstCD--;

        EMMobaWarChessManager.Instance._render._mapRender.HideActionRange();
        EMMobaWarChessManager.Instance._render._ui.RefreshPlayerDeatil();
        _state = State.Waiting;

        float buff = GetInitActValue();

        TickEndingBuff();

        actValue = buff > float.MinValue ? buff : act;

        if (actValue < -25)
            actValue = -25;

        if (null != OnActValueReset)
            OnActValueReset(actValue);

        EMMobaWarChessManager.Instance._pause = true;

        if (null != OnRoundEnd)
        {
            OnRoundEnd();
        }
    }

    public void ForceMove(int x, int y)
    {
        EMMobaWarChessRoleRender roleRender = EMMobaWarChessManager.Instance._render.GetRoleByPosition(_x, _y);
        if(null != roleRender)
            roleRender.Spwan(x, y);
        position = new Position2Int(x, y);
    }

    /// <summary>
    /// 重置到回合初始位置
    /// </summary>
    public void ResetPosition()
    {
        ForceMove(roundPosition.x, roundPosition.y);
        _moveStep = _roundAvaliableMoveStep;
    }

    public void RefreshCollocation()
    {
        RemoveCollocationBuff();

        foreach (var role in EMMobaWarChessManager.Instance._roles)
        {
            if(!role._player.IsDead())
            {
                if(role._player._side != _player._side)
                {
                    foreach (var collocation in _player._mobaPlayerChampionNew._champion._relationFight)
                    {
                        if(collocation._champion == role._player._mobaPlayerChampionNew._champion.ID)
                        {
                            List<EMMobaWarChessSkillLogData> data = null;

                            CfgCareerTalent.CfgCareerTalentEffect effect = Utility.Clone(collocation._buff._effect);
                            if (effect._type == CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbilityPercent_InSim)
                            {
                                effect._selfChampionAbilityPercentTemp = effect._championAbilityPercent;
                                effect._type = CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbilityPercent_InBattle;
                            }
                            else if (effect._type == CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbility_InSim)
                            {
                                effect._championAbilityTemp = effect._championAbility;
                                effect._type = CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbility_InBattle;
                            }

                            Buff buff = AddBuff(-1, role._player, effect, ref data);
                            buff._param = role._player._mobaPlayerChampionNew._champion.ID;
                            buff._collocationBuff = true;
                        }
                    }
                }
                else
                {
                    if(role._player._playerPosition != _player._playerPosition)
                    {
                        foreach (var collocation in _player._mobaPlayerChampionNew._champion._relationTeam)
                        {
                            if (collocation._champion == role._player._mobaPlayerChampionNew._champion.ID)
                            {
                                List<EMMobaWarChessSkillLogData> data = null;

                                CfgCareerTalent.CfgCareerTalentEffect effect = Utility.Clone(collocation._buff._effect);
                                if (effect._type == CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbilityPercent_InSim)
                                {
                                    effect._selfChampionAbilityPercentTemp = effect._championAbilityPercent;
                                    effect._type = CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbilityPercent_InBattle;
                                }
                                else if (effect._type == CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbility_InSim)
                                {
                                    effect._championAbilityTemp = effect._championAbility;
                                    effect._type = CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbility_InBattle;
                                }

                                Buff buff = AddBuff(-1, role._player, effect, ref data);
                                buff._param = role._player._mobaPlayerChampionNew._champion.ID;
                                buff._collocationBuff = true;
                            }
                        }
                    }
                }
            }
        }
    }

    //受击
    public void Hurt()
    {
        //受击时重置无伤回合数
        SafeRounds = 0;
    }

    public bool IsInSafeArea()
    {
        //团战时/进攻时不存在安全区
        if(EMMobaWarChessManager.Instance.MobaEvent._type == MobaEventController.EventType.Combat || _player._side == EMMobaWarChessManager.Instance.MobaEvent._team)
        {
            return false;
        }

        if(_player._side == 0)
        {
            return _x < 2;
        }
        else
        {
            return _x >= EMMobaWarChessManager.Instance._map._width - 2;
        }
    }

    public bool InOpSafeArea()
    {
        //团战时不存在安全区
        if (EMMobaWarChessManager.Instance.MobaEvent._type == MobaEventController.EventType.Combat)
        {
            return false;
        }

        if (_player._side == 1)
        {
            return _x < 2;
        }
        else
        {
            return _x >= EMMobaWarChessManager.Instance._map._width - 2;
        }
    }

    /// <summary>
    /// 被击飞
    /// </summary>
    public void Expel()
    {
        int range = 1;
        bool done = false;

        while (!done)
        {
            List<Position2Int> pos = Utility.GetAroundPositionInSquare(position, range);
            for(int i = pos.Count - 1; i >= 0; i --)
            {
                EMMobaWarChessTile tile = EMMobaWarChessManager.Instance._map.GetTile(pos[i].x, pos[i].y);
                if (null == tile || tile.CannotPass)
                {
                    pos.RemoveAt(i);
                }
            }

            if(pos.Count > 0)
            {
                Position2Int target = pos[Utility.Random(EMMobaWarChessManager.Instance._random, 0, pos.Count)];
                ForceMove(target.x, target.y);
                done = true;
            }
            else
            {
                range++;
            }
        }
    }

    /// <summary>
    /// 被位移(击退。拉扯)
    /// </summary>
    /// <param name="direction"></param>
    /// <param name="distance"></param>
    public void Push(Vector2 direction, int distance)
    {
        int x = (int)(direction.x * distance);
        int y = (int)(direction.y * distance);

        while(true)
        {
            EMMobaWarChessTile tile = EMMobaWarChessManager.Instance._map.GetTile(x, y);
            if (tile != null && !tile.CannotPass)
            {
                break;
            }

            if(x != _x)
            {
                if (x > _x) x--;
                else x++;
            }

            if(y != _y)
            {
                if (y > _y) y--;
                else y++;
            }

            if (x == _x && y == _y)
                return;
        }

        ForceMove(x, y);
    }

    public float GetChampionAbility(EMMobaChampionAbility ability)
    {
        float baseAbility = _player._mobaPlayerChampionNew.GetBaseAbility(ability);

        float result = baseAbility * GetBuffChampionScale(ability) + GetBuffChampionValueAbility(ability);

        if(ability == EMMobaChampionAbility.APP || ability == EMMobaChampionAbility.ADP)
        {
            if (result > 1)
                result = 1;
        }

        if (result < 0)
            result = 0;

        return result;
    }

    public float GetPlayerAbility(EMGameAblilityMoba ability)
    {
        float baseAbility = _player.GetPlayerAttribute(ability);
        int value = (int)(baseAbility + GetBuffPlayerAbility(ability));
        if (value < 0) value = 0;
        return value;
    }

    public void SetActLock(float time)
    {
        LockAct = true;
        _lockActTimer = time;
    }

    public void SetMoveLock(bool value)
    {
        LockMove = value;
    }

    public void SetAttackLock(bool value)
    {
        LockAttack = value;
    }

    public void SetSkillLock(bool value)
    {
        LockSkill = value;
    }

    public void ChangeActValue(float change)
    {
        actValue += change;
        if (actValue < -25)
            actValue = -25;

        if (null != OnActValueSet)
            OnActValueSet(actValue);
    }

    public void ChangeActSpeed()
    {
        if (_player._mobaPlayerChampionNew._skillEffect._enbaled)
        {
            _actSpeed = (_player.ActSpeed + _player._mobaPlayerChampionNew._skillEffect._buffActionSpeedChangeAfterActionValue * ActionCount) * (1 + GetBuffValue(CfgCareerTalent.TalentEffectType.ChangeSelfActSpeedPercent_InBattle) + GetBuffValue(CfgCareerTalent.TalentEffectType.ChangeTargetActSpeedPercent_InBattle));
        }
        else
            _actSpeed = _player.ActSpeed * (1 + GetBuffValue(CfgCareerTalent.TalentEffectType.ChangeSelfActSpeedPercent_InBattle) + GetBuffValue(CfgCareerTalent.TalentEffectType.ChangeTargetActSpeedPercent_InBattle));

        if (_actSpeed < 1)
            _actSpeed = 1;
    }
}
