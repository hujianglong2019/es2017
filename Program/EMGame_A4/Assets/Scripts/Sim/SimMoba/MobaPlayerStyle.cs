//using UnityEngine;
//using System.Collections;
//using System.Collections.Generic;
//using System;
//using BehaviorDesigner.Runtime;
//using LuaInterface;

//public class MobaPlayerStyleAdd
//{
//    /*
//        化身伤害+X%
//        选手Y属性+X%
//        选手Y属性X%增加到选手Z属性上


//        不会被进入战斗（被转化为消耗）
//        能提前x格发现对他的击杀
//        Z级前伤害-X%，W级后伤害+Y%
//        Z级前升级-X%，W级快+Y%
//        自己闪避后下次伤害+X%，不可叠加
//        目标闪避后，下次伤害+X%，最高叠加Y次
//    */

//    public float AvatorDamageAdd;
//    public float AvatorLevelAdd;
//    public Dictionary<EMGameAblilityMoba, float> AttributeAdd = new Dictionary<EMGameAblilityMoba, float>();
//    public bool BeKillToBeConsume;
//    public int FindBeKillDistanceX;

//    public void Clear()
//    {
//        AttributeAdd = new Dictionary<EMGameAblilityMoba, float>();
//        BeKillToBeConsume = false;
//        AvatorDamageAdd = 0;
//        AvatorLevelAdd = 0;
//        FindBeKillDistanceX = 0;
//    }

//    public void AddAttribute(EMGameAblilityMoba a, float x)
//    {
//        if (!AttributeAdd.ContainsKey(a))
//            AttributeAdd.Add(a, x);
//        else AttributeAdd[a] += x;
//    }

//}


//public class MobaPlayerStyle
//{
//    public EMMobaPlayerStyleCondition[] _condition;
//    public List<List<double>> _conditionParameter;

//    public EMMobaPlayerStyleAct[] _act;
//    public List<List<double>> _actParameter;

//    public EMMobaPlayerStyleTarget _target;
//    public List<double> _targetParameter;

//    public string _style;
//    public MobaPlayer _player;

//    public void SetStyle(string style)
//    {
//        _style = style;

//        LuaTable mobaPlayerStyleTable = null;
//        if (GameManager.Exists)
//            mobaPlayerStyleTable = LuaManager.Instance._mobaStyle[style.ToString()]; //不用再重新从lua读数据了吧 zjq
//        else
//        {
//            LuaManager.Instance.DoFile("CfgGameStyle.lua");
//            LuaTable CfgMobaPlayerStyle = LuaManager.Instance.GetTable("CfgMobaPlayerStyle");
//            mobaPlayerStyleTable = CfgMobaPlayerStyle[style.ToString()] as LuaTable;
//        }

//        //condition
//        LuaTable conditionTable = mobaPlayerStyleTable["condition"] as LuaTable;
//        _condition = new EMMobaPlayerStyleCondition[conditionTable.Length];
//        for (int i = 1; i <= conditionTable.Length; i++)
//        {
//            _condition[i - 1] = (EMMobaPlayerStyleCondition)Enum.Parse(typeof(EMMobaPlayerStyleCondition), conditionTable[i].ToString());
//        }

//        _conditionParameter = new List<List<double>>();
//        LuaTable conditionParameterTable = mobaPlayerStyleTable["conditionParameter"] as LuaTable;
//        for (int i = 1; i <= conditionParameterTable.Length; i++)
//        {
//            LuaTable pTable = conditionParameterTable[i] as LuaTable;
//            List<double> ps = new List<double>();

//            for (int j = 1; j <= pTable.Length; j++)
//            {
//                double p = Convert.ToDouble(pTable[j]);
//                ps.Add(p);
//            }

//            _conditionParameter.Add(ps);
//        }

//        //act
//        LuaTable actTable = mobaPlayerStyleTable["act"] as LuaTable;
//        _act = new EMMobaPlayerStyleAct[actTable.Length];
//        for (int i = 1; i <= actTable.Length; i++)
//        {
//            _act[i - 1] = (EMMobaPlayerStyleAct)Enum.Parse(typeof(EMMobaPlayerStyleAct), actTable[i].ToString());
//        }

