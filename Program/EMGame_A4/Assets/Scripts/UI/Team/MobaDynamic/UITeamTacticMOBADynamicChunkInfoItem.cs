using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UITeamTacticMOBADynamicChunkInfoItem : UIScrollView2Item
{
    public UnityEngine.Events.UnityAction<int> OnClickChunk;
    private Button _btn;
    public Button _addChunkBtn, _deleteChunkBtn;
    public GameObject _warning;
    private UITeamTacticMOBADynamicManagerInGame _uiTeamTacticMOBADynamicManager;
    private MobaTaskChunk _taskChunk;
    private int _taskChunkIndex;

    public Button _timeAdd;
    public Button _timeSub;
    public InputField _inputField;

    void Awake()
    {
        _btn = this.gameObject.GetComponent<Button>();
        _btn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClick);
        _timeAdd.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, AddTime);
        _timeSub.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, SubTime);
        _addChunkBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnAddChunkItem);
        _deleteChunkBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnDelChunkItem);
    }

    void AddTime()
    {
        _taskChunk._gameTime++;
        _inputField.text = _taskChunk._gameTime.ToString();
    }

    void SubTime()
    {
        if (_taskChunk._gameTime > 0)
        {
            _taskChunk._gameTime--;
            _inputField.text = _taskChunk._gameTime.ToString();
        }
    }

    void OnTimeChanged(string str)
    {
        _taskChunk._gameTime = int.Parse(_inputField.text);
        _uiTeamTacticMOBADynamicManager.ChunkTimeChanged();
    }

    public override void Selected(bool value)
    {
        base.Selected(value);

        //if(value)
        //{
        //   Utility.SetActive(_addChunkBtn.gameObject,true);
        //   Utility.SetActive(_deleteChunkBtn.gameObject,true);
        //}
        //else
        //{
        //    Utility.SetActive(_addChunkBtn.gameObject, false);
        //    Utility.SetActive(_deleteChunkBtn.gameObject, false);
        //}
    }

    void OnClick()
    {
        if (OnClickChunk != null)
            OnClickChunk(_taskChunkIndex);
    }

    public bool OnChunkTimeChange()
    {
        if (_uiTeamTacticMOBADynamicManager == null && !this.gameObject.activeSelf)
            return true;

        int totalChunkCount =  _uiTeamTacticMOBADynamicManager._taskSequence._dynamicMobaTaskChunks.Count;
 
        if (_taskChunkIndex < totalChunkCount-1)
        {
            int nextChunk = _taskChunkIndex+1;
            if (_taskChunk._gameTime >= _uiTeamTacticMOBADynamicManager._taskSequence._dynamicMobaTaskChunks[nextChunk]._gameTime)
            {
                Utility.SetActive(_warning.gameObject, true);
                return false;
            }
        }
         
        if (_taskChunkIndex > 0)
        {
            int lastChunk = _taskChunkIndex - 1;
            if (_taskChunk._gameTime <= _uiTeamTacticMOBADynamicManager._taskSequence._dynamicMobaTaskChunks[lastChunk]._gameTime)
            {
                Utility.SetActive(_warning.gameObject, true);
                return false;
            }
        }
            
        Utility.SetActive(_warning.gameObject, false);
        return true;
    }

    public void Show(UITeamTacticMOBADynamicManagerInGame  manager , MobaTaskChunk mobaTaskChunk ,int index)
    {
        _uiTeamTacticMOBADynamicManager = manager;
        _taskChunk = mobaTaskChunk;
        _inputField.onValueChanged.RemoveAllListeners();
        _inputField.text = mobaTaskChunk._gameTime.ToString();
        _taskChunkIndex = index;
        _inputField.onValueChanged.AddListener(OnTimeChanged);
    }

    void OnAddChunkItem()
    {
        _uiTeamTacticMOBADynamicManager.AddNewChunkItem(_taskChunkIndex);
    }

    void OnDelChunkItem()
    {
        _uiTeamTacticMOBADynamicManager.DeleteChunkItem(_taskChunk, _taskChunkIndex);
    }
}
