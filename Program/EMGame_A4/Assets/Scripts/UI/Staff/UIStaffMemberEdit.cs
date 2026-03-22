using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using System.Collections.Generic;
using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using XL.Game.Language;

public class UIStaffMemberEdit : UIBase
{
    protected List<LuaManager.CfgNationData> _nations;
    protected EMStaff _staff;
    protected List<EMStaff> _staffMembers = new List<EMStaff>();
    protected int _currentStaffIndex = 0;

    protected List<string> _headPath;
    protected List<Sprite> _headSprite;

    private List<StaffModifyData> _staffModifyDataList = new List<StaffModifyData>();

    public TMPro.TMP_InputField _staffName;
    public Dropdown _continent;
    public Dropdown _nation;
    public GameObject _continentLocation;
    public GameObject _nationLocation;
    public UIScrollView2 _headScrollView;
    public Button _applay;
    public Button _cancel;
    public List<UIStaffHead> _playerHeadList;

    public Action _editCallback;

    [Serializable]
    public class StaffModifyData: ICloneable
    {
        public string staffname;
        public int continentIndex;
        public int nationIndex;
        public string figure;

        public object Clone()
        {
            MemoryStream ms = new MemoryStream();

            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(ms, this);
            ms.Seek(0, 0);
            object value = bf.Deserialize(ms);
            ms.Close();
            return value;
        }
    }