//        _actParameter = new List<List<double>>();
//        LuaTable actParameterTable = mobaPlayerStyleTable["actParameter"] as LuaTable;
//        for (int i = 1; i <= actParameterTable.Length; i++)
//        {
//            LuaTable pTable = actParameterTable[i] as LuaTable;
//            List<double> ps = new List<double>();

//            for (int j = 1; j <= pTable.Length; j++)
//            {
//                double p = Convert.ToDouble(pTable[j]);
//                ps.Add(p);
//            }
//            _actParameter.Add(ps);
//        }

//        //target
//        _target = (EMMobaPlayerStyleTarget)Enum.Parse(typeof(EMMobaPlayerStyleTarget), mobaPlayerStyleTable["target"].ToString());

//        _targetParameter = new List<double>();
//        LuaTable targetParameterTable = mobaPlayerStyleTable["targetParameter"] as LuaTable;
//        for (int i = 1; i <= targetParameterTable.Length; i++)
//        {
//            double p = Convert.ToDouble(targetParameterTable[i]);
//            _targetParameter.Add(p);
//        }
//    }

//    public void Tick(MobaPlayer player)
//    {
//        _player = player;

//        for (int i = 0;i< _condition.Length;i++)
//        {
//            if (!IsCondition(_condition[i], _conditionParameter[i]))
//            {
//                //return;
//            }
//        }

//        for(int i=0;i< _act.Length;i++)
//        {
//            Act(_act[i], _actParameter[i], _target, _targetParameter);
//        }
//    }

//    bool IsCondition(EMMobaPlayerStyleCondition condition, List<double> parameter)
//    {
//        #region 同一格子参战队友
//        //同一格子参战队友大于X
//        if (condition == EMMobaPlayerStyleCondition.PlayerCountGTRX)
//        {
//            MobaTeam team = MobaGame.Instance._teams[_player._side];
//            int count = 0;
//            foreach (var p in team._players)
//            {
//                if (p.Position == _player.Position)
//                {
//                    count++;
//                }
//            }

//            int px = (int)parameter[0];
//            if (count > px)
//                return true;
//        }
//        //同一格子参战队友少于x
//        else if (condition == EMMobaPlayerStyleCondition.PlayerCountLZX)
//        {
//            MobaTeam team = MobaGame.Instance._teams[_player._side];
//            int count = 0;
//            foreach (var p in team._players)
//            {
//                if (p.Position == _player.Position)
//                {
//                    count++;
//                }
//            }

//            int px = (int)parameter[0];
//            if (count < px)
//                return true;
//        }
//        //同一格子参战队友 位置要求
//        else if (condition == EMMobaPlayerStyleCondition.InPosition)
//        {
//            MobaTeam team = MobaGame.Instance._teams[_player._side];

//            foreach (var p in team._players)
//            {
//                if (p.Position == _player.Position && p!= _player)
//                {
//                    for(int j=0;j<parameter.Count;j++)
//                    {
//                        MobaPlayerPosition position = (MobaPlayerPosition)(int)parameter[j];
//                        if (p._playerPosition == position)
//                            return true;
//                    }
//                }
//            }

//            return false;
//        }
//        #endregion

//        #region 选手属性
//        //选手的A属性 大于或小于 目标的B属性的X%
//        else if (condition == EMMobaPlayerStyleCondition.PlayerAttributeAGTRBX
//                || condition == EMMobaPlayerStyleCondition.PlayerAttributeALEBX)
//        {
//            if (_player._combatTarget.Count > 0)
//            {
//                MobaPlayer target = _player._combatTarget[0];

//                float x = (float)parameter[2];
//                EMGameAblilityMoba attributeB = (EMGameAblilityMoba)(int)parameter[1];
//                float targetAttributeBValue = target.GetPlayerAttribute(attributeB) * (1 + x);

//                EMGameAblilityMoba attributeA = (EMGameAblilityMoba)(int)parameter[0];
//                float attributeAValue = _player.GetPlayerAttribute(attributeA);

