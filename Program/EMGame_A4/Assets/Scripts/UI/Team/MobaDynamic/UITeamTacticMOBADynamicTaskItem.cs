using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System;
using XL.Game.Language;

public class UITeamTacticMOBADynamicTaskItem : MonoBehaviour
{
    public GameObject _taskTypeFixed, _taskTargetFixed;
    public Dropdown _taskTypeDD;
    public Dropdown _targetDD;
    public List<Toggle> _actionPlayersDDs;
    public Dropdown _mannerDD;
    public Button _upBtn;
    public Button _downBtn;
    public Button _deleteItemBtn;

    public MOBATaskType MobaTaskType
    {
        get
        {
            return _mobaTaskType;
        }
    }

    public string TargetStr
    {
        get
        {
            return _targetDD.options[_targetDD.value].text;
        }
    }

    public int TargetIndex
    {
        get
        {
            return _targetDD.value;
        }
    }

    public List<MobaPlayerPosition> ActionPlayerPositions
    {
        get
        {
            List<MobaPlayerPosition> tempList = new List<MobaPlayerPosition>();
            for (int i = 0; i < 5; i++)
            {
                if (_actionPlayersDDs[i].isOn)
                {
                    tempList.Add((MobaPlayerPosition)i);
                }
            }
            return tempList;
        }
    }

    public int MannerTypeIndex
    {
        get
        {
            return _mannerDD.value;
        }
    }

    bool _isInited = false;
    MOBATaskType _mobaTaskType;

    MobaTaskUnit _taskUnit;
    MobaTaskChunk _taskChunk;

    public GameObject _activeEffect;
    public GameObject[] _excutorEffect;

