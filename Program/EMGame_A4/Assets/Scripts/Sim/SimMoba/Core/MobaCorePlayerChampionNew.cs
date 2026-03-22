using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;


public class MobaCorePlayerChampionNew
{
    public CfgChampionNew _champion; //英雄

    private int _level = 1;

    public int Level
    {
        get
        {
            if (_level < 1)
                _level = 1;
            return _level;
        }

        set
        {
            OnLevelUp(_level, value);
            _level = value;
        }
    }

    private float _experience = 0;

    public float Experience
    {
        get { return _experience; }
        set { _experience = value; }
    }

    public MobaCorePlayer _player;

    public Dictionary<EMMobaChampionAbility, float> _bonusAbility;
    public Dictionary<EMMobaChampionAbility, float> _abilityScale;

    /// <summary>
    /// 对小兵的额外伤害（百分比）
    /// </summary>
    public float BonusCreepDamage
    {
        private set;
        get;
    }

    /// <summary>
    /// 击杀小兵的额外经济（百分比）
    /// </summary>
    public float BonusCreepMoney
    {
        private set;
        get;
    }

    public int _skillID;
    public int _skillIndex;
    public int _skillStarLevel;
    public uint _skillAttack = 1001;
    public uint _skillEffectID;
    public SkillEffect _skillEffect;
    public EMMobaSkillType _skillType;

    public void InitSkill()
    {
        _skillEffect = new SkillEffect(this, ModTalentSkillEffectManager.Instance.GetSkillEffect(_skillEffectID));
    }

    public void TickSkill()
    {
    }

    public float GetSkillDamage()
    {
        return 0;
    }

    public int GetCharacterAbility(EMCharacter character)
    {
        int ability = 0;
        foreach (var role in _champion._role)
        {
            if (role._role == character)
                ability += role._roleAbility;
        }

        return ability;
    }

    /// <summary>
    /// 克制对手
    /// </summary>
    /// <param name="player"></param>
    /// <returns></returns>
    public LuaManager.CfgMobaSkillRestrain Restrain(MobaCorePlayer player)
    {
        return null;
    }

    /// <summary>
    /// 被对手克制
    /// </summary>
    /// <param name="player"></param>
    /// <returns></returns>
    public LuaManager.CfgMobaSkillRestrain BeRestrain(MobaCorePlayer player)
    {
        return null;
    }

    /// <summary>
    /// 克制关系伤害系数
    /// </summary>
    /// <param name="player"></param>
    /// <returns></returns>
    public float BeRestrainCoef(MobaCorePlayer player)
    {
        switch(player._mobaPlayerChampionNew._skillType)
        {
            case EMMobaSkillType.Common:
                if (_skillType != EMMobaSkillType.Common && _skillType != EMMobaSkillType.Protect)
                    return 0.9f;
                break;
            case EMMobaSkillType.Dart:
                if (_skillType == EMMobaSkillType.MeleeAttack)
                    return 0.9f;
                if (_skillType == EMMobaSkillType.Common || _skillType == EMMobaSkillType.RemotePoke)
                    return 1.2f;
                break;
            case EMMobaSkillType.MeleeAttack:
                if (_skillType == EMMobaSkillType.RemotePoke)
                    return 0.9f;
                if (_skillType == EMMobaSkillType.Common || _skillType == EMMobaSkillType.Dart)
                    return 1.2f;
                break;
            case EMMobaSkillType.RemotePoke:
                if (_skillType == EMMobaSkillType.Dart)
                    return 0.9f;
                if (_skillType == EMMobaSkillType.Common || _skillType == EMMobaSkillType.MeleeAttack)
                    return 1.2f;
                break;
        }

        return 1;
    }

    /// <summary>
    /// 构造
    /// </summary>
    /// <param name="cfgChampion"></param>
    public MobaCorePlayerChampionNew(CfgChampionNew cfgChampion,MobaCorePlayer player)
    {
        _player = player;
        _champion = cfgChampion;

        _bonusAbility = new Dictionary<EMMobaChampionAbility, float>();
        _abilityScale = new Dictionary<EMMobaChampionAbility, float>();
    }

    public float GetSimATK()
    {
        float ad = GetSimAbility(EMMobaChampionAbility.AD);
        float ap = GetSimAbility(EMMobaChampionAbility.AP);

        if (ad > ap)
            return ad;
        else
            return ap;
    }

    /// <summary>
    /// 考虑加成后的能力
    /// </summary>
    /// <returns></returns>
    public float GetSimAbility(EMMobaChampionAbility ability)
    {
        return GetBaseAbility(ability);
    }

    public float GetBaseAbility(EMMobaChampionAbility ability, bool onlyHeroAbility = false)
    {
        float value = 0;
        switch(ability)
        {
            case EMMobaChampionAbility.HP:
                value = _champion._hp._base + (Level - 1) * _champion._hp._add;
                break;
            case EMMobaChampionAbility.AD:
                value = _champion._ad._base + (Level - 1) * _champion._ad._add;
                break;
            case EMMobaChampionAbility.AP:
                value = _champion._ap._base + (Level - 1) * _champion._ap._add;
                break;
            case EMMobaChampionAbility.DEF:
                value = _champion._def._base + (Level - 1) * _champion._def._add;
                break;
            case EMMobaChampionAbility.RES:
                value = _champion._res._base + (Level - 1) * _champion._res._add;
                break;
            case EMMobaChampionAbility.ADP:
                value = _champion._adPenetration._base + (Level - 1) * _champion._adPenetration._add;
                break;
            case EMMobaChampionAbility.APP:
                value = _champion._apPenetration._base + (Level - 1) * _champion._apPenetration._add;
                break;
            case EMMobaChampionAbility.MoveRange:
                value = _champion._moveRange;
                break;
            case EMMobaChampionAbility.AtkRange:
                value = _champion._attackRange;
                break;
        }

        if(onlyHeroAbility)
        {
            return value;
        }

        if (_abilityScale.ContainsKey(ability))
            value *= _abilityScale[ability];

        value += GetBonusAbility(ability);
        
        return value;
    }

