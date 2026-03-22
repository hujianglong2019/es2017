using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class UICareerResearch : UICareerBase
{
    public Button _btnHero, _btnLevel, _btnType, _btnEffect, _btnPreview;
    public GameObject _btnNext, _btnStart;
    public GameObject _coverLevel, _coverType, _coverEffect, _coverPreview;

    public UICareerResearchHeroPanel _heroPanel;
    public UICareerResearchLevelPanel _levelPanel;
    public UICareerResearchTypePanel _typePanel;
    public UICareerResearchEffectPanel _effectPanel;
    public UICareerResearchPreviewPanel _previewPanel;

    public UITutorialSequence _tutorialSequence;

    private Action _callback;

    public string _currentHero
    {
        private set;
        get;
    }
    public int _level
    {
        private set;
        get;
    }
    public uint _type
    {
        private set;
        get;
    }
    public uint _effect
    {
        private set;
        get;
    }

    protected override void Awake()
    {
        base.Awake();

        _btnHero.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnHeroClick);
        _btnLevel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnLevelClick);
        _btnType.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnTypeClick);
        _btnEffect.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnEffectClick);
        _btnPreview.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnPreviewClick);
    }

    protected override void Update()
    {
        base.Update();

        if(!_btnHero.interactable)
        {
            if(!string.IsNullOrEmpty(_heroPanel._hero))
            {
                if(_currentHero != _heroPanel._hero)
                {
                    _currentHero = _heroPanel._hero;

                    _level = 0;
                    _type = _effect = 0;

                    Utility.SetActive(_coverLevel, true);
                    Utility.SetActive(_coverType, true);
                    Utility.SetActive(_coverEffect, true);
                    Utility.SetActive(_coverPreview, true);

                }

                Utility.SetActive(_btnNext, true);
            }
            else
            {
                Utility.SetActive(_btnNext, false);

                Utility.SetActive(_coverLevel, true);
                Utility.SetActive(_coverType, true);
                Utility.SetActive(_coverEffect, true);
                Utility.SetActive(_coverPreview, true);
            }
        }
        else if(!_btnLevel.interactable)
        {
            if (_level != _levelPanel._level)
            {
                _level = _levelPanel._level;
            }

            Utility.SetActive(_btnNext, _level > 0);
        }
        else if(!_btnType.interactable)
        {
            if(_type != _typePanel._type)
            {
                _type = _typePanel._type;

                _effect = 0;

                Utility.SetActive(_coverEffect, true);
                Utility.SetActive(_coverPreview, true);
            }

            Utility.SetActive(_btnNext, _type > 0);
        }
        else if(!_btnEffect.interactable)
        {
            if(_effect != _effectPanel._effect)
            {
                _effect = _effectPanel._effect;
            }

            Utility.SetActive(_btnNext, _effect > 0);
        }
    }

    void OnHeroClick()
    {
        _btnHero.interactable = false;
        _btnLevel.interactable = _btnType.interactable = _btnEffect.interactable = _btnPreview.interactable = true;

        _heroPanel.Show(_currentHero);

        _levelPanel.Hide();
        _typePanel.Hide();
        _effectPanel.Hide();
        _previewPanel.Hide();

        Utility.SetActive(_btnStart, false);
    }

    void OnLevelClick()
    {
        _btnLevel.interactable = false;
        _btnHero.interactable = _btnType.interactable = _btnEffect.interactable = _btnPreview.interactable = true;

        _levelPanel.Show(_level, this);
        Utility.SetActive(_heroPanel.gameObject, false);
        _typePanel.Hide();
        _effectPanel.Hide();
        _previewPanel.Hide();

        Utility.SetActive(_btnStart, false);
    }

    void OnTypeClick()
    {
        _btnType.interactable = false;
        _btnHero.interactable = _btnLevel.interactable = _btnEffect.interactable = _btnPreview.interactable = true;

        _typePanel.Show(_type, this);
        Utility.SetActive(_heroPanel.gameObject, false);
        _levelPanel.Hide();
        _effectPanel.Hide();
        _previewPanel.Hide();

        Utility.SetActive(_btnStart, false);
    }

    void OnEffectClick()
    {
        _btnEffect.interactable = false;
        _btnHero.interactable = _btnLevel.interactable = _btnType.interactable = _btnPreview.interactable = true;

        _effectPanel.Show(_effect, this);
        Utility.SetActive(_heroPanel.gameObject, false);
        _levelPanel.Hide();
        _typePanel.Hide();
        _previewPanel.Hide();

        Utility.SetActive(_btnStart, false);
    }

    void OnPreviewClick()
    {
        _btnPreview.interactable = false;
        _btnHero.interactable = _btnLevel.interactable = _btnType.interactable = _btnEffect.interactable = true;

        _previewPanel.Show(this);
        Utility.SetActive(_heroPanel.gameObject, false);
        _levelPanel.Hide();
        _typePanel.Hide();
        _effectPanel.Hide();

        Utility.SetActive(_btnNext, false);
        Utility.SetActive(_btnStart, true);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if(GameManager.Instance._careerGame._player._skills.Count >= GameManager.Instance._careerGame._player._skillLimit)
        {
            if (argument.Length > 0)
            {
                _callback = argument[0] as Action;
                _callback();
            }

            List<UICareerDialogueCustom.DialogData> dialogData = new List<UICareerDialogueCustom.DialogData>();
            dialogData.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.RESEARCH.SKILL_LIMIT_WARNING") });
            dialogData.Add(new UICareerDialogueCustom.DialogData()
            {
                _type = UICareerDialogueCustom.DialogDataType.MultipleChoice,
                _choices = new List<string>() { XL.Game.Language.Language.Instance.GetText("STRINGS.WORD.CONFIRM"), XL.Game.Language.Language.Instance.GetText("STRINGS.WORD.CANCEL") },
                _choiceEffect = new List<UICareerDialogueCustom.DialogAction>() {
                                new UICareerDialogueCustom.DialogAction() { _type = UICareerDialogueCustom.DialogActionType.DoMethod, _method = (b)=>
                                {
                                    UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerSkillManage, UIManager.CanvasType.top, UICareerSkillManage.ManageType.Forget);
                                } } ,
                                new UICareerDialogueCustom.DialogAction() {  _type = UICareerDialogueCustom.DialogActionType.DoMethod, _method = (b)=>
                                {
                                    
                                } } }
            });

            UICareerDialogueCustom.Show(dialogData, null);

            UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerResearch, UIManager.CanvasType.top);
            return;
        }

        this.GetComponent<CanvasGroup>().alpha = 0F;
        this.GetComponent<CanvasGroup>().DOFade(1, 0.2F);

        _currentHero = "";
        _level = 0;
        _type = _effect = 0;

        OnHeroClick();

        _coverLevel.SetActive(true);
        _coverType.SetActive(true);
        _coverEffect.SetActive(true);
        _coverPreview.SetActive(true);

        _btnNext.SetActive(false);
        _btnStart.SetActive(false);

        if (argument.Length > 0)
            _callback = argument[0] as Action;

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
                if (_heroPanel._pool._currentHeroData.Count > 0)
                    GameManager.Instance._careerGame._player.ChangeHeorUnderstand(_heroPanel._pool._currentHeroData[0].id.ToString(), 500);
            }
        }
    }


    public override void Close(params object[] argument)
    {
        base.Close(argument);

        bool bCallback = true;
        if (argument.Length > 0)
            bCallback = (bool)argument[0];

        if (bCallback && _callback != null)
            _callback();
    }

    public void OnNextClick()
    {
        if(_heroPanel.gameObject.activeSelf)
        {
            OnLevelClick();

            Utility.SetActive(_coverLevel, false);
        }
        else if(_levelPanel.gameObject.activeSelf)
        {
            OnTypeClick();

            Utility.SetActive(_coverType, false);
        }
        else if(_typePanel.gameObject.activeSelf)
        {
            OnEffectClick();

            Utility.SetActive(_coverEffect, false);
        }
        else if(_effectPanel.gameObject.activeSelf)
        {
            OnPreviewClick();

            Utility.SetActive(_coverPreview, false);
        }
    }

    public void OnStartClick()
    {
        EMTeamMember.MemberSkill skill;

        int hero = 0;
        EMCharacter character = EMCharacter.Fighters;
        if (int.TryParse(_currentHero, out hero))
            skill = new EMTeamMember.MemberSkill(EMMobaSkillType.Common, _level, 0, hero, character);
        else
        {
            character = (EMCharacter)Enum.Parse(typeof(EMCharacter), _currentHero);
            skill = new EMTeamMember.MemberSkill(EMMobaSkillType.Common, _level, 0, 0, character);
        }

        skill.attack = _type;
        skill.effect = _effect;

        CfgCareerTalentSkill cfgSkill = GameManager.Instance._careerGame._talentSkillManager.GetTalentSkill(_type);

        List<int> heroes = new List<int>();
        List<int> levels = new List<int>();
        if (hero == 0) //通用技巧
        {
            foreach (var h in GameManager.Instance._careerGame._championManager.GetHeroByCharacter(character))
            {
                CfgChampionNew cfgHero = GameManager.Instance._careerGame._championManager.GetChampion(h);

                if (null != cfgSkill && null != cfgHero)
                {
                    if (cfgHero._tag != cfgSkill._talnet._tag)
                        continue;
                }

                int old = GameManager.Instance._careerGame._player.GetHeroSkillLevel((int)h);
                if (_level > old)
                {
                    heroes.Add((int)h);
                    levels.Add(old);
                }
            }
        }
        else //专属技巧
        {
            int oldLevel = GameManager.Instance._careerGame._player.GetHeroSkillLevel(hero);
            if (_level > oldLevel)
            {
                heroes.Add(hero);
                levels.Add(oldLevel);
            }
        }

        //消耗理解
        GameManager.Instance._careerGame._player.ChangeHeorUnderstand(_currentHero, -EMCareerRole.SKILL_COST[_level - 1]);
        //获得技巧
        GameManager.Instance._careerGame._player.AddSkill(skill);

        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerResearch, UIManager.CanvasType.top,false);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerResearchResult, UIManager.CanvasType.top, skill, heroes, levels,_callback);
    }

    public void OnTutorialHeroSelect()
    {
        if (_heroPanel._pool._currentHeroData.Count > 0)
            _heroPanel.OnHeroSelect(_heroPanel._pool._currentHeroData[0].id.ToString());
        else
            _heroPanel.OnHeroSelect("1");
    }

    public void OnTutorialEffectSelect()
    {
        if(_effectPanel._effects.Count > 0)
        {
            _effectPanel.OnItemSelect(0);
        }
    }

    public void OnTutorialLevelSelect()
    {
        _levelPanel.OnLevelSelect(1);
    }

    public void OnTutorialTypeSelect()
    {
        _typePanel.OnLevelSelect(0);
    }

    public void OnTutorialClose()
    {
        if (_heroPanel._pool._currentHeroData.Count > 0)
            GameManager.Instance._careerGame._player.ChangeHeorUnderstand(_heroPanel._pool._currentHeroData[0].id.ToString(), -500);

        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerResearch, UIManager.CanvasType.top);
    }

    protected override bool UpdateHotKey()
    {
        if(!base.UpdateHotKey())
        {
            return false;
        }

        if(Input.GetKeyDown(KeyCode.Return) && _btnNext.gameObject.activeSelf)
        {
            OnNextClick();
        }
        else if(Input.GetKeyDown(KeyCode.Return) && _btnStart.gameObject.activeSelf)
        {
            OnStartClick();
        }

        return true;
    }
}
