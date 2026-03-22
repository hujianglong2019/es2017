using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;
using XL.Game.Language;

public class UICreateClub : UIBase {

    public UICreateClubIcon _createClubIcon;

    public RectTransform _focusPanel;
    public TMPro.TMP_InputField _name;
    public Image _nameOK;
    public Text _nameError;

    public TMPro.TMP_InputField _nickName;
    public Image _nickNameOK;
    public Text _nickNameError;

    public Dropdown _Continent;
    public Dropdown _Nation;
    protected List<LuaManager.CfgNationData> _nations;
    public Dropdown _Region;
    protected List<string> _regions;

    public Toggle[] _finance;
    public Toggle[] _gameType;
    public Toggle[] _league;
    public Toggle[] _tutorials;
    public Toggle[] _cloud;
    public RectTransform _leagueSelect;

    public Button _btnOK;
    public Button _btnCancel;

    protected override void Awake()
    {
        base.Awake();
        _name.Select();
        _btnOK.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnStartGame);
        _btnCancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _name.onValueChanged.AddListener(OnNameChanged);
        _nickName.onValueChanged.AddListener(OnNickNameChanged);
        _nameOK.gameObject.SetActive(false);
        _nickNameOK.gameObject.SetActive(false);
        _btnOK.interactable = false;
        _nameError.gameObject.SetActive(false);
        _nickNameError.gameObject.SetActive(false);

        //setting continent
        Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();
        foreach (string s in LuaManager.Instance._continents)
        {
            dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.CONFIG.CONTINENT." + s)));
        }
        _Continent.onValueChanged.AddListener(onContinentChanged);
        _Continent.ClearOptions();
        _Continent.AddOptions(dropData.options);

        for(int i=0;i< LuaManager.Instance._continents.Count;i++)
        {
            if (LuaManager.Instance._continents[i] == "Asia")
            {
                _Continent.value = i;
                break;
            }
        }