    void SetAbilityScale(EMMobaChampionAbility ability, float scale)
    {
        if (!_abilityScale.ContainsKey(ability))
            _abilityScale.Add(ability, 1);
        _abilityScale[ability] += scale;
    }

    void SetBonusAbility(EMMobaChampionAbility ability, float value)
    {
        if (_bonusAbility.ContainsKey(ability))
            _bonusAbility[ability] += value;
        else
            _bonusAbility.Add(ability, value);
    }

    float GetBonusAbility(EMMobaChampionAbility ability)
    {
        if (_bonusAbility.ContainsKey(ability))
            return _bonusAbility[ability];
        else
            return 0;
    }

    #region Skill Effect

    public class SkillEffect
    {
        public bool _enbaled;
        public CfgCareerTalentSkillEffect _effect;

        public CfgCareerTalentSkillEffect.ConditionType Condition
        {
            get
            {
                if (null != _effect)
                    return _effect._condition;

                return CfgCareerTalentSkillEffect.ConditionType.None;
            }
        }

        public EMMobaChampionAbility _buffAbilityAddAfterAction = EMMobaChampionAbility.AD;
        public float _buffAbilityAddAfterActionValue = 0;
        public float _buffActionSpeedChangeAfterActionValue = 0;
        public bool _burst = false;
        public int _burstCD;
        public float _inBurstCoef, _outBurstCoef;

        public SkillEffect(MobaCorePlayerChampionNew champion, CfgCareerTalentSkillEffect effect)
        {
            _effect = effect;
            CheckSim(champion);
        }

        public void CheckSim(MobaCorePlayerChampionNew champion)
        {
            if (null == _effect)
                return;

            if (_effect._type != CfgCareerTalentSkillEffect.EffectType.Sim)
                return;

            bool enbaled = false;
            switch (_effect._condition)
            {
                case CfgCareerTalentSkillEffect.ConditionType.ChampionLevel:
                    enbaled = EMCareerUtility.Compare(_effect._conditionCompare, champion.Level, _effect._conditionValue);
                    break;
                case CfgCareerTalentSkillEffect.ConditionType.None:
                    enbaled = true;
                    break;
                default:
                    Debug.Log("TODO 完善效果对应的条件检查 " + _effect._condition.ToString());
                    break;
            }

            if(enbaled != _enbaled)
            {
                _enbaled = enbaled;

                List<EMMobaWarChessSkillLogData> logData = null;

                foreach (var e in _effect._effects)
                {
                    CfgCareerTalent.CfgCareerTalentEffect effect = Utility.Clone(e);
                    if (!enbaled)
                    {
                        if(effect._value.Count > 0)
                            effect._value[0]._opposite = true;
                    }

                    if (!enbaled && e._type == CfgCareerTalent.TalentEffectType.Burst_InSim)
                        _burst = false;
                    else
                        champion.TakeTalentSkillEffect(effect, champion._player, ref logData);
                }

                if (champion._player.CurrentHp > champion._player.MaxHp())
                    champion._player.CurrentHp = champion._player.MaxHp();
            }
        }

        public void CheckBattleRound(EMMobaWarChessRole role)
        {
            if (null == _effect)
                return;

            if (_effect._type != CfgCareerTalentSkillEffect.EffectType.Round)
                return;

            bool enable = true;
            if (_effect._condition != CfgCareerTalentSkillEffect.ConditionType.None)
            {
                if (_effect._condition.ToString().StartsWith("Target"))
                    enable = false;
                else
                    enable = EMCareerUtility.CheckTalentEffectCondition(_effect, role, null, 0);
            }

            if (enable)
            {
                List<EMMobaWarChessSkillLogData> logData = new List<EMMobaWarChessSkillLogData>();
                role.LaunchSkill(_effect.ID, role.position, ref logData);

                //if (null != render)
                {
                    if (logData.Count > 0)
                    {
                        foreach (var log in logData)
                        {
                            if (log.bufferHints.Count == 0 && log.textHints.Count == 0)
                                continue;

                            Vector3 position = EMMobaWarChessManager.Instance._render._mapRender.GetPosition(log.target._x, log.target._y);
                            EMMobaWarChessManager.Instance._render._ui.PopText(log.ToString(), 1, position);
                        }
                    }
                }
            }
        }

        public void CheckBattlePreAttack(EMMobaWarChessRole role, EMMobaWarChessRole target, uint skill)
        {
            if (null == _effect)
                return;

            if (_effect._type != CfgCareerTalentSkillEffect.EffectType.PreAction || null == target)
            {
                return;
            }

            if (_effect._target == CfgCareerTalent.TalentTarget.Enemy && target._player._side == role._player._side)
                return;

            if (_effect._target == CfgCareerTalent.TalentTarget.Friend && target._player._side != role._player._side)
                return;

            bool enable = true;
            if (_effect._condition != CfgCareerTalentSkillEffect.ConditionType.None)
            {
                enable = EMCareerUtility.CheckTalentEffectCondition(_effect, role, target, 0);
            }

            if (enable)
            {
                List<EMMobaWarChessSkillLogData> logData = new List<EMMobaWarChessSkillLogData>();
                role.LaunchSkill(_effect.ID, target.position, ref logData);

                //if (null != render)
                {
                    if (logData.Count > 0)
                    {
                        foreach (var log in logData)
                        {
                            if (log.bufferHints.Count == 0 && log.textHints.Count == 0)
                                continue;

                            Vector3 position = EMMobaWarChessManager.Instance._render._mapRender.GetPosition(log.target._x, log.target._y);
                            EMMobaWarChessManager.Instance._render._ui.PopText(log.ToString(), 1, position);
                        }
                    }
                }
            }
        }

