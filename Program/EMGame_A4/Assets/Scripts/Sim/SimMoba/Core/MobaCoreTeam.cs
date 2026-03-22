using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MobaTeamStatistics
{
    public int _score;
    public int _kills;
    public int _towers;
    public int _dragons;
}

public class MobaCoreTeam : MobaCoreActor
{
    public MobaTeamStatistics _statistics;
    public MobaCorePlayer[] _players;


    public List<MobaTaskChunk> _taskChunkRecord;

    private MobaTaskChunk _curTaskChunk;
    public MobaTaskChunk CurTaskChunk
    {
        get { return _curTaskChunk; }
    }

    public List<MobaTaskSequence> _taskSequences;
    public int _useIndex;

    public MobaTaskSequence TaskSequence
    {
        get
        {
            return _taskSequences[_useIndex];
        }
    }

    public void SetTactic(MobaTaskSequence taskSequence ,int index)
    {
        if (_taskSequences[index] != taskSequence)
        {
            _useIndex = index;
            _taskSequences[index] = taskSequence;
            _taskSequences[index].Init(this);
        }
    }

    /// <summary>
    /// 所在Game
    /// </summary>
    public MobaCoreGame _game;

    public EMTeam _team;

    public void Init(MobaCoreGame game,int side,EMTeam team, EMTeamMember[] members, string AIUseTactic = "")
    {
        _team = team;
        _side = side;
        _game = game;
        _players = new MobaCorePlayer[5];

        for (int i = 0; i < 5; i++)
        {
            _players[i] = new MobaCorePlayer();
            _players[i].Init(game, members[i], side, (MobaPlayerPosition)i);
        }

        _statistics = new MobaTeamStatistics();
        _taskChunkRecord = new List<MobaTaskChunk>();

        InitTactic();
    }

    public void Tick(int tickCount)
    {
        ResetTaskChunck(tickCount);

        if (CurTaskChunk == null)
            return;

        //update task priority,higher priority will can take the lower priority excutor. 
        List<MobaTaskUnit> taskUnitUpdate = new List<MobaTaskUnit>();
        for (int i = 0; i < CurTaskChunk.DynamicMobaTask.Count; i++)
        {
            MobaTaskUnit taskUnit = CurTaskChunk.DynamicMobaTask[i];
            taskUnit._mobaTask._priority = 100000 - i;
            taskUnitUpdate.Add(taskUnit);
        }

        taskUnitUpdate.Sort((x, y) => y._mobaTask._priority.CompareTo(x._mobaTask._priority));

        for (int i = 0; i < taskUnitUpdate.Count; i++)
        {
            MobaTaskUnit taskUnit = taskUnitUpdate[i];
            if (taskUnit._mobaTask.NeedUpdate())
            {
                taskUnit._mobaTask.Done();
                if (taskUnit._mobaTask.ComputeSuccessRate())
                    taskUnit._mobaTask.AssginTask();
            }

        }
    }

    public MobaEventController.EventType InEvent()
    {
        foreach (var p in _players)
        {
            if (p.mobaEvent != null)
            {
                return p.mobaEvent._type;
            }
        }

        return MobaEventController.EventType.None;
    }

    public List<MobaCorePlayer> GetInEventPlayer()
    {
        List<MobaCorePlayer> result = new List<MobaCorePlayer>();
        foreach (var p in _players)
        {
            if (p.mobaEvent != null)
            {
                result.Add(p);
            }
        }
        return result;
    }

    /// <summary>
    /// 转阶段时改变队伍player的精神阀值
    /// </summary>
    /// <param name="period"></param>
    public void ChangePeriod(MobaEventController.Period period)
    {
        float retain = 0;
        //TODO 从配置获取阀值
        switch(period)
        {
            case MobaEventController.Period.Early:
                retain = 60;
                break;
            case MobaEventController.Period.Middle:
                retain = 40;
                break;
            default:
                retain = 0;
                break;
        }

        foreach (var player in _players)
        {
            player._spiritRetain = retain;
        }
    }

    public int GetDeadCount()
    {
        int count = 0;
        foreach(var p in _players)
        {
            if(p.IsDead())
            {
                count++;
            }
        }
        return count;
    }

    /// <summary>
    /// 获取正在push指定lane的player
    /// </summary>
    /// <param name="lane"></param>
    /// <returns></returns>
    public List<MobaCorePlayer> GetPlayersOnLane(MobaCoreLane lane)
    {
        List<MobaCorePlayer> result = new List<MobaCorePlayer>();
        foreach (var player in _players)
        {
            if(null != player.CurrentRealTask && player.CurrentRealTask._taskData._targetIndex == (int)lane)
            {
                result.Add(player);
            }
        }

        return result;
    }

