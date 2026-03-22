using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using LuaInterface;

public class CSPlayerStyle
{
    public EMCSPlayerStyleCondition[] _condition;
    public List<List<double>> _conditionParameter;

    public EMCSPlayerBuffType[] _act;
    public List<List<double>> _actParameter;

    public EMCSPlayerStyleTarget _target;
    public List<double> _targetParameter;

    public string _style;
    public CSPlayer _player, _enemy;

    public bool _inCondition = false;

    public int _skillID;

    public void SetSkill(int skillID)
    {
        _skillID = skillID;
        _inCondition = false;

        LuaManager.CfgPlayerFpsSkill skillCfg = new LuaManager.CfgPlayerFpsSkill();
        if (CSGameManager.Instance._inGameMode)
        {
            LuaManager.Instance.DoFile("CfgPlayerFpsKnowledge.lua");
            LuaTable CfgCSPlayerStyle = LuaManager.Instance.GetTable("CfgPlayerFpsSkill");
            skillCfg.LoadCfg(CfgCSPlayerStyle[skillID] as LuaTable);
        }
        else
        {
            skillCfg = LuaManager.Instance._allFPSSkills[skillID];
        }

        
        //condition
        _condition = new EMCSPlayerStyleCondition[skillCfg.conditions.Length];
        _conditionParameter = new List<List<double>>();

        for (int i = 0; i < skillCfg.conditions.Length; i++)
        {
            string[] cStr = skillCfg.conditions[i].Split('_');

            _condition[i] = (EMCSPlayerStyleCondition)Enum.Parse(typeof(EMCSPlayerStyleCondition), cStr[0].ToString());

            List<double> ps = new List<double>();
            for (int j = 1; j < cStr.Length; j++)
            {
                double p = Convert.ToDouble(cStr[j]);
                ps.Add(p);
            }
            _conditionParameter.Add(ps);
        }

        //effect
        _act = new EMCSPlayerBuffType[skillCfg.effects.Length];
        _actParameter = new List<List<double>>();
        for (int i = 0; i < skillCfg.effects.Length; i++)
        {
            string[] effectStr = skillCfg.effects[i].Split('_');
            _act[i] = (EMCSPlayerBuffType)Enum.Parse(typeof(EMCSPlayerBuffType), effectStr[0].ToString());

            List<double> ps = new List<double>();
            for (int j = 1; j < effectStr.Length; j++)
            {
                double p = Convert.ToDouble(effectStr[j]);
                ps.Add(p);
            }
            _actParameter.Add(ps);
        }


        //target
        string[] targetStr = skillCfg.target.Split('_');
        _target = (EMCSPlayerStyleTarget)Enum.Parse(typeof(EMCSPlayerStyleTarget), targetStr[0].ToString());
        _targetParameter = new List<double>();
        for (int i = 1; i < targetStr.Length; i++)
        {
            double p = Convert.ToDouble(targetStr[i]);
            _targetParameter.Add(p);
        }

    }

    public void SetStyle(string style)
    {
        _style = style;

        LuaTable csPlayerStyleTable = null;
        if ( CSGameManager.Instance._inGameMode)
        {
            LuaManager.Instance.DoFile("CfgGameStyle.lua");
            LuaTable CfgCSPlayerStyle = LuaManager.Instance.GetTable("CfgCSPlayerStyle");
            csPlayerStyleTable = CfgCSPlayerStyle[style.ToString()] as LuaTable;
        }
        else
        {
            LuaTable CfgCSPlayerStyle = LuaManager.Instance.GetTable("CfgCSPlayerStyle");
            csPlayerStyleTable = CfgCSPlayerStyle[style.ToString()] as LuaTable;
        }

        //condition
        LuaTable conditionTable = csPlayerStyleTable["condition"] as LuaTable;
        _condition = new EMCSPlayerStyleCondition[conditionTable.Length];
        for (int i = 1; i <= conditionTable.Length; i++)
        {
            _condition[i - 1] = (EMCSPlayerStyleCondition)Enum.Parse(typeof(EMCSPlayerStyleCondition), conditionTable[i].ToString());
        }

        _conditionParameter = new List<List<double>>();
        LuaTable conditionParameterTable = csPlayerStyleTable["conditionParameter"] as LuaTable;
        for (int i = 1; i <= conditionParameterTable.Length; i++)
        {
            LuaTable pTable = conditionParameterTable[i] as LuaTable;
            List<double> ps = new List<double>();

            for (int j = 1; j <= pTable.Length; j++)
            {
                double p = Convert.ToDouble(pTable[j]);
                ps.Add(p);
            }

            _conditionParameter.Add(ps);
        }

        //act
        LuaTable actTable = csPlayerStyleTable["act"] as LuaTable;
        _act = new EMCSPlayerBuffType[actTable.Length];
        for (int i = 1; i <= actTable.Length; i++)
        {
            _act[i - 1] = (EMCSPlayerBuffType)Enum.Parse(typeof(EMCSPlayerBuffType), actTable[i].ToString());
        }

        _actParameter = new List<List<double>>();
        LuaTable actParameterTable = csPlayerStyleTable["actParameter"] as LuaTable;
        for (int i = 1; i <= actParameterTable.Length; i++)
        {
            LuaTable pTable = actParameterTable[i] as LuaTable;
            List<double> ps = new List<double>();

            for (int j = 1; j <= pTable.Length; j++)
            {
                double p = Convert.ToDouble(pTable[j]);
                ps.Add(p);
            }
            _actParameter.Add(ps);
        }

        //target
        _target = (EMCSPlayerStyleTarget)Enum.Parse(typeof(EMCSPlayerStyleTarget), csPlayerStyleTable["target"].ToString());

        _targetParameter = new List<double>();
        LuaTable targetParameterTable = csPlayerStyleTable["targetParameter"] as LuaTable;
        for (int i = 1; i <= targetParameterTable.Length; i++)
        {
            double p = Convert.ToDouble(targetParameterTable[i]);
            _targetParameter.Add(p);
        }
    }