        public void CheckBattleAfterAttack(EMMobaWarChessRole role, EMMobaWarChessRole target, uint skill)
        {
            if (null == _effect)
                return;

            if (_effect._type != CfgCareerTalentSkillEffect.EffectType.AfterAction || null == target)
            {
                return;
            }

            if (_effect._target == CfgCareerTalent.TalentTarget.Enemy && target._player._side == role._player._side)
                return;

            if (_effect._target == CfgCareerTalent.TalentTarget.Friend && target._player._side != role._player._side)
                return;

            bool enable = true;
            if (_effect._condition != CfgCareerTalentSkillEffect.ConditionType.None)
            {
                enable = EMCareerUtility.CheckTalentEffectCondition(_effect, role, target, 0);
            }

            if (enable)
            {
                List<EMMobaWarChessSkillLogData> logData = new List<EMMobaWarChessSkillLogData>();
                role.LaunchSkill(_effect.ID, target.position, ref logData);

                //if (null != render)
                {
                    if (logData.Count > 0)
                    {
                        foreach (var log in logData)
                        {
                            if (log.bufferHints.Count == 0 && log.textHints.Count == 0)
                                continue;

                            Vector3 position = EMMobaWarChessManager.Instance._render._mapRender.GetPosition(log.target._x, log.target._y);
                            EMMobaWarChessManager.Instance._render._ui.PopText(log.ToString(), 1, position);
                        }
                    }
                }
            }
        }
    }

    #endregion

    #region Champion Role effect

    /// <summary>
    /// 获得受英雄 role 影响下的最先攻击目标
    /// </summary>
    /// <param name="allEnemyMPs"></param>
    /// <returns></returns>
    public MobaCorePlayer GetDamageTarget(List<MobaCorePlayer> allEnemyMPs)
    {
        if (allEnemyMPs.Count == 1)
        {
            return allEnemyMPs[0];
        }

        ////无视吸引优先攻击特定目标
        //float[] ingnorChance = _player.GetChampionIgnoreAttractChance();
        //for (int i = 0; i < 5; i++)
        //{
        //    if(ingnorChance[i] > 0)
        //    {
        //        MobaCorePlayer target = allEnemyMPs.Find((n) => ((int)n._playerPosition == i));
        //        if(null != target)
        //        {
        //            if(Utility.RandomValid(_player._game._random, 0, 1f, ingnorChance[i]))
        //            {
        //                return target;
        //            }
        //        }
        //    }
        //}

        ////被对方吸引
        //foreach (var player in allEnemyMPs)
        //{
        //    if (Utility.RandomValid(_player._game._random, 0, 1f, player.GetChampionAttractChance()))
        //    {
        //        return player;
        //    }
        //}

        //随机攻击
        return allEnemyMPs[Utility.Random(_player._game._random, 0, allEnemyMPs.Count)];

        /**
        //排序,降序排列
        allEnemyMPs.Sort((x, y) => -GetDamagePriority(x._playerPosition).CompareTo(GetDamagePriority(y._playerPosition)));
        //
        List<MobaCorePlayer> _targetHasAttract = new List<MobaCorePlayer>();

        //用圆桌的概念计算概率和攻击目标，桌面最小值1（100），无最大值。
        float attractRoundTable = 0f;

        foreach (MobaCorePlayer mp in allEnemyMPs)
        {
            if (mp._mobaPlayerChampionNew._roleEffect._damageAttract > 0f)
            {
                _targetHasAttract.Add(mp);
                attractRoundTable += mp._mobaPlayerChampionNew._roleEffect._damageAttract;
            }
        }
        //吸引概率 - 无视“吸引”概率
        attractRoundTable -= this._roleEffect._directDamageEnemyCarry;

        if (attractRoundTable <= 0f)
        {
            //无视吸引的概率更大，直接攻击
            //选择意向靠前且在allEnemyMPs列表的
            return allEnemyMPs[allEnemyMPs.Count - 1];
        }
        else
        {
            float rand = _player._game.Random(0f, (attractRoundTable < 1f) ? 1f : attractRoundTable);
            //还是有打到非 “吸引”角色的概率  或者  //一定是打向“吸引”角色的
            foreach (MobaCorePlayer mp in _targetHasAttract)
            {
                if (rand < mp._mobaPlayerChampionNew._roleEffect._damageAttract - (this._roleEffect._directDamageEnemyCarry / _targetHasAttract.Count))
                {
                    return mp;
                }
            }
            //这次攻击没被“吸收”
            //选择意向靠前且在allEnemyMPs列表的
            return allEnemyMPs[allEnemyMPs.Count - 1];
        } **/
    }

    #endregion

    #region Champion gold Need effect
    /// <summary>
    /// 英雄 获得的经济
    /// </summary>
    float _goldHave;
    public float GoldHave
    {
        get { return _goldHave; }
        set
        {
            OnGoldAdd(_goldHave, value);
            _goldHave = value;
        }
    }


    void OnGoldAdd(float from, float to)
    {
        foreach (var item in _champion._keyECO)
        {
            if(from < item._key && to >= item._key)
            {
                List<EMMobaWarChessSkillLogData> logData = null;
                TakeTalentSkillEffect(item._buff._effect, _player,ref logData);
            }
        }
    }

    /// <summary>
    /// 经济带来的 英雄 基础HP的增加，上不封顶
    /// </summary>
    /// <returns></returns>
    public int GetGoldHaveEffectHP()
    {
        return 0;

        float gold = Mathf.Clamp(_goldHave, 0, MobaDataConfig._limitGold);
        return (int)(gold / MobaDataConfig._unitGold * MobaDataConfig._unitGoldEffectEveryDef * _champion._defenseAbility / 10);
    }

