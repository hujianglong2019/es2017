using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

public enum MOBATaskType
{
    TaskProtectTower = 0,
    TaskPushLane = 1,
    TaskUseCanAdd = 100,
    TaskKill = 101,
    TaskKillMonster = 102
}

public enum MOBATaskExecuteMannerType
{
    VeryLow,
    Low,
    Normal,
    High,
    VeryHigh,
}


/// <summary>
///  一个任务的基本单位
/// </summary> 
[System.Serializable]
public class MobaTaskUnit
{
    public string _taskTypeStr;
    public List<MobaPlayerPosition> _mustExcutePlayers;
    public string _targetStr;
    public string _mannerTypeStr;

    [NonSerialized]
    public MobaTask _mobaTask;

    public MobaTaskUnit()
    {
        _mustExcutePlayers = new List<MobaPlayerPosition>();
    }

    public MobaTaskUnit(MOBATaskType taskType, string targetStr, List<MobaPlayerPosition> excutePlayerPositions, MOBATaskExecuteMannerType mannerType)
    {
        _taskTypeStr = taskType.ToString();
        _targetStr = targetStr;
        _mustExcutePlayers = excutePlayerPositions;
        _mannerTypeStr = mannerType.ToString();
    }

    public void CreateTask(MobaCoreTeam team)
    {
        List<MobaCorePlayer> excutePlayers = new List<MobaCorePlayer>();

        foreach (MobaPlayerPosition mpp in _mustExcutePlayers)
        {
            excutePlayers.Add(team._players[(int)mpp]);
        }

        MobaTask tempNewMT = null;
        switch ((MOBATaskType)Enum.Parse(typeof(MOBATaskType), _taskTypeStr))
        {
            case MOBATaskType.TaskKill:
                tempNewMT = new DynamicTaskKill(team);
                tempNewMT._taskData._mustExcutePlayers = excutePlayers;
                tempNewMT._taskData._mannerType = (MOBATaskExecuteMannerType)Enum.Parse(typeof(MOBATaskExecuteMannerType), _mannerTypeStr);
                tempNewMT._taskData._targetIndex = int.Parse(_targetStr);
                break;

            case MOBATaskType.TaskProtectTower:
                tempNewMT = new DynamicTaskProtectTower(team);
                tempNewMT._taskData._mustExcutePlayers = excutePlayers;
                tempNewMT._taskData._mannerType = (MOBATaskExecuteMannerType)Enum.Parse(typeof(MOBATaskExecuteMannerType), _mannerTypeStr);
                tempNewMT._taskData._targetIndex = int.Parse(_targetStr);
                break;
            case MOBATaskType.TaskPushLane:
                tempNewMT = new DynamicTaskPushLane(team);
                tempNewMT._taskData._mustExcutePlayers = excutePlayers;
                tempNewMT._taskData._mannerType = (MOBATaskExecuteMannerType)Enum.Parse(typeof(MOBATaskExecuteMannerType), _mannerTypeStr);
                tempNewMT._taskData._targetIndex = int.Parse(_targetStr);
                break;
            case MOBATaskType.TaskKillMonster:
                tempNewMT = new DynamicTaskKillMonstor(team);
                tempNewMT._taskData._mustExcutePlayers = excutePlayers;
                tempNewMT._taskData._mannerType = (MOBATaskExecuteMannerType)Enum.Parse(typeof(MOBATaskExecuteMannerType), _mannerTypeStr);
                tempNewMT._taskData._targetIndex = int.Parse(_targetStr);
                break;
        }
        _mobaTask =  tempNewMT;
    }

    public MOBATaskType GetMobaTaskType()
    {
        return (MOBATaskType)Enum.Parse(typeof(MOBATaskType), _taskTypeStr);
    }
    public MOBATaskExecuteMannerType GetMannerType()
    {
        return (MOBATaskExecuteMannerType)Enum.Parse(typeof(MOBATaskExecuteMannerType), _mannerTypeStr);
    }

}


/// <summary>
///  一组任务的基本单位，时间为单位
/// </summary>
[System.Serializable]
public class MobaTaskChunk : ICloneable
{
    public int _gameTime;
    public int _fristTickTime;
    public List<string> _mobaPlayerBackMannerStrs;
    protected List<MobaTaskUnit> _dynamicMobaTask;

    public List<MobaTaskUnit> DynamicMobaTask
    {
        get
        {
            if (_dynamicMobaTask == null)
                _dynamicMobaTask = new List<MobaTaskUnit>();
            return _dynamicMobaTask;
        }

        set
        {
            _dynamicMobaTask = value;
        }
    }

