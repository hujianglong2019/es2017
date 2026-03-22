using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;


[Serializable]
public class MobaSkillEffect
{
    public EMMobaSkillEffect effect;
    public List<object> parameter = new List<object>();

    public virtual float GetAttack(System.Random random)
    {
        return 0;
    }

    public virtual float GetAttack(MobaCorePlayer self, MobaCorePlayer ally)
    {
        return 0;
    }

    public virtual void Tick()
    {

    }

    public virtual void Init()
    {

    }

    public virtual float GetRestrainAttrbution()
    {
        return 0;
    }

    public virtual float GetHeroAttrbution()
    {
        return 0;
    }

    public virtual float GetLostCreepExp(System.Random random)
    {
        return 0;
    }

    public virtual float GetLostCreepMoney(System.Random random)
    {
        return 0;
    }

    public virtual float GetLostCreepExpMoney(System.Random random)
    {
        return 0;
    }



    public static List<MobaSkillEffect> InitEffects(int skillId ,string[] effectStrs)
    {
        List<MobaSkillEffect> es = new List<MobaSkillEffect>();

        for (int i = 0; i < effectStrs.Length; i++)
        {
            string[] effectStr = effectStrs[i].Split('_');
            if (effectStr.Length <= 0)
                continue;

            string effectFunction = effectStr[0];
            if (!Enum.IsDefined(typeof(EMMobaSkillEffect), effectFunction))
                continue;

            //90 % 的效果无法发挥 SkillEffectAdd_ - 0.9
            //英雄属性降低30 % PlayerAttributeAdd_ - 0.3
            //30秒一次位移近身，爆发性伤害6刀 AttckCD_6_30
            //每次攻击额外50 % 概率消耗敌方1刀伤害EveryAttckChance_0.5_1
            //15秒一次近身贴脸，接下来的3次攻击每次额外伤害2刀AttckTimesCD_2_3_15
            //80 % 概率少1~2只钱LostCreepMoneyChance_0.8_1_2
            //80 % 概率少1~2只经验LostCreepExpChance_0.8_1_2
            //80 % 概率少1~2只钱和经验 LostCreepExpMoneyChance_0.8_1_2

           
            EMMobaSkillEffect skillEffect = (EMMobaSkillEffect)Enum.Parse(typeof(EMMobaSkillEffect), effectFunction);
            if (skillEffect == EMMobaSkillEffect.SkillEffectAdd)
            {
                //90 % 的效果无法发挥 SkillEffectAdd_ - 0.9
                float value = 0;
                if (effectStr.Length < 2)
                {
                    Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                }
                else
                {
                    if (!float.TryParse(effectStr[1], out value))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }
                }

                MobaSkillEffect_SkillEffectAdd effect = new MobaSkillEffect_SkillEffectAdd();
                effect.effect = EMMobaSkillEffect.SkillEffectAdd;
                effect.parameter = new List<object>();
                effect.parameter.Add(value);
                es.Add(effect);
            }
            else if (skillEffect == EMMobaSkillEffect.HeroAttributeAdd)
            {
                //英雄属性降低30 % HeroAttributeAdd - 0.3
                float value = 0;

                if (effectStr.Length < 2)
                {
                    Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                }
                else
                {
                    if (!float.TryParse(effectStr[1], out value))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }
                }
                MobaSkillEffect_HeroEffectAdd effect = new MobaSkillEffect_HeroEffectAdd();
                effect.effect = EMMobaSkillEffect.HeroAttributeAdd;
                effect.parameter = new List<object>();
                effect.parameter.Add(value);
                es.Add(effect);
            }
            else if (skillEffect == EMMobaSkillEffect.PlayerAttributeAdd)
            {
                //选手属性降低30 % PlayerAttributeAdd_ - 0.3
                float value = 0;

                if (effectStr.Length < 2)
                {
                    Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                }
                else
                {
                    if (!float.TryParse(effectStr[1], out value))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }
                }
                MobaSkillEffect_PlayerAttributeAdd effect = new MobaSkillEffect_PlayerAttributeAdd();
                effect.effect = EMMobaSkillEffect.PlayerAttributeAdd;
                effect.parameter = new List<object>();
                effect.parameter.Add(value);
                es.Add(effect);
            }
            else if (skillEffect == EMMobaSkillEffect.AttckCD)
            {
                //30秒一次位移近身，爆发性伤害6刀 AttckCD_6_30
                int hit = 0;
                int cd = 0;

                if (effectStr.Length < 3)
                {
                    Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                }
                else
                {
                    if (!int.TryParse(effectStr[1], out hit))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }

                    if (!int.TryParse(effectStr[2], out cd))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }
                }

                MobaSkillEffect_AttckCD effect = new MobaSkillEffect_AttckCD();
                effect.effect = EMMobaSkillEffect.AttckCD;
                effect.parameter = new List<object>();
                effect.parameter.Add(hit);
                effect.parameter.Add(cd);
                es.Add(effect);
            }
            else if (skillEffect == EMMobaSkillEffect.EveryAttckChance)
            {
                //每次攻击额外50 % 概率消耗敌方1刀伤害EveryAttckChance_0.5_1
                float chance = 0;
                int hit = 0;

                if (effectStr.Length < 3)
                {
                    Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                }
                else
                {
                    if (!float.TryParse(effectStr[1], out chance))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }

                    if (!int.TryParse(effectStr[2], out hit))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }
                }

                MobaSkillEffect_EveryAttckChance effect = new MobaSkillEffect_EveryAttckChance();
                effect.effect = EMMobaSkillEffect.EveryAttckChance;
                effect.parameter = new List<object>();
                effect.parameter.Add(chance);
                effect.parameter.Add(hit);
                es.Add(effect);
            }
            else if (skillEffect == EMMobaSkillEffect.AttckTimesCD)
            {
                //15秒一次近身贴脸，接下来的3次攻击每次额外伤害2刀AttckTimesCD_2_3_15
                int hit = 0;
                int times = 0;
                int cd = 0;


                if (effectStr.Length < 4)
                {
                    Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                }
                else
                {
                    if (!int.TryParse(effectStr[1], out hit))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }

                    if (!int.TryParse(effectStr[2], out times))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }

                    if (!int.TryParse(effectStr[3], out cd))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }
                }

                MobaSkillEffect_AttckTimesCD effect = new MobaSkillEffect_AttckTimesCD();
                effect.effect = EMMobaSkillEffect.AttckTimesCD;
                effect.parameter = new List<object>();
                effect.parameter.Add(hit);
                effect.parameter.Add(times);
                effect.parameter.Add(cd);
                es.Add(effect);
            }
            else if (skillEffect == EMMobaSkillEffect.LostCreepMoneyChance)
            {
                //80 % 概率少1~2只钱LostCreepMoneyChance_0.8_1_2
                float chance = 0;
                int min = 0;
                int max = 0;

                if (effectStr.Length < 4)
                {
                    Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                }
                else
                {
                    if (!float.TryParse(effectStr[1], out chance))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }

                    if (!int.TryParse(effectStr[2], out min))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }

                    if (!int.TryParse(effectStr[3], out max))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }
                }

                MobaSkillEffect_LostCreepMoneyChance effect = new MobaSkillEffect_LostCreepMoneyChance();
                effect.effect = EMMobaSkillEffect.LostCreepMoneyChance;
                effect.parameter = new List<object>();
                effect.parameter.Add(chance);
                effect.parameter.Add(min);
                effect.parameter.Add(max);
                es.Add(effect);
            }
            else if (skillEffect == EMMobaSkillEffect.LostCreepExpChance)
            {
                //80 % 概率少1~2只经验LostCreepExpChance_0.8_1_2
                float chance = 0;
                int min = 0;
                int max = 0;

                if (effectStr.Length < 4)
                {
                    Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                }
                else
                {
                    if (!float.TryParse(effectStr[1], out chance))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }

                    if (!int.TryParse(effectStr[2], out min))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }

                    if (!int.TryParse(effectStr[3], out max))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }
                }

                MobaSkillEffect_LostCreepExpChance effect = new MobaSkillEffect_LostCreepExpChance();
                effect.effect = EMMobaSkillEffect.LostCreepExpChance;
                effect.parameter = new List<object>();
                effect.parameter.Add(chance);
                effect.parameter.Add(min);
                effect.parameter.Add(max);
                es.Add(effect);
            }
            else if (skillEffect == EMMobaSkillEffect.LostCreepExpMoneyChance)
            {
                //80 % 概率少1~2只钱和经验 LostCreepExpMoneyChance_0.8_1_2
                float chance = 0;
                int min = 0;
                int max = 0;

                if (effectStr.Length < 4)
                {
                    Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                }
                else
                {
                    if (!float.TryParse(effectStr[1], out chance))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }

                    if (!int.TryParse(effectStr[2], out min))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }

                    if (!int.TryParse(effectStr[3], out max))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }
                }

                MobaSkillEffect_LostCreepExpMoneyChance effect = new MobaSkillEffect_LostCreepExpMoneyChance();
                effect.effect = EMMobaSkillEffect.LostCreepExpMoneyChance;
                effect.parameter = new List<object>();
                effect.parameter.Add(chance);
                effect.parameter.Add(min);
                effect.parameter.Add(max);
                es.Add(effect);
            }
            else if (skillEffect == EMMobaSkillEffect.RangeAlliesTimesAddAttck)
            {
                //让附近（1格子内）的2个队友(除自己外ATK最高)每3次攻击额外造成4刀伤害 RangeAlliesTimesAddAttck_1_2_3_4
                int range = 0;
                int players = 0;
                int times = 0;
                int attack = 0;

                if (effectStr.Length < 5)
                {
                    Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                }
                else
                {
                    if (!int.TryParse(effectStr[1], out range))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }

                    if (!int.TryParse(effectStr[2], out players))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }

                    if (!int.TryParse(effectStr[3], out times))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }

                    if (!int.TryParse(effectStr[4], out attack))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }
                }

                MobaSkillEffect_RangeAlliesTimesAddAttck effect = new MobaSkillEffect_RangeAlliesTimesAddAttck();
                effect.effect = EMMobaSkillEffect.RangeAlliesTimesAddAttck;
                effect.parameter = new List<object>();
                effect.parameter.Add(range);
                effect.parameter.Add(players);
                effect.parameter.Add(times);
                effect.parameter.Add(attack);
                es.Add(effect);
            }
            else if (skillEffect == EMMobaSkillEffect.RangeEnemyTimesReduceAttck)
            {
                //让附近（1格子内）的2个敌方(ATK最高)每3次攻击额外减少4刀伤害 RangeEnemyTimesReduceAttck_1_2_3_4
                int range = 0;
                int players = 0;
                int times = 0;
                int attack = 0;

                if (effectStr.Length < 5)
                {
                    Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                }
                else
                {
                    if (!int.TryParse(effectStr[1], out range))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }

                    if (!int.TryParse(effectStr[2], out players))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }

                    if (!int.TryParse(effectStr[3], out times))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }

                    if (!int.TryParse(effectStr[4], out attack))
                    {
                        Debug.LogError("CfgMobaSkill skill error id = " + skillId.ToString() + " " + skillEffect.ToString());
                    }
                }

                MobaSkillEffect_RangeEnemyTimesReduceAttck effect = new MobaSkillEffect_RangeEnemyTimesReduceAttck();
                effect.effect = EMMobaSkillEffect.RangeEnemyTimesReduceAttck;
                effect.parameter = new List<object>();
                effect.parameter.Add(range);
                effect.parameter.Add(players);
                effect.parameter.Add(times);
                effect.parameter.Add(attack);
                es.Add(effect);
            }
        }

        return es;
    }
}