    /// <summary>
    /// 经济带来的 英雄 基础ATK的增加，上不封顶
    /// </summary>
    /// <returns></returns>
    public int GetGoldHaveEffectATK()
    {
        return 0;

        float gold = Mathf.Clamp(_goldHave, 0, MobaDataConfig._limitGold);
        return (int)(gold / MobaDataConfig._unitGold * MobaDataConfig._unitGoldEffectEveryAtk * _champion._offenseAbility / 10);
    }

    #endregion

    //#region Champion  Cooperate pei he effect

    //public float GetDamageBuffWithChampionCooperate(List<MobaCorePlayer> allMateMPs)
    //{
    //    float buffValue = 0f;
    //    foreach (MobaCorePlayer mp in allMateMPs)
    //    {
    //        if (_championRelationShipCooperates.ContainsKey(mp._mobaPlayerChampionNew._champion.id))
    //        {
    //            buffValue += _championRelationShipCooperates[mp._mobaPlayerChampionNew._champion.id]._championBuff.atkBuff;
    //        }
    //    }
    //    return buffValue;
    //}

    //#endregion

    //#region Champion counter ke zhi effect

    //public float GetDamageBuffWithChampionCounter(List<MobaCorePlayer> allEnemyMPs)
    //{
    //    float buffValue = 0f;
    //    foreach (MobaCorePlayer mp in allEnemyMPs)
    //    {
    //        if (_championRelationShipCounters.ContainsKey(mp._mobaPlayerChampionNew._champion.id))
    //        {
    //            buffValue += _championRelationShipCounters[mp._mobaPlayerChampionNew._champion.id]._championBuff.atkBuff;
    //        }
    //    }
    //    return buffValue;
    //}

    //#endregion

    //#region champion description power

    //public float GetDamageEffectWithDesPower()
    //{
    //    float buffValue = 0f;
    //    //输出能力，0~10，配置表配置，额外输出加成：（输出能力-5）*6%。-30%~30%
    //    buffValue = (_champion.offenseAbility - 5) * MobaDataConfig._championAtkEffect;
    //    buffValue = Mathf.Clamp(buffValue, -0.3f, 0.3f);
    //    return buffValue;
    //}

    //public float GetAvoidDamageEffectWithDesPower(MobaCorePlayer enemy)
    //{
    //    float buffValue = 0f;
    //    //生存能力，0~10，配置表配置，额外免伤加成：（生存能力-5）*6%。-30%~30%
    //    buffValue = (enemy._mobaPlayerChampionNew._champion.defenseAbility - 5) * MobaDataConfig._championDefEffect;
    //    buffValue = Mathf.Clamp(buffValue, -0.3f, 0.3f);
    //    return buffValue;
    //}

    //#endregion

    #region Champion key level Effect

    void OnLevelUp(int from, int to)
    {
        foreach (var item in _champion._keyLevel)
        {
            if (from < item._key && to >= item._key)
            {
                List<EMMobaWarChessSkillLogData> logData = null;
                TakeTalentSkillEffect(item._buff._effect, _player,ref logData);
            }
        }

        if (_skillEffect.Condition == CfgCareerTalentSkillEffect.ConditionType.ChampionLevel)
            _skillEffect.CheckSim(this);
    }

    #endregion

    #region TalentSkill

