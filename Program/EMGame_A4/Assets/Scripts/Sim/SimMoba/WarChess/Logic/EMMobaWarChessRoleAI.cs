using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class EMMobaWarChessRole
{
    protected bool _escape;

    /// <summary>
    /// AI行动
    /// </summary>
    void AutoAction()
    {
        /**FIXME  临时自动AI行为逻辑 ： 始终以对方最少血量的英雄为目标 
        Position2Int position = this.position;

        float minHP = float.MaxValue;
        if (_moveStep > 0)
        {
            //向对方存活的血量最少的英雄移动
            foreach (var item in EMMobaWarChessManager.Instance._roles)
            {
                if (item._player._side == _player._sideD && !item._player.IsDead())
                {
                    if (item._player._currentHp < minHP)
                    {
                        minHP = item._player._currentHp;
                        position = item.position;
                    }
                }
            }

            List<EMMobaWarChessTile> path = EMMobaWarChessManager.Instance.FindPath(_x, _y, position.x, position.y);
            if (path.Count <= 2)
            {
                position = this.position;
            }
            else if (path.Count - 1 <= _moveStep)
            {
                position = path[path.Count - 2].position;
            }
            else
            {
                position = path[path.Count - 1 - _moveStep].position;
            }

            EMMobaWarChessManager.Instance.Move(position.x, position.y);
        }

        //到达或者移动次数用尽后，攻击范围内血量最少的对方英雄
        minHP = float.MaxValue;
        EMMobaWarChessRole target = null;
        foreach (var item in EMMobaWarChessManager.Instance._roles)
        {
            if (item._player._side == _player._sideD && !item._player.IsDead())
            {
                //TODO 检查攻击距离
                if (EMMobaWarChessManager.Instance.GetDistance(this, item) <= 1)
                {
                    if (item._player._currentHp < minHP)
                    {
                        minHP = item._player._currentHp;
                        target = item;
                    }
                }
            }
        }

        if (null == target)
            Wait();
        else
            EMMobaWarChessManager.Instance.AttackSkill(target._x, target._y);
        **/

        ///**
        DebugManager.Log("Proceed " + _player.GetPlayerNameWithPosition() + " " + _player.warChessPosition.ToString());
        _escape = false;
        if (EMMobaWarChessManager.Instance.MobaEvent._type != MobaEventController.EventType.Combat && !LockMove)
        {
            //进攻方
            if(EMMobaWarChessManager.Instance.MobaEvent._team == _player._side)
            {
                //敌方都在安全区(塔下)内时
                if(EMMobaWarChessManager.Instance.IsOpAllInSafe(_player._side))
                {
                    //有可击杀目标时优先尝试击杀
                    uint skillID = 0;
                    EMMobaWarChessRole killTarget = AttempToKill(ref skillID);
                    if (null != killTarget)
                    {
                        EMMobaWarChessActionAttack attack = new EMMobaWarChessActionAttack(this);
                        attack._target = killTarget.position;
                        attack._skill = skillID;
                        SetAction(attack);
                        return;
                    }

                    WannaEscape = true;

                    //否则会尝试撤退
                    if(!EMMobaWarChessManager.Instance.QuickPass && _player._side == 0 && null != EMMobaWarChessManager.Instance._roles.Find((n)=>(n._player._teamMember._data.id == 0 && !n._player.IsDead())))
                    {
                        //不快速模拟时 玩家存活时友方AI不会主动撤退
                        if (!LimitPosition(GetLastBackPosition()))
                        {
                            FinishAction();
                        }
                        return;
                    }
                    else if (EMMobaWarChessManager.Instance.CanEscape(_player._side, true) == 0)
                    {
                        EMMobaWarChessManager.Instance.EscapeFromBattle();
                        return;
                    }
                    else
                    {
                        //无法撤退时会尝试后退
                        if(!LimitPosition(GetLastBackPosition()))
                        {
                            FinishAction();
                        }
                        return;
                    }
                }
            }
            //防守方
            else
            { 
                int number = 0;
                foreach(var role in EMMobaWarChessManager.Instance._roles)
                {
                    if (!role._player.IsDead())
                    {
                        if (role._player._side == _player._side)
                        {
                            number++;
                        }
                        else
                        {
                            number--;
                        }
                    }
                }

                //非团战时 若人数劣势会尝试 逃跑:	如果单位的“正前方”没有被敌方单位挡住，那么他会优先向着“安全区”移动
                if(number <= 0)
                {
                    _escape = true;
                    if (null != EMMobaWarChessManager.Instance.GetTargetRoleByMapPosition(GetBackPosition().x, _y))
                    {

                    }
                    else
                    {
                        if(!LimitPosition(GetLastBackPosition()))
                        {
                            FinishAction();
                        }
                        return;
                    }
                }
            }
        }

        switch(_player.warChessPosition)
        {
            case EMGameMobaWarChessPosition.Front:
                ProceedAIFront();
                break;
            case EMGameMobaWarChessPosition.Back:
                ProceedAIBack();
                break;
            case EMGameMobaWarChessPosition.Support:
                ProceedAISupport();
                break;
            case EMGameMobaWarChessPosition.Strike:
                ProceedAIStrike();
                break;
            case EMGameMobaWarChessPosition.Disturb:
                ProceedAIDisturb();
                break;
        }
    //**/
    }

    /// <summary>
    /// 前排AI逻辑
    /// </summary>
    void ProceedAIFront()
    {
        if (!_escape && !LockMove)
        {
            //是否有后排需要保护
            bool haveProtectTarget = false;
            foreach (var role in EMMobaWarChessManager.Instance._roles)
            {
                if (role.IsTargetPosition(EMGameMobaWarChessPosition.Back, _player._side) && !role._player.IsDead())
                {
                    haveProtectTarget = true;
                    break;
                }
            }

            if (haveProtectTarget)
            {
                //检查是否有威胁
                List<EMMobaWarChessRole> menace = GetMenace(_player._side);
                if (menace.Count > 0)
                {
                    menace.Sort((x, y) => (EMMobaWarChessManager.Instance.GetDistance(x, this).CompareTo(EMMobaWarChessManager.Instance.GetDistance(y, this))));

                    //是否可以不移动直接攻击威胁
                    //否则向威胁移动
                    if (LimitTarget(menace[0]))
                        return;
                }
                else
                {
                    //站位
                    //己方后排（优先ADC）前两排直线有敌方单位且前1排直线没有我方单位，尝试向该位置移动
                    List<EMMobaWarChessRole> allBack = new List<EMMobaWarChessRole>();
                    foreach (var role in EMMobaWarChessManager.Instance._roles)
                    {
                        if (role.IsTargetPosition(EMGameMobaWarChessPosition.Back, _player._side))
                            allBack.Add(role);
                    }

                    if (allBack.Count > 0)
                    {
                        allBack.Sort((x, y) =>
                        {
                            if (x._player._playerPosition == MobaPlayerPosition.adc)
                                return 1;
                            else if (y._player._playerPosition == MobaPlayerPosition.adc)
                                return -1;
                            else
                                return 0;
                        });

                        for (int i = 0; i < allBack.Count; i++)
                        {
                            EMMobaWarChessRole front2 = EMMobaWarChessManager.Instance.GetTargetRoleByMapPosition(allBack[0].GetFrontPosition(2).x, allBack[0]._y);
                            if (null != front2 && front2._player._side != _player._side)
                            {
                                Position2Int position = new Position2Int(allBack[0].GetFrontPosition(1).x, allBack[0]._y);
                                EMMobaWarChessRole front1 = EMMobaWarChessManager.Instance.GetTargetRoleByMapPosition(position.x, position.y);
                                if (null == front1)
                                {
                                    List<EMMobaWarChessTile> path = EMMobaWarChessManager.Instance.FindPath(_x, _y, position.x, position.y);
                                    if (path.Count >= 2)
                                    {
                                        EMMobaWarChessActionMove move = new EMMobaWarChessActionMove(this);
                                        //本次移动后不可攻击
                                        if (path.Count - 2 >= _moveStep)
                                        {
                                            move._target = path[path.Count - 1 - _moveStep].position;
                                        }
                                        //移动后可攻击
                                        else
                                        {
                                            move._target = path[0].position;
                                        }

                                        //尝试攻击
                                        uint skillId = 0;
                                        EMMobaWarChessRole targetRole = FindAttackTarget(move._target.x, move._target.y, false, false, false, ref skillId);
                                        if (null != targetRole)
                                        {
                                            EMMobaWarChessActionAttack attack = new EMMobaWarChessActionAttack(this);
                                            attack._target = targetRole.position;
                                            attack._skill = skillId;
                                            SetAction(new List<EMMobaWarChessAction>() { move, attack });
                                        }
                                        else
                                            SetAction(new List<EMMobaWarChessAction>() { move, new EMMobaWarChessActionEnd(this) });

                                        return;
                                    }
                                }
                                else if (front2._player._side != _player._side)
                                {
                                    if (LimitTarget(front2))
                                        return;
                                }
                            }
                        }
                    }
                }
            }
        }

        //是否可以攻击敌方
        if (AttempToAttack())
        {
            return;
        }

        //是否向着敌方优先目标移动
        if (!_escape)
        {
            uint skill = 0;
            EMMobaWarChessRole target = FindAttackTarget(_x, _y, true, true, true, ref skill);
            if (null != target)
                if (LimitTarget(target))
                    return;
        }

        //待机
        FinishAction();
    }

    /// <summary>
    /// 后排AI逻辑
    /// </summary>
    void ProceedAIBack()
    {
        if (!_escape && !LockMove)
        {
            //周围1格是否有敌方单位
            List<EMMobaWarChessRole> enemy = EMMobaWarChessManager.Instance.GetEnemyInMoveRange(_player._sideD, _x, _y, 1);
            if (enemy.Count > 0)
            {

                //1是否可以击杀
                uint skill = 0;
                EMMobaWarChessRole killTarget = AttempToKill(ref skill);
                if (null != killTarget)
                {
                    EMMobaWarChessActionAttack attack = new EMMobaWarChessActionAttack(this);
                    attack._target = killTarget.position;
                    attack._skill = skill;
                    SetAction(attack);
                    return;
                }

                //2是否能向同一排己方单位移动 TODO

                //3能否向后一排移动
                //4攻击该单位
                enemy.Sort((x, y) => (x._player.CurrentHp.CompareTo(y._player.CurrentHp)));
                Position2Int backPosition = GetBackPosition();
                EMMobaWarChessTile tile = EMMobaWarChessManager.Instance._map.GetTile(backPosition.x, backPosition.y);
                if (null == tile || tile.CannotPass)
                {
                    EMMobaWarChessActionAttack attack = new EMMobaWarChessActionAttack(this);
                    attack._target = enemy[0].position;
                    SetAction(attack);
                    return;
                }
                else
                {
                    List<EMMobaWarChessAction> actions = new List<EMMobaWarChessAction>();

                    EMMobaWarChessActionMove move = new EMMobaWarChessActionMove(this);
                    move._target = backPosition;
                    actions.Add(move);

                    uint skillID = 0;
                    EMMobaWarChessRole target = FindAttackTarget(backPosition.x, backPosition.y, false, false, false, ref skillID);
                    if (null != target)
                    {
                        EMMobaWarChessActionAttack attack = new EMMobaWarChessActionAttack(this);
                        attack._target = target.position;
                        actions.Add(attack);
                    }
                    else
                    {
                        actions.Add(new EMMobaWarChessActionEnd(this));
                    }

                    SetAction(actions);
                    return;
                }
            }
        }

        //是否可以攻击敌方
        if (AttempToAttack())
        {
            return;
        }

        if (!_escape)
        {
            //是否向着敌方优先目标移动
            uint skill = 0;
            EMMobaWarChessRole target = FindAttackTarget(_x, _y, true, true, true, ref skill);
            if (null != target)
                if (LimitTarget(target))
                    return;
        }

        //待机
        FinishAction();
    }

    /// <summary>
    /// 支援AI逻辑
    /// </summary>
    void ProceedAISupport()
    {
        //是否有威胁
        if (!_escape && !LockMove)
        {
            List<EMMobaWarChessRole> menaces = GetMenace(_player._side);
            if (menaces.Count > 0)
            {
                //向其移动
                //尝试攻击
                if (LimitTarget(menaces[0]))
                    return;
            }

            //TODO 能否对我方队友使用辅助性选手技能(2回合一次)

            //是否在我方后排的同一排的周围一格位置.
            List<EMMobaWarChessRole> allBack = new List<EMMobaWarChessRole>();
            foreach (var role in EMMobaWarChessManager.Instance._roles)
            {
                if (role.IsTargetPosition(EMGameMobaWarChessPosition.Back, _player._side))
                {
                    allBack.Add(role);
                }
            }

            if (allBack.Count > 0)
            {
                bool inPosition = false;
                foreach (var item in allBack)
                {
                    if (_y == item._y && Mathf.Abs(_x - item._x) == 1)
                    {
                        inPosition = true;
                        break;
                    }
                }
                //没有则向该位置移动
                if (!inPosition)
                {
                    allBack.Sort((x, y) => (EMMobaWarChessManager.Instance.GetDistance(this, x).CompareTo(EMMobaWarChessManager.Instance.GetDistance(this, y))));
                    for (int i = 0; i < allBack.Count; i++)
                    {
                        List<EMMobaWarChessTile> path;
                        if (allBack[i]._x <= _x)
                            path = EMMobaWarChessManager.Instance.FindPath(_x, _y, allBack[i]._x + 1, allBack[i]._y);
                        else
                            path = EMMobaWarChessManager.Instance.FindPath(_x, _y, allBack[i]._x - 1, allBack[i]._y);
                        if (path.Count < 2)
                            continue;

                        EMMobaWarChessActionMove move = new EMMobaWarChessActionMove(this);
                        Position2Int position;
                        if (path.Count - 2 >= _moveStep)
                        {
                            position = path[path.Count - 1 - _moveStep].position;
                        }
                        else
                        {
                            position = path[0].position;
                            if (_moveStep - (path.Count - 2) > 0)
                            {
                                if (EMMobaWarChessManager.Instance.GetTargetRoleByMapPosition(path[path.Count - 1]._x, path[path.Count - 1]._y) == null)
                                {
                                    position = path[path.Count - 1].position;
                                }
                            }
                        }

                        move._target = position;

                        uint skill = 0;
                        EMMobaWarChessRole attackTarget = FindAttackTarget(position.x, position.y, false, true, true, ref skill);
                        if (null != attackTarget)
                        {
                            EMMobaWarChessActionAttack attack = new EMMobaWarChessActionAttack(this);
                            attack._target = attackTarget.position;
                            attack._skill = skill;
                            SetAction(new List<EMMobaWarChessAction>() { move, attack });
                        }
                        else
                            SetAction(new List<EMMobaWarChessAction>() { move, new EMMobaWarChessActionEnd(this) });

                        return;
                    }
                }
            }
        }

        //否则就尝试攻击
        if (AttempToAttack())
        {
            return;
        }

        if (!_escape)
        {
            //是否向着敌方优先目标移动
            uint skill = 0;
            EMMobaWarChessRole target = FindAttackTarget(_x, _y, true, true, true, ref skill);
            if (null != target)
                if (LimitTarget(target))
                    return;
        }

        //待机
        FinishAction();
    }

    /// <summary>
    /// 突袭AI逻辑
    /// </summary>
    void ProceedAIStrike()
    {
        //是否可以攻击敌方后排(不移动),攻击
        List<EMMobaWarChessRole> attackRange = GetAttackTargets();
        if(attackRange.Count > 0)
        {
            for (int i = attackRange.Count - 1; i >= 0; i --)
            {
                if(attackRange[i]._player.warChessPosition != EMGameMobaWarChessPosition.Back)
                {
                    attackRange.RemoveAt(i);
                }
            }

            if(attackRange.Count > 0)
            {
                attackRange.Sort((x, y) => (x._player.CurrentHp.CompareTo(y._player.CurrentHp)));
                EMMobaWarChessActionAttack action = new EMMobaWarChessActionAttack(this);
                action._target = attackRange[0].position;
                SetAction(action);
                return;
            }
        }

        if (!_escape && !LockMove)
        {
            //5格内是否有敌方后排,向目标移动
            List<EMMobaWarChessRole> targetIn5 = EMMobaWarChessManager.Instance.GetEnemyInMoveRange(_x, _y, _player._sideD, 5);
            if (targetIn5.Count > 0)
            {
                for (int i = targetIn5.Count - 1; i >= 0; i--)
                {
                    if (targetIn5[i]._player.warChessPosition != EMGameMobaWarChessPosition.Back)
                    {
                        targetIn5.RemoveAt(i);
                    }
                }

                if (targetIn5.Count > 0)
                {
                    targetIn5.Sort((x, y) => (x._player.CurrentHp.CompareTo(y._player.CurrentHp)));
                    LimitTarget(targetIn5[0]);
                    return;
                }
            }

        }
        //是否可以攻击敌方
        if (AttempToAttack())
        {
            return;
        }

        if (!_escape)
        {
            //是否向着敌方优先目标移动
            uint skill = 0;
            EMMobaWarChessRole target = FindAttackTarget(_x, _y, true, true, true, ref skill);
            if (null != target)
                if (LimitTarget(target))
                    return;
        }

        //待机
        FinishAction();
    }

    /// <summary>
    /// 干扰AI逻辑
    /// </summary>
    void ProceedAIDisturb()
    {
        //是否可以攻击敌方
        if(AttempToAttack())
        {
            return;
        }

        if (!_escape && !LockMove)
        {
            CfgCareerTalent cfgTalent = EMMobaWarChessManager.Instance.GetCfgTalent(_player._mobaPlayerChampionNew._skillAttack);
            float range = cfgTalent._range;
            if (range <= 0)
                range = _player._mobaPlayerChampionNew.GetBaseAbility(EMMobaChampionAbility.AtkRange);

            //同一排是否有能移动到的敌方单位,有则移动
            List<EMMobaWarChessRole> roles = new List<EMMobaWarChessRole>();
            for (int i = _x - _moveStep; i <= _x + _moveStep; i++)
            {
                if (i >= 0 && i < EMMobaWarChessManager.Instance._map._width && i != _x)
                {
                    foreach (var pos in EMMobaWarChessManager.Instance.GetAttackRange(i, _y, range, cfgTalent._cross))
                    {
                        EMMobaWarChessRole role = EMMobaWarChessManager.Instance.GetTargetRoleByMapPosition(pos.x, pos.y);
                        if (!roles.Contains(role))
                            roles.Add(role);
                    }
                    //roles.AddRange(EMMobaWarChessManager.Instance.GetAttackRangeEnemy(i, _y));
                }
            }
            if (roles.Count > 0)
            {
                roles.Sort((x, y) => (x._player.CurrentHp.CompareTo(y._player.CurrentHp)));
                if (LimitTarget(roles[0]))
                    return;
            }

            //是否向着敌方优先目标移动
            uint skill = 0;
            EMMobaWarChessRole target = FindAttackTarget(_x, _y, true, true, true, ref skill);
            if (null != target)
                if (LimitTarget(target))
                    return;
        }

        //待机
        FinishAction();
    }

    /// <summary>
    /// 锁定目标（尝试移动到目标周围并攻击目标）
    /// </summary>
    bool LimitTarget(EMMobaWarChessRole target)
    {
        //TODO 考虑所有技能的攻击
        CfgCareerTalent cfgTalent = EMMobaWarChessManager.Instance.GetCfgTalent(_player._mobaPlayerChampionNew._skillAttack);
        float range = cfgTalent._range;
        if (range <= 0)
            range = _player._mobaPlayerChampionNew.GetBaseAbility(EMMobaChampionAbility.AtkRange);

        //在攻击范围内则直接攻击
        if (EMMobaWarChessManager.Instance.GetAttackRange(_x, _y, range, cfgTalent._cross).Contains(target.position))
        {
            EMMobaWarChessActionAttack action = new EMMobaWarChessActionAttack(this);
            action._target = target.position;
            SetAction(action);
            return true;
        }
        //否则尝试移动到目标周围
        else
        {
            List<EMMobaWarChessTile> path = EMMobaWarChessManager.Instance.FindPath(_x, _y, target._x, target._y);
            if(path.Count < 2) //不可达
            {
                return false;
            }

            //本次移动后不可攻击
            if(path.Count - 2 >= _moveStep)
            {
                EMMobaWarChessActionMove action = new EMMobaWarChessActionMove(this);
                action._target = path[path.Count - 1 - _moveStep].position;

                //尝试攻击
                uint skillId = 0;
                EMMobaWarChessRole targetRole = FindAttackTarget(action._target.x, action._target.y, false, false, false, ref skillId);
                if (null != targetRole)
                {
                    EMMobaWarChessActionAttack attack = new EMMobaWarChessActionAttack(this);
                    attack._target = targetRole.position;
                    attack._skill = skillId;
                    SetAction(new List<EMMobaWarChessAction>() { action, attack });
                }
                else
                    SetAction(new List<EMMobaWarChessAction>() { action, new EMMobaWarChessActionEnd(this) });
            }
            //本次移动后可攻击
            else
            {
                EMMobaWarChessActionMove move = new EMMobaWarChessActionMove(this);
                move._target = path[0].position;

                //尝试攻击
                uint skillId = 0;
                EMMobaWarChessRole targetRole = FindAttackTarget(move._target.x, move._target.y, false, false, false, ref skillId);
                if (null != targetRole)
                {
                    EMMobaWarChessActionAttack attack = new EMMobaWarChessActionAttack(this);
                    attack._target = targetRole.position;
                    attack._skill = skillId;
                    SetAction(new List<EMMobaWarChessAction>() { move, attack });
                }
                else
                    SetAction(new List<EMMobaWarChessAction>() { move, new EMMobaWarChessActionEnd(this) });
            }
            return true;
        }
    }

    /// <summary>
    /// 尝试移动到目标位置
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    bool LimitPosition(Position2Int position)
    {
        if(LockMove)
        {
            return AttempToAttack();
        }

        List<EMMobaWarChessTile> path = EMMobaWarChessManager.Instance.FindPath(_x, _y, position.x, position.y);
        if (path.Count < 2) //不可达
        {
            //尝试攻击
            uint skillId = 0;
            EMMobaWarChessRole target = FindAttackTarget(_x, _y, false, false, false, ref skillId);
            if (null != target)
            {
                EMMobaWarChessActionAttack attack = new EMMobaWarChessActionAttack(this);
                attack._target = target.position;
                attack._skill = skillId;
                SetAction(attack);
                return true;
            }
            return false;
        }
        else
        {
            List<EMMobaWarChessAction> actions = new List<EMMobaWarChessAction>();

            EMMobaWarChessActionMove move = new EMMobaWarChessActionMove(this);
            int index = path.Count - 1 - _moveStep;
            if (index < 0) index = 0;
            if (index == 0 && path[index].CannotPass) index = 1;

            move._target = path[index].position;
            actions.Add(move);

            uint skillId = 0;
            EMMobaWarChessRole target = FindAttackTarget(move._target.x, move._target.y, false, false, false, ref skillId);
            if (null != target)
            {
                EMMobaWarChessActionAttack attack = new EMMobaWarChessActionAttack(this);
                attack._target = target.position;
                attack._skill = skillId;
                actions.Add(attack);
            }
            else
            {
                actions.Add(new EMMobaWarChessActionEnd(this));
            }

            SetAction(actions);
        }
        return true;
    }

    /// <summary>
    /// 尝试击杀
    /// </summary>
    /// <returns></returns>
    EMMobaWarChessRole AttempToKill(ref uint skillID)
    {
        uint skill = 0;
        EMMobaWarChessRole target = FindAttackTarget(_x, _y, false, false, false, ref skill);
        if (null != target)
        {
            float damage = 0;
            //考虑技能的攻击
            if (_player._talents.Count > 0)
            {
                CfgCareerTalent talent = EMMobaWarChessManager.Instance.GetCfgTalent(_player._talents[0]);
                if (null != talent)
                {
                    if (_player._spirit - _player._spiritRetain >= talent._cost)
                    {
                        damage = MobaDataConfig.ExpectDamageOnTarget(this, target, _player._talents[0]);

                        if (damage >= target._player.CurrentHp)
                        {
                            skillID = _player._talents[0];
                            return target;
                        }
                    }
                }
            }

            damage = MobaDataConfig.ExpectDamageOnTarget(this, target, _player._mobaPlayerChampionNew._skillAttack);

            if (damage >= target._player.CurrentHp)
            {
                skillID = _player._mobaPlayerChampionNew._skillAttack;
                return target;
            }
        }

        return null;
    }

    /// <summary>
    /// 尝试攻击
    /// </summary>
    bool AttempToAttack()
    {
        uint skill = 0;
        EMMobaWarChessRole target = FindAttackTarget(_x, _y, false, true, true, ref skill);
        if (null != target)
        {
            EMMobaWarChessActionAttack action = new EMMobaWarChessActionAttack(this);
            action._target = target.position;
            action._skill = skill;
            SetAction(action);

            return true;
        }
        else
            return false;
    } 

    /// <summary>
    /// 寻找攻击目标
    /// </summary>
    /// <returns></returns>
    EMMobaWarChessRole FindAttackTarget(int posX, int posY, bool allEnemy, bool considerMenace, bool considerIntrusion, ref uint skillID)
    {
        List<EMMobaWarChessRole> enemys = new List<EMMobaWarChessRole>();
        if (!allEnemy)
        {
            //考虑技能的攻击
            if (!LockSkill && _player._talents.Count > 0)
            {
                CfgCareerTalent talent = EMMobaWarChessManager.Instance.GetCfgTalent(_player._talents[0]);
                if (null != talent)
                {
                    if (_player._spirit - _player._spiritRetain >= talent._cost)
                    {
                        enemys.AddRange(GetAttackableTargets(posX, posY, talent));
                    }
                }
            }

            if (enemys.Count == 0)
            {
                enemys.AddRange(GetAttackableTargets(posX, posY));
            }
            else
            {
                skillID = _player._talents[0];
            }
        }
        else
        {
            if (!LockAttack)
            {
                foreach (var role in EMMobaWarChessManager.Instance._roles)
                {
                    if (!role._player.IsDead() && role._player._side != _player._side)
                        enemys.Add(role);
                }

                skillID = 0;
            }
        }

        if (enemys.Count == 0)
            return null;

        //优先攻击次序
        //威胁
        if (considerMenace)
        {
            foreach (var role in GetMenace(_player._side))
            {
                if (enemys.Contains(role))
                    return role;
            }
        }
        //入侵
        if (considerIntrusion)
        {
            foreach (var role in GetIntrusion(_player._side))
            {
                if (enemys.Contains(role))
                    return role;
            }
        }

        enemys.Sort((x, y) =>
        {
            if (x._player.CurrentHp != y._player.CurrentHp)
                return x._player.CurrentHp.CompareTo(y._player.CurrentHp);
            else
            {
                if (x._player.warChessPosition == EMGameMobaWarChessPosition.Back)
                    return 1;
                else if (y._player.warChessPosition == EMGameMobaWarChessPosition.Back)
                    return -1;
                else
                    return 0;
            }
        });
        //HP最低的 or 后排
        return enemys[0];
    }

    /// <summary>
    /// 可攻击目标
    /// </summary>
    /// <returns></returns>
    List<EMMobaWarChessRole> GetAttackTargets()
    {
        //考虑技能
        if (_player._talents.Count > 0)
        {
            CfgCareerTalent talent = EMMobaWarChessManager.Instance.GetCfgTalent(_player._talents[0]);
            if (null != talent)
            {
                if (_player._spirit - _player._spiritRetain >= talent._cost)
                {
                    List<EMMobaWarChessRole> targets = GetAttackableTargets(_x, _y, talent);
                    if (targets.Count > 0)
                        return targets;
                }
            }
        }

        return GetAttackableTargets(_x, _y);
    }

    /// <summary>
    /// 指定位置
    /// </summary>
    /// <returns></returns>
    public bool IsTargetPosition(EMGameMobaWarChessPosition poosition, int side)
    {
        //后排到前方最近的前排之间存在敌人时 则需要保护
        if (_player._side == side && _player.warChessPosition == poosition && !_player.IsDead())
        {
            return true;
        }
        return false;
    }

    /// <summary>
    /// 获取所有威胁单位（我方前排英雄后面的敌方单位）
    /// </summary>
    /// <param name="side"></param>
    /// <returns></returns>
    public List<EMMobaWarChessRole> GetMenace(int side)
    {
        List<EMMobaWarChessRole> menaces = new List<EMMobaWarChessRole>();

        List<int> indexes = new List<int>();
        for (int i = 0; i < EMMobaWarChessManager.Instance._roles.Count; i++)
        {
            indexes.Add(i);
        }
        indexes.Sort((x, y) => (EMMobaWarChessManager.Instance._roles[x]._x.CompareTo(EMMobaWarChessManager.Instance._roles[y]._x)));

        int index = -1;
        if(side == 0)
        {
            for (int i = 0; i < indexes.Count; i++)
            {
                if(EMMobaWarChessManager.Instance._roles[indexes[i]].IsTargetPosition(EMGameMobaWarChessPosition.Front, side))
                {
                    index = i;
                }
            }

            for (int i = 0; i < index; i++)
            {
                EMMobaWarChessRole role = EMMobaWarChessManager.Instance._roles[indexes[i]];
                if (role._player._side != side && !role._player.IsDead())
                {
                    menaces.Add(role);
                }
            }
        }
        else
        {
            for (int i = indexes.Count - 1; i >= 0; i--)
            {
                if (EMMobaWarChessManager.Instance._roles[indexes[i]].IsTargetPosition(EMGameMobaWarChessPosition.Front, side))
                {
                    index = i;
                }
            }

            for (int i = index; i >= 0; i--)
            {
                EMMobaWarChessRole role = EMMobaWarChessManager.Instance._roles[indexes[i]];
                if (role._player._side != side && !role._player.IsDead())
                {
                    menaces.Add(role);
                }
            }
        }

        return menaces;
    }

    /// <summary>
    /// 获取所有入侵单位（我方最靠前英雄竖直方向上的敌方单位）
    /// </summary>
    /// <param name="side"></param>
    /// <returns></returns>
    public List<EMMobaWarChessRole> GetIntrusion(int side)
    {
        List<EMMobaWarChessRole> instrusions = new List<EMMobaWarChessRole>();

        List<int> indexes = new List<int>();
        for (int i = 0; i < EMMobaWarChessManager.Instance._roles.Count; i++)
        {
            indexes.Add(i);
        }

        indexes.Sort((x, y) => (EMMobaWarChessManager.Instance._roles[x]._x.CompareTo(EMMobaWarChessManager.Instance._roles[y]._x)));

        int position = -1;
        if(side == 0)
        {
            for (int i = indexes.Count - 1; i >= 0; i--)
            {
                if(EMMobaWarChessManager.Instance._roles[indexes[i]]._player._side == side)
                {
                    position = EMMobaWarChessManager.Instance._roles[indexes[i]]._x;
                    break;
                }
            }
        }
        else
        {
            for (int i = 0; i < indexes.Count; i++)
            {
                if (EMMobaWarChessManager.Instance._roles[indexes[i]]._player._side == side)
                {
                    position = EMMobaWarChessManager.Instance._roles[indexes[i]]._x;
                    break;
                }
            }
        }

        foreach (var role in EMMobaWarChessManager.Instance._roles)
        {
            if (role._player._side != _player._side && role._x == position)
            {
                instrusions.Add(role);
            }
        }

        return instrusions;
    }

    /// <summary>
    /// 获取该英雄“前方”的位置
    /// </summary>
    /// <param name="distance"></param>
    /// <returns></returns>
    public Position2Int GetFrontPosition(int distance = 1)
    {
        if (_player._side == 0)
            return new Position2Int(_x + distance, _y);
        else
            return new Position2Int(_x - distance, _y);
    }

    /// <summary>
    /// 获取该英雄“后方”的位置
    /// </summary>
    /// <param name="distance"></param>
    /// <returns></returns>
    public Position2Int GetBackPosition(int distance = 1)
    {
        if (_player._side == 0)
            return new Position2Int(_x - distance, _y);
        else
            return new Position2Int(_x + distance, _y);
    }

    /// <summary>
    /// 获取该英雄最后位置
    /// </summary>
    /// <returns></returns>
    public Position2Int GetLastBackPosition()
    {
        if (_player._side == 0)
            return new Position2Int(0, _y);
        else
            return new Position2Int(EMMobaWarChessManager.Instance._map._width - 1, _y);
    }
}
