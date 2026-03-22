using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UITrainingMemberItem : UIScrollViewLayoutGroupItem
{
    public UITeamMemberItemBaseinfo _person;
    public UIExpBar _exp;
    public UIEnduranceBar _endurance;
    public Image _icon;
    public Button _confirm, _cancel;
    public UIFacilityProgress _timeSlider;
    public UIStaffHead _coach;
    public UITrainingBase _overView;
    public Text _trainName;
    public GameObject _noTrain, _noCoach;
    public UnityAction<int> OnClicked;

    private int _index;
    private EMTeamMember Mymember;
    private LuaManager.CfgTrainingData data;
    protected TrainingData trainPlan;
    private bool _init = false;

    private void Init()
    {
        _cancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, StopTraining);
        _init = true;
    }

    public void Click()
    {
        if (OnClicked != null)
            OnClicked(_index);
    }

    public void ShowItem(int index,EMTeamMember member)
    {
        if (!_init)
        {
            Init();
        }

        _index = index;
        Mymember = member;
        trainPlan = GameManager.Instance._game._trainingManager._trainingPlanData[member._data.id];
        
        int planID = trainPlan._trainingPlan.id;
        if (planID > 0)
        {
            data = LuaManager.Instance.GetTrainingPlanData(planID);
            _icon.sprite = ResourceManager.FindSprite("UI/UITrainingLogo/TrainingLogo", data.icon);
            _icon.gameObject.SetActive(true);
            _noTrain.SetActive(false);
            _trainName.ShowText(data.GetName());
            int pastDays = (GameManager.Instance._game.CurrentDate - trainPlan._trainingPlan.startTime).Days;
            _timeSlider.Show(pastDays, trainPlan._trainingPlan.days);
            _confirm.gameObject.SetActive(false);
            _cancel.gameObject.SetActive(true);
            _exp.transform.parent.gameObject.SetActive(false);
            _endurance.transform.parent.gameObject.SetActive(false);
        }
        else
        {
            _icon.sprite = ResourceManager.FindSprite("UI/Common", "icon_trainruning_none");
            _timeSlider.Hide();
            _exp.transform.parent.gameObject.SetActive(true);
            _endurance.transform.parent.gameObject.SetActive(true);

            _exp.ShowBar(member.experienceCurrent, member._data.experienceMax);
            _endurance.ShowBar(member.enduranceCurrent ,member._data.endurance);
            _confirm.gameObject.SetActive(true);

            if(member.PotentialIsFull)
            {
                _confirm.GetComponentInChildren<Text>().ShowText("STRINGS.UI.TRAINING.BASE.POTENTIALISFULL");
                _confirm.interactable = false;
            }
            else
            {
                _confirm.GetComponentInChildren<Text>().ShowText("STRINGS.UI.TRAINING.BASE.ADDTRAININGPLAN");
                _confirm.interactable = true;
            }
            _cancel.gameObject.SetActive(false);
            _trainName.ShowText("STRINGS.UI.STAFF_DETAIL.TRAININGPLAN");
            _icon.gameObject.SetActive(false);
            _noTrain.SetActive(true);
        }
        
        _person.Show(member);
        _person._lineupType.transform.parent.gameObject.gameObject.SetActive(false);

        if (trainPlan._trainingPlan.coach!= 0)
        {
            _coach.Show(trainPlan._trainingPlan.coach);
            _coach.ShowCoachEffect(member, trainPlan._trainingPlan.coach);
            _coach._icon.gameObject.SetActive(true);
            _noCoach.SetActive(false);
        }
        else
            ResetCoach();

    }

    void ResetCoach()
    {
        //_coach._icon.sprite = ResourceManager.FindSprite("UI/common", "unknown-person");
        _coach._name.gameObject.SetActive(false);
        _coach._coachEffect.gameObject.SetActive(false);
        _coach._icon.gameObject.SetActive(false);
        _noCoach.SetActive(true);
    }

    public UIStaffCoachTraningPlanPanel _detailPanel;
    public RectTransform _infoRect;
    public void OnInfoEnter()
    {
        if (null != _detailPanel)
        {
            _detailPanel.Show(Mymember._data.game, _infoRect, data);
        }
    }

    public void OnInfoExit()
    {
        if (null != _detailPanel)
        {
            _detailPanel.Hide();
        }
    }

    void StopTraining()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "STRINGS.UI.TRAINING.BASE.CANCELTRAININGPLAN", "STRINGS.UI.TRAINING.BASE.IFCANCELTRAINING", UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(ConfirmStop));
    }

    public void OnClickSetPlan()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        if(Mymember.OverallAbility >= Mymember._data.potential)
        {
            if(Mymember.upgradeData.state != MemberUpgradeState.Avaliable && Mymember.upgradeData.state != MemberUpgradeState.Doing)
                UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "STRINGS.UI.TRAINING.BASE.POTENTIALISFULL", UIDialogBtnStat.ok, null);
            else
                UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "STRINGS.UI.TRAINING.BASE.POTENTIALISFULLNEEDUPGRADE", UIDialogBtnStat.ok, null);
            return;
        }

        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.TrainingPlan, UIManager.CanvasType.normal, Mymember._data.id);
    }

    void ConfirmStop(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            trainPlan._trainingPlan.id = 0;
            trainPlan._trainingPlan.effect = 1;
            if (trainPlan._trainingPlan.coach > 0)
            {
                EMStaff coach = GameManager.Instance._game.GetStaff(trainPlan._trainingPlan.coach);
                if(null != coach)
                {
                    if ((coach as EMStaffCoach)._guideCount > 0)
                        (coach as EMStaffCoach)._guideCount--;
                }
            }
            trainPlan._trainingPlan.coach = 0;
            CancelPlan();
        }
    }

    void CancelPlan()
    {
        _overView.Refresh();
    }
}
