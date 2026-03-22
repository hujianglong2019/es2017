using UnityEngine;
using System.Collections;
using XL.Game.Language;

public class UITraining : UIBase
{
    public UITrainingBase _trainingBase;
    public UITeamTacticsDevelop _mobaDevelop;
    public UIHeroSkillRestraintDetail _mobaRestraint;

    protected UICenter _center;
    protected EMTeam _team;

    public UITutorialSequence _tutorialSequence;

    void ShowMoba()
    {
        _center._tabsName = new string[3];
        _center._tabsName[0] = "STRINGS.UI.TRAINING.COMMON.TITLE_TRAINING_BASE";
        _center._tabsName[1] = "STRINGS.UI.TRAINING.COMMON.TITLE_TRAINING_MOBATACTIC";
        _center._tabsName[2] = "STRINGS.UI.TRAINING.COMMON.TITLE_TRAINING_SKILLRESTRAINT";

        _center._tabsView = new RectTransform[3];
        _center._tabsView[0] = _trainingBase.GetComponent<RectTransform>();
        _center._tabsView[1] = _mobaDevelop.GetComponent<RectTransform>();
        _center._tabsView[2] = _mobaRestraint.GetComponent<RectTransform>();
        _center.ShowTime(false);

        _center._tabs[0].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, TrainingBase);
        _center._tabs[1].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, MobaTacticsDevelop);
        _center._tabs[2].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, ShowMobaRestraint);

        EventTriggerListener.Get(_center._tabs[0].gameObject).onClick.Invoke(_center._tabs[0].gameObject);
        _center._tabs[0].onClick.Invoke();
    }

    void ShowFPS()
    {
        _center._tabsName = new string[1];
        _center._tabsName[0] = "STRINGS.UI.TRAINING.COMMON.TITLE_TRAINING_BASE";

        _center._tabsView = new RectTransform[1];
        _center._tabsView[0] = _trainingBase.GetComponent<RectTransform>();
        _center.ShowTime(false);

        _center._tabs[0].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, TrainingBase);

        EventTriggerListener.Get(_center._tabs[0].gameObject).onClick.Invoke(_center._tabs[0].gameObject);
        _center._tabs[0].onClick.Invoke();

    }

    protected override void Awake()
    {
        base.Awake();

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;
        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _center._title.ShowText("STRINGS.UI.TRAINING.COMMON.TITLE_TRAINING");
    
    }

    public void TrainingBase()
    {
        _center.ShowView(0);
        _trainingBase.Show();
    }

    public void MobaTacticsDevelop()
    {
        _center.ShowView(1);
        _mobaDevelop.Show();
    }

    public void ShowMobaRestraint()
    {
        _center.ShowView(2);
        _mobaRestraint.Show();
    }

    public void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.Training, UIManager.CanvasType.normal);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _team = GameManager.Instance._game.GetPlayerTeam();

        _trainingBase.gameObject.SetActive(false);
        _mobaDevelop.gameObject.SetActive(false);
        _mobaRestraint.gameObject.SetActive(false);

        if (_team._data.game == EMGameType.FPS)
        {
            ShowFPS();
        }
        else
        {
            ShowMoba();
        }

        if (_tutorialSequence == null)
        {
            Transform tutorial = this.transform.Find("Tutorial");
            if (tutorial != null)
            {
                _tutorialSequence = tutorial.GetComponent<UITutorialSequence>();
            }
        }

        if (_tutorialSequence != null)
        {
            _tutorialSequence.StartTutorial(this.gameObject, UIManager.CanvasType.normal);
        }
    }

    public override void Reopen()
    {
        base.Reopen();

        _trainingBase.Show();
        if (_team._data.game == EMGameType.MOBA)
        {
            _mobaDevelop.Show();
        }
    }
}