    public MobaTaskChunk()
    {
        _mobaPlayerBackMannerStrs = new List<string>() { MOBATaskExecuteMannerType.Normal.ToString(),
                MOBATaskExecuteMannerType.Normal.ToString(),
                MOBATaskExecuteMannerType.Normal.ToString(),
                MOBATaskExecuteMannerType.Normal.ToString(),
                MOBATaskExecuteMannerType.Normal.ToString(),};
        _dynamicMobaTask = new List<MobaTaskUnit>();
    }

    public MOBATaskExecuteMannerType GetMobaPlayerBackBaseMannerType(int playerIndex)
    {
        if (null != _mobaPlayerBackMannerStrs
            && _mobaPlayerBackMannerStrs.Count > playerIndex)
        {
            return (MOBATaskExecuteMannerType)Enum.Parse(typeof(MOBATaskExecuteMannerType), _mobaPlayerBackMannerStrs[playerIndex]);
        }
        return MOBATaskExecuteMannerType.VeryHigh;
    }



    public object Clone()
    {
        MemoryStream ms = new MemoryStream();
        BinaryFormatter bf = new BinaryFormatter();
        bf.Serialize(ms, this);
        ms.Seek(0, 0);
        object value = bf.Deserialize(ms);
        ms.Close();
        return value;
    }
}

/// <summary>
/// 战术序列图，一场比赛的多组任务
/// </summary>
[System.Serializable]
public class MobaTaskSequence : ICloneable
{
    public string _tacticName;
    public string _tacticFileName;
    public List<MobaTaskChunk> _dynamicMobaTaskChunks;

    [NonSerialized]
    public bool _isInit = false;

    public MobaTaskSequence()
    {
        _dynamicMobaTaskChunks = new List<MobaTaskChunk>();
    }

    public object Clone()
    {
        MemoryStream ms = new MemoryStream();
        BinaryFormatter bf = new BinaryFormatter();
        bf.Serialize(ms, this);
        ms.Seek(0, 0);
        object value = bf.Deserialize(ms);
        ms.Close();
        return value;
    }


    public void Init(MobaCoreTeam team)
    {
        for (int i = 0; i < this._dynamicMobaTaskChunks.Count; ++i)
        {
            for (int j = 0; j < this._dynamicMobaTaskChunks[i].DynamicMobaTask.Count; ++j)
            {
                this._dynamicMobaTaskChunks[i].DynamicMobaTask[j].CreateTask(team);
            }
        }

        _isInit = true;
    }

    #region MOBATask param

    public static List<string> GetMOBATaskTypeList()
    {
        List<string> resultList = new List<string>() {
            MOBATaskType.TaskKill.ToString(),
            //MOBATaskType.TaskPushLane.ToString(),
            //MOBATaskType.TaskProtectTower.ToString(),
            MOBATaskType.TaskKillMonster.ToString(),
        };

        return resultList;
    }

    public static List<string> GetMOBAPlayerPositionList()
    {
        int count = Enum.GetValues(typeof(MobaPlayerPosition)).Length;
        List<string> resultList = new List<string>();

        for (int i = 0; i < count; ++i)
        {
            resultList.Add(((MobaPlayerPosition)i).ToString());
        }

        return resultList;
    }

    public static List<string> GetMOBATowerList()
    {
        int count = Enum.GetValues(typeof(MobaCoreTowerType)).Length;
        List<string> resultList = new List<string>();

        for (int i = 0; i < count; ++i)
        {
            resultList.Add(((MobaCoreTowerType)i).ToString());
        }

        return resultList;
    }

    public static List<string> GetMOBALaneList()
    {
        List<string> resultList = new List<string>() { MobaCoreLane.TopLane.ToString(), MobaCoreLane.MidLane.ToString(), MobaCoreLane.BotLane.ToString(), };
        return resultList;
    }

    //需要为每个任务类型都添加一下具体处理
    public static List<string> GetMOBATaskTargetList(MOBATaskType taskType)
    {
        switch (taskType)
        {
            case MOBATaskType.TaskKill:
                return GetMOBAPlayerPositionList();
            case MOBATaskType.TaskProtectTower:
                return GetMOBATowerList();
            case MOBATaskType.TaskPushLane:
                return GetMOBALaneList();
            case MOBATaskType.TaskKillMonster:
                return GetMOBAKillMonsterList();
        }
        return null;
    }

    public static List<string> GetMOBAKillMonsterList()
    {
        List<string> resultList = new List<string>();
        for (int i = 0; i < 3; ++i)
        {
            resultList.Add(((MobaCoreMonsterType)i).ToString());
        }
        return resultList;
    }

    public static List<string> GetMOBATaskMannerList()
    {
        int count = Enum.GetValues(typeof(MOBATaskExecuteMannerType)).Length;
        List<string> resultList = new List<string>();

        for (int i = 0; i < count; ++i)
        {
            resultList.Add(((MOBATaskExecuteMannerType)i).ToString());
        }

        return resultList;
    }

    #endregion


}

