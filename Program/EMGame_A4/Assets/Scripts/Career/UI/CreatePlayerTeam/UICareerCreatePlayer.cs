using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System;
using UnityEngine.UI.Extensions;
using XL.Game.Language;

public class UICareerCreatePlayer : UICareerBase
{
    public InputField _name, _id;
    public Dropdown _position;
    public UIPolygon _ability;
    public Button _btnConfirm;
    public Text _nameError;
    public CfgCareerRole _playerAbility;
    public Text[] _playerAbilityTitle;
    public EMGamePositionMoba _playerPosition;
    private Action _callback;

    protected override void Awake()
    {
        base.Awake();

        _btnConfirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnClickConfirm);

        Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();
        dropData.options.Add(new Dropdown.OptionData(LanguageManager.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + EMGamePositionMoba.Top.ToString().ToUpper())));
        dropData.options.Add(new Dropdown.OptionData(LanguageManager.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + EMGamePositionMoba.Jungle.ToString().ToUpper())));
        dropData.options.Add(new Dropdown.OptionData(LanguageManager.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + EMGamePositionMoba.Mid.ToString().ToUpper())));
        dropData.options.Add(new Dropdown.OptionData(LanguageManager.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + EMGamePositionMoba.Adc.ToString().ToUpper())));
        dropData.options.Add(new Dropdown.OptionData(LanguageManager.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + EMGamePositionMoba.Support.ToString().ToUpper())));
        _position.ClearOptions();
        _position.AddOptions(dropData.options);
        _position.onValueChanged.AddListener(OnDropDownChanged);
        _position.value = 0;

        _name.onValueChanged.AddListener(OnNameChanged);
        _id.onValueChanged.AddListener(OnNameChanged);
    }

    void OnNameChanged(string name)
    {
        _nameError.gameObject.SetActive(false);

        if (_name.text!= "" && _id.text != "")
        {
            Utility.SetActive(_btnConfirm.gameObject, true);
        }
        else
        {
            Utility.SetActive(_btnConfirm.gameObject, false);
        }
    }

    protected override void ShowBottomBar()
    {

    }

    protected override void HideBottomBar()
    {

    }

    void OnDropDownChanged(int index)
    {
        _playerPosition = (EMGamePositionMoba)index;
        _playerAbility = GameManager.Instance._careerGame._playerManager._abilityTop;
        if(_playerPosition == EMGamePositionMoba.Jungle)
            _playerAbility = GameManager.Instance._careerGame._playerManager._abilityJungle;
        else if (_playerPosition == EMGamePositionMoba.Mid)
            _playerAbility = GameManager.Instance._careerGame._playerManager._abilityMid;
        else if (_playerPosition == EMGamePositionMoba.Adc)
            _playerAbility = GameManager.Instance._careerGame._playerManager._abilityAdc;
        else if (_playerPosition == EMGamePositionMoba.Support)
            _playerAbility = GameManager.Instance._careerGame._playerManager._abilitySupport;

        for (int i = 0; i < 5; i++)
        {
            _ability.VerticesDistances[i] = Mathf.Sqrt( (_playerAbility._baseAbility[i] + _playerAbility._addAbilityPerLevel[i] * _playerAbility._level)) / 10F;
            _playerAbilityTitle[i].text = Language.Instance.GetText("STRINGS.CONFIG.MOBA_ABILITY." + ((EMGameAblilityMoba)(i+1)).ToString().ToUpper()) + "(" + ((int)_playerAbility._baseAbility[i]).ToString()+ ")";
        }
        _ability.Refresh();
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _callback = argument[0] as Action;

        _name.text = "";
        _id.text = "";

        this.GetComponent<CanvasGroup>().DOFade(1, 0.5F);
        OnDropDownChanged(0);
        Utility.SetActive(_nameError.gameObject,false);
        Utility.SetActive(_btnConfirm.gameObject, false);
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);

        if (_callback != null)
            _callback();
    }

    void OnEnable()
    {
        StartCoroutine(PolygonCO());
        this.GetComponent<CanvasGroup>().alpha = 0;
    }

    void OnDisable()
    {
        StopCoroutine(PolygonCO());
    }

    IEnumerator PolygonCO()
    {
        yield return null;
        _ability.Refresh();
        yield break;
    }

    void OnClickConfirm()
    {
        if (Language.Instance.ContainSensitiveWords(_name.text))
        {
            _nameError.gameObject.SetActive(true);
            _nameError.ShowText("STRINGS.UI.LOGIN.CONTAINSENSITIVE");
            return;
        }

        if (Language.Instance.ContainSensitiveWords(_id.text))
        {
            _nameError.gameObject.SetActive(true);
            _nameError.ShowText("STRINGS.UI.LOGIN.CONTAINSENSITIVE");
            return;
        }

        GameManager.Instance._careerGame._player._name = _name.text;
        GameManager.Instance._careerGame._player._nickName = _id.text;
        GameManager.Instance._careerGame._player._position = _playerPosition;

        for (int i = 0; i < 5; i++)
        {
            GameManager.Instance._careerGame._player._gamerAbility[i] = _playerAbility._baseAbility[i];
        }
        GameManager.Instance._careerGame._player._skills = new List<EMTeamMember.MemberSkill>();
        foreach (var skill in _playerAbility._skills)
        {
            GameManager.Instance._careerGame._player.AddSkill(skill);
        }
        GameManager.Instance._careerGame._player._talents = new List<uint>();
        foreach (var talent in _playerAbility._talents)
        {
            GameManager.Instance._careerGame._player._talents.Add(talent.ID);
        }

        GameManager.Instance._careerGame._playerTeamMembers[GameManager.Instance._careerGame._playerTeamMembers.Count - 1] = GameManager.Instance._careerGame._playerTeamMembers[(int)_playerPosition];
        GameManager.Instance._careerGame._playerTeamMembers[(int)_playerPosition] = 0;

        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerCreatePlayer, UIManager.CanvasType.normal);
    }

    protected override void Update()
    {
        base.Update();

        if (Input.GetKeyDown(KeyCode.Return) && _btnConfirm.gameObject.activeSelf)
        {
            OnClickConfirm();
        }
    }
}
