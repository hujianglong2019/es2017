using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;

 
public partial class CSPlayer{

    public int _lastTicksToRun = 10;
    public int _safeTicks = 20;

    public bool IsCT()
    {
        return this._team._side == CSTeamSide.CT;
    }

    public bool IsStimulated()
    {
        return this._isStimulated != CSStimulationType.None;
    }

    /// <summary>
    /// 残局是否进攻
    /// </summary>
    /// <returns></returns>
    public bool IsClutchAttack()
    {
        return this._clutchAttack;
    }

    public bool IsC4Safe()
    {
        if (this._game._stat._c4ExplodeLeftTime > _safeTicks)
            return true;
        return false;
    }
        
    public bool IsC4Danger()
    {
        if (this._game._stat._c4ExplodeLeftTime <= _lastTicksToRun)
        {
            return true;
        }
        return false;
    }

    public bool IsHaveC4()
    {
        return this._playerRoundStat._haveC4;
    }

    public bool IsC4Defusing()
    {
        if (_game._stat._c4DefusedPlayerIndex >= 0 && _game._stat._c4Defusing)
            return true;
        return false;
    }

    public bool IsC4Exploded()
    {
        return this._game._stat._c4Exploded;
    }

    public bool IsC4Defused()
    {
        return this._game._stat._c4Defused;
    }

    public bool IsC4Installed()
    {
        return this._game._stat._c4Installed;
    }

    public bool IsC4Installing()
    {
        return this._game._stat._c4Installed;
    }

    public bool IsCombat()
    {
        if (this._combatTargetPlayer.Count > 0 && this.CanAttack(this._combatTargetPlayer[this._combatTargetPlayer.Count - 1]))
            return true;
        return false;
    }

    public bool IsUnderCover()
    {
        CSMapTile tile = GetPlayerMapTile();
        if (tile == null)
            return false;

        if (tile._types == null)
            return false;


        if (!tile._types.Contains(CSMapTileType.Cover))
            return false;

        return true;
    }


    public bool CanAttack(CSPlayer p)
    {
        if (p._playerRoundStat.CurrentHp <= 0)
            return false;

        Vector2 end = p._position;

        float dis = Vector2.Distance(end, _position);
        if (dis > 10)
            return false;

        CSMapTile tile = _game._map._mapTiles[(int)_position.x, (int)_position.y];

        if (tile == null)
            return false;

        for (int i = 0; i < tile._visible.Count; i++)
        {
            if ((int)end.x == (int)tile._visible[i].x && (int)end.y == (int)tile._visible[i].y)
            {
                return true;
            }

        }

        return false;
    }

    public bool CanSee(CSPlayer p)
    {
        return CanSee(p._position);
    }

    public bool CanSee(Vector2 pos)
    {
        CSMapTile tile = GetPlayerMapTile();

        if (null == tile) return false;

        for (int i = 0; i < tile._visible.Count; i++)
        {
            if ((int)pos.x == (int)tile._visible[i].x && (int)pos.y == (int)tile._visible[i].y)
            {
                return true;
            }
        }

        return false;
    }
}