//                if(condition == EMMobaPlayerStyleCondition.PlayerAttributeAGTRBX)
//                {
//                    if (attributeAValue > targetAttributeBValue)
//                        return true;
//                }
//                else if (condition == EMMobaPlayerStyleCondition.PlayerAttributeALEBX)
//                {
//                    if (attributeAValue < targetAttributeBValue)
//                        return true;
//                }
//            }
//        }
//        #endregion

//        #region 化身属性

//        //血量
//        else if(condition == EMMobaPlayerStyleCondition.AvatarHpGTRX
//            || condition == EMMobaPlayerStyleCondition.AvatarHpLEX)
//        {
//            //当前属性有：等级0、HP1、攻击力2
//            float parameterX = (float)parameter[0];
//            float v = _player.CurrentHp / _player.MaxHp();

//            if(condition == EMMobaPlayerStyleCondition.AvatarHpGTRX)
//            {
//                if (v > parameterX)
//                    return true;
//            }
//            else if(condition == EMMobaPlayerStyleCondition.AvatarHpLEX)
//            {
//                if (v < parameterX)
//                    return true;
//            }
//        }
//        //目标血量
//        else if (condition == EMMobaPlayerStyleCondition.AvatarOpponentHpGTRX
//           || condition == EMMobaPlayerStyleCondition.AvatarOpponentHpLEX)
//        {
//            if (_player._combatTarget == null || _player._combatTarget.Count <= 0)
//            {
//                return false;
//            }

//            float parameterX = (float)parameter[0];
//            float v = _player._combatTarget[0].CurrentHp / _player._combatTarget[0].MaxHp();

//            if (condition == EMMobaPlayerStyleCondition.AvatarOpponentHpGTRX)
//            {
//                if (v > parameterX)
//                    return true;
//            }
//            else if (condition == EMMobaPlayerStyleCondition.AvatarOpponentHpLEX)
//            {
//                if (v < parameterX)
//                    return true;
//            }
//        }
//        else if (condition == EMMobaPlayerStyleCondition.AvatarAttributeAGTRBX
//            || condition == EMMobaPlayerStyleCondition.AvatarAttributeALEBX)
//        {
//            if (_player._combatTarget == null || _player._combatTarget.Count <= 0)
//            {
//                return false;
//            }

//            //当前属性有：等级0、HP1、攻击力2
//            int A = (int)parameter[0];
//            int B = (int)parameter[1];
//            int X = (int)parameter[2];

//            float v1 = _player.GetAvatarAttribute(A);
//            float v2 = _player._combatTarget[0].GetAvatarAttribute(B);

//            v2 *= (1 + X);

//            if(condition == EMMobaPlayerStyleCondition.AvatarAttributeAGTRBX)
//            {
//                if (v1 > v2)
//                    return true;
//            }
//            else if(condition == EMMobaPlayerStyleCondition.AvatarAttributeALEBX)
//            {
//                if (v1 < v2)
//                    return true;
//            }

//        }
//        #endregion

//        #region 位置

//        //我方野区
//        else if (condition == EMMobaPlayerStyleCondition.InAreaJungle)
//        {
//            return MobaGame.Instance._map.IsJungleArea(_player._side, _player._posX, _player._posY);
//        }
//        //敌方野区
//        else if (condition == EMMobaPlayerStyleCondition.InAreaJungleOpponent)
//        {
//            return MobaGame.Instance._map.IsJungleArea(_player._sideD, _player._posX, _player._posY);
//        }
//        //我方塔下
//        else if (condition == EMMobaPlayerStyleCondition.InAreaTower)
//        {
//           return MobaGame.Instance._map.IsUnderTower(_player._side, _player._posX, _player._posY);
//        }
//        //敌方塔下
//        else if(condition == EMMobaPlayerStyleCondition.InAreaTowerOpponent)
//        {
//            return MobaGame.Instance._map.IsUnderTower(_player._sideD, _player._posX, _player._posY);
//        }

//        #endregion

