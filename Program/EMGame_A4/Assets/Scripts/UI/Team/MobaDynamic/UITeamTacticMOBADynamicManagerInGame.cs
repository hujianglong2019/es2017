using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UITeamTacticMOBADynamicManagerInGame : MonoBehaviour
{
    public Text _curTacticName;
    public Dropdown _tacticTemplateDropdown;
    public UITeamTacticMOBADynamicChunkItem _chunkShowItem;
    public UIScrollView2 _tacticChunkScrollView;

    public MobaTaskSequence _taskSequence;

    [HideInInspector]
    public List<MobaTaskSequence> _taskSequences;
    [HideInInspector]
    public int _sequenceIndex;

    public Button _okBtn, _cancelBtn;

    private MobaCoreTeam _team;

    void Awake()
    {
        _tacticTemplateDropdown.onValueChanged.AddListener(OnTacticSelectChange);
        _tacticChunkScrollView.Init(new UIScrollView2.ItemUpdateDeleget(OnUpdateChunkItemInfo));
        _okBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnOK);
        _cancelBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnCancel);
    }

    protected virtual void OnTacticSelectChange(int value)
    {
        Show(_team,_taskSequences, value);
    }

    bool OnUpdateChunkItemInfo(bool init,int index,GameObject obj)
    {
        if (init)
            return false;

        if(index>= _taskSequence._dynamicMobaTaskChunks.Count)
            return false;
        obj.GetComponent<UITeamTacticMOBADynamicChunkInfoItem>().OnClickChunk = OnChunkInfoSelected;
        obj.GetComponent<UITeamTacticMOBADynamicChunkInfoItem>().Show(this, _taskSequence._dynamicMobaTaskChunks[index], index);

        return true;
    }

    protected void OnChunkInfoSelected(int index)
    {
        _chunkShowItem.SaveData();
        _tacticChunkScrollView.SelectedIndex = index;
        _chunkShowItem.Show(_taskSequence._dynamicMobaTaskChunks, index);
    }

    public void ChunkTimeChanged()
    {
        bool isOk = true;
        foreach(var it in _tacticChunkScrollView._items)
        {
            if (!it.gameObject.activeSelf)
                continue;
           
            bool timeOK =   it.GetComponent<UITeamTacticMOBADynamicChunkInfoItem>().OnChunkTimeChange();
            if (timeOK == false && isOk == true)
                isOk = false;
        }
        _okBtn.interactable = isOk;
    }

    public void Show(MobaCoreTeam team ,List<MobaTaskSequence> taskSequences,int showIndex)
    {
        _team = team;
        _okBtn.interactable = true;
        _taskSequences = taskSequences;
        _sequenceIndex = showIndex;
        _taskSequence = _taskSequences[showIndex].Clone() as MobaTaskSequence;

        //if ingame have task,need assgin it for show inactive task
        for(int i=0;i< _taskSequence._dynamicMobaTaskChunks.Count; i++)
        {
            MobaTaskChunk chunk = _taskSequence._dynamicMobaTaskChunks[i];
            MobaTaskChunk sourceChunk = _taskSequences[showIndex]._dynamicMobaTaskChunks[i];
            for(int j=0; j< sourceChunk.DynamicMobaTask.Count;j++)
            {
                if(chunk.DynamicMobaTask[j]!=null)
                    chunk.DynamicMobaTask[j]._mobaTask = sourceChunk.DynamicMobaTask[j]._mobaTask;
            }
        }

        for (int i = 0; i < _taskSequence._dynamicMobaTaskChunks.Count; i++)
        {
            for (int j = _taskSequence._dynamicMobaTaskChunks[i].DynamicMobaTask.Count -1; j>=0; j--)
            {
                if (_taskSequence._dynamicMobaTaskChunks[i].DynamicMobaTask[j] == null)
                    _taskSequence._dynamicMobaTaskChunks[i].DynamicMobaTask.RemoveAt(j);
            }
        }

        Utility.SetActive(this.gameObject, true);

        _tacticTemplateDropdown.ClearOptions();
        Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();
        for (int i = 0; i < _taskSequences.Count; i++)
        {
            dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText(_taskSequences[i]._tacticName)));
        }
        _tacticTemplateDropdown.AddOptions(dropData.options);
        _tacticTemplateDropdown.value = showIndex;

        _curTacticName.ShowText(_taskSequence._tacticName);
        _tacticChunkScrollView.Reload(_taskSequence._dynamicMobaTaskChunks.Count);

        int selectIndex = 0;
        if(_team!=null && _team._game!=null)
        {
            int timeM = _team._game.RealTimeMinute;

            for (int i = _taskSequence._dynamicMobaTaskChunks.Count - 1; i >= 0; i--)
            {
                if (timeM >= _taskSequence._dynamicMobaTaskChunks[i]._gameTime)
                {
                    selectIndex = i;
                    break;
                }
            }

        }

        _tacticChunkScrollView.SelectedIndex = selectIndex;
        OnChunkInfoSelected(_tacticChunkScrollView.SelectedIndex);

        ChunkTimeChanged();
    }

 
    /// <summary>
    /// 增加 Task Chunk
    /// </summary>
    public void AddNewChunkItem(int insertIndex)
    {
        MobaTaskChunk chunk = new MobaTaskChunk();
        if (insertIndex < _taskSequence._dynamicMobaTaskChunks.Count)
        {
            chunk._gameTime = _taskSequence._dynamicMobaTaskChunks[insertIndex]._gameTime + 1;
        }

        MobaTaskUnit defenceTowerTask = new MobaTaskUnit();
        defenceTowerTask._taskTypeStr = MOBATaskType.TaskProtectTower.ToString();
        defenceTowerTask._targetStr = ((int)MobaCoreTowerType.Any).ToString();
        defenceTowerTask._mustExcutePlayers = new List<MobaPlayerPosition>() { MobaPlayerPosition.top, MobaPlayerPosition.jungle, MobaPlayerPosition.mid, MobaPlayerPosition.adc, MobaPlayerPosition.support };
        defenceTowerTask._mannerTypeStr = MOBATaskExecuteMannerType.Normal.ToString();
        chunk.DynamicMobaTask.Add(defenceTowerTask);


        MobaTaskUnit topTask = new MobaTaskUnit();
        topTask._taskTypeStr = MOBATaskType.TaskPushLane.ToString();
        topTask._targetStr = ((int)MobaCoreLane.TopLane).ToString();
        topTask._mustExcutePlayers = new List<MobaPlayerPosition>() { MobaPlayerPosition.top};
        topTask._mannerTypeStr = MOBATaskExecuteMannerType.Normal.ToString();
        chunk.DynamicMobaTask.Add(topTask);

        MobaTaskUnit midTask = new MobaTaskUnit();
        midTask._taskTypeStr = MOBATaskType.TaskPushLane.ToString();
        midTask._targetStr = ((int)MobaCoreLane.MidLane).ToString();
        midTask._mustExcutePlayers = new List<MobaPlayerPosition>() { MobaPlayerPosition.mid };
        midTask._mannerTypeStr = MOBATaskExecuteMannerType.Normal.ToString();
        chunk.DynamicMobaTask.Add(midTask);

        MobaTaskUnit botTask = new MobaTaskUnit();
        botTask._taskTypeStr = MOBATaskType.TaskPushLane.ToString();
        botTask._targetStr = ((int)MobaCoreLane.BotLane).ToString();
        botTask._mustExcutePlayers = new List<MobaPlayerPosition>() { MobaPlayerPosition.adc, MobaPlayerPosition.support };
        botTask._mannerTypeStr = MOBATaskExecuteMannerType.Normal.ToString();
        chunk.DynamicMobaTask.Add(botTask);

        if (_taskSequence._dynamicMobaTaskChunks.Count <= 0)
            insertIndex = 0;
        else if (_taskSequence._dynamicMobaTaskChunks.Count < insertIndex)
            insertIndex = _taskSequence._dynamicMobaTaskChunks.Count;
        else insertIndex += 1;

        _taskSequence._dynamicMobaTaskChunks.Insert(insertIndex,chunk);

        _tacticChunkScrollView.Reload(_taskSequence._dynamicMobaTaskChunks.Count);
        _tacticChunkScrollView.SelectedIndex = insertIndex;

        OnChunkInfoSelected(_tacticChunkScrollView.SelectedIndex);
    }

    /// <summary>
    /// 删除 Task Chunk
    /// </summary>
    /// <param name="taskChunk"></param>
    public void DeleteChunkItem(MobaTaskChunk taskChunk,int index)
    {
        _taskSequence._dynamicMobaTaskChunks.Remove(taskChunk);

        if (_taskSequence._dynamicMobaTaskChunks.Count == 0)
        {
            AddNewChunkItem(0);
        }
        else
        {
            _tacticChunkScrollView.Reload(_taskSequence._dynamicMobaTaskChunks.Count);
            if(index == 0)
                _tacticChunkScrollView.SelectedIndex = 0;
            else _tacticChunkScrollView.SelectedIndex = index - 1;
            OnChunkInfoSelected(_tacticChunkScrollView.SelectedIndex);
        }
        
    }

 

    public virtual void OnCancel()
    {
        gameObject.SetActive(false);

        if(MobaGame.Exists)
            MobaGame.Instance.ShowBlurEffect(false);

        if(UITeamDetailsDynamicManager.Exists)
            UITeamDetailsDynamicManager.Instance.Close();
    }

    /// <summary>
    /// 保存战术
    /// </summary>
    public virtual void OnOK()
    {
        _chunkShowItem.SaveData();
        _team.SetTactic(_taskSequence, _sequenceIndex);
        MobaUIController.Instance.EndTacticPause();
        OnCancel();
    }
}
