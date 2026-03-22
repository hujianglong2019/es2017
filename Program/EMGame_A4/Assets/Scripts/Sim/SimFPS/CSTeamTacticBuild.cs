using UnityEngine;
using System;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;
using XL.Game.Language;

[Serializable]
public class TacticsAction
{
    public enum ActionType
    {
        none,
        aim,            //瞄准
        throwFlash,     //投掷闪光弹
        throwGrenade,   //投掷手雷
        throwSmoke,     //投掷烟雾弹
    }

    public string _name;
    public int _targetPositionX;
    public int _targetPositionY;
    public int _waitTickTime;
    public ActionType _action;
    public List<float> _params;

    [NonSerialized]
    public TacticsAction _lastAction;
    [NonSerialized]
    public TacticsAction _nextAction;
    [NonSerialized]
    public int _index;
    [NonSerialized]
    public List<TacticsAction> _actionList;

    public TacticsAction GetMoveAction()
    {
        if (_lastAction == null || this._action == ActionType.none)
            return this;

        TacticsAction last = _lastAction;
        while (last != null)
        {
            if (last._action == ActionType.none)
                return last;

            last = last._lastAction;
        }

        return this;
    }

    public int GetLastMoveActionIndex()
    {
        if (_lastAction == null)
            return -1;

        TacticsAction last = _lastAction;
        int count = 0;
        while (last != null)
        {
            if (last._action == ActionType.none)
                count++;
            last = last._lastAction;
        }

        return count-1;
    }

    public int GetNextMoveActionIndex()
    {
        if (_nextAction == null)
            return this._index+1;

        TacticsAction next = _nextAction;
        while (next != null)
        {
            if (next._action == ActionType.none)
                return next._index;

            if (next._nextAction == null)
                return next._index + 1;

            next = next._nextAction;
        }

        return this._index + 1;
    }

    public string GetName()
    {
        if (_name == null)
            _name = "name";
        return _name;
    }

    public string GetDesc()
    {
        TacticsAction moveAction = GetMoveAction();
        if(this == moveAction)
        {
            string stepInfo = Language.Instance.GetText("FpsTacticEditor.tacticstepdesc") + ":\n";
            stepInfo += Language.Instance.GetText("FpsTacticEditor.MoveToTarget") +"(" + this._targetPositionX.ToString() + "," + this._targetPositionY.ToString() + ")";

            TacticsAction next = this._nextAction;
            while (next != null && next._action!= ActionType.none)
            {
                stepInfo += ",";
                if (next._action == ActionType.aim)
                {
                    stepInfo += Language.Instance.GetText("FpsTacticEditor.AimToTarget") + "(" + next._params[0].ToString() + "," + next._params[1].ToString() + ")";
                }
                else if (next._action == ActionType.throwFlash)
                {
                    stepInfo += Language.Instance.GetText("FpsTacticEditor.FlashToTarget") + "(" + next._params[0].ToString() + "," + next._params[1].ToString() + ")";
                }
                else if (next._action == ActionType.throwSmoke)
                {
                    stepInfo += Language.Instance.GetText("FpsTacticEditor.SmokeToTarget") + "(" + next._params[0].ToString() + "," + next._params[1].ToString() + ")";
                }
                else if (next._action == ActionType.throwGrenade)
                {
                    stepInfo += Language.Instance.GetText("FpsTacticEditor.GrenadeToTarget") +"(" + next._params[0].ToString() + ", " + next._params[1].ToString() + ")";
                }

                next = next._nextAction;
            }

            return stepInfo;
        }
        else
        {
            return moveAction.GetDesc();
        }
    }

    public Vector2 _targetPosition
    {
        get { return new Vector2(_targetPositionX, _targetPositionY); }
    }
}

[Serializable]
public class TacticsActionGroup
{
    public int _playerIndex;
    public List<TacticsAction> _actions;

    public TacticsActionGroup(int playerIndex)
    {
        _playerIndex = playerIndex;
        _actions = new List<TacticsAction>();
    }
}

[Serializable]
public class CSTeamTactic : ICloneable
{
    public int _id;
    public string _name;
    public string _desc;
    public string Desc
    {
        get
        {
            if (_desc == null)
                _desc = "";
            return _desc;
        }
    }

    public string _tacticType;//ct,t
    public int _tempo; //节奏0最快 4最慢
    public List<TacticsActionGroup> _playerActionGroupList;

    #region Power
    public int _power;
    public int _daysToDevelop;
    public int _cost;
    private Dictionary<EMGamePositionFPS, int> _playerStarRequire;

    public Dictionary<EMGamePositionFPS, int> PlayerStarRequire
    {
        get
        {
            if (_playerStarRequire == null)
                _playerStarRequire = new Dictionary<EMGamePositionFPS, int>();
            return _playerStarRequire;
        }
    }

    #endregion

    public CSTeamTactic(CSTeamSide side, string name)
    {
        _name = name;
        _playerActionGroupList = new List<TacticsActionGroup>();

        for (int i = 0; i < 5; i++)
        {
            _playerActionGroupList.Add(new TacticsActionGroup(i));
        }

        _tacticType = side.ToString();
    }

    public object Clone()
    {
        MemoryStream ms = new MemoryStream();

        BinaryFormatter bf = new BinaryFormatter();
        bf.Serialize(ms, this);
        ms.Seek(0, 0);
        object value = bf.Deserialize(ms);

        ms.Close();

        return value;//this.MemberwiseClone();

    }

    public TacticsActionGroup GetPlayerActionGroup(int playerIndex)
    {
        TacticsActionGroup group = _playerActionGroupList[playerIndex];

        int px = 0;
        int py = 0;

        for(int i=0;i<group._actions.Count;i++)
        {
            if(group._actions[i]._action!= TacticsAction.ActionType.none)
            {
                group._actions[i]._targetPositionX = px;
                group._actions[i]._targetPositionY = py;
            }
            else
            {
                px = group._actions[i]._targetPositionX;
                py = group._actions[i]._targetPositionY;
            }

            group._actions[i]._actionList = group._actions;
            group._actions[i]._index = i;

            if (i > 0)
                group._actions[i]._lastAction = group._actions[i - 1];
            else 
                group._actions[i]._lastAction = null;


            if (i < group._actions.Count - 1)
                group._actions[i]._nextAction = group._actions[i + 1];
            else
                group._actions[i]._nextAction = null;
        }

        return group;
    }
}

public class CSTeamTacticBuild : MonoBehaviour
{

    public CSTeamTactic _tactic;

}
