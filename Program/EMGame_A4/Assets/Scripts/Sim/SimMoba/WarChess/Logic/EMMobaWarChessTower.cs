using System;
using System.Collections.Generic;
using UnityEngine;

public class EMMobaWarChessTower
{
    public int _team;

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
    public float _attackRange;
    protected float _attackPower;

    protected float _attackWaiting;

    protected int _targetIndex;
    public int targetIndex
    {
        set
        {
            _targetIndex = value;
            if(null != OnTargertChange)
            {
                OnTargertChange(_targetIndex >= 0);
            }
        }
        get
        {
            return _targetIndex;
        }
    }

    public Action<float> OnActValueSet;
    public Action<float> OnActValueReset;
    public Action<bool> OnTargertChange;

    public EMMobaWarChessTowerRender _render;

    public void Init(int team, float speed, float range, float power)
    {
        _team = team;
        _actSpeed = speed;
        actValue = EMMobaWarChessManager.MAX_ACTVALUE;
        _attackRange = range;
        _attackPower = power;
        targetIndex = -1;
        _attackWaiting = 0;
    }

    public bool Tick()
    {
        if (actValue < EMMobaWarChessManager.MAX_ACTVALUE)
        {
            actValue += _actSpeed * Time.deltaTime;
            OnActValueSet(actValue);
        }
        else
        {
            if (_attackWaiting > 0)
            {
                _attackWaiting -= Time.deltaTime;
                if (_attackWaiting <= 0)
                {
                    actValue = 0;
                    OnActValueSet(actValue);

                    Debug.Log("防御塔攻击");

                    foreach (var role in EMMobaWarChessManager.Instance._roles)
                    {
                        if (role._player._sideD == _team && targetIndex == (int)role._player._playerPosition && !role._player.IsDead())
                        {
                            float damage = role._player.DamageInWarChess(_attackPower, EMMobaChampionAbility.AD);
                            EMMobaWarChessManager.Instance._render._ui.PopText(((int)damage).ToString(), 1, EMMobaWarChessManager.Instance._render._mapRender.GetPosition(role._x, role._y));
                            break;
                        }
                    }

                    return false;
                }

                return true;
            }

            //有可攻击目标的话攻击
            if (targetIndex >= 0)
            {
                OnActValueSet(actValue);

                foreach (var role in EMMobaWarChessManager.Instance._roles)
                {
                    if (role._player._sideD == _team && targetIndex == (int)role._player._playerPosition && !role._player.IsDead())
                    {
                        _attackWaiting = _render.FireAndWait(role);
                        return true;
                    }
                }

                //Debug.Log("播放防御塔攻击动画/特效");
                return false;
            }
        }

        return false;
    }

    protected List<Position2Int> _area;
    public void SetArea(List<Position2Int> area)
    {
        _area = area;
    }

    public List<Position2Int> GetArea()
    {
        return _area;
    }
}
