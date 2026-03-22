using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;


/// <summary>
/// 刺激类型
/// </summary>
public enum CSPlayerStimulation
{
    Move = 1,
    Combat = 2,
    InstallC4 = 10001,
    DefuseC4 = 10002,
    TacticCombat = 10003,
}

/// <summary>
/// 刺激范围
/// </summary>
public enum CSStimulationType
{
    None,
    Local,
    Global,
}

 

public partial class CSPlayer
{
    
    public CSStimulationType _isStimulated = CSStimulationType.None;  
    public Vector2 _simulateTarget;
    private int _simulateCD = 10; //被刺激冷却Cd
    private int _curSimulateCD = 0;

    void RoundInitStimulate()
    {
        _isStimulated = CSStimulationType.None;
        _curSimulateCD = 0;
    }

    public void StimulatePlayer(CSPlayerStimulation type, Vector2 position, float chance, params object[] p)
    {
        if (_tacticDone == CSPlayerTacticState.UnderWay)
            return;

        if (_team.IsClutch && !_clutchAttack) //TODO 需要具体方案 残局保枪时不响应刺激
        {
            return;
        }

        switch (type) //TODO 刺激结果应结合player属性生成
        {
            //局部刺激
            case CSPlayerStimulation.Combat:
            case CSPlayerStimulation.Move:
                if (_isStimulated == CSStimulationType.Global || _curSimulateCD > 0 || CanSee(position))
                    return;

                CSGameManager.Instance.Log(CSLogType.Stimulation, ("<color=yellow>" + GetPlayerName() + " will be stimulated from " + type.ToString() + " ( chance : " + chance + " )</color>"));

                if (Utility.RandomValid(_game._random, 0f, 1f, chance))
                {
                    //考虑战术个人设置-防守区域
                    //float[] pushChance = new float[] {0.2f, 0.5f, 0.7f };
                    //if (Utility.RandomValid(_game._random,0f, 1f, pushChance[_tacticArea])) // push or hold
                    {
                        // 刺激成功时会前压至目标点
                        _isStimulated = CSStimulationType.Local;
                        _simulateTarget = position;

                        _curSimulateCD = _simulateCD;
                        CSGameManager.Instance.Log(CSLogType.Stimulation, ("<color=blue>" + GetPlayerName() + " is stimulated from " + type.ToString() + " and will push</color>"));
                    }
                    //else
                    //{
                    //    CSGameManager.Instance.Log(CSLogType.Stimulation, ("<color=blue>" + GetPlayerName() + " is stimulated from " + type.ToString() + " and will defense</color>"));
                    //}
                }
                else
                    CSGameManager.Instance.Log(CSLogType.Stimulation, ("<color=orange>" + GetPlayerName() + " failed to be stimulated from " + type.ToString() + " ( chance : " + chance + " )</color>"));

                break;

            //全局刺激
            //拆放包强制全体回防
            case CSPlayerStimulation.DefuseC4:
            case CSPlayerStimulation.InstallC4:
                if (Utility.RandomValid(_game._random, 0f, 1f, chance))
                {
                    CSGameManager.Instance.Log(CSLogType.Stimulation, ("<color=red>" + GetPlayerName() + " is stimulated from " + type.ToString() + "</color>"));

                    _isStimulated = CSStimulationType.Global;
                    _simulateTarget = position;
                }
                break;
            //TODO 战术交火 全部回防/部分回防/不回防
            case CSPlayerStimulation.TacticCombat:
                if (_isStimulated == CSStimulationType.Global || CanSee(position))
                    return;

                CSGameManager.Instance.Log(CSLogType.Stimulation, ("<color=yellow>" + GetPlayerName() + " will be stimulated from " + type.ToString() + " ( chance : " + chance + " )</color>"));

                if (Utility.RandomValid(_game._random, 0f, 1f, chance))
                {
                    //考虑战术个人设置-防守区域
                    //float[] defenseChance = new float[] { 0.2f, 0.5f, 0.7f };
                    //if (Utility.RandomValid(_game._random,0f, 1f, defenseChance[_tacticArea])) //退防
                    {
                        // 前往目标点防守
                        _isStimulated = CSStimulationType.Local;
                        _simulateTarget = position;

                        _curSimulateCD = _simulateCD;
                        CSGameManager.Instance.Log(CSLogType.Stimulation, ("<color=blue>" + GetPlayerName() + " is stimulated from " + type.ToString() + " and will defense</color>"));
                    }
                    //else
                    //{
                    //TODO 召唤队友
                    //    CSGameManager.Instance.Log(CSLogType.Stimulation, ("<color=blue>" + GetPlayerName() + " is stimulated from " + type.ToString() + " and will call teammates</color>"));
                    //}
                }
                else
                    CSGameManager.Instance.Log(CSLogType.Stimulation, ("<color=orange>" + GetPlayerName() + " failed to be stimulated from " + type.ToString() + " ( chance : " + chance + " )</color>"));

                break;
        }
    }
 
    void TickStimulate()
    {
        if (_curSimulateCD > 0)
        {
            _curSimulateCD--;
        }
    }
}