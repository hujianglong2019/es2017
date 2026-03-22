using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UITeamTacticMOBADynamicManager : UITeamTacticMOBADynamicManagerInGame
{
    public UITeamTacticMOBACreate _uiCreate;
    private Action<bool> _callback;
    private bool _createNewTactic;

    public void CreateTactic(Action<bool> callback)
    {
        _callback = callback;
        _taskSequence = new MobaTaskSequence();
        _taskSequence._tacticName = Language.Instance.GetText("word.mcm_newtactic");

        if (_taskSequence._dynamicMobaTaskChunks.Count == 0)
        {
            AddNewChunkItem(0);
        }

        List<MobaTaskSequence> sequence = new List<MobaTaskSequence>();
        sequence.AddRange(GameManager.Instance._game._tacticManager._tactics);
        sequence.Insert(0,_taskSequence);
        Show(null,sequence, 0);
        _createNewTactic = true;
    }

    public void EditTactic(List<MobaTaskSequence> sequence, int editIndex, Action<bool> callback)
    {
        _callback = callback;
        Show(null,sequence, editIndex);
        _createNewTactic = false;
    }

    protected override void OnTacticSelectChange(int value)
    {
        Refresh(_taskSequences[value]);
    }

    public void Refresh(MobaTaskSequence taskSequences)
    {
        _okBtn.interactable = true;
        _taskSequence = taskSequences;
        _tacticChunkScrollView.Reload(_taskSequence._dynamicMobaTaskChunks.Count);
        _tacticChunkScrollView.SelectedIndex = 0;
        OnChunkInfoSelected(_tacticChunkScrollView.SelectedIndex);
    }

    public override void OnOK()
    {
        if (_createNewTactic)
            _uiCreate.Show(_taskSequence._tacticName);
        else SaveEditTactic();
    }

    public void SaveCreateTactic(string name)
    {
        _chunkShowItem.SaveData();
        _taskSequence._tacticName = name;
        GameManager.Instance._game._tacticManager.AddUserTactic(_taskSequence);
        if (null != _callback)
            _callback(false);
        gameObject.SetActive(false);
    }

    public void SaveEditTactic()
    {
        _chunkShowItem.SaveData();
        _taskSequences[_sequenceIndex] = _taskSequence;

        GameManager.Instance._game._tacticManager._userTactics[_sequenceIndex] = _taskSequence;

        GameManager.Instance._game._tacticManager._currentTacticIndex = _sequenceIndex;

#if UNITY_EDITOR
        if(_taskSequences[_sequenceIndex]._tacticFileName!=null)
        {
            EMTacticManager.SaveTacticData(_taskSequences[_sequenceIndex], _taskSequences[_sequenceIndex]._tacticFileName);
        }
#endif
        if (null != _callback)
            _callback(true);
        gameObject.SetActive(false);
    }

}