/// <summary>
/// //90 % 的效果无法发挥 SkillEffectAdd_ - 0.9
/// </summary>
[Serializable]
public class MobaSkillEffect_SkillEffectAdd : MobaSkillEffect
{

}


/// <summary>
/// //90 % 的效果无法发挥 HeroEffectAdd - 0.9
/// </summary>
[Serializable]
public class MobaSkillEffect_HeroEffectAdd : MobaSkillEffect
{
    private float RestrainAttrbution
    {
        get
        {
            return (float)parameter[0];
        }
    }

    public override float GetHeroAttrbution()
    {
        return RestrainAttrbution;
    }
}

/// <summary>
/// //英雄属性降低30 % PlayerAttributeAdd_ - 0.3
/// </summary>
[Serializable]
public class MobaSkillEffect_PlayerAttributeAdd : MobaSkillEffect
{
    private float RestrainAttrbution
    {
        get
        {
            return (float)parameter[0];
        }
    }

    public override float GetRestrainAttrbution()
    {
        return RestrainAttrbution;
    }

}

/// <summary>
/// //30秒一次位移近身，爆发性伤害6刀 AttckCD_6_30
/// </summary>
[Serializable]
public class MobaSkillEffect_AttckCD : MobaSkillEffect
{
    private int currentCD;
    private int Hit
    {
        get
        {
            return (int)parameter[0];
        }
    }
    private int CD
    {
        get
        {
            return (int)parameter[1];
        }
    }