    protected override void Awake()
    {
        base.Awake();

        _applay.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, ApplyEdit);
        _cancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Cancel);

        for (int i = 0; i < _playerHeadList.Count; i++)
        {
            _playerHeadList[i].name = i.ToString();
            EventTriggerListener.Get(_playerHeadList[i].gameObject).onClick = OnClickStaff;
        }

        _headScrollView.Init(new UIScrollView2.ItemUpdateDeleget(OnHeadItemUpdate));

        Dropdown.OptionDataList dropDownContinent = new Dropdown.OptionDataList();
        dropDownContinent.options = new List<Dropdown.OptionData>();
        foreach (string s in LuaManager.Instance._continents)
        {
            dropDownContinent.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.CONFIG.CONTINENT." + s)));
        }
        _continent.onValueChanged.AddListener(OnContinentChanged);
        _continent.ClearOptions();
        _continent.AddOptions(dropDownContinent.options);

        _staffName.onValueChanged.AddListener(OnStaffNameChanged);
        _nation.onValueChanged.AddListener(OnNationChanged);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        int id = int.Parse(argument[0].ToString());
        _staffModifyDataList = new List<StaffModifyData>();

        if (GameManager.Instance._game._staffManager.observers.Contains(id) || GameManager.Instance._game._staffManager.coaches.Contains(id) || id == -1)
        {
            _staffMembers = new List<EMStaff>();
            _staffMembers.Add(GameManager.Instance._game.Secretary);
            for (int i = 0; i < GameManager.Instance._game._staffManager.coaches.Count; i++)
            {
                _staffMembers.Add(GameManager.Instance._game.GetStaff(GameManager.Instance._game._staffManager.coaches[i]));
            }
            for (int i = 0; i < GameManager.Instance._game._staffManager.observers.Count; i++)
            {
                _staffMembers.Add(GameManager.Instance._game.GetStaff(GameManager.Instance._game._staffManager.observers[i]));
            }
        }
        else
        {
            _staffMembers = new List<EMStaff>();
            _staffMembers.Add(GameManager.Instance._game.GetStaff(id));
        }

        StaffModifyData data = new StaffModifyData();
        for (int i = 0; i < _staffMembers.Count; i++)
        {
            data.staffname = _staffMembers[i]._data.name;
            data.figure = _staffMembers[i]._data.head;

            for (int continenti = 0; continenti < LuaManager.Instance._continents.Count; continenti++)
            {
                List<LuaManager.CfgNationData> mNations = LuaManager.Instance.GetContinentNations(LuaManager.Instance._continents[continenti]);
                for (int j = 0; j < mNations.Count; j++)
                {
                    if (mNations[j].nation == _staffMembers[i]._data.nation)
                    {
                        data.continentIndex = continenti;
                        data.nationIndex = j;
                        break;
                    }
                }
            }
            _staffModifyDataList.Add(data.Clone() as StaffModifyData);
        }

        _currentStaffIndex = 0;
        for (int i = 0; i < _staffMembers.Count; i++)
        {
            if (_staffMembers[i]._data.id == id)
            {
                _currentStaffIndex = i;
                break;
            }
        }

        foreach (var p in _playerHeadList)
        {
            p.Selected(false);
        }

        ShowStaff();
        LoadInformation(id);
    }

    public override void Close(params object[] argument)
    {
        if (null != _editCallback && gameObject.activeSelf)
        {
            _editCallback();
            _editCallback = null;
        }

        base.Close(argument);
    }

    public void LoadImage(string st)
    {
        _headPath = new List<string>();
        _headSprite = new List<Sprite>();
        string secretaryData = Path.Combine(Application.persistentDataPath, "GameSaveData/" + st);
        foreach (string path in Directory.GetFiles(secretaryData))
        {
            if (System.IO.Path.GetExtension(path) == ".png" && !path.Contains("_halflength"))
            {
                _headPath.Add(System.IO.Path.GetFileName(path));
                Sprite sp = ResourceManager.GetPersistentDataTexture(st, path);
                if (sp != null)
                    _headSprite.Add(sp);
            }
        }
        _headScrollView.Reload((_headSprite.Count - 1) / UITeamMemberEditHeadItemBig._headCount + 1);
    }

    public void LoadInformation(int id)
    {
        if (GameManager.Instance._game._staffManager.observers.Contains(id) || GameManager.Instance._game._staffManager.coaches.Contains(id) || id == -1)
        {
            for (int i = 0; i < _staffMembers.Count; i++)
            {
                if (id == _staffMembers[i]._data.id)
                {
                    for (int j = 0; j < GameManager.Instance._game._staffManager.observers.Count; j++)
                    {
                        if (id == GameManager.Instance._game._staffManager.observers[j])
                        {
                            LoadImage("ObserverData");
                        }
                    }
                    for (int k = 0; k < GameManager.Instance._game._staffManager.coaches.Count; k++)
                    {
                        if (id == GameManager.Instance._game._staffManager.coaches[k])
                        {
                            LoadImage("CoachData");
                        }
                    }
                    _continentLocation.SetActive(true);
                    _nationLocation.SetActive(true);
                    _playerHeadList[i].Selected(true);
                    _staffName.text = _staffModifyDataList[i].staffname;
                    _continent.value = _staffModifyDataList[i].continentIndex;
                    _nation.value = _staffModifyDataList[i].nationIndex;
                }
                if (id == -1)
                {
                    LoadImage("SecretaryData");
                    _continentLocation.SetActive(false);
                    _nationLocation.SetActive(false);
                    _playerHeadList[0].Selected(true);
                    _staffName.text = Language.Instance.GetText(_staffModifyDataList[0].staffname);
                }
            }
        }
        else
        {
            if (GameManager.Instance._game.GetStaff(id) is EMStaffCoach)
            {
                LoadImage("CoachData");
            }
            else
            {
                LoadImage("ObserverData");
            }
            _continentLocation.SetActive(true);
            _nationLocation.SetActive(true);
            _playerHeadList[_currentStaffIndex].Selected(true);
            _staffName.text = _staffModifyDataList[_currentStaffIndex].staffname;
            _continent.value = _staffModifyDataList[_currentStaffIndex].continentIndex;
            _nation.value = _staffModifyDataList[_currentStaffIndex].nationIndex;        
        }
    }

    private void ShowStaff()
    {
        for (int i = 0; i < _playerHeadList.Count; i++)
        {
            _playerHeadList[i].gameObject.SetActive(false);
        }
        for (int i = 0; i < _staffMembers.Count; i++)
        {
            if (GameManager.Instance._game._staffManager.observers.Contains(_staffMembers[i]._data.id) || GameManager.Instance._game._staffManager.coaches.Contains(_staffMembers[i]._data.id) || _staffMembers[i]._data.id == -1)
            {
                _playerHeadList[0].gameObject.SetActive(true);
                _playerHeadList[0].ShowIcon(EMStaffType.Secretary, _staffMembers[0]._data.head);
                for (int j = 1; j < _staffMembers.Count; j++)
                {
                    _playerHeadList[j].gameObject.SetActive(true);
                    _playerHeadList[j].ShowIcon(_staffMembers[j]._data.type, _staffMembers[j]._data.head);
                }
            }
            else
            {
                _playerHeadList[i].gameObject.SetActive(true);
                _playerHeadList[i].ShowIcon(_staffMembers[i]._data.type, _staffMembers[i]._data.head);
            }
        }
    }

    public void OnClickStaff(GameObject go)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        int index = int.Parse(go.name);
        _currentStaffIndex = index;

        foreach (var p in _playerHeadList)
        {
            p.Selected(false);
        }
        _playerHeadList[_currentStaffIndex].Selected(true);

        if (_currentStaffIndex == 0)
        {
            if (GameManager.Instance._game.GetStaff(_staffMembers[_currentStaffIndex]._data.id) is EMStaffObserver)
            {
                _continentLocation.SetActive(true);
                _nationLocation.SetActive(true);
                _staffName.text = _staffModifyDataList[_currentStaffIndex].staffname;
                _continent.value = _staffModifyDataList[_currentStaffIndex].continentIndex;
                _nation.value = _staffModifyDataList[_currentStaffIndex].nationIndex;
                LoadImage("ObserverData");
            }
            else if (GameManager.Instance._game.GetStaff(_staffMembers[_currentStaffIndex]._data.id) is EMStaffCoach)
            {
                _continentLocation.SetActive(true);
                _nationLocation.SetActive(true);
                _staffName.text = _staffModifyDataList[_currentStaffIndex].staffname;
                _continent.value = _staffModifyDataList[_currentStaffIndex].continentIndex;
                _nation.value = _staffModifyDataList[_currentStaffIndex].nationIndex;
                LoadImage("CoachData");
            }
            else
            {
                _continentLocation.SetActive(false);
                _nationLocation.SetActive(false);
                LoadImage("SecretaryData");
                _staffName.text = Language.Instance.GetText(_staffModifyDataList[_currentStaffIndex].staffname);
            }
        }
        else
        {
            if (GameManager.Instance._game._staffManager.observers.Contains(_staffMembers[_currentStaffIndex]._data.id))
            {
                LoadImage("ObserverData");
            }
            if (GameManager.Instance._game._staffManager.coaches.Contains(_staffMembers[_currentStaffIndex]._data.id))
            {
                LoadImage("CoachData");
            }
            _staffName.text = _staffModifyDataList[_currentStaffIndex].staffname;
            _continent.value = _staffModifyDataList[_currentStaffIndex].continentIndex;
            _nation.value = _staffModifyDataList[_currentStaffIndex].nationIndex;
            _continentLocation.SetActive(true);
            _nationLocation.SetActive(true);
        }
    }

    void OnHeadSelect(int index)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        _headScrollView.Refresh();

        if (_currentStaffIndex == 0)
        {
            if (GameManager.Instance._game.GetStaff(_staffMembers[_currentStaffIndex]._data.id) is EMStaffObserver|| GameManager.Instance._game.GetStaff(_staffMembers[_currentStaffIndex]._data.id) is EMStaffCoach)
            {
                _staffModifyDataList[_currentStaffIndex].figure = _headPath[index];
                _playerHeadList[_currentStaffIndex].ShowIcon(_staffMembers[_currentStaffIndex]._data.type, _staffModifyDataList[_currentStaffIndex].figure);
            }
            else
            {
                _staffModifyDataList[_currentStaffIndex].figure = _headPath[index];
                _playerHeadList[_currentStaffIndex].ShowIcon(EMStaffType.Secretary, _staffModifyDataList[_currentStaffIndex].figure);
            }
        }
        else
        {
            _staffModifyDataList[_currentStaffIndex].figure = _headPath[index];
            _playerHeadList[_currentStaffIndex].ShowIcon(_staffMembers[_currentStaffIndex]._data.type, _staffModifyDataList[_currentStaffIndex].figure);
        }
    }

    void OnStaffNameChanged(string text)
    {
        _staffModifyDataList[_currentStaffIndex].staffname = _staffName.text;
    }

    void OnContinentChanged(int index)
    {
        string continentName = LuaManager.Instance._continents[index];
        _nations = LuaManager.Instance.GetContinentNations(continentName);

        Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();
        foreach (var s in _nations)
        {
            dropData.options.Add(new Dropdown.OptionData(s.name));
        }

        _nation.ClearOptions();
        _nation.AddOptions(dropData.options);
        _nation.value = 0;

        _staffModifyDataList[_currentStaffIndex].continentIndex = _continent.value;
    }

    void OnNationChanged(int index)
    {
        _staffModifyDataList[_currentStaffIndex].nationIndex = _nation.value;
    }

    public bool OnHeadItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
        {
            item.GetComponent<UIStaffMemberEditHeadItemBig>().OnSelect(new UnityAction<int>(OnHeadSelect));
            return false;
        }
        if (index >= (_headSprite.Count - 1) / UIStaffMemberEditHeadItemBig._headCount + 1)
        {
            return false;
        }
        item.GetComponent<UIStaffMemberEditHeadItemBig>().gameObject.SetActive(true);
        item.GetComponent<UIStaffMemberEditHeadItemBig>().Show(index, _headSprite);
        return true;
    }

    public void ApplyEdit()
    {
        // check for sensitive content
        for (int i = 0; i < _staffMembers.Count; i++)
        {
            if (Language.Instance.ContainSensitiveWords(_staffModifyDataList[i].staffname))
            {
                _staffName.text = Language.Instance.GetText("STRINGS.UI.LOGIN.CONTAINSENSITIVE");
                return;
            }
            EMStaff staff = _staffMembers[i];
            staff._data.name = _staffModifyDataList[i].staffname;
            string continentName = LuaManager.Instance._continents[_staffModifyDataList[i].continentIndex];
            staff._data.nation = LuaManager.Instance.GetContinentNations(continentName)[_staffModifyDataList[i].nationIndex].nation;
            staff._data.head = _staffModifyDataList[i].figure;
        }
        UIManager.Instance.RefreshActiveUI();
        Cancel();
    }

    public void Cancel()
    {
        _staffName.text = "";
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.UIStaffMemberEdit, UIManager.CanvasType.top);
    }
}
