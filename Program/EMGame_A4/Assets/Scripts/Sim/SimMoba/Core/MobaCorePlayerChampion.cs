using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;


 

public class MobaCorePlayerChampion
{
    public class MobaPlayerChampionRoleEffect
    {
        public float _damageAttract; //战士，坦克对敌方伤害的“吸收”，团战抗伤害
        public float _disturbEnemyCarry; //对敌方mid 和 adc的输出干扰，减少他们输出
        public float _directDamageEnemyCarry; //无视敌方吸引，直接攻击他们的mid和adc
        public float _oddDamageAdd; //奇数伤害增加
        public float _evenDamageAdd; //偶数伤害增加,负伤就是减少
        public float _toEnemyCarryDamageAdd; //对敌方mid和adc输出增加或其它高优先级的
        public float _avoidDamage; //免疫伤害,伤害减免百分比
        public float _damageAddEveryTick; //每tick伤害持续增加
        public float _protectCarry; //减少adc,mid受到的伤害

        public MobaPlayerChampionRoleEffect() { }
        public MobaPlayerChampionRoleEffect(MobaPlayerChampionRoleEffect copy)
        {
            if (null != copy)
            {
                this._damageAttract = copy._damageAttract;
                this._disturbEnemyCarry = copy._disturbEnemyCarry;
                this._directDamageEnemyCarry = copy._directDamageEnemyCarry;
                this._oddDamageAdd = copy._oddDamageAdd;
                this._evenDamageAdd = copy._evenDamageAdd;
                this._toEnemyCarryDamageAdd = copy._toEnemyCarryDamageAdd;
                this._avoidDamage = copy._avoidDamage;
                this._damageAddEveryTick = copy._damageAddEveryTick;
                this._protectCarry = copy._protectCarry;
            }
        }

        public static MobaPlayerChampionRoleEffect operator +(MobaPlayerChampionRoleEffect lhs, MobaPlayerChampionRoleEffect rhs)
        {
            MobaPlayerChampionRoleEffect result = new MobaPlayerChampionRoleEffect(lhs);

            result._damageAttract = rhs._damageAttract;
            result._disturbEnemyCarry = rhs._disturbEnemyCarry;
            result._directDamageEnemyCarry = rhs._directDamageEnemyCarry;
            result._oddDamageAdd = rhs._oddDamageAdd;
            result._evenDamageAdd = rhs._evenDamageAdd;
            result._toEnemyCarryDamageAdd = rhs._toEnemyCarryDamageAdd;
            result._avoidDamage = rhs._avoidDamage;
            result._damageAddEveryTick = rhs._damageAddEveryTick;
            result._protectCarry = rhs._protectCarry;

            return result;
        }
    }

    public class MobaPlayerChampionRelationShip
    {
        public int _championID;
        public int _buffID;
        public LuaManager.CfgChampionBuffs _championBuff;
    }

    public LuaManager.CfgChampions _champion; //英雄
    public List<EMCharacter> _roleList; //英雄有哪些角色属性
    public MobaPlayerChampionRoleEffect _roleEffect;    //英雄的角色属性效果总和
    public Dictionary<int, MobaPlayerChampionRelationShip> _championRelationShipCooperates; //英雄的搭配效果,有益
    public Dictionary<int, MobaPlayerChampionRelationShip> _championRelationShipCounters; //英雄的搭配效果,克制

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

    public int _skillID;
    public int _skillIndex;
    public int _skillStarLevel;
    public EMMobaSkillType SkillType
    {
        get
        {
            if (Skill != null)
                return Skill.skillType;

            return EMMobaSkillType.NONE;
        }
    }

    public LuaManager.CfgMobaSkill Skill
    {
        get
        {
            if(_skillID!=0)
                return LuaManager.Instance.GetCfgMobaSkill(_skillID);
            return null;
        }
    }

    private List<MobaSkillEffect> _skillEffects;
    public List<MobaSkillEffect> SkillEffects
    {
        get
        {
            return _skillEffects;
        }
    }