    void Awake()
    {
        _deleteItemBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnItemDel);
        _upBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, UpStep);
        _downBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, DownStep);
        _taskTypeDD.onValueChanged.AddListener(OnTaskTypeChanged);
    }

    void Update()
    {
        Utility.SetActive(_activeEffect, false);
        foreach (var player in _excutorEffect)
        {
            Utility.SetActive(player, false);
        }

        if (_taskUnit != null && _taskUnit._mobaTask != null)
        {
            if (_taskUnit._mobaTask._taskData._assignStat == MobaTaskAssignStat.active)
            {
                Utility.SetActive(_activeEffect,true);
                foreach (var player in _taskUnit._mobaTask._taskData._excutePlayers)
                {
                    Utility.SetActive(_excutorEffect[(int)player._playerPosition],true);
                }
            }
        }
    }

    void UpStep()
    {
        int upIndex = transform.GetSiblingIndex() - 1;//上一个item的index
        transform.SetSiblingIndex(upIndex);

        transform.parent.GetComponent<UITeamTacticMOBADynamicChunkItem>().CheakTaskItemBtnState();
    }

    void DownStep()
    {
        int downIndex = transform.GetSiblingIndex() + 1;//下一个item的index
        transform.SetSiblingIndex(downIndex);

        transform.parent.GetComponent<UITeamTacticMOBADynamicChunkItem>().CheakTaskItemBtnState();
    }

    void InitUIData(MOBATaskType mobaTaskType)
    {
        _mobaTaskType = mobaTaskType;
        SetTargetData(mobaTaskType);
        SetActionPlayersData();
        SetMannerData();
        _isInited = true;
    }

    void SetTaskTypeData(MOBATaskType mobaTaskType)
    {
        _taskTypeDD.ClearOptions();
        Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();
        List<string> names = MobaTaskSequence.GetMOBATaskTypeList();
        for (int i = 0; i < names.Count; i++)
        {
            dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("word.mcm_" + names[i])));
        }
        _taskTypeDD.AddOptions(dropData.options);
        _taskTypeDD.value = (int)mobaTaskType - (int)MOBATaskType.TaskUseCanAdd -1;
    }

    void SetTargetData(MOBATaskType mobaTaskType)
    {
        if ((int)mobaTaskType <= (int)MOBATaskType.TaskUseCanAdd)
            return;

        _targetDD.ClearOptions();
        //_targetDD.AddOptions(GetMOBATaskTargetList(_mobaTaskType));
        Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();
        List<string> names = MobaTaskSequence.GetMOBATaskTargetList(_mobaTaskType);
        for (int i = 0; i < names.Count; i++)
        {
            dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("word.mcm_" + names[i])));
        }
        _targetDD.AddOptions(dropData.options);
        _targetDD.value = 0;

    }

    void SetActionPlayersData()
    {
        foreach (Toggle dd in _actionPlayersDDs)
        {
            dd.isOn = false;
        }
    }

    void SetMannerData()
    {
        _mannerDD.ClearOptions();
        Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();
        List<string> names = MobaTaskSequence.GetMOBATaskMannerList();
        for (int i = 0; i < names.Count; i++)
        {
            dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("word.mcm_" + names[i])));
        }
        _mannerDD.AddOptions(dropData.options);
        _mannerDD.value = 2;
    }

    public void Show(MobaTaskUnit taskUnit,MobaTaskChunk taskChunk)
    {
        this.gameObject.SetActive(true);
        transform.parent.GetComponent<UITeamTacticMOBADynamicChunkItem>().CheakTaskItemBtnState();

        _taskUnit = taskUnit;
        _taskChunk = taskChunk;

        _mobaTaskType = (MOBATaskType)Enum.Parse(typeof(MOBATaskType), _taskUnit._taskTypeStr);
        InitUIData(_mobaTaskType);

        _taskTypeDD.gameObject.SetActive(false);
        _taskTypeFixed.gameObject.SetActive(false);
        _targetDD.gameObject.SetActive(false);
        _taskTargetFixed.gameObject.SetActive(false);

        if (_mobaTaskType == MOBATaskType.TaskProtectTower)
        {
            //task type
            _taskTypeFixed.gameObject.SetActive(true);
            string name = Language.Instance.GetText("word.mcm_" + _mobaTaskType.ToString());
            _taskTypeFixed.transform.GetChild(0).GetComponent<Text>().text = name;
            Utility.SetActive(_deleteItemBtn.gameObject, false);

        }
        else if (_mobaTaskType == MOBATaskType.TaskPushLane)
        {
            _taskTypeFixed.gameObject.SetActive(true);
            string name = Language.Instance.GetText("word.mcm_" + _mobaTaskType.ToString());
            _taskTypeFixed.transform.GetChild(0).GetComponent<Text>().text = name;

            MobaCoreLane lan = (MobaCoreLane)(int.Parse(_taskUnit._targetStr));
            _taskTargetFixed.gameObject.SetActive(true);
            string target = Language.Instance.GetText("word.mcm_" + lan.ToString());
            _taskTargetFixed.transform.GetChild(0).GetComponent<Text>().text = target;

            Utility.SetActive(_deleteItemBtn.gameObject, false);
        }
        else
        {
            _taskTypeDD.gameObject.SetActive(true);
            _targetDD.gameObject.SetActive(true);
            Utility.SetActive(_deleteItemBtn.gameObject, true);

            SetTaskTypeData(_mobaTaskType);
            _targetDD.value = int.Parse(taskUnit._targetStr);
        }

        for (int i = 0; i < taskUnit._mustExcutePlayers.Count; ++i)
        {
            _actionPlayersDDs[(int)(taskUnit._mustExcutePlayers[i])].isOn = true;
        }
        _mannerDD.value = (int)(MOBATaskExecuteMannerType)Enum.Parse(typeof(MOBATaskExecuteMannerType), _taskUnit._mannerTypeStr);

    }

    public MobaTaskUnit SaveData()
    {
        if (_mobaTaskType == MOBATaskType.TaskProtectTower || _mobaTaskType == MOBATaskType.TaskPushLane)
        {
            //_taskTypeStr and  _targetStr no changed
        }
        else
        {
            _taskUnit._taskTypeStr = this.MobaTaskType.ToString();
            _taskUnit._targetStr = TargetIndex.ToString();
        }

        _taskUnit._mustExcutePlayers = ActionPlayerPositions;
        _taskUnit._mannerTypeStr = ((MOBATaskExecuteMannerType)MannerTypeIndex).ToString();

        if((int)this.MobaTaskType > (int)MOBATaskType.TaskUseCanAdd)
        {
            if (_taskUnit._mustExcutePlayers.Count == 0)
            {
                OnItemDel();
            }
        }

        return _taskUnit;
    }

    void OnTaskTypeChanged(int value)
    {
        InitUIData((MOBATaskType)(_taskTypeDD.value+(int)MOBATaskType.TaskUseCanAdd + 1));
    }

    void OnItemDel()
    {
        if(this.MobaTaskType!= MOBATaskType.TaskPushLane && this.MobaTaskType!= MOBATaskType.TaskProtectTower)
        {
            _taskChunk.DynamicMobaTask.Remove(_taskUnit);
            _taskUnit = null;
            this.gameObject.SetActive(false);
            transform.parent.GetComponent<UITeamTacticMOBADynamicChunkItem>().CheakTaskItemBtnState();
        }
    }
}
