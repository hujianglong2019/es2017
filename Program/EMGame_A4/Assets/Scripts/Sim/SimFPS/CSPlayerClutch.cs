using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

public enum CSPlayerActionType
{
    Hold,
    Move,
}

public partial class CSPlayer
{
    [NonSerialized]
    public bool _clutchAttack = false; //残局是否进攻 该值应该也影响残局时队员对刺激的反馈

    public CSPlayerActionType CurCustomAction //当前自由行为类型
    {
        private set; get;
    }


    private Vector2 _tAttackPos = new Vector2(-1, -1);
    private Vector2 _tDefensePos = new Vector2(-1, -1);

    void RoundInitClutch()
    {
        _clutchAttack = false;
        ResetPlayerAction();
    }


    /// <summary>
    /// 进入残局阶段 
    /// </summary>
    public void EnterClutch(bool attack)
    {
        if (_playerRoundStat.CurrentHp <= 0)
            return;

        _clutchAttack = attack;

        //清除刺激反馈
        _isStimulated = CSStimulationType.None;

    }

    void ResetPlayerAction()
    {
        _tAttackPos = new Vector2(-1, -1);
        _tDefensePos = new Vector2(-1, -1);
    }

    public Vector2 GetPlayerAction()
    {
        Vector2 target = _position;
        //TODO 根据即时情况决定自由行动目标

        if (_team._side == CSTeamSide.T)
        {
            if (_clutchAttack) //T执行缴枪
            {
                if (_game._stat._c4ExplodeLeftTime < 25) // 不立即缴枪
                {
                    if (_tAttackPos.x < 0)
                    {
                        bool _searchSide = Utility.RandomValid(_game._random, 0, 1f, 0.5f); //是搜另一个炸弹点还是搜家
                        if (_searchSide)
                        {
                            List<CSMapTile> c4Site = _game._map.GetMapTile(CSMapTileName.ASide);
                            c4Site.AddRange(_game._map.GetMapTile(CSMapTileName.BSide));
                            for (int i = 0; i < c4Site.Count; i++)
                            {
                                if (c4Site[i] != _game._stat._c4InstallSite) //TODO 恰当的缴枪路线 暂时是直接去另一个埋包点搜索CT
                                {
                                    target = new Vector2(c4Site[i]._posX, c4Site[i]._posY);
                                    break;
                                }
                            }
                        }
                        else
                            target = _game._map.GetRandomSpawnTile(_team._side,_game._random).MapPosition;
                        _tAttackPos = target;
                    }
                    target = _tAttackPos;
                    CurCustomAction = CSPlayerActionType.Move;
                }
                else //先蹲点守包
                {
                    if (_tDefensePos.x < 0)
                    {
                        List<CSMapTile> sideCover = _game._map.GetMapTile(_game._stat._c4InstallSite, CSMapTileType.Cover);
                        int r = Utility.Random(_game._random, 0, sideCover.Count);
                        _tDefensePos.x = sideCover[r]._posX;
                        _tDefensePos.y = sideCover[r]._posY;
                    }
                    target = _tDefensePos;
                    CurCustomAction = CSPlayerActionType.Move;
                }
            }
            else //T蹲守时
            {
                if (_game._stat._c4ExplodeLeftTime <= 20) //炸弹快爆炸时T撤离埋包点
                {
                    target = _tactic.GetPlayerActionGroup(0)._actions[0]._targetPosition; //回家
                }
            }

            if (_game._stat._c4Defusing)
            {
                target = _game._stat._c4InstallSite.MapPosition;
            }
        }
        else
        {
            if (_team.IsClutch)
            {
                if (!_clutchAttack) //保枪局
                {
                    if (_team.Situation >= -1 && _game._stat._c4ExplodeLeftTime > 20) //局势渐好时尝试拆包
                    {
                        //TODO 考虑C4爆炸时间  时间过短时仍然保枪
                        _clutchAttack = true;
                        CurCustomAction = CSPlayerActionType.Move;
                    }
                    else
                    {
                        //TODO : 寻找藏匿点
                        CurCustomAction = CSPlayerActionType.Hold;
                    }
                }
            }
            else
            {
                if (_team._forceBack) //全体回防时 前往回防包点
                {
                    target = _team._forceBackTarget.MapPosition;
                    if ((int)_position.x == (int)_team._forceBackTarget.MapPosition.x && (int)_position.y == (int)_team._forceBackTarget.MapPosition.y)
                    {
                        _team._forceBack = false;
                        //TODO : 寻找藏匿点
                        target = _team._forceBackTarget.MapPosition + new Vector2(Utility.Random(_game._random, -3, 4), Utility.Random(_game._random, -3, 4));
                    }
                }
            }
        }

        return target;
    }

}