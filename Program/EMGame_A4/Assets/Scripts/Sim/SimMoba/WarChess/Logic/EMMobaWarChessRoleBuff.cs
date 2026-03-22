using System;
using System.Collections.Generic;
using UnityEngine;

public partial class EMMobaWarChessRole
{
	public class Buff
    {
        public int _time;

        public MobaCorePlayer _source;

        public CfgCareerTalent.CfgCareerTalentEffect _effect;

        public float _param;

        public bool _collocationBuff;

        //回合后结算标识
        public bool ProceedInEnding
        {
            get
            {
                return _effect._type == CfgCareerTalent.TalentEffectType.LimitSelfActValue || _effect._type == CfgCareerTalent.TalentEffectType.LimitTargetActValue ||
                    _effect._type == CfgCareerTalent.TalentEffectType.LockAttack || _effect._type == CfgCareerTalent.TalentEffectType.LockMove || _effect._type == CfgCareerTalent.TalentEffectType.LockSkill;
            }
        }

        public void OnStart(EMMobaWarChessRole role)
        {
            switch(_effect._type)
            {
                case CfgCareerTalent.TalentEffectType.ShieldADSelf:
                case CfgCareerTalent.TalentEffectType.ShieldAllSelf:
                case CfgCareerTalent.TalentEffectType.ShieldAPSelf:
                case CfgCareerTalent.TalentEffectType.ShieldAD:
                case CfgCareerTalent.TalentEffectType.ShieldAll:
                case CfgCareerTalent.TalentEffectType.ShieldAP:
                    _param = MobaDataConfig.AnalizeTalentValue(role._player, _source, _effect._entryTime);
                    break;
                case CfgCareerTalent.TalentEffectType.LockMove:     //禁止移动
                    role.SetMoveLock(true);
                    break;
                case CfgCareerTalent.TalentEffectType.LockAttack:   //禁止攻击
                    role.SetAttackLock(true);
                    break;
                case CfgCareerTalent.TalentEffectType.LockSkill:   //禁止使用技能
                    role.SetSkillLock(true);
                    break;
                case CfgCareerTalent.TalentEffectType.ChangeSelfActSpeedPercent_InBattle:
                case CfgCareerTalent.TalentEffectType.ChangeTargetActSpeedPercent_InBattle:
                    role.ChangeActSpeed();
                    break;
            }

            if((_effect._type == CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbility_InBattle && _effect._championAbilityTemp == EMMobaChampionAbility.HP) ||
              (_effect._type == CfgCareerTalent.TalentEffectType.ChangeTargetChampionAbility_InBattle && _effect._targetChampionAbilityTemp == EMMobaChampionAbility.HP))
            {
                role._player._hp += MobaDataConfig.AnalizeTalentValue(role._player, _source, _effect._value);
                if (role._player._currentHp > role._player._hp) role._player._currentHp = role._player._hp;
            }
        }

        public void OnEnd(EMMobaWarChessRole role)
        {
            switch (_effect._type)
            {
                case CfgCareerTalent.TalentEffectType.LockMove:     //禁止移动
                    role.SetMoveLock(false);
                    break;
                case CfgCareerTalent.TalentEffectType.LockAttack:   //禁止攻击
                    role.SetAttackLock(false);
                    break;
                case CfgCareerTalent.TalentEffectType.LockSkill:   //禁止使用技能
                    role.SetSkillLock(false);
                    break;
                case CfgCareerTalent.TalentEffectType.ChangeSelfActSpeedPercent_InBattle:
                case CfgCareerTalent.TalentEffectType.ChangeTargetActSpeedPercent_InBattle:
                    role.ChangeActSpeed();
                    break;
            }

            if ((_effect._type == CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbility_InBattle && _effect._championAbilityTemp == EMMobaChampionAbility.HP) ||
               (_effect._type == CfgCareerTalent.TalentEffectType.ChangeTargetChampionAbility_InBattle && _effect._targetChampionAbilityTemp == EMMobaChampionAbility.HP))
            {
                role._player._hp -= MobaDataConfig.AnalizeTalentValue(role._player, _source, _effect._value);
                if (role._player._currentHp > role._player._hp) role._player._currentHp = role._player._hp;
            }
        }
    }

    public List<Buff> _buffs;

    public Action _onBuffChanged;

    protected void TickPreBuff()
    {
        for (int i = _buffs.Count - 1; i >= 0; i--)
        {
            if (_buffs[i].ProceedInEnding)
                continue;

            List<EMMobaWarChessSkillLogData> logData = null;
            _player._mobaPlayerChampionNew.TakeTalentSkillEffect(_buffs[i]._effect, _buffs[i]._source,ref logData);

            if (!_buffs[i]._collocationBuff)
            {
                _buffs[i]._time--;
                if (_buffs[i]._time <= 0)
                {
                    RemoveBuff(i);
                }
            }
        }

        if (_player._mobaPlayerChampionNew._skillEffect._enbaled)
        {
            _actSpeed += _player._mobaPlayerChampionNew._skillEffect._buffActionSpeedChangeAfterActionValue;
            if (_actSpeed < 1) _actSpeed = 1;
        }
    }