//        #region 状态
//        else if (condition == EMMobaPlayerStyleCondition.InStatusConsume)
//        {
//            return _player.IsConsume();
//        }
//        else if (condition == EMMobaPlayerStyleCondition.InStatusPushingTower)
//        {
//            return _player.IsAttackTower();
//        }
//        else if(condition == EMMobaPlayerStyleCondition.InStatusDefenseTower)
//        {
//            return _player.IsDefenseTower();
//        }
//        else if(condition == EMMobaPlayerStyleCondition.InStatusLimit)
//        {
//            return _player.IsLimit();
//        }
//        else if (condition == EMMobaPlayerStyleCondition.InStatusConsumeOpponent)
//        {
//            if (_player._combatTarget == null || _player._combatTarget.Count <= 0)
//            {
//                return false;
//            }

//            MobaPlayer target = _player._combatTarget[0];
//            return target.IsConsume();
//        }
//        else if (condition == EMMobaPlayerStyleCondition.InStatusPushingTowerOpponent)
//        {
//            if (_player._combatTarget == null || _player._combatTarget.Count <= 0)
//            {
//                return false;
//            }

//            MobaPlayer target = _player._combatTarget[0];
//            return target.IsAttackTower();
//        }
//        else if (condition == EMMobaPlayerStyleCondition.InStatusDefenseTowerOpponent)
//        {
//            if (_player._combatTarget == null || _player._combatTarget.Count <= 0)
//            {
//                return false;
//            }

//            MobaPlayer target = _player._combatTarget[0];
//            return target.IsDefenseTower();
//        }
//        else if(condition == EMMobaPlayerStyleCondition.InStatusLimitOpponent)
//        {
//            if (_player._combatTarget == null || _player._combatTarget.Count <= 0)
//            {
//                return false;
//            }

//            MobaPlayer target = _player._combatTarget[0];
//            return target.IsLimit();    
//        }
//        else if(condition == EMMobaPlayerStyleCondition.InPositionOpponent)
//        {
//            if (_player._combatTarget == null || _player._combatTarget.Count <= 0)
//            {
//                return false;
//            }

//            MobaPlayer target = _player._combatTarget[0];
//            for(int i=0;i< parameter.Count;i++)
//            {
//                MobaPlayerPosition position = (MobaPlayerPosition)(int)parameter[i];
//                if (target._playerPosition == position)
//                    return true;
//            }
//        }
//        #endregion

//        return false;
//    }

//    void Act(EMMobaPlayerStyleAct act, List<double> parameter, EMMobaPlayerStyleTarget target, List<double> targetParameter)
//    {
//        List<MobaPlayer> actTargetPlayers = new List<MobaPlayer>();

//        //自己
//        if(target == EMMobaPlayerStyleTarget.Player)
//        {
//            actTargetPlayers.Add(_player);
//        }   
//        //范围内的队友
//        else if(target == EMMobaPlayerStyleTarget.PlayerSamePosition)
//        {
//            MobaTeam team =   MobaGame.Instance._teams[_player._side];
//            foreach (var p in team._players)
//            {
//                if( p.Position == _player.Position && p != _player)
//                {
//                    actTargetPlayers.Add(p);
//                }
//            }
//        }
//        //范围内的队友 包括自己
//        else if (target == EMMobaPlayerStyleTarget.PlayerSamePositionSelf)
//        {
//            MobaTeam team = MobaGame.Instance._teams[_player._side];
//            foreach (var p in team._players)
//            {
//                if (p.Position == _player.Position)
//                {
//                    actTargetPlayers.Add(p);
//                }
//            }
//        }

//        ActToTarget(act,parameter, actTargetPlayers);
//    }

