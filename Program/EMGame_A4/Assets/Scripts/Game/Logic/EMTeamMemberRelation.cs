using System;
using System.Collections.Generic;

public enum RelationState
{
    Close = 2,          //亲密
    Friendly = 1,       //友好
    Normal = 0,         //普通
    Indifferent = -1,    //冷漠
    Bad = -2,            //恶劣
}

/// <summary>
/// 选手队内关系
/// </summary>
public partial class EMTeamMember
{
    public int _badRelationFlag; //关系不和标记
    public int _badRelationTarget; //关系不合对象

    public void ChangePersonality(EMTeamMember other, float value)
    {
        float delta1 = Math.Abs(_data.personality - other._data.personality);
        float delta2 = _data.personality > other._data.personality ? other._data.personality + 150 - _data.personality : _data.personality + 150 - other._data.personality;

        if (delta1 < delta2)
        {
            if (_data.personality > other._data.personality)
                _data.personality -= value;
            else
                _data.personality += value;
        }
        else
        {
            if (_data.personality > other._data.personality)
                _data.personality += value;
            else
                _data.personality -= value;
        }
    }

    private Dictionary<int, float> _relationValue; //关系值
    public Dictionary<int, float> relationValue { get { if (null == _relationValue) _relationValue = new Dictionary<int, float>(); return _relationValue; } }


    /// <summary>
    /// 初始化对目标选手的关系值
    /// </summary>
    /// <param name="member"></param>
    public void ResetRelationValue(EMTeamMember member)
    {
        if (member._data.id == _data.id)
            return;

        float delta1 = Math.Abs(_data.personality - member._data.personality);
        float delta2 = _data.personality > member._data.personality ? member._data.personality + 150 - _data.personality : _data.personality + 150 - member._data.personality;
        float value = delta1 > delta2 ? delta2 : delta1;

        if (relationValue.ContainsKey(member._data.id))
        {
            relationValue[member._data.id] = value;
        }
        else
        {
            relationValue.Add(member._data.id, value);
        }
    }

    public void ContinueRelation()
    {
        if (_badRelationFlag > 0)
            _badRelationFlag--;

        if (!IsPlayerMember())
        {
            //非玩家选手的关系值不需要保留
            if (relationValue.Count > 0)
            {
                foreach (var item in relationValue)
                {
                    EMTeamMember member = GameManager.Instance._game.GetTeamMember(item.Key);
                    member.RemoveRelationValue(this);
                }
                relationValue.Clear();
            }
        }
    }


    /// <summary>
    /// 移除目标选手的关系值
    /// </summary>
    /// <param name="member"></param>
    public void RemoveRelationValue(EMTeamMember member)
    {
        if (member._data.id == _data.id)
            return;

        if (relationValue.ContainsKey(member._data.id))
        {
            relationValue.Remove(member._data.id);
        }
    }


    /// <summary>
    /// 改变对目标选手的关系值
    /// </summary>
    /// <param name="member"></param>
    /// <param name="change"></param>
    public void ChangeRelationValue(EMTeamMember member, float change)
    {
        float value = 0;
        if (relationValue.TryGetValue(member._data.id, out value))
        {
            value += change;
            if (value > 75)
                value = 75;
            if (value < 0)
                value = 0;
            relationValue[member._data.id] = value;
        }
    }


    /// <summary>
    /// 得到目标选手的关系
    /// </summary>
    /// <param name="other"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public RelationState GetTeamMemberRelation(EMTeamMember other, ref float value)
    {
        float delta = 0;
        if (!relationValue.TryGetValue(other._data.id, out delta))
        {
            other.ResetRelationValue(this);
            ResetRelationValue(other);
            delta = relationValue[other._data.id];
        }

        value = delta;

        if (delta <= 5)
            return RelationState.Close;
        else if (delta <= 20)
            return RelationState.Friendly;
        else if (delta <= 37.5f)
            return RelationState.Normal;
        else if (delta <= 67.5f)
            return RelationState.Indifferent;
        else
            return RelationState.Bad;
    }

    public RelationState GetTeamMemberRelationState(int other)
    {
        return GetTeamMemberRelationState(GameManager.Instance._game.GetTeamMember(other));
    }

    public RelationState GetTeamMemberRelationState(EMTeamMember other)
    {
        float delta = 0;
        if (!relationValue.TryGetValue(other._data.id, out delta))
        {
            other.ResetRelationValue(this);
            ResetRelationValue(other);
            delta = relationValue[other._data.id];
        }

        return GetRelationState(delta);
    }

    public static RelationState GetRelationState(float relationValue)
    {
        if (relationValue <= 5)
            return RelationState.Close;
        else if (relationValue <= 20)
            return RelationState.Friendly;
        else if (relationValue <= 37.5f)
            return RelationState.Normal;
        else if (relationValue <= 67.5f)
            return RelationState.Indifferent;
        else
            return RelationState.Bad;
    }
}