using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerPreMatch : UICareerBase
{
    public Button _btnOverview, _btnBP;
    public Button _btnNext, _btnStart;

    public UITutorialSequence _tutorialSequence;

    protected UICareerPreMatchOverView _overViewPanel;
    protected UICareerPreMatchBP _bpPanel;

    protected override void Awake()
    {
        base.Awake();

        _overViewPanel = Instantiate(Resources.Load<UICareerPreMatchOverView>("UIPrefabs/Career/PreMatch/UICareerPreMatchOverView"));
        _overViewPanel.transform.SetParent(transform);

        _bpPanel = Instantiate(Resources.Load<UICareerPreMatchBP>("UIPrefabs/Career/PreMatch/UICareerPreMatchBP"));
        _bpPanel.transform.SetParent(transform);

        _btnOverview.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnOverviewClick);
        _btnBP.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnBPClick);

        _btnNext.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnNextClick);
        _btnStart.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnStartClick);
    }

    void OnOverviewClick()
    {
        _btnOverview.interactable = false;
        _btnBP.interactable = true;

        Utility.SetActive(_btnNext.gameObject, true);
        Utility.SetActive(_btnStart.gameObject, false);

        _overViewPanel.Show(GameManager.Instance._careerGame._match,true);
        _bpPanel.Hide();
    }

    void OnBPClick()
    {
        _btnOverview.interactable = true;
        _btnBP.interactable = false;

        Utility.SetActive(_btnNext.gameObject, false);
        Utility.SetActive(_btnStart.gameObject, true);

        _overViewPanel.Hide();
        _bpPanel.Show();
    }

    public void OnNextClick()
    {
        OnBPClick();
    }

    public void OnStartClick()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerPreMatch, UIManager.CanvasType.top);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerStartMatch, UIManager.CanvasType.top);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        OnOverviewClick();

        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_PreMatch, false, 0);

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
            }
        }
    }

    public override void Reopen()
    {
        base.Reopen();

        if (_overViewPanel.gameObject.activeSelf)
            _overViewPanel.Show(GameManager.Instance._careerGame._match,false);
        else
            _bpPanel.Show();
    }

    protected override void ShowBottomBar()
    {
    }

    protected override void HideBottomBar()
    {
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
