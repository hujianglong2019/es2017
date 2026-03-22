using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UITrainingPlan : UIBase
{
    [HideInInspector]
    public int _selectedCoachIndex;

    public UITeamMemberItemBaseinfo _memberInfo;
    public UIExpBar _expBar;
    public UIEnduranceBar _enduranceBar;
    public List<UIStaffHead> _coaches;
    public List<GameObject> _coachEmpty;

    public UINavigation _navigation;
    public List<UIStaffCoachTraningPlanPanel> _traningPlans;

    public Button _btnLeft, _btnRight, _btnConfirm;

    public Text _summaryText;

    public RectTransform _scrollContent;

    private LuaManager.CfgTrainingData _currentTrainingData;
    private int _coachIndex = -1;

    private int _index;
    private List<int> _avaliableTrainingPlan;

    private bool _init;
    private EMGameType _game;

    private EMTeamMember _member;

    void Init()
    {
        if (!_init)
        {
            _btnLeft.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnBtnLeftClick);
            _btnRight.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnBtnRightClick);

            _init = true;
        }
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _scrollContent.anchoredPosition = Vector2.zero;

        _member = GameManager.Instance._game.GetTeamMember(int.Parse(argument[0].ToString()));

        Init();

        _game = GameManager.Instance._game.gameType;
        _avaliableTrainingPlan = new List<int>();
        _avaliableTrainingPlan.AddRange(LuaManager.Instance.GetInitialTrainingPlan(_game));
        foreach (var c in GameManager.Instance._game._staffManager.coaches)
        {
            EMStaff coach = GameManager.Instance._game.GetStaff(c);
            if(null != coach)
            {
                foreach (var skill in coach._data.skillPool)
                {
                    if(!_avaliableTrainingPlan.Contains(skill))
                    {
                        _avaliableTrainingPlan.Add(skill);
                    }
                }
            }
        }
        _index = 0;
        _coachIndex = -1;
        _currentTrainingData = null;

        _btnConfirm.interactable = false;

        _summaryText.text = "";

        foreach (var item in _traningPlans)
        {
            item.Select(false);
        }
        foreach (var item in _coaches)
        {
            item.Selected(false);
        }
        ShowMember();
        ShowCoach();
        _navigation.Show(_avaliableTrainingPlan.Count % _traningPlans.Count == 0 ? _avaliableTrainingPlan.Count / _traningPlans.Count : (_avaliableTrainingPlan.Count / _traningPlans.Count + 1));

        RefreshTraningPlan(true);
    }

    public override void Reopen()
    {
        base.Reopen();
        if (_member.IsPlayerMember())
            Open(_member._data.id);
        else
            UIManager.Instance.Command(UIOperation.HideStack, UIModelName.TrainingPlan, UIManager.CanvasType.normal);
    }

    public void OnBtnConfirmClick()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        int coach = _coachIndex >= 0 ? GameManager.Instance._game._staffManager.coaches[_coachIndex] : 0;

        GameManager.Instance._game._trainingManager.StartPlayerTrainingPlan(_member, _currentTrainingData.id, coach, GameManager.Instance._game.CurrentDate);

        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.TrainingPlan, UIManager.CanvasType.normal);

        UIManager.Instance.RefreshActiveUI();
    }

    public void OnBtnCancelClick()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.TrainingPlan, UIManager.CanvasType.normal);
    }

    public void OnTrainingPlanClick(int index)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        for (int i = 0; i < _traningPlans.Count; i++)
        {
            _traningPlans[i].Select(i == index);
        }

        _currentTrainingData = LuaManager.Instance.GetTrainingPlanData(_avaliableTrainingPlan[_index + index]);

        bool disable = false;
        if(_currentTrainingData.enduranceCost > _member.enduranceCurrent)
        {
            disable = true;
        }
        if(_currentTrainingData.expCost > _member.experienceCurrent)
        {
            disable = true;
        }

        ShowMember();

        SummaryModify();

        _btnConfirm.interactable = !disable;
    }

    public void OnCoachClick(int index)
    {
        if (index == _coachIndex)
            _coachIndex = -1;
        else
            _coachIndex = index;

        for (int i = 0; i < _coaches.Count; i++)
        {
            if (i == _coachIndex)
            {
                _coaches[i].Selected(true);
                EMStaff staff = GameManager.Instance._game.GetStaff(GameManager.Instance._game._staffManager.coaches[i]);
                _coaches[i].ShowCoachEffect(_member, staff, (staff as EMStaffCoach)._guideCount + 1);
            }
            else
            {
                _coaches[i].Selected(false);
                if(i < GameManager.Instance._game._staffManager.coaches.Count)
                    _coaches[i].ShowCoachEffect(_member, GameManager.Instance._game._staffManager.coaches[i]);
            }
        }

        SummaryModify();
    }

    private void SummaryModify()
    {
        string content = "";
        if(null != _currentTrainingData)
        {
            content += string.Format(Language.Instance.GetText("STRINGS.UI.TRAINING.SPECIALTRAINING.TRAINSUMMARYPLAN"), Language.Instance.GetText(_currentTrainingData.GetName()));

            if(_coachIndex >= 0)
            {
                EMStaffCoach coach = GameManager.Instance._game.GetStaff(GameManager.Instance._game._staffManager.coaches[_coachIndex]) as EMStaffCoach;
                if (null != coach)
                {
                    content += "," + string.Format(Language.Instance.GetText("STRINGS.UI.TRAINING.SPECIALTRAINING.TRAINSUMMARYCOACH"), coach._data.name);
                    if(coach._guideCount > 0)
                    {
                        string members = "";
                        foreach (var m in GameManager.Instance._game.GetPlayerTeam()._data.members)
                        {
                            TrainingData trainPlan = GameManager.Instance._game._trainingManager._trainingPlanData[m];
                            if(trainPlan._trainingPlan.id > 0 && trainPlan._trainingPlan.coach == coach._data.id)
                            {
                                members += "," + GameManager.Instance._game.GetTeamMember(m)._data.nickName;
                            }
                        }

                        content += string.Format(Language.Instance.GetText("STRINGS.UI.TRAINING.SPECIALTRAINING.TRAINSUMMARYINFLUENCE"), members);
                    }
                }
            }

            content += ".";
        }

        _summaryText.text = content;
    }

    private void ShowMember()
    {
        _memberInfo.Show(_member);

        if(null == _currentTrainingData)
        {
            _expBar.ShowBar(_member.experienceCurrent, _member._data.experienceMax);
            _enduranceBar.ShowBar(_member.enduranceCurrent, _member._data.endurance);
        }
        else
        {
            _expBar.ShowCostBar(_member.experienceCurrent, _member._data.experienceMax, _currentTrainingData.expCost);
            _enduranceBar.ShowCostBar(_member.enduranceCurrent, _member._data.endurance, -_currentTrainingData.enduranceCost);
        }
    }

    private void ShowCoach()
    {
        for (int i = 0; i < _coaches.Count; i++)
        {
            if(i < GameManager.Instance._game._staffManager.coaches.Count)
            {
                _coaches[i].gameObject.SetActive(true);
                _coachEmpty[i].SetActive(false);

                int coachID = GameManager.Instance._game._staffManager.coaches[i];
                _coaches[i].Show(coachID);
                _coaches[i].ShowCoachEffect(_member, coachID);
            }
            else
            {
                _coaches[i].gameObject.SetActive(false);
                _coachEmpty[i].SetActive(true);
            }
        }
    }

    private void RefreshTraningPlan(bool resetSelect = false)
    {
        for (int i = _index; i < _index + _traningPlans.Count; i++)
        {
            if (_index < _avaliableTrainingPlan.Count && i < _avaliableTrainingPlan.Count)
            {
                LuaManager.CfgTrainingData trainData = LuaManager.Instance.GetTrainingPlanData(_avaliableTrainingPlan[i]);

                _traningPlans[i - _index].Show(_game, trainData);
                _traningPlans[i - _index].gameObject.SetActive(true);

                _traningPlans[i - _index].SetExpWaringEnable(_member.experienceCurrent < trainData.expCost);
                _traningPlans[i - _index].SetEnduranceWaringEnable(_member.enduranceCurrent < trainData.enduranceCost);
            }
            else
            {
                _traningPlans[i - _index].gameObject.SetActive(false);
            }
        }

        _btnLeft.interactable = _index > 0;
        _btnRight.interactable = _index < _avaliableTrainingPlan.Count - _traningPlans.Count;
    }

    private void OnBtnLeftClick()
    {
        _index -= _traningPlans.Count;
        _navigation.ChangeToIndex(((_index + 1) % _traningPlans.Count == 0 ? ((_index + 1) / _traningPlans.Count - 1) : (_index + 1) / _traningPlans.Count) + 1);
        RefreshTraningPlan();

        for (int i = 0; i < _traningPlans.Count; i++)
        {
            _traningPlans[i].Select(_currentTrainingData != null && _traningPlans[i].trainingDataID == _currentTrainingData.id);
        }
    }

    private void OnBtnRightClick()
    {
        _index += _traningPlans.Count;
        _navigation.ChangeToIndex(((_index + 1) % _traningPlans.Count == 0 ? ((_index + 1) / _traningPlans.Count - 1) : (_index + 1) / _traningPlans.Count) + 1);
        RefreshTraningPlan();

        for (int i = 0; i < _traningPlans.Count; i++)
        {
            _traningPlans[i].Select(_currentTrainingData != null && _traningPlans[i].trainingDataID == _currentTrainingData.id);
        }
    }

    public void OnNevigationClick(GameObject button)
    {
        int index = (int.Parse(button.name) - 1) * _traningPlans.Count;
        if (index < _index)
        {
            while (index < _index)
            {
                OnBtnLeftClick();
            }
        }
        else if (index > _index)
        {
            while (index > _index)
            {
                OnBtnRightClick();
            }
        }
    }
}