    public void TakeTalentSkillEffect(CfgCareerTalent.CfgCareerTalentEffect effect, MobaCorePlayer source, ref List<EMMobaWarChessSkillLogData> log)
    {
        EMMobaWarChessSkillLogData logData = null;

        EMMobaWarChessRole role = _player.GetRole();
        if (null != log)
        {
            logData = new EMMobaWarChessSkillLogData();
            logData.target = _player.GetRole();
            log.Add(logData);
        }

        switch (effect._type)
        {
            case CfgCareerTalent.TalentEffectType.CauseDamage:        //造成伤害
                EMMobaChampionAbility damageType = EMMobaChampionAbility.AD;
                switch(effect._damageType)
                {
                    case CfgCareerTalent.TalentCauseDamageType.AD:
                        damageType = EMMobaChampionAbility.AD;
                        break;
                    case CfgCareerTalent.TalentCauseDamageType.AP:
                        damageType = EMMobaChampionAbility.AP;
                        break;
                    case CfgCareerTalent.TalentCauseDamageType.Hero:
                        if (source._mobaPlayerChampionNew._champion._tag == EMMobaChampionTag.AP)
                            damageType = EMMobaChampionAbility.AP;
                        else
                            damageType = EMMobaChampionAbility.AD;
                        break;
                }

                float damage = _player.DamageInWarChess(source, MobaDataConfig.AnalizeTalentValue(source, _player, effect._value), damageType);

                if(logData!=null)
                {
                    if(damageType== EMMobaChampionAbility.AD)
                    {
                        logData.textHints.Add("<color=#EED31A>" + ((int)damage).ToString() + "</color>\n");
                        //logData.textHints.Add(Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.PHYSICALDAMAGE") + ((int)damage).ToString()+"\n");
                    }
                    else if (damageType == EMMobaChampionAbility.AP)
                    {
                        logData.textHints.Add("<color=#D11BFF>" + ((int)damage).ToString() + "</color>\n");
                        //logData.textHints.Add(Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.MAGICDAMAGE") + ((int)damage).ToString() + "\n");
                    }
                }

                break;

            case CfgCareerTalent.TalentEffectType.CauseRecovery:      //恢复生命

                float hpRecover = _player.Recover(MobaDataConfig.AnalizeTalentValue(source, _player, effect._value));

                if (logData != null)
                {
                    logData.textHints.Add(Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.HEALTHRECOVER") + ((int)hpRecover).ToString() + "\n");
                }
                break;

            case CfgCareerTalent.TalentEffectType.ChangeTargetStress:       //改变目标单位的压力
            case CfgCareerTalent.TalentEffectType.ChangeSelfStress:        //改变自己的压力 
                float stress = MobaDataConfig.AnalizeTalentValue(source, _player, effect._value);
                _player.ChangeStress(stress);
                if (logData != null)
                {
                    logData.textHints.Add(Language.Instance.GetText("STRINGS.UI.CAREERUI.STATUS.STRESS") + (stress < 0 ? "" : "+") + ((int)stress).ToString() + "\n");
                }
                break;

            case CfgCareerTalent.TalentEffectType.ChangeTargetSpirit:       //改变目标单位的精神
            case CfgCareerTalent.TalentEffectType.ChangeSelfSpirit:        //改变自己的精神 
                float spirit = MobaDataConfig.AnalizeTalentValue(source, _player, effect._value);
                _player.ChangeSpirit(spirit);
                if (logData != null)
                {
                    logData.textHints.Add(Language.Instance.GetText("STRINGS.UI.CAREERUI.STATUS.SPIRIT") + (spirit < 0 ? "" : "+") + ((int)spirit).ToString() + "\n");
                }
                break;

            case CfgCareerTalent.TalentEffectType.ChangeTargetChampionAbility_InSim://改变英雄能力
                if (!EMMobaWarChessManager.Instance.Inited) //非战棋时
                    SetBonusAbility(effect._targetChampionAbility, MobaDataConfig.AnalizeTalentValue(source, _player, effect._value));
                break;

            case CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbility_InSim:
                if (!EMMobaWarChessManager.Instance.Inited) //非战棋时
                    SetBonusAbility(effect._championAbility, MobaDataConfig.AnalizeTalentValue(source, _player, effect._value));
                break;

            case CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbilityPercent_InSim:
                if (!EMMobaWarChessManager.Instance.Inited) //非战棋时
                    SetAbilityScale(effect._championAbility, MobaDataConfig.AnalizeTalentValue(source, _player, effect._value));
                break;

            case CfgCareerTalent.TalentEffectType.ChangeTargetActSpeedPercent_InBattle:      //改变目标行动条速度比率
            case CfgCareerTalent.TalentEffectType.ChangeSelfActSpeedPercent_InBattle:        //改变自己行动条速度比率
                if (!EMMobaWarChessManager.Instance.Inited) //非战棋时直接改变默认行动速度，战棋时作为buff
                {
                    _player.ChangeActSpeedScale(MobaDataConfig.AnalizeTalentValue(source, _player, effect._value));
                }
                break;

            case CfgCareerTalent.TalentEffectType.ChangeTargetChampionAbility_InBattle:  //临时改变目标英雄能力
            case CfgCareerTalent.TalentEffectType.ChangeTargetChampionAbilityPercent_InBattle:
            case CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbility_InBattle:    //临时改变自己英雄能力
            case CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbilityPercent_InBattle: //临时百分比改变英雄能力
            case CfgCareerTalent.TalentEffectType.LimitTargetActValue:     //限定目标（回合初始的）行动值
            case CfgCareerTalent.TalentEffectType.LimitSelfActValue:       //限定自己（回合初始的）行动值
            //case CfgCareerTalent.TalentEffectType.AddAttack:       //增加伤害
            //case CfgCareerTalent.TalentEffectType.AddInjure:       //增加受到的伤害
            case CfgCareerTalent.TalentEffectType.ShieldAllSelf:       //全伤害护盾
            case CfgCareerTalent.TalentEffectType.ShieldADSelf:        //物理护盾
            case CfgCareerTalent.TalentEffectType.ShieldAPSelf:        //法术护盾
            case CfgCareerTalent.TalentEffectType.ShieldAll:       //全伤害护盾
            case CfgCareerTalent.TalentEffectType.ShieldAD:        //物理护盾
            case CfgCareerTalent.TalentEffectType.ShieldAP:        //法术护盾
            case CfgCareerTalent.TalentEffectType.Blessing:        //复活祝福
            case CfgCareerTalent.TalentEffectType.ReduceSkillSuccessRate: //降低技能成功率
            case CfgCareerTalent.TalentEffectType.LockMove:     //禁止移动
            case CfgCareerTalent.TalentEffectType.LockAttack:   //禁止攻击
            case CfgCareerTalent.TalentEffectType.LockSkill:   //禁止使用技能
                //增减益性质,不主动触发效果,用到时再查询
                break;

            case CfgCareerTalent.TalentEffectType.Burst_InSim: //爆发攻击buff
                if (!EMMobaWarChessManager.Instance.Inited) //非战棋时
                {
                    _skillEffect._burst = true;
                    _skillEffect._burstCD = effect._burstCD;
                    _skillEffect._inBurstCoef = effect._inBurstCoef;
                    _skillEffect._outBurstCoef = effect._outBurstCoef;
                }
                break;

            case CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbilityAfterAction_InBattle: //每次行动后改变属性
                if (!EMMobaWarChessManager.Instance.Inited) //非战棋时
                {
                    _skillEffect._buffAbilityAddAfterAction = effect._championAbilityAfterAction;
                    _skillEffect._buffAbilityAddAfterActionValue = MobaDataConfig.AnalizeTalentValue(source, _player, effect._value);
                }
                break;

            case CfgCareerTalent.TalentEffectType.ChangeSelfActSpeedAfterAction_InBattle: //每次行动后改变速度
                if (!EMMobaWarChessManager.Instance.Inited) //非战棋时
                {
                    _skillEffect._buffActionSpeedChangeAfterActionValue = MobaDataConfig.AnalizeTalentValue(source, _player, effect._value);
                }
                break;

            case CfgCareerTalent.TalentEffectType.ChangeTargetActValue:       //改变目标单位行动值
                if (null != role)
                {
                    float actValue = MobaDataConfig.AnalizeTalentValue(source, _player, effect._value);
                    role.ChangeActValue(actValue);
                    if (logData != null)
                    {
                        logData.textHints.Add(Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.ACTVALUE") + (actValue < 0 ? "" : "+") + ((int)actValue).ToString() + "\n");
                    }
                }
                break;
            case CfgCareerTalent.TalentEffectType.ClearTargetActValue:        //目标行动值清零
                if (null != role && role.actValue > 0)
                {
                    role.ChangeActValue(-role.actValue);
                    if (logData != null)
                    {
                        logData.textHints.Add(Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.ACTVALUE") + ((int)-role.actValue).ToString() + "\n");
                    }
                }
                break;

            case CfgCareerTalent.TalentEffectType.ChangeTargetActSpeedValue:      //改变目标行动条速度值
            case CfgCareerTalent.TalentEffectType.ChangeSelfActSpeedValue:        //改变自己行动条速度值
                if (!EMMobaWarChessManager.Instance.Inited) //非战棋时直接改变默认行动速度，战棋时作为buff
                {
                    _player.ChangeActSpeed(MobaDataConfig.AnalizeTalentValue(source, _player, effect._value));
                }
                break;

            case CfgCareerTalent.TalentEffectType.Shift:
                EMMobaWarChessRole shiftTarget = source.GetRole();
                if(null != shiftTarget && null != role)
                {
                    if (EMMobaWarChessManager.Instance.GetDistance(shiftTarget, role) == 1)
                        break;

                    //将位移到目标附近1格（随机，挤开其他人）
                    List<Position2Int> arounds = Utility.GetAroundPositionInSquare(role.position, 1);
                    for (int i = arounds.Count - 1; i >= 0; i--)
                    {
                        EMMobaWarChessTile tile = EMMobaWarChessManager.Instance._map.GetTile(arounds[i].x, arounds[i].y);
                        if (tile == null || tile._isObstacle || tile._isTower)
                            arounds.RemoveAt(i);
                    }

                    if(arounds.Count > 0)
                    {
                        Position2Int pos = arounds[Utility.Random(_player._random, 0, arounds.Count)];
                        EMMobaWarChessRole posRole = EMMobaWarChessManager.Instance.GetTargetRoleByMapPosition(pos.x, pos.y);
                        if (null != posRole)
                            posRole.Expel();

                        //TODO 动画 or 特效
                        shiftTarget.ForceMove(pos.x, pos.y);
                    }
                }
                break;
            case CfgCareerTalent.TalentEffectType.KnockBack:      //击退
            case CfgCareerTalent.TalentEffectType.PullIn:         //拉近
                //直接在发动时根据位置信息生效， 不在此处处理
                break;
            case CfgCareerTalent.TalentEffectType.LockAct:      //锁定行动条
                //因为是计时而非计回合,所以效果直接在发动时生效
                break;

            case CfgCareerTalent.TalentEffectType.CreepDamage:       //对小兵的伤害
                BonusCreepDamage += MobaDataConfig.AnalizeTalentValue(source, _player, effect._value);
                break;
            case CfgCareerTalent.TalentEffectType.CreepMoney:        //来自小兵的收入
                BonusCreepMoney += MobaDataConfig.AnalizeTalentValue(source, _player, effect._value);
                break;

            case CfgCareerTalent.TalentEffectType.SkillAttack_Dart_AD:
            case CfgCareerTalent.TalentEffectType.SkillAttack_Dart_AP:
            case CfgCareerTalent.TalentEffectType.SkillAttack_MeleeAttack_AD:
            case CfgCareerTalent.TalentEffectType.SkillAttack_MeleeAttack_AP:
            case CfgCareerTalent.TalentEffectType.SkillAttack_Protect_AD:
            case CfgCareerTalent.TalentEffectType.SkillAttack_Protect_AP:
            case CfgCareerTalent.TalentEffectType.SkillAttack_RemotePoke_AD:
            case CfgCareerTalent.TalentEffectType.SkillAttack_RemotePoke_AP:

                if (source._side == _player._side) //基础技巧不对友方造成伤害
                    break;

                EMMobaChampionAbility attackType;
                int coefIndex;
                MobaDataConfig.GetTalentAttackSkillCoef(effect._type, out attackType, out coefIndex);

                float attackDamage = _player.DamageInWarChess(source, source._mobaPlayerChampionNew.GetBaseAbility(attackType) *
                        MobaDataConfig._warchessAttackCoef[source._mobaPlayerChampionNew._skillStarLevel, coefIndex], attackType, true);

                bool restrain = _player._mobaPlayerChampionNew.BeRestrainCoef(source) > 1;

                if (logData != null)
                {
                    if (attackType == EMMobaChampionAbility.AD)
                    {
                        if(restrain)
                            logData.textHints.Add("<sprite=\"IconDamage\" name=\"IconDamage\" color=\"#EED31A\"><color=#EED31A>" + ((int)attackDamage).ToString() + "</color>\n");
                        else
                            logData.textHints.Add("<color=#EED31A>" + ((int)attackDamage).ToString() + "</color>\n");
                    }
                    else
                    {
                        if (restrain)
                            logData.textHints.Add("<sprite=\"IconDamage\" name=\"IconDamage\" color=\"#D11BFF\"><color=#D11BFF>" + ((int)attackDamage).ToString() + "</color>\n");
                        else
                            logData.textHints.Add("<color=#D11BFF>" + ((int)attackDamage).ToString() + "</color>\n");
                    }
                    //logData.textHints.Add(Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.MAGICDAMAGE") + ((int)remoteDamage).ToString() + "\n");
                }
                break;

                //case CfgCareerTalent.TalentEffectType.SkillAttack_Dart_AD: //爆发技巧物攻 可爆发时，对目标造成【英雄：总物攻 * B3_1】 伤害，不可爆发时，对目标造成【英雄：总物攻 * B3_2】伤害.如果目标是远程技巧，减少其行动条A(和刺客或战士定位值相关) A = （英雄定位：刺客+英雄定位：战士） * 3
                //case CfgCareerTalent.TalentEffectType.SkillAttack_Dart_AP: //爆发技巧魔攻 可爆发时，对目标造成【英雄：总魔攻 * B4_1】伤害，不可爆发时，对目标造成【英雄：总魔攻 * B4_2】伤害.如果目标是远程技巧，减少其行动条A(和刺客或战士定位值相关) A = (英雄定位：刺客+ 英雄定位：法师)* 3
                //    float dartDamage = 0;
                //    EMMobaChampionAbility dartDamageType = effect._type == CfgCareerTalent.TalentEffectType.SkillAttack_Dart_AD?EMMobaChampionAbility.AD : EMMobaChampionAbility.AP;
                //    //5	回合爆发1次
                //    bool burst = false; // source.GetRole().IsBurst;
                //    if (dartDamageType == EMMobaChampionAbility.AD)
                //    {
                //        dartDamage = _player.DamageInWarChess(source, source._mobaPlayerChampionNew.GetBaseAbility(EMMobaChampionAbility.AD) *
                //            MobaDataConfig._warchessAttackCoef[source._mobaPlayerChampionNew._skillStarLevel, (int)(burst ? MobaWarChessAttackCoef.B3_1 : MobaWarChessAttackCoef.B3_2)], dartDamageType, true);
                //    }
                //    else
                //    {
                //        dartDamage = _player.DamageInWarChess(source, source._mobaPlayerChampionNew.GetBaseAbility(EMMobaChampionAbility.AP) *
                //            MobaDataConfig._warchessAttackCoef[source._mobaPlayerChampionNew._skillStarLevel, (int)(burst? MobaWarChessAttackCoef.B4_1 : MobaWarChessAttackCoef.B4_2)], dartDamageType, true);
                //    }

                //    if (logData != null)
                //    {
                //        if (dartDamageType == EMMobaChampionAbility.AD)
                //            logData.textHints.Add("<color=#EED31A>" + ((int)dartDamage).ToString() + "</color>\n");
                //            //logData.textHints.Add(Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.PHYSICALDAMAGE") + ((int)dartDamage).ToString() + "\n");
                //        else
                //            logData.textHints.Add("<color=#D11BFF>" + ((int)dartDamage).ToString() + "</color>\n");
                //            //logData.textHints.Add(Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.MAGICDAMAGE") + ((int)dartDamage).ToString() + "\n");
                //    }

                //if (_skillType == EMMobaSkillType.RemotePoke)
                //{
                //    float reduceAct = 0;
                //    if (dartDamageType == EMMobaChampionAbility.AD)
                //        reduceAct = (source._mobaPlayerChampionNew.GetCharacterAbility(EMCharacter.Assassin) + source._mobaPlayerChampionNew.GetCharacterAbility(EMCharacter.Fighters)) * 3;
                //    else
                //        reduceAct = (source._mobaPlayerChampionNew.GetCharacterAbility(EMCharacter.Assassin) + source._mobaPlayerChampionNew.GetCharacterAbility(EMCharacter.Master)) * 3;

                //    _player.GetRole().ChangeActValue(-reduceAct);
                //    if (logData != null)
                //        logData.textHints.Add(Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.ACTVALUE") + ((int)-reduceAct).ToString() + "\n");
                //}

                //    break;
                //case CfgCareerTalent.TalentEffectType.SkillAttack_RemotePoke_AD: //远程技巧物攻1 对目标造成【英雄：总物攻 * B1】伤害，如果周围1格内没有敌方单位，重置行动条到A(和射手定位值相关) A = 英雄定位：射手 * 4
                //case CfgCareerTalent.TalentEffectType.SkillAttack_RemotePoke_AP: //远程技巧魔攻1 对目标造成【英雄：总魔攻 * B2】 伤害，如果周围1格内没有敌方单位，重置行动条到A(和法师定位值相关) A = 英雄定位：法师 * 4
                //    float remoteDamage = 0;
                //    EMMobaChampionAbility remoteDamageType;
                //    if (remoteDamageType == EMMobaChampionAbility.AD)
                //    {
                //        remoteDamage = _player.DamageInWarChess(source, source._mobaPlayerChampionNew.GetBaseAbility(EMMobaChampionAbility.AD) *
                //            MobaDataConfig._warchessAttackCoef[source._mobaPlayerChampionNew._skillStarLevel, (int)MobaWarChessAttackCoef.B1], remoteDamageType, true);
                //    }
                //    else
                //    {
                //        remoteDamage = _player.DamageInWarChess(source, source._mobaPlayerChampionNew.GetBaseAbility(EMMobaChampionAbility.AP) *
                //            MobaDataConfig._warchessAttackCoef[source._mobaPlayerChampionNew._skillStarLevel, (int)MobaWarChessAttackCoef.B2], remoteDamageType, true);
                //    }

                //    if (logData != null)
                //    {
                //        if (remoteDamageType == EMMobaChampionAbility.AD)
                //            logData.textHints.Add("<color=#EED31A>" + ((int)remoteDamage).ToString() + "</color>\n");
                //            //logData.textHints.Add(Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.PHYSICALDAMAGE") + ((int)remoteDamage).ToString() + "\n");
                //        else
                //            logData.textHints.Add("<color=#D11BFF>" + ((int)remoteDamage).ToString() + "</color>\n");
                //            //logData.textHints.Add(Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.MAGICDAMAGE") + ((int)remoteDamage).ToString() + "\n");
                //    }

                //bool noEnemy = true;
                //EMMobaWarChessRole remoteAttaker = source.GetRole();
                //List<Position2Int> remoteAround = EMMobaWarChessManager.Instance.GetMoveRange(remoteAttaker._x, remoteAttaker._y, 1);
                //foreach (var r in EMMobaWarChessManager.Instance._roles)
                //{
                //    if(!r._player.IsDead() && r._player._side != source._side && remoteAround.Contains(r.position))
                //    {
                //        noEnemy = false;
                //        break;
                //    }
                //}

                //if(noEnemy)
                //{
                //    List<EMMobaWarChessSkillLogData> buffData = null;
                //    remoteAttaker.AddBuff(1, source, new CfgCareerTalent.CfgCareerTalentEffect()
                //    {
                //        _type = CfgCareerTalent.TalentEffectType.LimitSelfActValue,
                //        _value = new List<CfgCareerTalent.CfgCareerTalentValue>() { new CfgCareerTalent.CfgCareerTalentValue() { _value =
                //           (remoteDamageType == EMMobaChampionAbility.AD ? source._mobaPlayerChampionNew.GetCharacterAbility(EMCharacter.Shooter) : source._mobaPlayerChampionNew.GetCharacterAbility(EMCharacter.Master)) * 3f } }
                //    },ref buffData);
                //}

                //    break;
                //case CfgCareerTalent.TalentEffectType.SkillAttack_MeleeAttack_AD: //近身技巧物防 对目标造成【英雄：总物攻 * B5】 伤害。增加A物抗（A和坦克或战士定位相关） A = 英雄定位：坦克 * 8
                //    float meleeAttackDamageAD = 0;
                //    meleeAttackDamageAD = _player.DamageInWarChess(source, source._mobaPlayerChampionNew.GetBaseAbility(EMMobaChampionAbility.AD) *
                //        MobaDataConfig._warchessAttackCoef[source._mobaPlayerChampionNew._skillStarLevel, (int)MobaWarChessAttackCoef.B5], EMMobaChampionAbility.AD, true);
                //    if (logData != null)
                //    {
                //        logData.textHints.Add("<color=#EED31A>" + ((int)meleeAttackDamageAD).ToString() + "</color>\n");
                //    }
                //    break;

                //case CfgCareerTalent.TalentEffectType.SkillAttack_MeleeAttack_AP: //近身技巧魔防 对目标造成【英雄：总物攻 * B5】伤害。增加A魔抗（A和坦克或战士定位相关） A = 英雄定位：坦克 * 8
                //    float meleeAttackDamageAP = 0;
                //    meleeAttackDamageAP = _player.DamageInWarChess(source, source._mobaPlayerChampionNew.GetBaseAbility(EMMobaChampionAbility.AP) *
                //           MobaDataConfig._warchessAttackCoef[source._mobaPlayerChampionNew._skillStarLevel, (int)MobaWarChessAttackCoef.B5], EMMobaChampionAbility.AP, true);
                //    if (logData != null)
                //    {
                //        logData.textHints.Add("<color=#D11BFF>" + ((int)meleeAttackDamageAP).ToString() + "</color>\n");
                //    }

                //List<EMMobaWarChessSkillLogData> defBuffData = null;
                //source.GetRole().AddBuff(1, source, new CfgCareerTalent.CfgCareerTalentEffect()
                //{
                //    _type = CfgCareerTalent.TalentEffectType.ChangeSelfChampionAbilityTemp,
                //    _championAbilityTemp = meleeType,
                //    _value = new List<CfgCareerTalent.CfgCareerTalentValue>() { new CfgCareerTalent.CfgCareerTalentValue() { _value = source._mobaPlayerChampionNew.GetCharacterAbility( EMCharacter.Tank) * 8f} } 
                //}, ref defBuffData);
                //    break;
                //case CfgCareerTalent.TalentEffectType.SkillAttack_Protect_AD: //对目标造成【英雄：总物攻 * B6】 伤害，随机增加相邻1格的友方行动条A A = 英雄定位：辅助 * 1.5
                //case CfgCareerTalent.TalentEffectType.SkillAttack_Protect_AP: //对目标造成【英雄：总魔攻 * B6】 伤害，随机增加相邻1格的友方行动条A A = 英雄定位：辅助 * 1.5
                //    EMMobaChampionAbility protectType = effect._type == CfgCareerTalent.TalentEffectType.SkillAttack_Protect_AD ? EMMobaChampionAbility.AD : EMMobaChampionAbility.AP;
                //    float protectDamage = _player.DamageInWarChess(source, source._mobaPlayerChampionNew.GetBaseAbility(protectType) *
                //            MobaDataConfig._warchessAttackCoef[source._mobaPlayerChampionNew._skillStarLevel, (int)MobaWarChessAttackCoef.B6], protectType, true);

                //    if (logData != null)
                //    {
                //        if(protectType == EMMobaChampionAbility.AD)
                //            logData.textHints.Add("<color=#EED31A>" + ((int)protectDamage).ToString() + "</color>\n");
                //        //logData.textHints.Add(Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.PHYSICALDAMAGE") + ((int)protectDamage).ToString() + "\n");
                //        else
                //            logData.textHints.Add("<color=#D11BFF>" + ((int)protectDamage).ToString() + "</color>\n");
                //    }

                //EMMobaWarChessRole protectAttaker = source.GetRole();
                //List<Position2Int> protectAround = EMMobaWarChessManager.Instance.GetMoveRange(protectAttaker._x, protectAttaker._y, 1);
                //List<EMMobaWarChessRole> protectRoles = new List<EMMobaWarChessRole>();
                //foreach (var r in EMMobaWarChessManager.Instance._roles)
                //{
                //    if (!r._player.IsDead() && r._player._side == source._side && protectAround.Contains(r.position))
                //    {
                //        protectRoles.Add(r);
                //        break;
                //    }
                //}

                //if(protectRoles.Count > 0)
                //{
                //    EMMobaWarChessRole protectTarget = protectRoles[Utility.Random(_player._game._random, 0, protectRoles.Count)];
                //    float actValue = source._mobaPlayerChampionNew.GetCharacterAbility(EMCharacter.Support) * 1.5f;
                //    protectTarget.ChangeActValue(actValue);
                //    if(null != log)
                //    {
                //        EMMobaWarChessSkillLogData protectData = new EMMobaWarChessSkillLogData();
                //        protectData.target = protectTarget;
                //        protectData.textHints.Add(Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.ACTVALUE") + (actValue < 0 ? "" : "+") + ((int)actValue).ToString() + "\n");
                //    }
                //}
                break;
        }
    }

    #endregion
}