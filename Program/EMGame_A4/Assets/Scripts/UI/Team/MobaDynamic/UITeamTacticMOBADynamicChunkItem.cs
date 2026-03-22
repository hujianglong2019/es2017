using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UITeamTacticMOBADynamicChunkItem : MonoBehaviour
{
    public List<Dropdown> _mobaPlayerBackBses;
    public Button _btnAddTask;

    public GameObject _tacticActived;
    public bool _isInited = false;

    public MobaTaskChunk _taskChunk;

    #region Task

    public UITeamTacticMOBADynamicTaskItem _defaultTaskItem;

    public List<UITeamTacticMOBADynamicTaskItem> _taskItems;

    void UpdateTaskItemPosition()
    {
        if (_taskItems == null)
            _taskItems = new List<UITeamTacticMOBADynamicTaskItem>();

        List<UITeamTacticMOBADynamicTaskItem> newTaskItems = new List<UITeamTacticMOBADynamicTaskItem>();
        newTaskItems.AddRange(_taskItems);

        for (int i = 0; i < _taskItems.Count; i++)
        {
            UITeamTacticMOBADynamicTaskItem it = _taskItems[i];
            if (!it.gameObject.activeSelf)
            {
                it.transform.SetAsLastSibling();
                newTaskItems.Remove(it);
                newTaskItems.Insert(newTaskItems.Count, it);
            }
        }
        _taskItems = newTaskItems;
        _taskItems.Sort((x, y) => x.transform.GetSiblingIndex().CompareTo(y.transform.GetSiblingIndex()));
        _btnAddTask.transform.parent.SetAsLastSibling();
    }

    public UITeamTacticMOBADynamicTaskItem GetTaskItem()
    {
        UpdateTaskItemPosition();

        UITeamTacticMOBADynamicTaskItem taskItem = null;
        for (int i=0;i< _taskItems.Count;i++)
        {
            UITeamTacticMOBADynamicTaskItem it = _taskItems[i];
            if (!it.gameObject.activeSelf)
            {
                taskItem = it;
                break;
            }
        }

        if (taskItem == null)
        {
            taskItem = GameObject.Instantiate(_defaultTaskItem, Vector3.zero, Quaternion.identity) as UITeamTacticMOBADynamicTaskItem;
            taskItem.transform.SetParent(this.transform);
            taskItem.name = _defaultTaskItem.name + _taskItems.Count.ToString();
            taskItem.transform.localScale = new Vector3(1f, 1f, 1f);
            _btnAddTask.transform.parent.SetAsLastSibling();
            AddTaskItems(taskItem);
        }

        return taskItem;
    }

    public void AddTaskItems(UITeamTacticMOBADynamicTaskItem item)
    {
        if (_taskItems == null)
            _taskItems = new List<UITeamTacticMOBADynamicTaskItem>();

        _taskItems.Add(item);
    }

    public void OnClickAddTaskItem()
    {
        MobaTaskUnit mtu = new MobaTaskUnit();
        mtu._taskTypeStr = MOBATaskType.TaskKill.ToString();
        mtu._targetStr = ((int)MobaPlayerPosition.top).ToString();
        mtu._mustExcutePlayers = new List<MobaPlayerPosition>();
        mtu._mannerTypeStr = MOBATaskExecuteMannerType.Normal.ToString();
        _taskChunk.DynamicMobaTask.Add(mtu);
        AddTaskItem(mtu);
    }

    public void CheakTaskItemBtnState()
    {
        UpdateTaskItemPosition();
        for (int i = 0; i < _taskItems.Count; i++)
        {
            if (i == 0)
                _taskItems[i]._upBtn.interactable = false;
            else
                _taskItems[i]._upBtn.interactable = true;

            if (i == _taskItems.Count - 1)
                _taskItems[i]._downBtn.interactable = false;
            else
                _taskItems[i]._downBtn.interactable = true;
        }
    }
    #endregion

    void Awake()
    {
        _btnAddTask.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickAddTaskItem);
        _taskItems = new List<UITeamTacticMOBADynamicTaskItem>();
        _taskItems.Add(_defaultTaskItem);
    }

    void Start()
    {
        if (false == _isInited)
        {
            //data
            Init();
        }
    }

    void OnDisable()
    {
        _isInited = false;
        _taskChunk = null;
    }

    public void SaveData()
    {
        if(_isInited && _taskChunk!=null)
        {
            _taskChunk._mobaPlayerBackMannerStrs = new List<string>();
            for(int i=0;i< _mobaPlayerBackBses.Count;i++)
            {
                MOBATaskExecuteMannerType manner = (MOBATaskExecuteMannerType)_mobaPlayerBackBses[i].value;
                _taskChunk._mobaPlayerBackMannerStrs.Add(manner.ToString());
            }

            _taskChunk.DynamicMobaTask = new List<MobaTaskUnit>();
            foreach (var t in _taskItems)
            {
                if(t.gameObject.activeSelf)
                {
                    MobaTaskUnit task = t.SaveData();
                    if(task!=null)
                        _taskChunk.DynamicMobaTask.Add(task);
                }
            }
        }
    }

    void Init(bool actived = false)
    {
        for (int i = 0; i < _mobaPlayerBackBses.Count; ++i)
        {
            _mobaPlayerBackBses[i].ClearOptions();
            List<Dropdown.OptionData> options = new List<Dropdown.OptionData>();
            List<string> names = MobaTaskSequence.GetMOBATaskMannerList();
            for (int j = 0; j < names.Count; j++)
            {
                options.Add(new Dropdown.OptionData(Language.Instance.GetText("word.mcm_" + names[j])));
            }
            _mobaPlayerBackBses[i].AddOptions(options);
            _mobaPlayerBackBses[i].value = 2;
        }

        _isInited = true;

        _tacticActived.SetActive(actived);

        foreach(var it in _taskItems)
        {
            Utility.SetActive(it.gameObject, false);
        }
    }

    /// <summary>
    /// 显示 Task Chunk
    /// </summary>
    /// <param name="taskChunk"></param>
    public void Show(List<MobaTaskChunk> dmtcs,int index, bool actived = false)
    {
        _taskChunk = dmtcs[index];

        //data
        Init(actived);

        for (int i = 0; i < this._mobaPlayerBackBses.Count; ++i)
        {
            this._mobaPlayerBackBses[i].value = (int)(_taskChunk.GetMobaPlayerBackBaseMannerType(i));
        }

        foreach (MobaTaskUnit mtu in _taskChunk.DynamicMobaTask)
        {
            AddTaskItem(mtu);
        }
    }


    /// <summary>
    /// 显示 Task 
    /// </summary>
    /// <param name="taskChunk"></param>
    void AddTaskItem(MobaTaskUnit mtu)
    {
        UITeamTacticMOBADynamicTaskItem taskItem = GetTaskItem();
        //data
        taskItem.Show(mtu,_taskChunk);
    }


}
