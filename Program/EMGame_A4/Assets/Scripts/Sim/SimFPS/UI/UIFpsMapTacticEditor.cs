using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Collections;
using System.Collections.Generic;

public class UIFpsMapTacticEditor : UIBase {

    public UIFpsMapEditorSelect.CfgFpsMap _cfgFpsMap;

    public Button _btnClose;
    public Button _btnSave;
    public Button _btnSaveInfo;
 
    public UIFpsMapTacticEditorMap _editorMap;

    public Button _btnAddTactic;
    public Toggle _btnCTTactic;
    public Toggle _btnTTactic;
    public UIScrollView2 _tacticList;
    public InputField _tacticName;
    public InputField _tacticDesc;

    private List<CSTeamTactic> _tactics_t;
    private List<CSTeamTactic> _tactics_ct;

    [HideInInspector]
    public List<CSTeamTactic> _currentTactics;
    [HideInInspector]
    public CSTeamTactic _currentTactic;

    protected override void Awake()
    {
        base.Awake();
        _btnCTTactic.isOn = true;
        _btnTTactic.isOn = false;
        _btnCTTactic.onValueChanged.AddListener(OnCTTValueChanged);
        _btnTTactic.onValueChanged.AddListener(OnCTTValueChanged);

        _btnAddTactic.onClick.AddListener(AddNewTactic);
        _tacticList.Init(new UIScrollView2.ItemUpdateDeleget(this.OnTacticItemUpdate));
        _btnClose.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Close);
        _btnSave.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Save);
        _btnSaveInfo.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, SaveTacticInfo);
    }

    public void Show()
    {
        _tactics_t = new List<CSTeamTactic>();
        _tactics_ct = new List<CSTeamTactic>();
        for(int i=0;i< _cfgFpsMap.mapData._tTactics.Count;i++)
        {
            _tactics_t.Add(_cfgFpsMap.mapData._tTactics[i]);
        }

        for (int i = 0; i < _cfgFpsMap.mapData._ctTactics.Count; i++)
        {
            _tactics_ct.Add(_cfgFpsMap.mapData._ctTactics[i]);
        }

        if (_tactics_t == null)
            _tactics_t = new List<CSTeamTactic>();

        if (_tactics_ct == null)
            _tactics_ct = new List<CSTeamTactic>();

        OnCTTValueChanged(true);
    }

    bool OnTacticItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (_currentTactics == null || index >= _currentTactics.Count)
            return false;

        item.GetComponent<UIFpsMapTacticItem>().Show(_tacticList, index, _currentTactics[index], this);

        return true;
    }

    void OnCTTValueChanged(bool value)
    {
        if (_btnCTTactic.isOn)
        {
            _currentTactics = _tactics_ct;

            foreach (var t in _tactics_ct)
            {
                t._tacticType = CSTeamSide.CT.ToString();
            }
        }
        else if (_btnTTactic.isOn)
        {
            _currentTactics = _tactics_t;

            foreach (var t in _tactics_t)
            {
                t._tacticType = CSTeamSide.T.ToString();
            }
        }

        _tacticList.Reload(_currentTactics.Count);

        if(_currentTactics.Count>0)
        {
            ShowTactic(0);
        }
    }

    public void EditTactic(int tacticIndex)
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.NetworkWait, UIManager.CanvasType.top);

        StartCoroutine("StartEditMap", tacticIndex);

    }

    IEnumerator StartEditMap(int tacticIndex)
    {
        yield return new WaitForSeconds(0.2f);

        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.FpsMapTacticEditorSetting, UIManager.CanvasType.normal, _currentTactics[tacticIndex], _cfgFpsMap);

        yield return null;
    }

    public void CopyTactic(int tacticIndex)
    {
        _currentTactics.Add(Utility.Clone(_currentTactics[tacticIndex]));
        _tacticList.Reload(_currentTactics.Count);

        int newIndex = _currentTactics.Count - 1;
        _tacticList._items[newIndex].GetComponent<UIFpsMapTacticItem>().OnPointerDown(null);
    }

    public void ShowTactic(int tacticIndex)
    {
        _currentTactic = _currentTactics[tacticIndex];

        if (_currentTactic._name != null)
            _tacticName.text = _currentTactic._name;
        if (_currentTactic._desc != null)
            _tacticDesc.text = _currentTactic._desc;

        _editorMap.gameObject.SetActive(true);
        _editorMap.Show(_currentTactic);
    }

    public void AddNewTactic()
    {
        if (_currentTactics == _tactics_t)
            _currentTactics.Add(new CSTeamTactic(CSTeamSide.T, "t tactic" + _currentTactics.Count.ToString()));
        else _currentTactics.Add(new CSTeamTactic(CSTeamSide.CT, "ct tactic" + _currentTactics.Count.ToString()));

        _tacticList.Reload(_currentTactics.Count);

        int newIndex = _currentTactics.Count - 1;
        _tacticList._items[newIndex].GetComponent<UIFpsMapTacticItem>().OnPointerDown(null);
    }

    void SaveTacticInfo()
    {
        if(_currentTactic!=null)
        {
            _currentTactic._name = _tacticName.text;
            _currentTactic._desc = _tacticDesc.text;
            Reload();
        }
    }

    public void Reload()
    {
        _tacticList.Reload(_currentTactics.Count);
    }

    public override void Reopen()
    {
        base.Reopen();

        OnCTTValueChanged(true);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if (argument.Length <= 0)
            return;

        if (!(argument[0] is UIFpsMapEditorSelect.CfgFpsMap))
            return;

        _cfgFpsMap = argument[0] as UIFpsMapEditorSelect.CfgFpsMap;
        _cfgFpsMap.mapData.Init();
        _editorMap.Init(_cfgFpsMap);
        Show();

        UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
    }

    void Close()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.FpsMapTacticEditor, UIManager.CanvasType.normal);
    }

    void Save()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.NetworkWait, UIManager.CanvasType.top);
        StartCoroutine("StartSave");
    }

    IEnumerator StartSave()
    {
        _cfgFpsMap.mapData._ctTactics = this._tactics_ct;
        _cfgFpsMap.mapData._tTactics = this._tactics_t;

        yield return new WaitForSeconds(0.2f);
        CSMap.SaveMapData(_cfgFpsMap.mapData, GameConst.GameFpsMapDataEditFilePath, _cfgFpsMap.mapDataName);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "Save Successfully!", UIDialogBtnStat.ok, null);

        UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
    }

}