    public override float GetAttack(System.Random random)
    {
        if (currentCD <= 0)
        {
            currentCD = CD;
            return Hit;
        }

        return 0;
    }

    public override void Tick()
    {
        currentCD--;
    }

    public override void Init()
    {
        currentCD = CD;
    }
}

/// <summary>
/// //每次攻击额外50 % 概率消耗敌方1刀伤害EveryAttckChance_0.5_1
/// </summary>
[Serializable]
public class MobaSkillEffect_EveryAttckChance : MobaSkillEffect
{
    private float Chance
    {
        get
        {
            return (float)parameter[0];
        }
    }
    private int Hit
    {
        get
        {
            return (int)parameter[1];
        }
    }

    public override float GetAttack(System.Random random)
    {
        if (Utility.RandomValid(random, 0, 1, Chance))
        {
            return Hit;
        }
        return 0;
    }
}

/// <summary>
///  //15秒一次近身贴脸，接下来的3次攻击每次额外伤害2刀AttckTimesCD_2_3_15
/// </summary>
[Serializable]
public class MobaSkillEffect_AttckTimesCD : MobaSkillEffect
{
    private int Hit
    {
        get
        {
            return (int)parameter[0];
        }
    }

    private int Times
    {
        get
        {
            return (int)parameter[1];
        }
    }

