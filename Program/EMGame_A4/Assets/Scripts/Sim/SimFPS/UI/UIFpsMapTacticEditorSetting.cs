using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIFpsMapTacticEditorSetting : UIBase {

    public UIFpsMapTacticEditorSettingMap _mapEdit;

    public InputField _tacticId;
    public InputField _tacticName;
    public InputField _tacticDesc;

    public InputField _tacticPower;
    public InputField _tacticCost;
    public InputField _tacticDaysToDevelop;

    public InputField _tacticStarRequire_EntryFragger;
    public InputField _tacticStarRequire_Support;
    public InputField _tacticStarRequire_Lurker;
    public InputField _tacticStarRequire_IGL;
    public InputField _tacticStarRequire_Sniper;

    public UIFpsMapTacticEditorSettingSelectPlayer[] _selectPlayers;
    public Text _playRoleTitle;
    public Button _btnAddNewStep;
    public UIScrollViewLayoutGroup _tacticStepList;
    public Text _stepInfo;

    public Button _btnCancel;
    public Button _btnRestore;
    public Button _btnSave;

    private CSTeamTactic _tactic;
    private CSTeamTactic _tacticClone;

    private int _currentPlayerIndex;
    private int _currentActionIndex;
    public TacticsAction CurrentAction
    {
        get
        {
            TacticsActionGroup actionGroup = _tacticClone.GetPlayerActionGroup(_currentPlayerIndex);
            if (_currentActionIndex < actionGroup._actions.Count)
                return actionGroup._actions[_currentActionIndex];
            return null;
        }
    }
    public int CurrentPlayerIndex
    {
        get
        {
            return _currentPlayerIndex;
        }
    }
    public int CurrentActionIndex
    {
        get
        {
            return _currentActionIndex;
        }
    }

    protected override void Awake()
    {
        _btnAddNewStep.onClick.AddListener(AddStep);
        _btnCancel.onClick.AddListener(OnCancel);
        _btnSave.onClick.AddListener(OnSave);
        _btnRestore.onClick.AddListener(OnRestore);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _tactic = argument[0] as CSTeamTactic; 
 
        _tacticClone = Utility.Clone(_tactic);
        _tacticId.text = _tacticClone._id.ToString();
        _tacticId.interactable = false;
        _tacticName.text = _tacticClone._name;
        _tacticDesc.text = _tacticClone.Desc;

        _tacticPower.text = _tacticClone._power.ToString();
        _tacticCost.text = _tacticClone._cost.ToString();
        _tacticDaysToDevelop.text = _tacticClone._daysToDevelop.ToString();

        _tacticStarRequire_EntryFragger.text = "0";
        _tacticStarRequire_Support.text = "0"; 
        _tacticStarRequire_Lurker.text = "0"; 
        _tacticStarRequire_IGL.text = "0"; 
        _tacticStarRequire_Sniper.text = "0";

 
        if (_tacticClone.PlayerStarRequire.ContainsKey(EMGamePositionFPS.EntryFragger))
        {
            _tacticStarRequire_EntryFragger.text = _tacticClone.PlayerStarRequire[EMGamePositionFPS.EntryFragger].ToString() ;
        }

        if (_tacticClone.PlayerStarRequire.ContainsKey(EMGamePositionFPS.Support))
        {
            _tacticStarRequire_Support.text = _tacticClone.PlayerStarRequire[EMGamePositionFPS.Support].ToString();
        }

        if (_tacticClone.PlayerStarRequire.ContainsKey(EMGamePositionFPS.Lurker))
        {
            _tacticStarRequire_Lurker.text = _tacticClone.PlayerStarRequire[EMGamePositionFPS.Lurker].ToString();
        }

        if (_tacticClone.PlayerStarRequire.ContainsKey(EMGamePositionFPS.IGL))
        {
            _tacticStarRequire_IGL.text = _tacticClone.PlayerStarRequire[EMGamePositionFPS.IGL].ToString();
        }

        if (_tacticClone.PlayerStarRequire.ContainsKey(EMGamePositionFPS.Sniper))
        {
            _tacticStarRequire_Sniper.text = _tacticClone.PlayerStarRequire[EMGamePositionFPS.Sniper].ToString();
        }

        UIFpsMapEditorSelect.CfgFpsMap map = argument[1] as UIFpsMapEditorSelect.CfgFpsMap;
        _mapEdit.Init(map);
        _mapEdit.Show(_tacticClone, this);

        ShowPlayer(0);

        UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
    }

    public void AddStep()
    {
        TacticsAction newAction = new TacticsAction();
        newAction._targetPositionX = 0;
        newAction._targetPositionY = 0;
        newAction._waitTickTime = 0;

        int insertIndex = 0;
        if(CurrentAction!=null)
        {
            newAction._targetPositionX = CurrentAction._targetPositionX;
            newAction._targetPositionY = CurrentAction._targetPositionY;
            insertIndex = CurrentAction.GetNextMoveActionIndex();
        }

        TacticsActionGroup actionGroup = _tacticClone.GetPlayerActionGroup(_currentPlayerIndex);
        actionGroup._actions.Insert(insertIndex, newAction);

        actionGroup = _tacticClone.GetPlayerActionGroup(_currentPlayerIndex);
        _tacticStepList.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(this.OnStepItemUpdate), actionGroup._actions.Count);
        _tacticStepList.SelectedIndex = insertIndex;
       
    }

    public void AddActionStep(TacticsAction currentMoveAction)
    {
        TacticsAction newAction = new TacticsAction();
        newAction._targetPositionX = currentMoveAction._targetPositionX;
        newAction._targetPositionY = currentMoveAction._targetPositionY;
        newAction._action = TacticsAction.ActionType.aim;
        newAction._params = new List<float>();
        newAction._params.Add(0);
        newAction._params.Add(0);
        newAction._waitTickTime = 0;

        TacticsActionGroup actionGroup = _tacticClone.GetPlayerActionGroup(_currentPlayerIndex);
        int insertIndex = currentMoveAction.GetNextMoveActionIndex();
        actionGroup._actions.Insert(insertIndex, newAction);

        actionGroup = _tacticClone.GetPlayerActionGroup(_currentPlayerIndex);
        _tacticStepList.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(this.OnStepItemUpdate), actionGroup._actions.Count);
        _tacticStepList.SelectedIndex = insertIndex;
    }

    public void RemoveStep(int playIndex, int actionIndex)
    {
        TacticsActionGroup actionGroup = _tacticClone.GetPlayerActionGroup(playIndex);
        if(actionIndex < actionGroup._actions.Count)
        {
            TacticsAction action = actionGroup._actions[actionIndex];
            if(action._action == TacticsAction.ActionType.none)
            {
                while(action._nextAction!=null && action._nextAction._action != TacticsAction.ActionType.none)
                {
                    actionGroup._actions.Remove(action._nextAction);
                    action = action._nextAction;
                }
            }
            actionGroup._actions.RemoveAt(actionIndex);
        }

        actionGroup = _tacticClone.GetPlayerActionGroup(playIndex);
        _tacticStepList.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(this.OnStepItemUpdate), actionGroup._actions.Count);
        _tacticStepList.SelectedIndex = actionIndex;
    }

    public void ShowPlayer(int playerIndex)
    {
        for(int i=0;i< _selectPlayers.Length;i++)
        {
            _selectPlayers[i].Select(false);
            _selectPlayers[i].Show(i, _tacticClone._tacticType == "CT",this);
        }
        _selectPlayers[playerIndex].Select(true);

        _playRoleTitle.text = Language.Instance.GetText("fps." + ((EMGamePositionFPS)(playerIndex)).ToString());
        _currentPlayerIndex = playerIndex;
        TacticsActionGroup actionGroup = _tacticClone.GetPlayerActionGroup(_currentPlayerIndex);
        _tacticStepList.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(this.OnStepItemUpdate), actionGroup._actions.Count);
        _tacticStepList.SelectedIndex = 0;
        ShowPlayerStep(playerIndex, 0);
    }

    public void ShowPlayerStep(int playerIndex, int stepIndex)
    {
        _currentActionIndex = stepIndex;
        _currentPlayerIndex = playerIndex;

        if (CurrentAction == null)
            return;

        TacticsActionGroup actionGroup = _tacticClone.GetPlayerActionGroup(_currentPlayerIndex);

        _tacticStepList.GetItem(_tacticStepList.SelectedIndex).GetComponent<CSUITeamTacticStepItem>().Show(this, _tacticStepList, CurrentAction._index, CurrentAction);

        _stepInfo.text = CurrentAction.GetDesc();

        List<UIFpsMapTacticEditorSettingMapPlayer> playerAndBomb = _mapEdit.ShowPlayer(playerIndex, stepIndex);
        foreach (var p in playerAndBomb)
        {
            p.OnPositionChanged = OnPlayerPositionChanged;
        }
    }

    bool OnStepItemUpdate(int index, GameObject item)
    {
        if (_tacticClone == null)
            return false;

        TacticsActionGroup actionGroup = _tacticClone.GetPlayerActionGroup(_currentPlayerIndex);

        if (index >= actionGroup._actions.Count)
            return false;

        item.GetComponent<CSUITeamTacticStepItem>().Show(this, _tacticStepList, index, actionGroup._actions[index]);
        return true;
    }

    void OnCancel()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", Language.Instance.GetText("Dialog.TacticClose"), UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(OnCancelCallback));
    }

    void OnCancelCallback(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            UIManager.Instance.Command(UIOperation.HideStack, UIModelName.FpsMapTacticEditorSetting, UIManager.CanvasType.normal);
        }
    }

    void OnSave()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.NetworkWait, UIManager.CanvasType.top);
        StartCoroutine("Save");
    }

    IEnumerator Save()
    {
        _tacticClone._name = _tacticName.text;
        _tacticClone._desc = _tacticDesc.text;
        _tactic._name = _tacticClone._name;
        _tactic._desc = _tacticClone._desc;
        _tactic._playerActionGroupList = _tacticClone._playerActionGroupList;
        _tactic._tacticType = _tacticClone._tacticType;

        _tactic._power = int.Parse(_tacticPower.text);
        _tactic._cost = int.Parse(_tacticCost.text);
        _tactic._daysToDevelop = int.Parse(_tacticDaysToDevelop.text);


        int EntryFragger = int.Parse(_tacticStarRequire_EntryFragger.text);
        int Support = int.Parse(_tacticStarRequire_Support.text);
        int Lurker = int.Parse(_tacticStarRequire_Lurker.text);
        int IGL = int.Parse(_tacticStarRequire_IGL.text);
        int Sniper = int.Parse(_tacticStarRequire_Sniper.text);
 
        if (EntryFragger>0)
        {
            if (!_tactic.PlayerStarRequire.ContainsKey(EMGamePositionFPS.EntryFragger))
            {
                _tactic.PlayerStarRequire.Add(EMGamePositionFPS.EntryFragger, EntryFragger);
            }
            else
            {
                _tactic.PlayerStarRequire[EMGamePositionFPS.EntryFragger] = EntryFragger;
            }
        }
        else
        {
            _tactic.PlayerStarRequire.Remove(EMGamePositionFPS.EntryFragger);
        }

        if (Support > 0)
        {
            if (!_tactic.PlayerStarRequire.ContainsKey(EMGamePositionFPS.Support))
            {
                _tactic.PlayerStarRequire.Add(EMGamePositionFPS.Support, Support);
            }
            else
            {
                _tactic.PlayerStarRequire[EMGamePositionFPS.Support] = Support;
            }
        }
        else
        {
            _tactic.PlayerStarRequire.Remove(EMGamePositionFPS.Support);
        }

        if (Lurker > 0)
        {
            if (!_tactic.PlayerStarRequire.ContainsKey(EMGamePositionFPS.Lurker))
            {
                _tactic.PlayerStarRequire.Add(EMGamePositionFPS.Lurker, Lurker);
            }
            else
            {
                _tactic.PlayerStarRequire[EMGamePositionFPS.Lurker] = Lurker;
            }
        }
        else
        {
            _tactic.PlayerStarRequire.Remove(EMGamePositionFPS.Lurker);
        }

        if (IGL > 0)
        {
            if (!_tactic.PlayerStarRequire.ContainsKey(EMGamePositionFPS.IGL))
            {
                _tactic.PlayerStarRequire.Add(EMGamePositionFPS.IGL, IGL);
            }
            else
            {
                _tactic.PlayerStarRequire[EMGamePositionFPS.IGL] = IGL;
            }
        }
        else
        {
            _tactic.PlayerStarRequire.Remove(EMGamePositionFPS.IGL);
        }

        if (Sniper > 0)
        {
            if (!_tactic.PlayerStarRequire.ContainsKey(EMGamePositionFPS.Sniper))
            {
                _tactic.PlayerStarRequire.Add(EMGamePositionFPS.Sniper, Sniper);
            }
            else
            {
                _tactic.PlayerStarRequire[EMGamePositionFPS.Sniper] = Sniper;
            }
        }
        else
        {
            _tactic.PlayerStarRequire.Remove(EMGamePositionFPS.Sniper);
        }

        yield return new WaitForSeconds(0.2f);

        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", Language.Instance.GetText("Dialog.TacticSaveSuccessfullyAndClose"), UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(OnSaveSuccessfullyAndClose));

        UIManager.Instance.Command(UIOperation.Hide, UIModelName.NetworkWait, UIManager.CanvasType.top);
    }

    void OnSaveSuccessfullyAndClose(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            UIManager.Instance.Command(UIOperation.HideStack, UIModelName.FpsMapTacticEditorSetting, UIManager.CanvasType.normal);
        }
    }

 
    void OnRestore()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", Language.Instance.GetText("Dialog.TacticRestore"), UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(OnRestoreCallback));
    }

    void OnRestoreCallback(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            _tacticClone = Utility.Clone(_tactic);

            _tacticName.text = _tacticClone._name;
            _tacticDesc.text = _tacticClone.Desc;
            _mapEdit.Show(_tacticClone, this);
            ShowPlayer(0);
        }
    }

    void OnWaitTimeValueChanged()
    {
        //if(CurrentAction!=null)
        //    CurrentAction._waitTickTime = Convert.ToInt32(_stepInfoWaitTime.text);
    }

    void OnPlayerPositionChanged()
    {
        ShowPlayerStep(_currentPlayerIndex, _currentActionIndex);
    }
}