    protected void TickEndingBuff()
    {
        for (int i = _buffs.Count - 1; i >= 0; i--)
        {
            if (_buffs[i].ProceedInEnding)
            {
                if (!_buffs[i]._collocationBuff)
                {
                    _buffs[i]._time--;
                    if (_buffs[i]._time <= 0)
                    {
                        RemoveBuff(i);
                    }
                }
            }
        }
    }

    public Buff AddBuff(int time, MobaCorePlayer source, CfgCareerTalent.CfgCareerTalentEffect effect,ref List<EMMobaWarChessSkillLogData> logData)
    {
        Buff buff = new Buff();
        buff._time = time;
        buff._source = source;
        buff._effect = effect;

        buff.OnStart(this);

        _buffs.Add(buff);

        //if(logData!=null)
        //{
        //    string hintText = "";
        //    if (buff._effect._type == CfgCareerTalent.TalentEffectType.ShieldAP)
        //    {
        //        hintText += "<sprite=\"Knife2\" name=\"Knife2\" color=\"#FF0000\"> 魔法护盾 +1 \n";
        //    }
        //    logData.bufferHints.Add(hintText);
        //}

        //因为buff是在回合前结算，而限定行动值是在回合结束后，所以该buff时长会比设置的多1。
        //if (effect._type == CfgCareerTalent.TalentEffectType.LimitSelfActValue)
        //    buff._time++;

        if (null != _onBuffChanged)
            _onBuffChanged();

        return buff;
    }

    void RemoveBuff(int index)
    {
        if(index < _buffs.Count)
        {
            _buffs[index].OnEnd(this);
            _buffs.RemoveAt(index);

            if (null != _onBuffChanged)
                _onBuffChanged();
        }
    }

    void RemoveCollocationBuff()
    {
        for (int i = _buffs.Count - 1; i >= 0; i--)
        {
            if (_buffs[i]._collocationBuff)
                RemoveBuff(i);
        }
    }

    /// <summary>
    /// buff提供的选手能力数值
    /// </summary>
    public float GetBuffPlayerAbility(EMGameAblilityMoba ability)
    {
        float value = 0;

        foreach (var buff in _buffs)
        {
            if (null == buff || null == buff._effect)
                continue;

            if (buff._effect._targetAbility == ability && buff._effect._type == CfgCareerTalent.TalentEffectType.ChangeTargetAbilityPercent_InBattle) 
            {
                value += MobaDataConfig.AnalizeTalentValue(buff._source, _player, buff._effect._value);
            }
            else if(buff._effect._targetAbilityPercent == ability && buff._effect._type == CfgCareerTalent.TalentEffectType.ChangeTargetAbilityPercent_InBattle)
            {
                value += MobaDataConfig.AnalizeTalentValue(buff._source, _player, buff._effect._value) * _player.GetPlayerAttribute(ability);
            }
        }

        return value;
    }

    /// <summary>
    /// Buff提供的英雄能力数值
    /// </summary>
    /// <param name="ability"></param>
    /// <returns></returns>
    public float GetBuffChampionValueAbility(EMMobaChampionAbility ability)
    {
        float value = 0;

        foreach (var buff in _buffs)
        {
            if (null == buff || null == buff._effect)
                continue;

            if ((buff._effect._championAbilityTemp == ability && buff._effect._type == CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbility_InBattle) ||
                (buff._effect._targetChampionAbilityTemp == ability && buff._effect._type == CfgCareerTalent.TalentEffectType.ChangeTargetChampionAbility_InBattle))
            {
                value += MobaDataConfig.AnalizeTalentValue(buff._source, _player, buff._effect._value);
            }
        }

        if (_player._mobaPlayerChampionNew._skillEffect._enbaled && _player._mobaPlayerChampionNew._skillEffect._buffAbilityAddAfterAction == ability)
            value += _player._mobaPlayerChampionNew._skillEffect._buffAbilityAddAfterActionValue * ActionCount;

        return value;
    }

    public float GetBuffChampionScale(EMMobaChampionAbility ability)
    {
        float scale = 1;

        foreach (var buff in _buffs)
        {
            if (null == buff || null == buff._effect)
                continue;

            if ((buff._effect._selfChampionAbilityPercentTemp == ability && buff._effect._type == CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbilityPercent_InBattle) || (buff._effect._targetChampionAbilityPercentTemp == ability && buff._effect._type == CfgCareerTalent.TalentEffectType.ChangeTargetChampionAbilityPercent_InBattle))
            {
                scale += MobaDataConfig.AnalizeTalentValue(buff._source, _player, buff._effect._value);
            }
        }

        return scale;
    }