        onContinentChanged(_Continent.value);
    }

    void OnNameChanged(string name)
    {
        if(name!=null && name !="")
        {
            _nameOK.gameObject.SetActive(true);
            _btnOK.interactable = true;

            if(name.Length>20)
            {
                name = name.Substring(0, 20);
                _name.text = name;
                _nameError.gameObject.SetActive(true);
            }
            else
            {
                _nameError.gameObject.SetActive(false);
            }
        }
        else
        {
            _nameOK.gameObject.SetActive(false);
            _btnOK.interactable = false;
        }
    }

    void OnNickNameChanged(string name)
    {
        if (name != null && name != "")
        {
            _nickNameOK.gameObject.SetActive(true);

            if (name.Length > 20)
            {
                name = name.Substring(0, 20);
                _nickName.text = name;
                _nickNameError.gameObject.SetActive(true);
            }
            else
            {
                _nickNameError.gameObject.SetActive(false);
            }
        }
        else
        {
            _nameOK.gameObject.SetActive(false);
        }
    }

    protected override void Update()
    {
        base.Update();
        _focusPanel.gameObject.SetActive(false);

        if (_name.isFocused)
        {
            ShowFocus(_name.GetComponent<RectTransform>());
        }

        if (_nickName.isFocused)
        {
            ShowFocus(_nickName.GetComponent<RectTransform>());
        }
    }

    void ShowFocus(RectTransform P)
    {
        _focusPanel.transform.SetParent(P.transform.parent, false);
        _focusPanel.anchoredPosition = P.anchoredPosition;
        _focusPanel.gameObject.SetActive(true);
    }

    void onContinentChanged(int index)
    {
        string continentName = LuaManager.Instance._continents[index];
        _nations = LuaManager.Instance.GetContinentNations(continentName);
 
        Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();
        foreach (var s in _nations)
        {
            dropData.options.Add(new Dropdown.OptionData(s.name));
        }

        _Nation.ClearOptions();
        _Nation.AddOptions(dropData.options);
        _Nation.onValueChanged.AddListener(onNationChanged);
        _Nation.value = 0;

        for (int i = 0; i < _nations.Count; i++)
        {
            if (_nations[i].nation.ToString() == "CHN")
            {
                _Nation.value = i;
                break;
            }
        }

        onNationChanged(_Nation.value);
    }

    void onNationChanged(int index)
    {
        _regions = LuaManager.Instance.GetNationRegions(_nations[index].nation);

        Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();

        foreach (string s in _regions)
        {
            dropData.options.Add(new Dropdown.OptionData(s));
        }
        _Region.ClearOptions();
        _Region.AddOptions(dropData.options);
        _Region.value = 0;

        for (int i = 0; i < _regions.Count; i++)
        {
            if (_regions[i] == "Zhejiang")
            {
                _Region.value = i;
                break;
            }
        }
    }

    void BtnStartGame()
    {
        
        if (Language.Instance.ContainSensitiveWords(_name.text))
        {
            _name.text = Language.Instance.GetText("STRINGS.UI.LOGIN.CONTAINSENSITIVE");
            return;
        }

        NewGameData newData = new NewGameData();
        newData.clubName = _name.text;
        newData.nickName = _nickName.text;
        newData.clubIconFigure = _createClubIcon.GetFiugre();
        newData.continent = LuaManager.Instance._continents[_Continent.value];
        newData.nation = _nations[_Nation.value].nation;
        newData.region = _regions[_Region.value];

        //游戏类别
        newData.gameType = EMGameType.FPS;
        for (int i = 0; i < _gameType.Length; i++)
        {
            if (_gameType[i].isOn)
            {
                newData.gameType = (EMGameType)(i);
                break;
            }
        }

        //财政
        newData.financeLevel = 0;
        for (int i = 0; i < _finance.Length; i++)
        {
            if (_finance[i].isOn)
            {
                newData.financeLevel = i;
                break;
            }
        }

        //引导
        for (int i = 0; i < _tutorials.Length; i++)
        {
            if(_tutorials[i].isOn)
            {
                PlayerPrefs.SetInt("tutorial", i);
                break;
            }
        }

        newData.tutorial = GameConst.TutorialAvaliable();

        //联赛等级
        newData.leagueLevel = 0;
        for (int i = 0; i < _league.Length; i++)
        {
            if (_league[i].isOn)
            {
                newData.leagueLevel = i;
                break;
            }
        }

        //云存档
        newData.cloud = _cloud[1].isOn;

        UIManager.Instance.Command(UIOperation.Show, UIModelName.LoginLoading, UIManager.CanvasType.normal,true);

        StartCoroutine("NewGame", newData);
    }

    IEnumerator NewGame(NewGameData newData)
    {
        yield return new WaitForSeconds(0.1f);

        int createGameCount = 0;
        if (PlayerPrefs.HasKey("CreateGameCount"))
        {
            createGameCount = PlayerPrefs.GetInt("CreateGameCount");
        }
        createGameCount++;
        PlayerPrefs.SetInt("CreateGameCount", createGameCount);

        GameManager.Instance.NewGame(newData);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CreateClub, UIManager.CanvasType.normal);
    }

    void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CreateClub, UIManager.CanvasType.normal);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Login, UIManager.CanvasType.normal);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if (GameManager.Instance._debugMode)
        {
            _leagueSelect.gameObject.SetActive(true);
        }
        else
        {
            _leagueSelect.gameObject.SetActive(false);
        }

        _tutorials[1].isOn = GameConst.TutorialAvaliable();
        _tutorials[0].isOn = !GameConst.TutorialAvaliable();

        int createGameCount = 0;
        if (PlayerPrefs.HasKey("CreateGameCount"))
        {
            createGameCount = PlayerPrefs.GetInt("CreateGameCount");
        }

        if (GameManager.Instance._isSteam || createGameCount>=1)
        {
            _tutorials[1].transform.parent.gameObject.SetActive(true);
        }
        else
        {
            _tutorials[1].transform.parent.gameObject.SetActive(false);
            _tutorials[1].isOn = true;
            _tutorials[0].isOn = false;
        }

    }
}