    private int CD
    {
        get
        {
            return (int)parameter[2];
        }
    }

    private int currentCD;

    private int curretnTimes;

    public override float GetAttack(System.Random random)
    {
        if (currentCD <= 0 && curretnTimes>0)
        {
            curretnTimes--;
            return Hit;
        }

        if(currentCD <= 0 && curretnTimes <= 0)
        {
            Init();
        }

        return 0;
    }

    public override void Tick()
    {
        currentCD--;
    }

    public override void Init()
    {
        currentCD = CD;
        curretnTimes = Times;
    }
}

/// <summary>
/// //80 % 概率少1~2只钱LostCreepMoneyChance_0.8_1_2
/// </summary>
[Serializable]
public class MobaSkillEffect_LostCreepMoneyChance : MobaSkillEffect
{
    private float Chance
    {
        get
        {
            return (float)parameter[0];
        }
    }
    private int Min
    {
        get
        {
            return (int)parameter[1];
        }
    }
    private int Max
    {
        get
        {
            return (int)parameter[2];
        }
    }

    public override float GetLostCreepMoney(System.Random random)
    {
        if(Utility.RandomValid(random,0,1, Chance))
        {
            return Utility.Random(random, Min, Max);
        }

        return 0;
    }
}

/// <summary>
///  //80 % 概率少1~2只经验LostCreepExpChance_0.8_1_2
/// </summary>
[Serializable]
public class MobaSkillEffect_LostCreepExpChance : MobaSkillEffect
{
    private float Chance
    {
        get
        {
            return (float)parameter[0];
        }
    }
    private int Min
    {
        get
        {
            return (int)parameter[1];
        }
    }
    private int Max
    {
        get
        {
            return (int)parameter[2];
        }
    }

    public override float GetLostCreepExp(System.Random random)
    {
        if (Utility.RandomValid(random, 0, 1, Chance))
        {
            return Utility.Random(random, Min, Max);
        }

        return 0;
    }
}