    /// <summary>
    /// buff数值
    /// </summary>
    /// <returns></returns>
    public float GetBuffValue(CfgCareerTalent.TalentEffectType effect)
    {
        float value = 0;

        foreach (var buff in _buffs)
        {
            if (null == buff || null == buff._effect)
                continue;

            if (buff._effect._type == effect)
            {
                value += MobaDataConfig.AnalizeTalentValue(buff._source, _player, buff._effect._value);
            }
        }

        return value;
    }

    public float GetInitActValue()
    {
        //总是重置到最后设置的行动值
        for (int i = _buffs.Count - 1; i >= 0; i--)
        {
            if (null == _buffs[i] || null == _buffs[i]._effect)
                continue;

            if (_buffs[i]._effect._type == CfgCareerTalent.TalentEffectType.LimitSelfActValue || _buffs[i]._effect._type == CfgCareerTalent.TalentEffectType.LimitTargetActValue)
            {
                return MobaDataConfig.AnalizeTalentValue(_buffs[i]._source, _player, _buffs[i]._effect._value);
            }
        }

        return float.MinValue;
    }

    /// <summary>
    /// 经过护盾抵消后的伤害
    /// </summary>
    /// <param name="damage"></param>
    /// <returns></returns>
    public float GetDamageWithShield(float damage, EMMobaChampionAbility damageType)
    {
        List<int> brokenShield = new List<int>();
        
        for(int i = 0; i < _buffs.Count; i ++)
        {
            if (null == _buffs[i] || null == _buffs[i]._effect)
                continue;

            if (_buffs[i]._effect._type == CfgCareerTalent.TalentEffectType.ShieldAll || _buffs[i]._effect._type == CfgCareerTalent.TalentEffectType.ShieldAllSelf ||
                (damageType == EMMobaChampionAbility.AD && (_buffs[i]._effect._type == CfgCareerTalent.TalentEffectType.ShieldAD || _buffs[i]._effect._type == CfgCareerTalent.TalentEffectType.ShieldADSelf)) ||
                (damageType == EMMobaChampionAbility.AP && (_buffs[i]._effect._type == CfgCareerTalent.TalentEffectType.ShieldAP || _buffs[i]._effect._type == CfgCareerTalent.TalentEffectType.ShieldAPSelf)))
            {
                if(_buffs[i]._param > damage)
                {
                    _buffs[i]._param -= damage;
                    damage = 0;
                    break;
                }
                else if(_buffs[i]._param == damage)
                {
                    brokenShield.Add(i);
                    break;
                }
                else
                {
                    damage -= _buffs[i]._param;
                    brokenShield.Add(i);
                }
            }
        }

        for (int i = brokenShield.Count - 1; i >= 0; i--)
        {
            RemoveBuff(brokenShield[i]);
        }

        return damage;
    }

    /// <summary>
    /// 当前的护盾量
    /// </summary>
    /// <param name="damageType"></param>
    /// <returns></returns>
    public float GetShieldValue(EMMobaChampionAbility damageType)
    {
        float value = 0;

        for (int i = 0; i < _buffs.Count; i++)
        {
            if (null == _buffs[i] || null == _buffs[i]._effect)
                continue;

            if (_buffs[i]._effect._type == CfgCareerTalent.TalentEffectType.ShieldAll || _buffs[i]._effect._type == CfgCareerTalent.TalentEffectType.ShieldAllSelf ||
                (damageType == EMMobaChampionAbility.AD && (_buffs[i]._effect._type == CfgCareerTalent.TalentEffectType.ShieldAD || _buffs[i]._effect._type == CfgCareerTalent.TalentEffectType.ShieldADSelf)) ||
                (damageType == EMMobaChampionAbility.AP && (_buffs[i]._effect._type == CfgCareerTalent.TalentEffectType.ShieldAP || _buffs[i]._effect._type == CfgCareerTalent.TalentEffectType.ShieldAPSelf)))
            {
                value += _buffs[i]._param;
            }
        }

        return value;
    }

    /// <summary>
    /// 尝试复活
    /// </summary>
    /// <returns></returns>
    public float Revive()
    {
        float life = 0;

        for(int i = 0; i < _buffs.Count; i ++)
        {
            if (null == _buffs[i] || null == _buffs[i]._effect)
                continue;

            if (_buffs[i]._effect._type == CfgCareerTalent.TalentEffectType.Blessing)
            {
                life = MobaDataConfig.AnalizeTalentValue(_buffs[i]._source, _player, _buffs[i]._effect._value);
                RemoveBuff(i);
                break;
            }
        }

        return life;
    }
}