    public void InitSkill()
    {
        _skillEffects = new List<MobaSkillEffect>();
        //技巧效果
        if (this.Skill != null)
        {
            List<MobaSkillEffect> effects = this.Skill.GetEffects(this._skillStarLevel);
            foreach (var e in effects)
            {
                _skillEffects.Add(Utility.Clone<MobaSkillEffect>(e));
            }
        }

        foreach(var e in _skillEffects)
        {
            e.Init();
        }
    }

    public void TickSkill()
    {
        foreach (var e in _skillEffects)
        {
            e.Tick();
        }
    }

    public float GetSkillDamage()
    {
        float attckDamage = 0;
        if (this.Skill != null)
        {
            List<MobaSkillEffect> effects = this.SkillEffects;
            foreach (var e in effects)
            {
                attckDamage += e.GetAttack(_player._game._random);
            }
        }

        ///我方辅助
        foreach(var ally in _player.Team._players)
        {
            List<MobaSkillEffect> effects = ally._mobaPlayerChampion.SkillEffects;
            foreach (var e in effects)
            {
                if(e.effect == EMMobaSkillEffect.RangeAlliesTimesAddAttck)   
                    attckDamage += e.GetAttack(ally,_player);
            }
        }


        ///敌方辅助
        foreach (var enemy in _player.Team._players)
        {
            List<MobaSkillEffect> effects = enemy._mobaPlayerChampion.SkillEffects;
            foreach (var e in effects)
            {
                if (e.effect == EMMobaSkillEffect.RangeEnemyTimesReduceAttck)
                    attckDamage -= e.GetAttack(enemy,_player);
            }
        }

        return attckDamage;
    }

    /// <summary>
    /// 克制对手
    /// </summary>
    /// <param name="player"></param>
    /// <returns></returns>
    public LuaManager.CfgMobaSkillRestrain Restrain(MobaCorePlayer player)
    {
 
        EMMobaSkillType mySkill = this.SkillType;
        EMMobaSkillType targetSkill = player._mobaPlayerChampion.SkillType;

        if (_skillStarLevel > player._mobaPlayerChampion._skillStarLevel)
            targetSkill = EMMobaSkillType.NONE;
        else if (_skillStarLevel < player._mobaPlayerChampion._skillStarLevel)
            mySkill = EMMobaSkillType.NONE;

        LuaManager.CfgMobaSkillRestrain restrain = LuaManager.Instance._cfgMobaSkillRestrain[mySkill][targetSkill];
        if (restrain.effect != null)
        {
            return restrain;
        }

        return null;
    }

    /// <summary>
    /// 被对手克制
    /// </summary>
    /// <param name="player"></param>
    /// <returns></returns>
    public LuaManager.CfgMobaSkillRestrain BeRestrain(MobaCorePlayer player)
    {
        EMMobaSkillType mySkill = this.SkillType;
        EMMobaSkillType targetSkill = player._mobaPlayerChampion.SkillType;

        if (_skillStarLevel > player._mobaPlayerChampion._skillStarLevel)
            targetSkill = EMMobaSkillType.NONE;
        else if (_skillStarLevel < player._mobaPlayerChampion._skillStarLevel)
            mySkill = EMMobaSkillType.NONE;

        LuaManager.CfgMobaSkillRestrain beRestrain = LuaManager.Instance._cfgMobaSkillRestrain[targetSkill][mySkill];
        if (beRestrain.effect != null)
        {
            return beRestrain;
        }

        return null;
    }

 

