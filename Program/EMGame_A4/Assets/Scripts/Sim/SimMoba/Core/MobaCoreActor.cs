using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

[Serializable]
public class MobaCoreActor
{
    /// <summary>
    /// 位置
    /// </summary>
    public int _posX;
    public int _posY;
    public Vector2 Position
    {
        get { return new Vector2(_posX, _posY); }
    }

    /// <summary>
    /// 队伍
    /// </summary>
    public int _side;
    public int _sideD
    {
        get { return 1 - _side; }
    }

    /// <summary>
    /// 最大血量
    /// </summary>
    public float _hp;
    public virtual float MaxHp()
    {
        return _hp;
    }

    /// <summary>
    /// 当前血量
    /// </summary>
    public float _currentHp;
    public float CurrentHp
    {
        get
        {
            return _currentHp;
        }

        set { _currentHp = value; }
    }

    /// <summary>
    /// 攻击力
    /// </summary>
    public float _atk;

    /// <summary>
    /// 承受总伤害
    /// </summary>
    [NonSerialized]
    private float _sufferDamage;
    public float SufferDamage
    {
        get { return _sufferDamage; }
        set { _sufferDamage = value; }
    }

    /// <summary>
    /// 输出总伤害
    /// </summary>
    [NonSerialized]
    private float _outPut;
    public float OutPut
    {
        get { return _outPut; }
        set { _outPut = value; }
    }


    /// <summary>
    /// 事件注册
    /// </summary>
    public Action<MobaCoreActor> OnDamage;
    public Action<MobaCoreActor> OnDestoryed;

    /// <summary>
    /// 攻击者和攻击伤害
    /// </summary>
    [NonSerialized]
    public Dictionary<MobaCoreActor, float> _attacksDamage;

    /// <summary>
    /// 重设血量
    /// </summary>
    public virtual void ResetHp()
    {
        CurrentHp = MaxHp();
        _attacksDamage = new Dictionary<MobaCoreActor, float>();
    }

    public bool IsDead()
    {
        return CurrentHp <= 0;
    }

    /// <summary>
    /// 受伤
    /// </summary>
    public virtual float Damage(MobaCoreActor attackActor, float damage)
    {
        CurrentHp -= damage;

        if(this is MobaCorePlayer && attackActor != null && attackActor is MobaCorePlayer)
        {
            SufferDamage += damage;
            attackActor.OutPut += damage;
        }

        //加入到伤害列表，计算助攻
        if (attackActor is MobaCorePlayer)
        {
            if (_attacksDamage.ContainsKey(attackActor))
            {
                _attacksDamage[attackActor] += damage;
            }
            else
            {
                _attacksDamage.Add(attackActor, damage);
            }
        }

        if (CurrentHp <= 0)
        {
            CurrentHp = 0;
            if (OnDestoryed != null)
                OnDestoryed(this);
        }
        else
        {
            if (OnDamage != null)
                OnDamage(this);
        }

        return damage;
    }

    /// <summary>
    /// 计算战斗力计算
    /// </summary>
    /// <returns>战斗力值</returns>
    public virtual float GetDPS()
    {
        float dps = CurrentHp * GetATK();
        return dps;
    }

    /// <summary>
    /// 计算攻击力
    /// </summary>
    /// <returns>攻击力值</returns>
    public virtual float GetATK()
    {
        return _atk;
    }

}