    public void InitTactic()
    {

        MobaTaskChunk chunk = new MobaTaskChunk();
        //chunk.DynamicMobaTask.Add(new MobaTaskUnit(MOBATaskType.TaskProtectTower, "0", new List<MobaPlayerPosition>() { MobaPlayerPosition.top, MobaPlayerPosition.jungle, MobaPlayerPosition.mid, MobaPlayerPosition.adc, MobaPlayerPosition.support }, MOBATaskExecuteMannerType.VeryHigh));
        chunk.DynamicMobaTask.Add(new MobaTaskUnit(MOBATaskType.TaskPushLane, "0", new List<MobaPlayerPosition>() { MobaPlayerPosition.top }, MOBATaskExecuteMannerType.VeryHigh));
        chunk.DynamicMobaTask.Add(new MobaTaskUnit(MOBATaskType.TaskPushLane, "1", new List<MobaPlayerPosition>() { MobaPlayerPosition.mid }, MOBATaskExecuteMannerType.VeryHigh));
        chunk.DynamicMobaTask.Add(new MobaTaskUnit(MOBATaskType.TaskPushLane, "2", new List<MobaPlayerPosition>() { MobaPlayerPosition.adc, MobaPlayerPosition.support }, MOBATaskExecuteMannerType.VeryHigh));
        List<MobaTaskChunk> chunks = new List<MobaTaskChunk>();
        chunks.Add(chunk);

        MobaTaskSequence sequence = new MobaTaskSequence() { _dynamicMobaTaskChunks = chunks };

        _taskSequences = new List<MobaTaskSequence>();
        _taskSequences.Add(sequence);
        _useIndex = 0;
        
        //MobaTaskSequence sequence = null;

        //if(RecordTacticChunks != null)//replay data
        //{
        //    sequence = new MobaTaskSequence();
        //    sequence._dynamicMobaTaskChunks = new List<MobaTaskChunk>();
        //    for (int i = 0; i < RecordTacticChunks.Count; i++)
        //    {
        //        sequence._dynamicMobaTaskChunks.Add(RecordTacticChunks[i]);
        //    }

        //    _taskSequences = new List<MobaTaskSequence>();
        //    _taskSequences.Add(sequence);
        //    _useIndex = 0;
        //}
        //else if (_team.IsPlayerTeam())//player team
        //{
        //    _taskSequences = new List<MobaTaskSequence>();
        //    foreach (var t in GameManager.Instance._game._tacticManager._tactics)
        //    {
        //        _taskSequences.Add(t.Clone() as MobaTaskSequence);
        //    }

        //    _taskSequences.Add(new MobaTaskSequence() { _dynamicMobaTaskChunks = chunks });
        //    _useIndex = GameManager.Instance._game._tacticManager._currentTacticIndex;
        //    sequence = GameManager.Instance._game._tacticManager.GetCurentTactic();
        //}
        //else if (null == _team._data.tactics || _team._data.tactics.Count <= 0)// ai team
        //{
        //    sequence = EMTacticManager.LoatDefaultTacticData();
        //    _taskSequences = new List<MobaTaskSequence>();
        //    _taskSequences.Add(sequence);
        //    _useIndex = 0;
        //}
        //else
        //{
        //    if (AIUseTactic == "")
        //    {
        //        sequence = EMTacticManager.LoatTacticData(_team._data.tactics[0]);
        //    }
        //    else
        //    {
        //        sequence = EMTacticManager.LoatTacticData(AIUseTactic);
        //    }
        //    _taskSequences = new List<MobaTaskSequence>();
        //    _taskSequences.Add(sequence);
        //    _useIndex = 0;
        //}

        if (sequence == null)
        {
            Utility.LogError("Load DynamicMobaTacticSequence Failed.");
        }

        TaskSequence.Init(this);
    }

    bool ResetTaskChunck(int tickCount)
    {
        int timeM = _game.RealTimeMinute;

        if (TaskSequence._isInit == false)
            TaskSequence.Init(this);

        for (int i = TaskSequence._dynamicMobaTaskChunks.Count - 1; i >= 0; i--)
        {
            MobaTaskChunk chunk = TaskSequence._dynamicMobaTaskChunks[i];

            if (timeM >= chunk._gameTime)
            {
                if (CurTaskChunk != chunk)
                {
                    //task chunk changed done the pervious task chunk
                    if (CurTaskChunk != null)
                    {
                        foreach (var taskUnit in CurTaskChunk.DynamicMobaTask)
                        {
                            taskUnit._mobaTask.UnLock();
                            taskUnit._mobaTask.Done();
                        }
                    }

                    chunk._fristTickTime = tickCount;
                    _taskChunkRecord.Add(chunk);
                    _curTaskChunk = chunk;
                }
                return true;
            }
        }

        return false;
    }

    public void RebuildPlayerTask(MobaCorePlayer player)
    {
        List<MobaTaskUnit> taskUnitUpdate = new List<MobaTaskUnit>();
        for (int i = 0; i < CurTaskChunk.DynamicMobaTask.Count; i++)
        {
            MobaTaskUnit taskUnit = CurTaskChunk.DynamicMobaTask[i];
            taskUnit._mobaTask._priority = 100000 - i;
            taskUnitUpdate.Add(taskUnit);
        }

        taskUnitUpdate.Sort((x, y) => y._mobaTask._priority.CompareTo(x._mobaTask._priority));

        for (int i = 0; i < taskUnitUpdate.Count; i++)
        {
            MobaTaskUnit taskUnit = taskUnitUpdate[i];
            if (taskUnit._mobaTask._taskData._excutePlayers.Contains(player))
                player.AssignTask(taskUnit._mobaTask);
        }
    }


    #region Utlity
    public float GetTeamMoney()
    {
        float num = 0;
        for (int i = 0; i < _players.Length; i++)
        {
            num += _players[i].GoldHave;
        }
        return num;
    }
    #endregion
}
