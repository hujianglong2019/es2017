using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using XL.Game.Language;

public class UIMobaTacticSetting : MonoBehaviour
{
    public Toggle _toggleKeyPeriodEarly, _toggleKeyPeriodMid;
    public Toggle _toggleControlSingle, _toggleControlTeam;
    public Text _textKeyPeriod, _textControl;
    public Dropdown _gankJungleDrop, _gankMidDrop, _laneTopDrop, _laneMidDrop, _laneBotDrop;
    public Text _gankJungleText, _gankMidText, _laneTopText, _laneMidText, _laneBotText;
    public Toggle _toggleCommon, _toggleCustom;
    public GameObject _panelCommon, _panelCustom;
    public List<Transform> _togglePositions;
    public Text _laneWarningText;
    public Dropdown _defenseDrop;
    public Text _defenseText;

    private EMTeam _team;
    private bool[,] _laneSettings;
    private UIToggle[,] _laneToggles;

    void Awake()
    {
        //init dropdown content
        Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();
        for (int i = 0; i < 5; i++)
        {
            string name = Language.Instance.GetText("STRINGS.UI.TACTICMOBA.GANKOPTION" + (i + 1));
            dropData.options.Add(new Dropdown.OptionData(name));
        }
        _gankJungleDrop.ClearOptions();
        _gankMidDrop.ClearOptions();

        _gankJungleDrop.AddOptions(dropData.options);
        dropData.options.RemoveAt(0); //中单没有"游走中路"选项
        _gankMidDrop.AddOptions(dropData.options);

        dropData.options.Clear();
        for (int i = 0; i < 3; i++)
        {
            string name = Language.Instance.GetText("STRINGS.UI.TACTICMOBA.LANEOPTION" + (i + 1));
            dropData.options.Add(new Dropdown.OptionData(name));
        }
        _laneTopDrop.ClearOptions();
        _laneMidDrop.ClearOptions();
        _laneBotDrop.ClearOptions();

        _laneTopDrop.AddOptions(dropData.options);
        _laneMidDrop.AddOptions(dropData.options);
        _laneBotDrop.AddOptions(dropData.options);

        _gankJungleDrop.onValueChanged.AddListener(OnGankJungleChanged);
        _gankMidDrop.onValueChanged.AddListener(OnGankMidChanged);
        _laneTopDrop.onValueChanged.AddListener(OnLaneTopChanged);
        _laneMidDrop.onValueChanged.AddListener(OnLaneMidChanged);
        _laneBotDrop.onValueChanged.AddListener(OnLaneBotChanged);

        _toggleCommon.onValueChanged.AddListener(OnToggleCommonChange);
        if(null != _toggleKeyPeriodEarly)
            _toggleKeyPeriodEarly.onValueChanged.AddListener(OnToggleKeyPeriodChange);

        if (null != _toggleControlSingle)
            _toggleControlSingle.onValueChanged.AddListener(OnToggleControlSingleChange);

        //init lane button
        _laneSettings = new bool[3, 5];
        _laneToggles = new UIToggle[3, 5];
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if (i > 0)
                {
                    Transform item = Instantiate(_togglePositions[j].GetChild(0));
                    item.SetParent(_togglePositions[j]);
                    item.transform.localScale = Vector3.one;
                    item.transform.localPosition = Vector3.zero;
                    item.GetComponentInChildren<Text>().ShowText("STRINGS.CONFIG.POSITION_MOBA." + ((MobaPlayerPosition)i).ToString());
                    _laneToggles[j, i] = item.GetComponent<UIToggle>();
                }
                else
                {
                    _laneToggles[j, i] = _togglePositions[j].GetChild(0).GetComponent<UIToggle>();
                }
                _laneSettings[j, i] = false;
                _laneToggles[j, i].onValueChanged.AddListener(OnToggleLanePositinChanged);
            }
        }

        dropData.options.Clear();
        for (int i = 0; i < 3; i++)
        {
            string name = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.TACTICSETTING.DEFENSEOPTION" + (i + 1));
            dropData.options.Add(new Dropdown.OptionData(name));
        }
        _defenseDrop.ClearOptions();
        _defenseDrop.AddOptions(dropData.options);
        _defenseDrop.onValueChanged.AddListener(OnDefenseChanged);
    }

    void OnDisable()
    {
        if(GameManager.Instance._gameMode == GameMode.Career)
        {
            if (null != _team && _team._data.id == 0)
                GameManager.Instance._careerGame._teamInstruction = _team._data.mobaLineupData.teamInstruction;
        }
    }

    void OnToggleKeyPeriodChange(bool enable)
    {
        if (enable)
        {
            _team._data.Key_Period = 0;
            _textKeyPeriod.ShowText("STRINGS.UI.CAREERUI.STARTMATCH.KEY_PERIOD_DESC0");
        }
        else
        {
            _team._data.Key_Period = 1;
            _textKeyPeriod.ShowText("STRINGS.UI.CAREERUI.STARTMATCH.KEY_PERIOD_DESC1");
        }
    }

    void OnToggleControlSingleChange(bool enable)
    {
        if (enable)
        {
            _team._data.Control_Setting = 0;
            _textControl.ShowText("STRINGS.UI.CAREERUI.STARTMATCH.CONTROL_DESC1");
        }
        else
        {
            _team._data.Control_Setting = 1;
            _textControl.ShowText("STRINGS.UI.CAREERUI.STARTMATCH.CONTROL_DESC0");
        }
    }

    void OnToggleCommonChange(bool enable)
    {
        _panelCommon.SetActive(enable);
        _panelCustom.SetActive(!enable);
        _team._data.IsCustomLane = !enable;
    }

    void OnGankJungleChanged(int index)
    {
        _team._data.Gank_Jungle = index;
        _gankJungleText.ShowText("STRINGS.UI.TACTICMOBA.GANKDESC" + (index + 1));
    }

    void OnGankMidChanged(int index)
    {
        _team._data.Gank_Mid = index + 1;
        _gankMidText.ShowText("STRINGS.UI.TACTICMOBA.GANKDESC" + (index + 2));
    }

    void OnLaneTopChanged(int index)
    {
        _team._data.Attitude_Top = index;
        _laneTopText.ShowText("STRINGS.UI.TACTICMOBA.LANEDESC" + (index + 1));
    }

    void OnLaneMidChanged(int index)
    {
        _team._data.Attitude_Mid = index;
        _laneMidText.ShowText("STRINGS.UI.TACTICMOBA.LANEDESC" + (index + 1));
    }

    void OnLaneBotChanged(int index)
    {
        _team._data.Attitude_Bot = index;
        _laneBotText.ShowText("STRINGS.UI.TACTICMOBA.LANEDESC" + (index + 1));
    }

    void OnToggleLanePositinChanged(bool value)
    {
        bool b = false;
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                if(_laneToggles[i, j].IsOn != _laneSettings[i, j])
                {
                    if(_laneToggles[i, j].IsOn)
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            if (k != i)
                            {
                                _laneToggles[k, j].IsOn = false;
                                _laneSettings[k, j] = false;
                            }
                        }
                    }
                    _laneSettings[i, j] = _laneToggles[i, j].IsOn;
                    b = true;
                    break;
                }
            }
            if(b)
            {
                break;
            }
        }

        List<int> settings = new List<int>() { -1, -1, -1, -1, -1 };
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                if(_laneSettings[i, j])
                {
                    settings[j] = i;
                }
            }
        }
        _team._data.CustomLane = settings;

        if (settings.Contains(-1))
        {
            string str = "<color=red>";
            for (int i = 0; i < 5; i++)
            {
                if (settings[i] < 0)
                {
                    str += Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + ((MobaPlayerPosition)i).ToString()) + ",";
                }
            }
            str = str.Substring(0, str.Length - 1) + "</color>";
            _laneWarningText.text = string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.TACTICSETTING.LANE_WARNING"), str);
        }
        else
        {
            _laneWarningText.text = "";
        }
    }

    void OnDefenseChanged(int index)
    {
        _team._data.Attitude_Defense = index;
        _defenseText.ShowText("STRINGS.UI.SIM_MOBA.TACTICSETTING.DEFENSEDESC" + (index + 1));
    }

    public void Show(EMTeam team = null)
    {
        if (null == team)
            _team = GameManager.Instance.GetPlayerTeam();
        else
            _team = team;

        if(null != _toggleKeyPeriodEarly)
        {
            bool early = _team._data.Key_Period == 0; ;
            _toggleKeyPeriodEarly.isOn = early;
            _toggleKeyPeriodMid.isOn = !early;
            OnToggleKeyPeriodChange(early);
        }

        if(null != _toggleControlSingle)
        {
            bool single = _team._data.Control_Setting == 0;
            _toggleControlSingle.isOn = single;
            _toggleControlTeam.isOn = !single;
            OnToggleControlSingleChange(single);
        }

        _gankJungleDrop.value = _team._data.Gank_Jungle;
        _gankMidDrop.value = _team._data.Gank_Mid - 1;
        _laneTopDrop.value = _team._data.Attitude_Top;
        _laneMidDrop.value = _team._data.Attitude_Mid;
        _laneBotDrop.value = _team._data.Attitude_Bot;

        OnGankJungleChanged(_gankJungleDrop.value);
        OnGankMidChanged(_gankMidDrop.value);
        OnLaneTopChanged(_laneTopDrop.value);
        OnLaneMidChanged(_laneMidDrop.value);
        OnLaneBotChanged(_laneBotDrop.value);

        _toggleCommon.isOn = !_team._data.IsCustomLane;
        _toggleCustom.isOn = !_toggleCommon.isOn;
        OnToggleCommonChange(_toggleCommon.isOn);

        List<int> settings = _team._data.CustomLane;
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                bool value = (settings[j] == i);
                _laneToggles[i, j].IsOn = value;
                _laneSettings[i, j] = value;
            }
        }

        if(settings.Contains(-1))
        {
            string str = "<color=red>";
            for (int i = 0; i < 5; i++)
            {
                if(settings[i] < 0)
                {
                    str += Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + ((MobaPlayerPosition)i).ToString()) + ",";
                }
            }
            str = str.Substring(0, str.Length - 1) + "</color>";
            _laneWarningText.text = string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.TACTICSETTING.LANE_WARNING"), str);
        }
        else
        {
            _laneWarningText.text = "";
        }

        _defenseDrop.value = _team._data.Attitude_Defense;
        OnDefenseChanged(_defenseDrop.value);
    }
}