    public void Tick(CSPlayer player)
    {
        _player = player;
        _enemy = player.GetCurrentTarget();

        List<float> coefficient = new List<float>();
        for (int i = 0; i < _condition.Length; i++)
        {
            float coef = 1;
            bool result = IsCondition(_condition[i], _conditionParameter[i], ref coef);
            if(result)
                CSGameManager.Instance.Log(CSLogType.Style, ("<color=green>" + _player.GetPlayerName() + " 's style condition " + _condition[i].ToString() + " : " + result + "</color>"));
            else
                CSGameManager.Instance.Log(CSLogType.Style, ("<color=red>" + _player.GetPlayerName() + " 's style condition " + _condition[i].ToString() + " : " + result + "</color>"));
            if (!result)
            {
                _inCondition = false;
                return;
            }

            coefficient.Add(coef);
        }

        _inCondition = true;
        for (int i = 0; i < _act.Length; i++)
        {
            Act(_act[i], _actParameter[i], _target, _targetParameter, i >= coefficient.Count ? 0 : coefficient[i]);
        }

        if (player._skillUpdate!=null)
            player._skillUpdate();
    }

    bool IsCondition(EMCSPlayerStyleCondition condition, List<double> parameter, ref float coef)
    {
        //无条件
        if (condition == EMCSPlayerStyleCondition.Aways)
        {
            return true;
        }
        //与目标成角度
        else if (condition == EMCSPlayerStyleCondition.BehindTarget)
        {
            if(null != _enemy)
            {
                float angle = _player.GetTargetDegree(_enemy);
                if (angle < parameter[0] || angle > 360 - parameter[0])
                    return true;
            }
            return false;
        }
        //全场第一枪
        else if (condition == EMCSPlayerStyleCondition.FirstFire)
        {
            return CSGameManager.Instance._game._stat._firstFire;
        }
        //残局下
        else if(condition == EMCSPlayerStyleCondition.InClutch)
        {
            return _player._team.IsClutch;
        }
        //ECO局下
        else if(condition == EMCSPlayerStyleCondition.InECO)
        {
            return _player._team._roundEcoType == CSRoundEcoType.eco;
        }
        //强起局时
        else if(condition == EMCSPlayerStyleCondition.InForceBuy)
        {
            return _player._team._roundEcoType == CSRoundEcoType.forceBuy;
        }
        //前压时
        else if (condition == EMCSPlayerStyleCondition.InPush)
        {
            return _player._clutchAttack; //TODO 等待前压逻辑完成
        }
        //架枪时
        else if (condition == EMCSPlayerStyleCondition.InStack)
        {
            return false; //TODO 等待架枪逻辑完成
        }
        //击杀敌人后
        else if (condition == EMCSPlayerStyleCondition.KillEnemy)
        {
            return _player._playerRoundStat._kills > 0;
        }
        //距离小于
        else if (condition == EMCSPlayerStyleCondition.LessThanDis)
        {
            if (null != _enemy)
            {
                return Vector2.Distance(_player._position, _enemy._position) < parameter[0];
            }
            return false;
        }
        //距离大于
        else if (condition == EMCSPlayerStyleCondition.MoreThanDis)
        {
            if(null != _enemy)
            {
                return Vector2.Distance(_player._position, _enemy._position) > parameter[0];
            }
            return false;
        }
        // 每 损失一定血量
        else if (condition == EMCSPlayerStyleCondition.LoseHealth)
        {
            coef = (int)((1 - _player._playerRoundStat.CurrentHp / CSGameCfg._baseHp) / parameter[0]);
            return coef >= 1;
        }
        //比分落后时
        else if (condition == EMCSPlayerStyleCondition.ScoreBehind)
        {
            return _player._team._gameStatistics._winRound < _player._team._teamD._gameStatistics._winRound;
        }
        //目标无护甲时
        else if (condition == EMCSPlayerStyleCondition.TargetWithoutArmor)
        {
            if(null != _enemy)
            {
                return !_enemy.HaveKevlarVest();
            }
            return false;
        }
        //有掩体时
        else if (condition == EMCSPlayerStyleCondition.UnderCover)
        {
            return _player.IsUnderCover();
        }
        //使用特定枪械时
        else if (condition == EMCSPlayerStyleCondition.WithGun)
        {
            if (_player.PrimaryWeapon != EMWeapon.NONE)
            {
                return (int)_player.PrimaryWeapon == (int)parameter[0];
            }
            else
            {
                return (int)_player.PrimaryWeapon == (int)parameter[0];
            }
        }

        return false;
    }

