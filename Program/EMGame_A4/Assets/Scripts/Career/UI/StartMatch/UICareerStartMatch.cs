using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerStartMatch : UICareerBase
{
    public Button _btnBP, _btnDuty, _btnSkill, _btnTactic;
    public GameObject _btnNext, _btnStart;
    public GameObject _coverDuty, _coverSkill, _coverTactic;

    public UITutorialSequence _tutorialSequence;

    protected UICareerStartMatchBP _bpPanel;
    protected UICareerStartMatchDuty _dutyPanel;
    protected UICareerStartMatchSkill _skillPanel;
    protected UICareerStartMatchTactic _tacticPanel;

    protected override void Awake()
    {
        base.Awake();

        _btnBP.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnBPClick);
        _btnDuty.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnDutyClick);
        _btnSkill.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnSkillClick);
        _btnTactic.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnTacticClick);

        //_btnNext.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnNextClick);
        //_btnStart.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnStartClick);
    }

    void OnBPClick()
    {
        _btnBP.interactable = false;
        _btnDuty.interactable = _btnSkill.interactable = _btnTactic.interactable = true;

        if(null == _bpPanel)
        {
            _bpPanel = Instantiate(Resources.Load<UICareerStartMatchBP>("UIPrefabs/Career/StartMatch/UICareerStartMatchBP"));
            Utility.SetParent(_bpPanel.transform, transform);
        }

        _bpPanel.Show();

        if(null != _dutyPanel)
            _dutyPanel.Hide();
        if (null != _skillPanel)
            _skillPanel.Hide();
        if (null != _tacticPanel)
            _tacticPanel.Hide();

        Utility.SetActive(_btnNext, false);
        Utility.SetActive(_btnStart, false);
    }

    void OnDutyClick()
    {
        _btnDuty.interactable = false;
        _btnBP.interactable = _btnSkill.interactable = _btnTactic.interactable = true;

        if (null == _dutyPanel)
        {
            _dutyPanel = Instantiate(Resources.Load<UICareerStartMatchDuty>("UIPrefabs/Career/StartMatch/UICareerStartMatchDuty"));
            Utility.SetParent(_dutyPanel.transform, transform);
        }

        _dutyPanel.Show();

        if (null != _bpPanel)
            _bpPanel.Hide();
        if (null != _skillPanel)
            _skillPanel.Hide();
        if (null != _tacticPanel)
            _tacticPanel.Hide();

        Utility.SetActive(_btnNext, true);
        Utility.SetActive(_btnStart, false);
    }

    void OnSkillClick()
    {
        _btnSkill.interactable = false;
        _btnDuty.interactable = _btnTactic.interactable = _btnBP.interactable = true;

        if (null == _skillPanel)
        {
            _skillPanel = Instantiate(Resources.Load<UICareerStartMatchSkill>("UIPrefabs/Career/StartMatch/UICareerStartMatchSkill"));
            Utility.SetParent(_skillPanel.transform, transform);
        }

        _skillPanel.Show();

        if (null != _bpPanel)
            _bpPanel.Hide();
        if (null != _dutyPanel)
            _dutyPanel.Hide();
        if (null != _tacticPanel)
            _tacticPanel.Hide();

        Utility.SetActive(_btnNext, true);
        Utility.SetActive(_btnStart, false);
    }

    void OnTacticClick()
    {
        _btnTactic.interactable = false;
        _btnDuty.interactable = _btnSkill.interactable = _btnBP.interactable = true;

        if (null == _tacticPanel)
        {
            _tacticPanel = Instantiate(Resources.Load<UICareerStartMatchTactic>("UIPrefabs/Career/StartMatch/UICareerStartMatchTactic"));
            Utility.SetParent(_tacticPanel.transform, transform);
        }

        _tacticPanel.Show();

        if (null != _bpPanel)
            _bpPanel.Hide();
        if (null != _dutyPanel)
            _dutyPanel.Hide();
        if (null != _skillPanel)
            _skillPanel.Hide();

        Utility.SetActive(_btnNext, false);
        Utility.SetActive(_btnStart, true);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        EMMatch match = GameManager.Instance.GetCurrentMatch();
        for (int i = 0; i < 5; i++)
        {
            string position = ((EMGamePositionMoba)i).ToString();
            int id = (int)GameManager.Instance._careerGame._playerTeamMembers[i];
            GameManager.Instance.GetTeamMember(id)._data.position = new string[1] { position };
            id = match.Team2._data.members[i];
            GameManager.Instance.GetTeamMember(id)._data.position = new string[1] { position };
        }

        if(null != _bpPanel)
            _bpPanel.Reset();
        if (null != _dutyPanel)
            _dutyPanel.Reset();
        if (null != _skillPanel)
            _skillPanel.Reset();
        if (null != _tacticPanel)
            _tacticPanel.Reset();

        Utility.SetActive(_coverDuty, true);
        Utility.SetActive(_coverSkill, true);
        Utility.SetActive(_coverTactic, true);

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
            if (_tutorialSequence.StartTutorial(this.gameObject, this._canvasType))
            {
                GameManager.Instance._careerGame._bpStep = BPStepType.Hand;
                GameManager.Instance.GetCurrentMatch().Team1._data.Control_Setting = 1;
                GameManager.Instance._careerGame._teamInstruction = GameManager.Instance.GetCurrentMatch().Team1._data.mobaLineupData.teamInstruction;
            }
        }

        OnBPClick();

        AudioManager.Instance.PlayerMusicBg(false, AudioNameEnum.Career_UI_StartMatchBg, true);
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_StartMatch, false, 0);
    }

    protected override void ShowBottomBar()
    {
    }

    protected override void HideBottomBar()
    {
    }

    public void OnBPTutorialStep()
    {
        StartCoroutine(BPTutorialStepCO());
        //_bpPanel.OnStepButtonClick();
        //_bpPanel.OnStartButtonClick();
    }

    IEnumerator BPTutorialStepCO()
    {
        _bpPanel.OnStepButtonClick();
        yield return null;
        _bpPanel.OnStartButtonClick();
    }

    public void OnNextClick()
    {
        if(_bpPanel.gameObject.activeSelf)
        {
            Utility.SetActive(_coverDuty, false);
            OnDutyClick();
        }
        else if(_dutyPanel.gameObject.activeSelf)
        {
            Utility.SetActive(_coverSkill, false);
            OnSkillClick();
        }
        else if(_skillPanel.gameObject.activeSelf)
        {
            Utility.SetActive(_coverTactic, false);
            OnTacticClick();
        }
    }

    public void OnStartClick()
    {
        _skillPanel.ApplySkills();

        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerStartMatch, UIManager.CanvasType.top);
        UIManager.Instance.GetUI(UIModelName.PerGame, UIManager.CanvasType.normal).GetComponent<UIPerGame>().StartTrueGame();
        //UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerMatchResult, UIManager.CanvasType.top, _onMatchEnd);
    }

    protected override bool UpdateHotKey()
    {
        if (!base.UpdateHotKey())
        {
            return false;
        }

        if (Input.GetKeyDown(KeyCode.Return) && _btnNext.gameObject.activeSelf)
        {
            OnNextClick();
        }
        else if (Input.GetKeyDown(KeyCode.Return) && _btnStart.gameObject.activeSelf)
        {
            OnStartClick();
        }

        return true;
    }
}
