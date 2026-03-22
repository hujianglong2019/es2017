using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class EMMobaWarChessRole
{


    public void LaunchSkill(uint skill, Position2Int target, ref List<EMMobaWarChessSkillLogData> logData)
    {
        CfgCareerTalent cfgTalent = EMMobaWarChessManager.Instance.GetCfgTalent(skill);
        if (null == cfgTalent)
            return;

        DebugManager.Log("Launch skill " + XL.Game.Language.Language.Instance.GetText(cfgTalent._name));

        #region 影响目标
        List<EMMobaWarChessRole> roles = new List<EMMobaWarChessRole>();

        if (cfgTalent._target == CfgCareerTalent.TalentTarget.Self)
        {
            roles.Add(this);
        }
        else
        {
            //单目标
            if (cfgTalent._targetCount == CfgCareerTalent.TalentTargetCount.Single)
            {
                EMMobaWarChessRole role = EMMobaWarChessManager.Instance.GetTargetRoleByMapPosition(target.x, target.y);
                if (null != role)
                    roles.Add(role);
            }
            //全体目标
            else if (cfgTalent._targetCount == CfgCareerTalent.TalentTargetCount.All)
            {
                foreach (var role in EMMobaWarChessManager.Instance._roles)
                {
                    if (!role._player.IsDead())
                    {
                        if (cfgTalent._target == CfgCareerTalent.TalentTarget.Enemy && role._player._side == _player._side)
                            continue;
                        if (cfgTalent._target == CfgCareerTalent.TalentTarget.Friend && role._player._side != _player._side)
                            continue;

                        roles.Add(role);
                    }
                }
            }
            //范围目标
            else
            {
                EMMobaWarChessRole role = EMMobaWarChessManager.Instance.GetTargetRoleByMapPosition(target.x, target.y);
                if(null != role)
                {
                    EMMobaWarChessRoleRender roleRender = EMMobaWarChessManager.Instance._render.GetRoleByData(role);
                    if(null != roleRender)
                    {
                        List<EMMobaWarChessRoleRender> roleRenders = EMMobaWarChessManager.Instance._render.GetRolesInArea(roleRender.transform.position, cfgTalent._area);
                        foreach (var item in roleRenders)
                        {
                            if (cfgTalent._target == CfgCareerTalent.TalentTarget.Enemy && item._roleData._player._side == _player._side)
                                continue;
                            if (cfgTalent._target == CfgCareerTalent.TalentTarget.Friend && item._roleData._player._side != _player._side)
                                continue;

                            roles.Add(item._roleData);
                        }
                    }

                    if(roles.Count == 0)
                    {
                        roles.Add(role);
                    }
                }
                //foreach (var pos in cfgTalent._area)
                //{
                //    EMMobaWarChessRole role = EMMobaWarChessManager.Instance.GetTargetRoleByMapPosition(target.x + pos.x, target.y + pos.y);
                //    if (null != role)
                //    {
                //        if (cfgTalent._target == CfgCareerTalent.TalentTarget.Enemy && role._player._side == _player._side)
                //            continue;
                //        if (cfgTalent._target == CfgCareerTalent.TalentTarget.Friend && role._player._side != _player._side)
                //            continue;

                //        roles.Add(role);
                //    }
                //}
            }
        }
        #endregion

        foreach (var effect in cfgTalent._effects)
        {
            DebugManager.Log(effect._type.ToString());

            //需要立刻触发的一些特殊效果
            if (effect._type == CfgCareerTalent.TalentEffectType.KnockBack)// 击退
            {
                foreach (var role in roles)
                {
                    if (CheckSkillSuccess(role, cfgTalent._successRate))
                        role.Push(GetAttackDirection(target, role, cfgTalent._cross), (int)MobaDataConfig.AnalizeTalentValue(_player, role._player, effect._entryTime));
                }
            }
            else if(effect._type == CfgCareerTalent.TalentEffectType.PullIn)//拉近
            {
                foreach (var role in roles)
                {
                    if (CheckSkillSuccess(role, cfgTalent._successRate))
                        role.Push(GetAttackDirection(target, role, cfgTalent._cross) * -1, (int)MobaDataConfig.AnalizeTalentValue(_player, role._player, effect._entryTime));
                }
            }
            else if(effect._type == CfgCareerTalent.TalentEffectType.LockAct)//锁定行动条
            {
                foreach (var role in roles)
                {
                    if (CheckSkillSuccess(role, cfgTalent._successRate))
                    {
                        float time = MobaDataConfig.AnalizeTalentValue(_player, role._player, effect._entryTime);
                        role.SetActLock(time);
                    }
                }
            }
            //对目标的效果
            else
            {
                ////处理有触发条件的效果
                //bool enable = true;
                //if(effect._type == CfgCareerTalent.TalentEffectType.LimitSelfActValueWithoutEnemy)
                //{
                //    List<Position2Int> range = EMMobaWarChessManager.Instance.GetMoveRange(_x, _y, 1);
                //    foreach (var role in EMMobaWarChessManager.Instance._roles)
                //    {
                //        if(!role._player.IsDead() && role._player._side != _player._side && range.Contains(role.position))
                //        {
                //            enable = false;
                //            break;
                //        }
                //    }
                //}

                ////未满足条件时不触发
                //if (!enable)
                //    continue;

                bool toSelf = effect._type.ToString().Contains("Self");
                if (toSelf) //对自身起效的buff
                {
                    List<EMMobaWarChessSkillLogData> log = new List<EMMobaWarChessSkillLogData>();
                    
                    if (effect._entry == CfgCareerTalent.TalentEffectEntry.Instant) //瞬发
                    {
                        if (CheckSkillSuccess(this, cfgTalent._successRate))
                        {
                            _player._mobaPlayerChampionNew.TakeTalentSkillEffect(effect, _player,ref log);
                        }
                            
                    }
                    else
                    {
                        if (CheckSkillSuccess(this, cfgTalent._successRate))
                        {
                            int time = (int)MobaDataConfig.AnalizeTalentValue(_player, this._player, effect._entryTime);
                            this.AddBuff(time, _player, effect, ref log);
                        }
                    }

                    logData.AddRange(log);
                }
                else
                {
                    if (effect._entry == CfgCareerTalent.TalentEffectEntry.Instant) //瞬发
                    {
                        foreach (var role in roles)
                        {
                            List<EMMobaWarChessSkillLogData> log = new List<EMMobaWarChessSkillLogData>();

                            if (CheckSkillSuccess(role, cfgTalent._successRate))
                            {
                                role._player._mobaPlayerChampionNew.TakeTalentSkillEffect(effect, _player, ref log);
                            }     

                            logData.AddRange(log);
                        }
                    }
                    else
                    {
                        foreach (var role in roles)
                        {
                            List<EMMobaWarChessSkillLogData> log = new List<EMMobaWarChessSkillLogData>();

                            if (CheckSkillSuccess(role, cfgTalent._successRate))
                            {
                                int time = (int)MobaDataConfig.AnalizeTalentValue(_player, role._player, effect._entryTime);

                                //特殊处理属性转移
                                if(effect._type == CfgCareerTalent.TalentEffectType.TransferAbilityPercent_InBattle)
                                {
                                    float ability = _player.GetPlayerAttribute(effect._transferAbility) * MobaDataConfig.AnalizeTalentValue(_player, role._player, effect._value);
                                    AddBuff(time, _player, new CfgCareerTalent.CfgCareerTalentEffect() { _type = CfgCareerTalent.TalentEffectType.ChangeTargetAbilityValue_InBattle, _targetAbility = effect._transferAbility, _value = new List<CfgCareerTalent.CfgCareerTalentValue>() { new CfgCareerTalent.CfgCareerTalentValue() { _value = -ability } } }, ref log);
                                    role.AddBuff(time, _player, new CfgCareerTalent.CfgCareerTalentEffect() { _type = CfgCareerTalent.TalentEffectType.ChangeTargetAbilityValue_InBattle, _targetAbility = effect._transferAbility, _value = new List<CfgCareerTalent.CfgCareerTalentValue>() { new CfgCareerTalent.CfgCareerTalentValue() { _value = ability } } }, ref log);
                                }
                                else
                                    role.AddBuff(time, _player, effect, ref log);
                            }

                            logData.AddRange(log);
                        }
                    }
                }
            }
        }

        if(cfgTalent._haveSpecialEffect)
        {
            foreach(var item in cfgTalent._specialEffects)
            {
                switch (item._condition)
                {
                    case CfgCareerTalent.TalentSpecialEffectCondition.TargetDie:
                        foreach (var role in roles)
                        {
                            List<EMMobaWarChessSkillLogData> log = new List<EMMobaWarChessSkillLogData>();

                            if (role._player.IsDead())
                            {
                                foreach(var effect in item._effects)
                                {
                                    bool toSelf = effect._type.ToString().Contains("Self");
                                    if (toSelf) //对自身起效的buff
                                    {
                                        if (effect._entry == CfgCareerTalent.TalentEffectEntry.Instant) //瞬发
                                        {
                                            _player._mobaPlayerChampionNew.TakeTalentSkillEffect(effect, _player, ref log);
                                        }
                                        else
                                        {
                                            int time = (int)MobaDataConfig.AnalizeTalentValue(_player, this._player, effect._entryTime);
                                            this.AddBuff(time, _player, effect, ref log);
                                        }
                                    }
                                    else
                                    {
                                        if (effect._entry == CfgCareerTalent.TalentEffectEntry.Instant) //瞬发
                                        {
                                            role._player._mobaPlayerChampionNew.TakeTalentSkillEffect(effect, _player, ref log);
                                        }
                                        else
                                        {
                                            int time = (int)MobaDataConfig.AnalizeTalentValue(_player, role._player, effect._entryTime);
                                            role.AddBuff(time, _player, effect, ref log);
                                        }
                                    }
                                }
                            }

                            logData.AddRange(log);
                        }
                        break;
                }
            }
        }
    }

    Vector2 GetAttackDirection(Position2Int target, EMMobaWarChessRole role, bool isCross)
    {
        Vector2 direction = Vector2.zero;

        if (isCross) //十字攻击时 攻击方向为沿十字方向扩展
        {
            if (target.y > _y) //上
            {
                direction = Vector2.up;
            }
            else if (target.y < _y) //下
            {
                direction = Vector2.down;
            }
            else if (target.x < _x) //左
            {
                direction = Vector2.left;
            }
            else //右
            {
                direction = Vector2.right;
            }
        }
        else
        {
            direction = (role.position.Vector2 - position.Vector2).normalized;
        }

        return direction;
    }

    bool CheckSkillSuccess(EMMobaWarChessRole role, List<CfgCareerTalent.CfgCareerTalentValue> rate)
    {
        //TODO 失败的时候会不会有特效？
        return Utility.RandomValid(EMMobaWarChessManager.Instance._random, 0f, 1f, MobaDataConfig.AnalizeTalentValue(_player, role._player, rate) - GetBuffValue(CfgCareerTalent.TalentEffectType.ReduceSkillSuccessRate));
    }

    /// <summary>
    /// 获取扩展范围后的格子
    /// </summary>
    /// <returns></returns>
    List<Position2Int> GetMutiplePositions(List<Position2Int> positions, List<Position2Int> area, bool isCross)
    {
        List<Position2Int> result = new List<Position2Int>();

        result.AddRange(positions);

        if(isCross)
        {
            foreach (var item in positions)
            {
                if(item.x == _x && item.y >= _y) //上
                {
                    foreach (var pos in area)
                    {
                        Position2Int p = item + pos;
                        if (!result.Contains(p))
                            result.Add(p);
                    }
                }
                else if(item.x == _x && item.y < _y) //下
                {
                    foreach (var pos in area)
                    {
                        Position2Int p = new Position2Int(item.x - pos.x, pos.y - pos.y);
                        if (!result.Contains(p))
                            result.Add(p);
                    }
                }
                else if (item.y == _y && item.x <= _x) //左
                {
                    foreach (var pos in area)
                    {
                        Position2Int p = new Position2Int(item.x - pos.y, pos.y + pos.x);
                        if (!result.Contains(p))
                            result.Add(p);
                    }
                }
                else if (item.y == _y && item.x > _x) //右
                {
                    foreach (var pos in area)
                    {
                        Position2Int p = new Position2Int(item.x + pos.y, pos.y - pos.x);
                        if (!result.Contains(p))
                            result.Add(p);
                    }
                }
            }
        }
        else
        {
            foreach (var item in positions)
            {
                foreach (var pos in area)
                {
                    Position2Int p = item + pos;
                    if (!result.Contains(p))
                        result.Add(p);
                }
            }
        }

        return result;
    }

    /// <summary>
    /// 技能可释放目标
    /// </summary>
    /// <param name="cfgTalent"></param>
    /// <returns></returns>
    public List<EMMobaWarChessRole> GetAttackableTargets(int x, int y, CfgCareerTalent cfgTalent = null)
    {
        if (cfgTalent == null)
            cfgTalent = EMMobaWarChessManager.Instance.GetCfgTalent(_player._mobaPlayerChampionNew._skillAttack);

        List<EMMobaWarChessRole> roles = new List<EMMobaWarChessRole>();

        float range = cfgTalent._range;
        if(range == 0)
        {
            range = _player._mobaPlayerChampionNew.GetBaseAbility(EMMobaChampionAbility.AtkRange);
        }

        if (cfgTalent._target == CfgCareerTalent.TalentTarget.Self)
        {
            roles.Add(this);
        }
        else if(cfgTalent._target == CfgCareerTalent.TalentTarget.Any)
        {
            List<Position2Int> positions = EMMobaWarChessManager.Instance.GetAttackRange(x, y, range, cfgTalent._cross);
            foreach (var role in EMMobaWarChessManager.Instance._roles)
            {
                if (!role._player.IsDead() && positions.Contains(role.position))
                {
                    roles.Add(role);
                }
            }
        }
        else
        {
            if (cfgTalent._targetCount == CfgCareerTalent.TalentTargetCount.All)
            {
                foreach (var role in EMMobaWarChessManager.Instance._roles)
                {
                    if (!role._player.IsDead())
                    {
                        if (cfgTalent._target == CfgCareerTalent.TalentTarget.Enemy && role._player._side == _player._side)
                            continue;
                        if (cfgTalent._target == CfgCareerTalent.TalentTarget.Friend && role._player._side != _player._side)
                            continue;

                        roles.Add(role);
                    }
                }
            }
            else// if (cfgTalent._targetCount == CfgCareerTalent.TalentTargetCount.Single)
            {
                if (cfgTalent._target == CfgCareerTalent.TalentTarget.Enemy)
                {
                    List<Position2Int> positions = EMMobaWarChessManager.Instance.GetAttackRange(x, y, range, cfgTalent._cross);
                    foreach (var role in EMMobaWarChessManager.Instance._roles)
                    {
                        if (role._player._side != _player._side && !role._player.IsDead() && positions.Contains(role.position))
                        {
                            roles.Add(role);
                        }
                    }
                }
                else if(cfgTalent._target == CfgCareerTalent.TalentTarget.Friend)
                {
                    List<Position2Int> positions = EMMobaWarChessManager.Instance.GetAttackRange(x, y, range, cfgTalent._cross, false);
                    foreach (var role in EMMobaWarChessManager.Instance._roles)
                    {
                        if (role._player._side == _player._side && !role._player.IsDead() && positions.Contains(role.position))
                        {
                            roles.Add(role);
                        }
                    }
                }
            }
            //else if(cfgTalent._targetCount == CfgCareerTalent.TalentTargetCount.Multiple)
            //{
            //    if (cfgTalent._target == CfgCareerTalent.TalentTarget.Enemy)
            //    {
            //        List<Position2Int> positions = GetMutiplePositions(EMMobaWarChessManager.Instance.GetAttackRange(_x, _y, range, cfgTalent._cross), cfgTalent._area, cfgTalent._cross);
            //        foreach (var role in EMMobaWarChessManager.Instance._roles)
            //        {
            //            if (role._player._side != _player._side && !role._player.IsDead() && positions.Contains(role.position))
            //            {
            //                roles.Add(role);
            //            }
            //        }
            //    }
            //    else if (cfgTalent._target == CfgCareerTalent.TalentTarget.Friend)
            //    {
            //        List<Position2Int> positions = GetMutiplePositions(EMMobaWarChessManager.Instance.GetAttackRange(_x, _y, range, cfgTalent._cross, false), cfgTalent._area, cfgTalent._cross);
            //        foreach (var role in EMMobaWarChessManager.Instance._roles)
            //        {
            //            if (role._player._side == _player._side && !role._player.IsDead() && positions.Contains(role.position))
            //            {
            //                roles.Add(role);
            //            }
            //        }
            //    }
            //}
        }

        return roles;
    }


}
 