//    void ActToTarget(EMMobaPlayerStyleAct act, List<double> parameter,List<MobaPlayer> targetList)
//    {
//        //不会被进入战斗（被转化为消耗）
//        if (act == EMMobaPlayerStyleAct.BeKillToBeConsume)
//        {
//            foreach(var t in targetList)
//            {
//                t._playerStyleAdd.BeKillToBeConsume = true;
//            }
//        }
//        //化身伤害+X%
//        else if (act == EMMobaPlayerStyleAct.AvatarDamageAddX)
//        {
//            int p = (int)parameter[0];
//            foreach (var t in targetList)
//            {
//                t._playerStyleAdd.AvatorDamageAdd += p;
//            }
//        }
//        //能提前x格发现对他的击杀
//        else if (act == EMMobaPlayerStyleAct.FindBeKillDistanceX)
//        {
//            int p = (int)parameter[0];
//            foreach (var t in targetList)
//            {
//                t._playerStyleAdd.FindBeKillDistanceX += p;
//            }
//        }
//        //Z级前伤害-X%，W级后伤害+Y%
//        else if (act == EMMobaPlayerStyleAct.AvatarDamageAddAXBY)
//        {
//            int lv1 = (int)parameter[2];
//            int lv2 = (int)parameter[3];

//            float px = (float)parameter[0];
//            float py = (float)parameter[1];

//            foreach (var t in targetList)
//            {
//                if(t.GetLevel()< lv1)
//                {
//                    t._playerStyleAdd.AvatorDamageAdd += px;
//                }
//                else if(t.GetLevel()> lv2)
//                {
//                    t._playerStyleAdd.AvatorDamageAdd += py;
//                }
//            }
//        }
//        //Z级前升级-X%，W级快+Y%
//        else if (act == EMMobaPlayerStyleAct.AvatarLevelAddAXBY)
//        {
//            int lv1 = (int)parameter[2];
//            int lv2 = (int)parameter[3];

//            float px = (float)parameter[0];
//            float py = (float)parameter[1];

//            foreach (var t in targetList)
//            {
//                if (t.GetLevel() < lv1)
//                {
//                    t._playerStyleAdd.AvatorLevelAdd += px;
//                }
//                else if (t.GetLevel() > lv2)
//                {
//                    t._playerStyleAdd.AvatorLevelAdd += py;
//                }
//            }
//        }
//        //闪避后下次伤害+X%，不可叠加
//        else if (act == EMMobaPlayerStyleAct.MissAvatarDamageAddX)
//        {
//            float p = (float)parameter[0];
//            foreach (var t in targetList)
//            {
//                if(t.MissCount>0)
//                    t._playerStyleAdd.AvatorDamageAdd += p;
//            }
//        }
//        //目标闪避后，下次伤害+X%，最高叠加Y次
//        else if (act == EMMobaPlayerStyleAct.MissOpponentAvatarDamageAddXY)
//        {
//            float px = (float)parameter[0];
//            int py = (int)parameter[1];

//            foreach (var t in targetList)
//            {
//                if(t._combatTarget!=null && t._combatTarget.Count>0)
//                {
//                    MobaPlayer opponent = t._combatTarget[0];

//                    //最高叠加Y次
//                    int c = opponent.MissCount;
//                    if (c > py)
//                        c = py;

//                    t._playerStyleAdd.AvatorDamageAdd += px*c;
//                }
//            }

//        }
//        //选手Y属性+X%
//        else if (act == EMMobaPlayerStyleAct.PlayerAttributeAAddX)
//        {
//            float px = (float)parameter[0];
//            EMGameAblilityMoba attribute = (EMGameAblilityMoba)parameter[1];

//            foreach (var t in targetList)
//            {
//                t._playerStyleAdd.AddAttribute(attribute, px);
//            }
//        }
//        //选手Y属性X%增加到选手Z属性上,把百分比转移到Z属性上。
//        else if (act == EMMobaPlayerStyleAct.PlayerAttributeAAddXToB)
//        {
//            float px = (float)parameter[0];
//            EMGameAblilityMoba attributeY = (EMGameAblilityMoba)parameter[1];
//            EMGameAblilityMoba attributeZ = (EMGameAblilityMoba)parameter[2];

//            foreach (var t in targetList)
//            {
//                float yValue = t.GetPlayerAttribute(attributeY) * px ;
//                float zValue = t.GetPlayerAttribute(attributeZ);
//                px = yValue / zValue;

//                t._playerStyleAdd.AddAttribute(attributeZ, px);
//            }
//        }
//    }

//}