    /// <summary>
    /// 构造
    /// </summary>
    /// <param name="cfgChampion"></param>
    public MobaCorePlayerChampion(LuaManager.CfgChampions cfgChampion,MobaCorePlayer player)
    {
        _player = player;
        _roleList = new List<EMCharacter>();
        _champion = cfgChampion;
        _roleEffect = GetRoleListAndEffect(cfgChampion);
        //友方配合
        _championRelationShipCooperates = new Dictionary<int, MobaPlayerChampionRelationShip>();
        if (null != _champion.partnerChampions)
        {
            for (int i = 0; i < _champion.partnerChampions.Length; ++i)
            {
                MobaPlayerChampionRelationShip rShip = new MobaPlayerChampionRelationShip()
                {
                    _championID = _champion.partnerChampions[i],
                    _buffID = _champion.partnerChampionsBufferID[i],
                    _championBuff = LuaManager.Instance._cfgGetHeroBuffsData(_champion.partnerChampionsBufferID[i]),
                };
                if(!_championRelationShipCooperates.ContainsKey(rShip._championID))
                    _championRelationShipCooperates.Add(rShip._championID, rShip);
            }
        }

        //敌方克制
        _championRelationShipCounters = new Dictionary<int, MobaPlayerChampionRelationShip>();
        if (null != _champion.restraintChampions)
        {
            for (int i = 0; i < _champion.restraintChampions.Length; ++i)
            {
                MobaPlayerChampionRelationShip rShip = new MobaPlayerChampionRelationShip()
                {
                    _championID = _champion.restraintChampions[i],
                    _buffID = _champion.restraintChampionsBufferID[i],
                    _championBuff = LuaManager.Instance._cfgGetHeroBuffsData(_champion.restraintChampionsBufferID[i]),
                };
                if (!_championRelationShipCounters.ContainsKey(rShip._championID))
                    _championRelationShipCounters.Add(rShip._championID, rShip);
            }
        }
    }

    public MobaPlayerChampionRoleEffect GetRoleListAndEffect(LuaManager.CfgChampions champion)
    {
        MobaPlayerChampionRoleEffect effect = new MobaPlayerChampionRoleEffect();

        if(champion.roleAbility.Length < champion.role.Length)
        {
            if(SteamManager.Initialized)
            {
                GameManager.Instance.ShowModError("Champions", champion.name + "-roleAbility");
            }
        }

        for (int i = 0; i < champion.role.Length; ++i)
        {
            EMCharacter roleType = (EMCharacter)Enum.Parse(typeof(EMCharacter), champion.role[i]);
            _roleList.Add(roleType);
            //
            switch (roleType)
            {
                case EMCharacter.Fighters:
                    effect._damageAttract += 8f / 100 * champion.roleAbility[i];
                    effect._disturbEnemyCarry += 2f / 100 * champion.roleAbility[i];
                    effect._directDamageEnemyCarry += 2.5f / 100 * champion.roleAbility[i];
                    break;
                case EMCharacter.Master:
                    effect._oddDamageAdd += 20f / 100 * champion.roleAbility[i];
                    effect._evenDamageAdd += -10f / 100 * champion.roleAbility[i];
                    break;
                case EMCharacter.Assassin:
                    effect._toEnemyCarryDamageAdd += 3f / 100 * champion.roleAbility[i];
                    effect._disturbEnemyCarry += 2f / 100 * champion.roleAbility[i];
                    effect._directDamageEnemyCarry += 15f / 100 * champion.roleAbility[i];
                    break;
                case EMCharacter.Tank:
                    effect._damageAttract += 8f / 100 * champion.roleAbility[i];
                    effect._avoidDamage += 5f / 100 * champion.roleAbility[i];
                    break;
                case EMCharacter.Shooter:
                    effect._damageAddEveryTick += 7f / 100 * champion.roleAbility[i];
                    break;
                case EMCharacter.Support:
                    effect._protectCarry += 3f / 100 * champion.roleAbility[i];
                    break;
            }
        }
        return effect;
    }

    public float GetHeroEscapePositionParam()
    {
        if (_roleList.Count == 1)
            return MobaDataConfig._heroEscapePositionParam[(int)_roleList[0] - 1];
        float param = float.MinValue;
        foreach (var hero in _roleList)
        {
            float mParam = MobaDataConfig._heroEscapePositionParam[(int)hero - 1];
            if (mParam > param)
            {
                param = mParam;
            }
        }

        return param;
    }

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