/// <summary>
/// 80 % 概率少1~2只钱和经验 LostCreepExpMoneyChance_0.8_1_2
/// </summary>
[Serializable]
public class MobaSkillEffect_LostCreepExpMoneyChance : MobaSkillEffect
{
    private float Chance
    {
        get
        {
            return (float)parameter[0];
        }
    }
    private int Min
    {
        get
        {
            return (int)parameter[1];
        }
    }
    private int Max
    {
        get
        {
            return (int)parameter[2];
        }
    }

    public override float GetLostCreepExpMoney(System.Random random)
    {
        if (Utility.RandomValid(random, 0, 1, Chance))
        {
            return Utility.Random(random, Min, Max);
        }

        return 0;
    }
}


/// <summary>
/// 让附近（1格子内）的2个队友(除自己外ATK最高)每3次攻击额外造成4刀伤害 RangeAlliesTimesAddAttck_1_2_3_4
/// </summary>
[Serializable]
public class MobaSkillEffect_RangeAlliesTimesAddAttck : MobaSkillEffect
{
    private int Range
    {
        get
        {
            return (int)parameter[0];
        }
    }
    private int Players
    {
        get
        {
            return (int)parameter[1];
        }
    }
    private int Times
    {
        get
        {
            return (int)parameter[2];
        }
    }
    private int Attack
    {
        get
        {
            return (int)parameter[3];
        }
    }

    private Dictionary<MobaCorePlayer, int> alliseAttackTimes;

    public override float GetAttack(MobaCorePlayer self,MobaCorePlayer ally)
    {
        List<MobaCorePlayer> allies = self._game._map.GetAroundPlayers(self.Position, Range, self._side);
        allies.Remove(self);

        if (allies.Count <= 0 || !allies.Contains(ally))
            return 0;

        allies.Sort((x, y) => x.GetATK().CompareTo(y.GetATK()));

        while(Players < allies.Count)
        {
            allies.RemoveAt(allies.Count-1);
        }

        if (allies.Count <= 0 || !allies.Contains(ally))
            return 0;

        if(!alliseAttackTimes.ContainsKey(ally))
        {
            alliseAttackTimes.Add(ally, Times);
        }

        if(alliseAttackTimes[ally] >0)
        {
            alliseAttackTimes[ally]--;
            return 0;
        }
        else
        {
            alliseAttackTimes[ally] = Times;
            return Attack;
        }

        return 0;
    }

    public override void Init()
    {
        base.Init();
        alliseAttackTimes = new Dictionary<MobaCorePlayer, int>();

    }
}

/// <summary>
/// 让附近（1格子内）的2个敌方(ATK最高)每3次攻击额外减少4刀伤害 RangeEnemyTimesReduceAttck_1_2_3_4
/// </summary>
[Serializable]
public class MobaSkillEffect_RangeEnemyTimesReduceAttck : MobaSkillEffect
{
    private int Range
    {
        get
        {
            return (int)parameter[0];
        }
    }
    private int Players
    {
        get
        {
            return (int)parameter[1];
        }
    }
    private int Times
    {
        get
        {
            return (int)parameter[2];
        }
    }
    private int Attack
    {
        get
        {
            return (int)parameter[3];
        }
    }

    private Dictionary<MobaCorePlayer, int> alliseAttackTimes;

    public override float GetAttack(MobaCorePlayer self, MobaCorePlayer enemy)
    {
        List<MobaCorePlayer> enemys = self._game._map.GetAroundPlayers(self.Position, Range, self._sideD);
        enemys.Remove(self);

        if (enemys.Count <= 0 || !enemys.Contains(enemy))
            return 0;

        enemys.Sort((x, y) => x.GetATK().CompareTo(y.GetATK()));

        while (Players < enemys.Count)
        {
            enemys.RemoveAt(enemys.Count - 1);
        }

        if (enemys.Count <= 0 || !enemys.Contains(enemy))
            return 0;

        if (!alliseAttackTimes.ContainsKey(enemy))
        {
            alliseAttackTimes.Add(enemy, Times);
        }

        if (alliseAttackTimes[enemy] > 0)
        {
            alliseAttackTimes[enemy]--;
            return 0;
        }
        else
        {
            alliseAttackTimes[enemy] = Times;
            return Attack;
        }

        return 0;
    }

    public override void Init()
    {
        base.Init();
        alliseAttackTimes = new Dictionary<MobaCorePlayer, int>();

    }
}