    void Act(EMCSPlayerBuffType act, List<double> parameter, EMCSPlayerStyleTarget target, List<double> targetParameter, float coef)
    {
        List<CSPlayer> actTargetPlayers = new List<CSPlayer>();

        //自己
        if (target == EMCSPlayerStyleTarget.Player)
        {
            actTargetPlayers.Add(_player);
        }
        //范围内的队友
        else if (target == EMCSPlayerStyleTarget.PlayerSamePosition)
        {
            //TODO
        }
        //范围内的队友 包括自己
        else if (target == EMCSPlayerStyleTarget.PlayerSamePositionSelf)
        {
            //TODO
        }

        ActToTarget(act, parameter, actTargetPlayers, coef);
    }

    void ActToTarget(EMCSPlayerBuffType act, List<double> parameter, List<CSPlayer> targetList, float coef)
    {
        for (int i = 0; i < targetList.Count; i++)
        {
            targetList[i].AddBuff(CSPlayerBuffScource.Style, act, (float)parameter[0] * coef);
        }
    }

}


public partial class CSPlayer
{
    public CSPlayerStyle[] _playerStyle;
    public EMWeapon _goodAtPistol; //擅长的手枪
    

    void RoundInitStyle()
    {
        //player style
        _goodAtPistol = EMWeapon.NONE;

        //if (_teamMember._data.style != null && _teamMember._data.style.Length > 0)
        //{
        //    _playerStyle = new CSPlayerStyle[_teamMember._data.style.Length];
        //    for (int i = 0; i < _playerStyle.Length; i++)
        //    {
        //        _playerStyle[i] = new CSPlayerStyle();
        //        _playerStyle[i].SetStyle(_teamMember._data.style[i]);
        //        for (int j = 0; j < _playerStyle[i]._condition.Length; j++)
        //        {
        //            if (_playerStyle[i]._condition[j] == EMCSPlayerStyleCondition.WithGun && CSWeapon.IsPositol((int)_playerStyle[i]._conditionParameter[j][0]))
        //            {
        //                _goodAtPistol = (EMWeapon)((int)_playerStyle[i]._conditionParameter[j][0]);
        //            }
        //        }
        //    }
        //}

         
        _playerStyle = new CSPlayerStyle[_teamMember.fpsSkills.Count];
        for (int i = 0; i < _teamMember.fpsSkills.Count; i++)
        {
            _playerStyle[i] = new CSPlayerStyle();
            _playerStyle[i].SetSkill(_teamMember.fpsSkills[i].skillID);

            for (int j = 0; j < _playerStyle[i]._condition.Length; j++)
            {
                if (_playerStyle[i]._condition[j] == EMCSPlayerStyleCondition.WithGun && CSWeapon.IsPositol((int)_playerStyle[i]._conditionParameter[j][0]))
                {
                    _goodAtPistol = (EMWeapon)((int)_playerStyle[i]._conditionParameter[j][0]);
                }
            }
        }
      

        if (_skillUpdate != null)
            _skillUpdate();
    }

    void TickPlayerStyle()
    {
        _buffStyle.Init();

        if (_playerStyle != null)
        {
            for (int i = 0; i < _playerStyle.Length; i++)
            {
                _playerStyle[i].Tick(this);
            }
        }
    }
}