        //无视吸引优先攻击特定目标
        float[] ingnorChance = _player.GetChampionIgnoreAttractChance();
        for (int i = 0; i < 5; i++)
        {
            if(ingnorChance[i] > 0)
            {
                MobaCorePlayer target = allEnemyMPs.Find((n) => ((int)n._playerPosition == i));
                if(null != target)
                {
                    if(Utility.RandomValid(_player._game._random, 0, 1f, ingnorChance[i]))
                    {
                        return target;
                    }
                }
            }
        }

        //被对方吸引
        foreach (var player in allEnemyMPs)
        {
            if (Utility.RandomValid(_player._game._random, 0, 1f, player.GetChampionAttractChance()))
            {
                return player;
            }
        }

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
            if (mp._mobaPlayerChampion._roleEffect._damageAttract > 0f)
            {
                _targetHasAttract.Add(mp);
                attractRoundTable += mp._mobaPlayerChampion._roleEffect._damageAttract;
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
                if (rand < mp._mobaPlayerChampion._roleEffect._damageAttract - (this._roleEffect._directDamageEnemyCarry / _targetHasAttract.Count))
                {
                    return mp;
                }
            }
            //这次攻击没被“吸收”
            //选择意向靠前且在allEnemyMPs列表的
            return allEnemyMPs[allEnemyMPs.Count - 1];
        } **/
    }

    /// <summary>
    /// 获得该目标的攻击优先级，数值越大优先级越高
    /// </summary>
    /// <param name="mobaPlayerPosition"></param>
    /// <returns></returns>
    public int GetDamagePriority(MobaPlayerPosition mobaPlayerPosition)
    {
        //团战输出顺序：adc和mid，sup，jug，top。这是理想顺序，实际较难达到
        switch (mobaPlayerPosition)
        {
            case MobaPlayerPosition.adc:
                return 5;
            case MobaPlayerPosition.mid:
                return 4;
            case MobaPlayerPosition.support:
                return 3;
            case MobaPlayerPosition.jungle:
                return 2;
            case MobaPlayerPosition.top:
                return 1;
        }
        return 0;
    }

    /// <summary>
    /// 是在攻击后加1，所以使用的时候不用-1
    /// </summary>
    public int _continuousDoDamageTickCount;

    /// <summary>
    /// 获得 英雄 角色 带来的伤害buff和debuff 数值,基本只在战斗发生时启用
    /// </summary>
    /// <param name="allEnemyMPs"></param>
    /// <param name="damageTarget"></param>
    /// <returns></returns>
    public float GetDamageBuffAndDeBuffWithChampionRole(MobaCorePlayer player, List<MobaCorePlayer> allEnemyMPs, MobaCorePlayer damageTarget)
    {
        float damageBuff = 0f;


        if ((damageTarget._playerPosition == MobaPlayerPosition.adc || damageTarget._playerPosition == MobaPlayerPosition.mid)) //对carry增伤
        {
            damageBuff += this._roleEffect._toEnemyCarryDamageAdd;
        }

        //tick增伤
        damageBuff += this._roleEffect._damageAddEveryTick * _continuousDoDamageTickCount;

        if (_player._game._tickCount % 2 == 0) //偶数减伤
        {
            damageBuff += this._roleEffect._evenDamageAdd;
        }
        else if (_player._game._tickCount % 2 == 1) //奇数增伤
        {
            damageBuff += this._roleEffect._oddDamageAdd;
        }

        //敌方对carry的伤害干扰,如果自己是mid和adc位置，会受到对面role的干扰，降低输出
        if ((player._playerPosition == MobaPlayerPosition.adc || player._playerPosition == MobaPlayerPosition.mid))
        {
            foreach (MobaCorePlayer mp in allEnemyMPs)
            {
                damageBuff -= mp._mobaPlayerChampion._roleEffect._disturbEnemyCarry;
            }
        }

        return damageBuff;
    }

    /// <summary>
    /// 获得 英雄 角色 带来的免伤buff和debuff 数值,基本只在战斗发生时启用
    /// </summary>
    /// <param name="allMates"></param>
    /// <returns></returns>
    public float GetAvoidDamageBuffAndDeBuffWithChampionRole(MobaCorePlayer player, List<MobaCorePlayer> allMates)
    {
        float avoidDamageBuff = 0f;
        if ((player._playerPosition == MobaPlayerPosition.adc || player._playerPosition == MobaPlayerPosition.mid))  //role 对adc和mid的保护作用
        {
            foreach (MobaCorePlayer mp in allMates)
            {
                avoidDamageBuff += mp._mobaPlayerChampion._roleEffect._protectCarry;
            }
        }

        avoidDamageBuff += this._roleEffect._avoidDamage;  //坦克 role 自身的免伤

        return avoidDamageBuff;
    }

    #endregion

    #region Champion opTime effect

    /// <summary>
    /// 获得 英雄 强势期 带来的伤害buff和debuff
    /// </summary>
    /// <returns></returns>
    public float GetDamageBuffWithChampionOPTime()
    {
        for (int i = 0; i < this._champion.strongTerm.Length; ++i)
        {
            LuaManager.CfgStrongPeriodData spData = LuaManager.Instance._cfgGetStrongPeriodData(this._champion.strongTerm[i]);
            if (null == spData)
            {
                continue;
            }
            if (_player._game.RealTimeMinute >= spData.startT && _player._game.RealTimeMinute < spData.endT)
            {
                LuaManager.CfgChampionBuffs buff = LuaManager.Instance._cfgGetHeroBuffsData(spData.buffID);
                return buff.atkBuff;
            }
        }
        return 0f;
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
        set { _goldHave = value; }
    }


    /// <summary>
    /// 获得 英雄对 经济需求程度 带来的伤害buff和debuff
    /// </summary>
    /// <returns></returns>
    public float GetDamageBuffAndDeBuffWithChampionGoldNeed()
    {
        LuaManager.CfgEquipmentResData erData = LuaManager.Instance._cfgGetEquipmentResData(this._champion.goldNeed,
            (int)_goldHave);
        if (null == erData)
        {
            return 0f;
        }

        LuaManager.CfgChampionBuffs buff = LuaManager.Instance._cfgGetHeroBuffsData(erData.buffID);

        if (null != buff)
        {
            return buff.atkBuff;
        }
        else
        {
            return 0f;
        }
    }

    #endregion

    #region Champion  Cooperate pei he effect

    public float GetDamageBuffWithChampionCooperate(List<MobaCorePlayer> allMateMPs)
    {
        float buffValue = 0f;
        foreach (MobaCorePlayer mp in allMateMPs)
        {
            if (_championRelationShipCooperates.ContainsKey(mp._mobaPlayerChampion._champion.id))
            {
                buffValue += _championRelationShipCooperates[mp._mobaPlayerChampion._champion.id]._championBuff.atkBuff;
            }
        }
        return buffValue;
    }

    #endregion

    #region Champion counter ke zhi effect

    public float GetDamageBuffWithChampionCounter(List<MobaCorePlayer> allEnemyMPs)
    {
        float buffValue = 0f;
        foreach (MobaCorePlayer mp in allEnemyMPs)
        {
            if (_championRelationShipCounters.ContainsKey(mp._mobaPlayerChampion._champion.id))
            {
                buffValue += _championRelationShipCounters[mp._mobaPlayerChampion._champion.id]._championBuff.atkBuff;
            }
        }
        return buffValue;
    }

    #endregion

    #region gold have Effect

    /// <summary>
    /// 经济带来的 英雄 基础HP的增加，上不封顶
    /// </summary>
    /// <returns></returns>
    public int GetGoldHaveEffectHP()
    {
        float gold = Mathf.Clamp(_goldHave, 0, MobaDataConfig._limitGold);
        return (int)(gold / MobaDataConfig._unitGold * MobaDataConfig._unitGoldEffectEveryDef * _champion.defenseAbility);
    }

    /// <summary>
    /// 经济带来的 英雄 基础ATK的增加，上不封顶
    /// </summary>
    /// <returns></returns>
    public int GetGoldHaveEffectATK()
    {
        float gold = Mathf.Clamp(_goldHave, 0, MobaDataConfig._limitGold);
        return (int)(gold / MobaDataConfig._unitGold * MobaDataConfig._unitGoldEffectEveryAtk * _champion.offenseAbility);
    }

    #endregion

    #region champion description power

    public float GetDamageEffectWithDesPower()
    {
        float buffValue = 0f;
        //输出能力，0~10，配置表配置，额外输出加成：（输出能力-5）*6%。-30%~30%
        buffValue = (_champion.offenseAbility - 5) * MobaDataConfig._championAtkEffect;
        buffValue = Mathf.Clamp(buffValue, -0.3f, 0.3f);
        return buffValue;
    }

    public float GetAvoidDamageEffectWithDesPower(MobaCorePlayer enemy)
    {
        float buffValue = 0f;
        //生存能力，0~10，配置表配置，额外免伤加成：（生存能力-5）*6%。-30%~30%
        buffValue = (enemy._mobaPlayerChampion._champion.defenseAbility - 5) * MobaDataConfig._championDefEffect;
        buffValue = Mathf.Clamp(buffValue, -0.3f, 0.3f);
        return buffValue;
    }

    #endregion

    #region Champion key level Effect

    public float GetDamageEffectWithKeyLv()
    {
        float buffValue = 0f;
        if (_champion.keyLevels == null || _champion.keyLevelsBufferID == null)
        {
            return buffValue;
        }
        for (int i = 0; i < _champion.keyLevels.Length; ++i)
        {
            if (_level >= _champion.keyLevels[i])
            {
                LuaManager.CfgChampionBuffs buff = LuaManager.Instance._cfgGetHeroBuffsData(_champion.keyLevelsBufferID[i]);
                if (null != buff)
                {
                    buffValue += buff.atkBuff;
                }
            }
        }
        return buffValue;
    }

    public float GetAvoidDamageEffectWithKeyLv(MobaCorePlayer enemy)
    {
        float buffValue = 0f;
        if (enemy._mobaPlayerChampion._champion.keyLevels == null || enemy._mobaPlayerChampion._champion.keyLevelsBufferID == null)
        {
            return buffValue;
        }
        for (int i = 0; i < enemy._mobaPlayerChampion._champion.keyLevels.Length; ++i)
        {
            if (_level >= enemy._mobaPlayerChampion._champion.keyLevels[i])
            {
                LuaManager.CfgChampionBuffs buff = LuaManager.Instance._cfgGetHeroBuffsData(enemy._mobaPlayerChampion._champion.keyLevelsBufferID[i]);
                if (null != buff)
                {
                    buffValue += buff.hpBuff;
                }
            }
        }
        return buffValue;
    }

    #endregion

    #region Champion Character Buff

    private List<List<MobaCombatBuff>> _buffs;
    public List<List<MobaCombatBuff>> buffs
    {
        get
        {
            return _buffs;
        }
    }

    public void InitCharacterBuff()
    {
        _buffs = new List<List<MobaCombatBuff>>();

        for (int i = 0; i < _champion.role.Length; i ++)
        {
            List<MobaCombatBuff> bf = new List<MobaCombatBuff>();
            EMCharacter character = (EMCharacter)Enum.Parse(typeof(EMCharacter), _champion.role[i]);
            LuaManager.CfgMobaCombatBuff cfgBuff = LuaManager.Instance._cfgMobaCombatBuff[character];
            foreach (var b in cfgBuff.growth)
            {
                MobaCombatBuff buff = new MobaCombatBuff();
                buff.Init(b, _champion.roleAbility[i]);
                bf.Add(buff);
            }

            _buffs.Add(bf);
        }
    }

    #endregion
}