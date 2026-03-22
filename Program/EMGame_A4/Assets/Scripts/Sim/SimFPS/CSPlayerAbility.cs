using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;


public class CSPlayerAbilityData
{
    private Dictionary<EMGameAblilityFps, float> _baseAbility, _addAbility;

    public float marksmanship { get { return _baseAbility[EMGameAblilityFps.marksmanship] + _addAbility[EMGameAblilityFps.marksmanship]; } } //枪法
    public float agility { get { return _baseAbility[EMGameAblilityFps.agility] + _addAbility[EMGameAblilityFps.agility]; } } //身法
    public float mentality { get { return _baseAbility[EMGameAblilityFps.mentality] + _addAbility[EMGameAblilityFps.mentality]; } } //意识
    public float response { get { return _baseAbility[EMGameAblilityFps.response] + _addAbility[EMGameAblilityFps.response]; } } //反应
    public float tacticability { get { return _baseAbility[EMGameAblilityFps.tacticability] + _addAbility[EMGameAblilityFps.tacticability]; } } //战术能力

    public CSPlayerAbilityData(EMTeamMember member, EMGamePositionFPS ingamePosition)
    {
        float notPositionDebuffer = LuaManager.Instance.GetPositionDebuffer();
        foreach (var p in member.FpsPositon)
        {
            if (p == ingamePosition)
            {
                notPositionDebuffer = 1;
                break;
            }
        }

        _baseAbility = new Dictionary<EMGameAblilityFps, float>();
        _addAbility = new Dictionary<EMGameAblilityFps, float>();

        float marksmanship = member.GetAblilityFps(EMGameAblilityFps.marksmanship) * notPositionDebuffer;
        float agility = member.GetAblilityFps(EMGameAblilityFps.agility) * notPositionDebuffer;
        float mentality = member.GetAblilityFps(EMGameAblilityFps.mentality) * notPositionDebuffer;
        float response = member.GetAblilityFps(EMGameAblilityFps.response) * notPositionDebuffer;
        float tacticability = member.GetAblilityFps(EMGameAblilityFps.tacticability) * notPositionDebuffer;
 

        _baseAbility.Add(EMGameAblilityFps.marksmanship, marksmanship);
        _baseAbility.Add(EMGameAblilityFps.agility, agility);
        _baseAbility.Add(EMGameAblilityFps.mentality, mentality);
        _baseAbility.Add(EMGameAblilityFps.response, response);
        _baseAbility.Add(EMGameAblilityFps.tacticability, tacticability);

    
        _addAbility.Add(EMGameAblilityFps.marksmanship, 0);
        _addAbility.Add(EMGameAblilityFps.agility, 0);
        _addAbility.Add(EMGameAblilityFps.mentality, 0);
        _addAbility.Add(EMGameAblilityFps.response, 0);
        _addAbility.Add(EMGameAblilityFps.tacticability, 0);

    }
}
