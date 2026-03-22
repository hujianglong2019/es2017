using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UISetting : UIBase
{
    public Button _btnGame;
    public Button _btnVideo;
    public Button _btnAudio;

    public Color _btnNormalColor;
    public Color _btnSelectedColor;

    public RectTransform _game;
    public RectTransform _video;
    public RectTransform _audio;

    //game
    public Dropdown _languageConfig;
    public Dropdown _currencyConfig;
    public Dropdown _autoSavesConfig;
    public Toggle _tutorial;
    public Toggle[] _tutorials;
    public Toggle[] _runInBackgrounds;
    public Dropdown _timeFormatConfig;

    //video
    public Dropdown _resolutionConfig;
    public Dropdown _graphicConfig;
    public Dropdown _fullScreen;

    //audio
    public Slider _masterSound;
    public Text _masterSoundValue;
    public Slider _sound;
    public Text _soundValue;
    public Slider _music;
    public Text _musicValue;

    //btn
    public Button _btnCancel;
    public Button _btnOK;

    public Text _verson;

    //last data
    protected int _languageIndex;
    protected int _currencyIndex;
    protected int _autosaveIdnex;
    protected int _tutorialIndex;
    protected int _runinbackgroundIndex;
    protected int _timeFormatIndex;

    protected int _resolutionIndex;
    protected int _fullScreenIndex;
    protected int _graphicQuality;

    protected float _masterVolume;
    protected float _muicsVolume;
    protected float _soundVolume;

    protected bool _bSetting;

    protected override void Awake()
    {
        base.Awake();

        //GameObject bg = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UIBlack") as GameObject);
        //bg.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        //bg.GetComponent<RectTransform>().SetAsFirstSibling();
        //bg.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _btnGame.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickGame);
        _btnVideo.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickVideo);
        _btnAudio.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickAudio);

        _languageConfig.onValueChanged.AddListener(OnLanguageChanged);
        _currencyConfig.onValueChanged.AddListener(OnCurrencyChanged);
        _autoSavesConfig.onValueChanged.AddListener(OnAutoSaveChanged);
        _tutorial.onValueChanged.AddListener(OnTutorialChanged);
        _timeFormatConfig.onValueChanged.AddListener(OnTimeFormatChanged);
        _tutorials[1].onValueChanged.AddListener(OnTutorialChanged);
        _runInBackgrounds[1].onValueChanged.AddListener(OnRunInBackgroundChanged);

        _resolutionConfig.onValueChanged.AddListener(OnScreenResolutionChanged);
        _graphicConfig.onValueChanged.AddListener(OnGraphicQualityChanged);
        _fullScreen.onValueChanged.AddListener(OnFullScreenChanged);

        _masterSound.onValueChanged.AddListener(OnMasterVolumeChanged);
        _music.onValueChanged.AddListener(OnMusicVolumeChanged);
        _sound.onValueChanged.AddListener(OnSoundVolumeChanged);

        _btnCancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnCancel);
        _btnOK.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnApply);

        _verson.text = GameManager.Instance._saveSystem.GameVerson;
    }

    void OnEnable()
    {
        OnClickGame();
    }

    void OnClickGame()
    {
        _game.gameObject.SetActive(true);
        _game.SetAsLastSibling();
        _btnGame.transform.GetChild(0).GetComponent<Text>().color = _btnSelectedColor;
        _btnVideo.transform.GetChild(0).GetComponent<Text>().color = _btnNormalColor;
        _btnAudio.transform.GetChild(0).GetComponent<Text>().color = _btnNormalColor;
    }

    void OnClickVideo()
    {
        _video.gameObject.SetActive(true);
        _video.SetAsLastSibling();
        _btnGame.transform.GetChild(0).GetComponent<Text>().color = _btnNormalColor;
        _btnVideo.transform.GetChild(0).GetComponent<Text>().color = _btnSelectedColor;
        _btnAudio.transform.GetChild(0).GetComponent<Text>().color = _btnNormalColor;
    }

    void OnClickAudio()
    {
        _audio.gameObject.SetActive(true);
        _audio.SetAsLastSibling();
        _btnGame.transform.GetChild(0).GetComponent<Text>().color = _btnNormalColor;
        _btnVideo.transform.GetChild(0).GetComponent<Text>().color = _btnNormalColor;
        _btnAudio.transform.GetChild(0).GetComponent<Text>().color = _btnSelectedColor;
    }

    public override void Open(params object[] argument)
    {
        LuaManager.Instance.InitLocalization();

        #region Video

        //resolution
        Resolution[] res =    Screen.resolutions;
        List<Dropdown.OptionData> options = new List<Dropdown.OptionData>();

        for (int i= res.Length - 1; i>=0;i--)
        {
            if (res[i].width < 1024)
                continue;

            string str = res[i].width.ToString() + "*" + (res[i].width * 9 / 16).ToString();
            bool canAdd = true;
            foreach(var d in options)
            {
                if(d.text == str)
                {
                    canAdd = false;
                    break;
                }
            }
            if(canAdd)
			    options.Add(new Dropdown.OptionData(str));
        }
        _resolutionConfig.ClearOptions();
        _resolutionConfig.AddOptions(options);

        _resolutionIndex = 0;
        _resolutionConfig.value = _resolutionIndex;

        for (int i = 0; i < options.Count; i++)
        {
            string[] data = options[i].text.Split('*');
            int w = int.Parse(data[0]);
            int h = int.Parse(data[1]);

            if ( w == Screen.width && h ==  Screen.height)
            {
                _resolutionIndex = i;
                _resolutionConfig.value = _resolutionIndex;
                break;
            }
        }

        //graphic quality
        Dropdown.OptionDataList  dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();

        dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.SETTING.LOW")));
        dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.SETTING.MID")));
        dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.SETTING.HIGH")));
 
        _graphicConfig.ClearOptions();
        _graphicConfig.AddOptions(dropData.options);
        _graphicQuality = QualitySettings.GetQualityLevel() / 2;
        _graphicConfig.value = _graphicQuality;
        PlayerPrefs.SetInt("graphicquality", _graphicQuality * 2 + 1);


        //displaymode
        dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();

        dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.SETTING.WINDOWED")));
        dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.SETTING.FULLSCREEN")));

        _fullScreen.ClearOptions();
        _fullScreen.AddOptions(dropData.options);

        if (Screen.fullScreen)
            PlayerPrefs.SetInt("fullscreen", 1);
        else PlayerPrefs.SetInt("fullscreen", 0);

        _fullScreenIndex = PlayerPrefs.GetInt("fullscreen");
        _fullScreen.value = _fullScreenIndex;

        #endregion

        #region Game
        //language
        dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();

        for (int i=0;i< LuaManager.Instance._languages.Count;i++)
        {
            dropData.options.Add(new Dropdown.OptionData(LuaManager.Instance._languages[i].name));
        }
        _languageConfig.ClearOptions();
        _languageConfig.AddOptions(dropData.options);
        _languageConfig.value = Language.Instance.CurrentLanguage;
      
        if (Language.Instance.CurrentLanguage >= LuaManager.Instance._languages.Count)
            _languageIndex = 0;
        else _languageIndex = Language.Instance.CurrentLanguage;

        Language.Instance.CurrentLanguage = _languageIndex;

        //currency
        dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();

        foreach (string s in Enum.GetNames(typeof(CurrencyType)))
        {
            dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.SETTING." + s.ToUpper())));
        }

        _currencyConfig.ClearOptions();
        _currencyConfig.AddOptions(dropData.options);
        _currencyConfig.value = PlayerPrefs.GetInt("currency");
        _currencyIndex = PlayerPrefs.GetInt("currency");

        //AUTO SAVE
        dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();
  
        dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.SETTING.EVERYDAY")));
        dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.SETTING.EVERYWEEK")));
        dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.SETTING.EVERYTWOWEEK")));
        dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.SETTING.EVERYMONTH")));
        dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.SETTING.EVERYYEAR")));
        dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.SETTING.NEVERAUTOSAVE")));

        _autoSavesConfig.ClearOptions();
        _autoSavesConfig.AddOptions(dropData.options);

        if(!PlayerPrefs.HasKey("autosave"))
        {
            PlayerPrefs.SetInt("autosave", 1); //默认一周一次
        }

        _autoSavesConfig.value = PlayerPrefs.GetInt("autosave");
        _autosaveIdnex = PlayerPrefs.GetInt("autosave");

        //Tutorial
        _tutorialIndex = PlayerPrefs.GetInt("tutorial");
        _tutorial.isOn = _tutorialIndex == 1;
        _tutorials[1].isOn = _tutorial.isOn;
        _tutorials[0].isOn = !_tutorials[1].isOn;

        //Run In Background
        _runinbackgroundIndex = PlayerPrefs.GetInt("runinbackground");
        _runInBackgrounds[1].isOn = _runinbackgroundIndex == 1;
        _runInBackgrounds[0].isOn = !_runInBackgrounds[1].isOn;

        //Time Format
        dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();

        dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.SETTING.DDMMYY")));
        dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.SETTING.MMDDYY")));
        dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.SETTING.YYMMDD")));

        _timeFormatConfig.ClearOptions();
        _timeFormatConfig.AddOptions(dropData.options);
        _timeFormatConfig.value = PlayerPrefs.GetInt("timeformat");
        _timeFormatIndex = PlayerPrefs.GetInt("timeformat");

        #endregion

        #region Audio
        //audio
        _masterSound.value = AudioManager.Instance.PlayMasterVolume;
        _masterSoundValue.text = ((int)(AudioManager.Instance.PlayMasterVolume * 100)).ToString();
        _music.value = AudioManager.Instance.PlayMusicVolume;
        _musicValue.text = ((int)(AudioManager.Instance.PlayMusicVolume * 100)).ToString();
        _sound.value = AudioManager.Instance.PlaySoundVolume;
        _soundValue.text = ((int)(AudioManager.Instance.PlaySoundVolume * 100)).ToString();

        _masterVolume = AudioManager.Instance.PlayMasterVolume;
        _muicsVolume = AudioManager.Instance.PlayMusicVolume;
        _soundVolume = AudioManager.Instance.PlaySoundVolume;
        #endregion

        _bSetting = false;

        base.Open(argument);
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);
    }

    void BtnCancel()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        if(_bSetting)
            UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top,"", "STRINGS.UI.SETTING.CANCELSETTING", UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(CancelCallback));
        else UIManager.Instance.Command(UIOperation.Hide, UIModelName.Setting, this._canvasType);
    }

    void CancelCallback(UIDialogBtnStat stat)
    {
        if(stat== UIDialogBtnStat.ok)
        {
            Language.Instance.CurrentLanguage = _languageIndex;
            PlayerPrefs.SetInt("currency", _currencyIndex);
            PlayerPrefs.SetInt("autosave", _autosaveIdnex);
            PlayerPrefs.SetInt("tutorial", _tutorialIndex);

            PlayerPrefs.SetInt("runinbackground", _runinbackgroundIndex);
            Application.runInBackground = _runinbackgroundIndex == 1;
            //_tutorial.isOn = PlayerPrefs.GetInt("tutorial") == _tutorialIndex;
            //_tutorials[1].isOn = _tutorial.isOn;
            //_tutorials[0].isOn = !_tutorials[1].isOn;
            PlayerPrefs.SetInt("timeformat", _timeFormatIndex);

            //display mode and resolution
            PlayerPrefs.SetInt("fullscreen", _fullScreenIndex);
            _resolutionConfig.value = _resolutionIndex;

            //graphic quality
            PlayerPrefs.SetInt("graphicquality", _graphicQuality * 2 + 1);
            QualitySettings.SetQualityLevel(_graphicQuality * 2 + 1);

            //audion
            AudioManager.Instance.PlayMasterVolume = _masterVolume;
            AudioManager.Instance.PlayMusicVolume = _muicsVolume;
            AudioManager.Instance.PlaySoundVolume = _soundVolume;
            UIManager.Instance.Command(UIOperation.Hide, UIModelName.Setting, this._canvasType);
        }
    }

    void BtnApply()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.Setting, this._canvasType);
        UIManager.Instance.RefreshActiveUI();
    }

    void OnLanguageChanged(int index)
    {
        Language.Instance.CurrentLanguage = index;

        //刷新
        Open();

        _bSetting = true;
    }

    void OnCurrencyChanged(int index)
    {
        PlayerPrefs.SetInt("currency", index);
        _bSetting = true;
    }

    void OnAutoSaveChanged(int index)
    {
        PlayerPrefs.SetInt("autosave", index);
        _bSetting = true;
    }

    void OnTutorialChanged(bool value)
    {
        if(value)
            PlayerPrefs.SetInt("tutorial", 1);
        else PlayerPrefs.SetInt("tutorial", 0);
        _bSetting = true;
    }

    void OnRunInBackgroundChanged(bool value)
    {
        if (value)
            PlayerPrefs.SetInt("runinbackground", 1);
        else PlayerPrefs.SetInt("runinbackground", 0);
        UnityEngine.Application.runInBackground = value;
        _bSetting = true;
    }

    void OnTimeFormatChanged(int index)
    {
        PlayerPrefs.SetInt("timeformat", index);
        _bSetting = true;
    }

    void OnScreenResolutionChanged(int index)
    {
        bool fullscreen = PlayerPrefs.GetInt("fullscreen") == 1;
        string[] data = _resolutionConfig.options[index].text.Split('*');
        int w = int.Parse(data[0]);
        int h = int.Parse(data[1]);
        Screen.SetResolution(w, h, fullscreen);
        _bSetting = true;
    }

    void OnGraphicQualityChanged(int index)
    {
        PlayerPrefs.SetInt("graphicquality", index * 2 + 1);
        QualitySettings.SetQualityLevel(index*2 + 1);
        _bSetting = true;
    }

    void OnFullScreenChanged(int value)
    {
        PlayerPrefs.SetInt("fullscreen", value);
        OnScreenResolutionChanged(_resolutionConfig.value);
        _bSetting = true;
    }

    void OnMasterVolumeChanged(float value)
    {
        AudioManager.Instance.PlayMasterVolume = value;
        _masterSoundValue.text = ((int)(AudioManager.Instance.PlayMasterVolume * 100)).ToString();
        _bSetting = true;
    }

    void OnMusicVolumeChanged(float value)
    {
        AudioManager.Instance.PlayMusicVolume = value;
        _musicValue.text = ((int)(AudioManager.Instance.PlayMusicVolume * 100)).ToString();
        _bSetting = true;
    }

    void OnSoundVolumeChanged(float value)
    {
        AudioManager.Instance.PlaySoundVolume = value;
        _soundValue.text = ((int)(AudioManager.Instance.PlaySoundVolume * 100)).ToString();
        _bSetting = true;
    }
}
