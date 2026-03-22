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

public class UITeamMemberEdit : UIBase {

    public TMPro.TMP_InputField _nickName, _firstName, _lastName;
    public Dropdown _continent, _nation;

    public List<UITeamMemberHead> _playerHeadList;
    public Button _btnNext;
    public Button _btnLast;
    public Text _page;
    private int _pageNumber;
    private int _pageMax;

    public UIScrollView2 _headScrollView;
    protected List<string> _headPath;
    protected List<Sprite> _headSprite;

    public Button _applay;
    public Button _cancel;

    protected List<LuaManager.CfgNationData> _nations;
    protected EMTeamMember _member;
    protected int _currentPlayerIndex;
    protected EMTeam _team;
    protected List<EMTeamMember> _teamMembers;

    [Serializable]
    public class MemberModifyData : ICloneable
    {
        public string nickname;
        public string fristname;
        public string lastname;
        public int continentIndex;
        public int nationIndex;
        public string figure;

        #region ICloneable 成员
        public object Clone()
        {
            MemoryStream ms = new MemoryStream();

            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(ms, this);
            ms.Seek(0, 0);
            object value = bf.Deserialize(ms);
            ms.Close();
            return value;//this.MemberwiseClone();

        }
        #endregion
    }

    public List<MemberModifyData> _memberModifyDataList;
    public List<MemberModifyData> _memberModifyDataListNew;

    public Action _editCallback;

    protected override void Awake()
    {
        base.Awake();

        //GameObject bg = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UIBlack") as GameObject);
        //bg.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        //bg.GetComponent<RectTransform>().SetAsFirstSibling();
        //bg.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _applay.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, ApplyEdit);
        _cancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Cancel);
        _btnNext.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnPlayerNext);
        _btnLast.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnPlayerLast);

        for (int i = 0; i < _playerHeadList.Count; i++)
        {
            _playerHeadList[i].name = i.ToString();
            EventTriggerListener.Get(_playerHeadList[i].gameObject).onClick = OnClickPlayer;
        }

        _headScrollView.Init(new UIScrollView2.ItemUpdateDeleget(OnHeadItemUpdate));

        //_continents
        Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();
        foreach (string s in LuaManager.Instance._continents)
        {
            dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.CONFIG.CONTINENT." + s)));
        }
        _continent.onValueChanged.AddListener(onContinentChanged);
        _continent.ClearOptions();
        _continent.AddOptions(dropData.options);

        _nation.onValueChanged.AddListener(onNationChanged);
        _nickName.onValueChanged.AddListener(OnTextChangedNickName);
        _firstName.onValueChanged.AddListener(OnTextChangedFirstName);
        _lastName.onValueChanged.AddListener(OnTextChangedLastName);

    }

    public bool OnHeadItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= (_headSprite.Count - 1) / UITeamMemberEditHeadItemBig._headCount + 1)
            return false;

        item.GetComponent<UITeamMemberEditHeadItemBig>().gameObject.SetActive(true);
        item.GetComponent<UITeamMemberEditHeadItemBig>().OnSelect(new UnityAction<int>(OnHeadSelect));
        item.GetComponent<UITeamMemberEditHeadItemBig>().Show(index,_headSprite);
        return true;
    }

    void OnHeadSelect(int index)
    {
        _headScrollView.Refresh();
        Debug.Log(_headPath[index]);

        _memberModifyDataListNew[_currentPlayerIndex].figure = _headPath[index];

        int headIndex = _currentPlayerIndex % _playerHeadList.Count;
        _playerHeadList[headIndex].ShowHeadIcon(_memberModifyDataListNew[_currentPlayerIndex].figure);
    }

    void OnPlayerNext()
    {
        if (_pageNumber < _pageMax - 1)
        {
            _pageNumber++;
            ShowPage();
            ShowPlayer();
        }
    }

    void OnPlayerLast()
    {
        if (_pageNumber > 0)
        {
            _pageNumber--;
            ShowPage();
            ShowPlayer();
        }
    }

    void OnClickPlayer(GameObject obj)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        int index = int.Parse(obj.name);
        _currentPlayerIndex = _pageNumber * _playerHeadList.Count + index;
        _member = _teamMembers[_currentPlayerIndex];

        foreach (var p in _playerHeadList)
        {
            p.Selected(false);
        }
        _playerHeadList[index].Selected(true);

        Show(_member, _currentPlayerIndex);
    }

    void ShowPage()
    {
        _pageMax = _teamMembers.Count / (_playerHeadList.Count + 1) + 1;
        _page.text = (_pageNumber + 1).ToString() + "/" + _pageMax.ToString();

        if (_pageNumber == 0)
        {
            _btnLast.interactable = false;
        }
        else
        {
            _btnLast.interactable = true;
        }

        if (_pageNumber < _pageMax - 1)
        {
            _btnNext.interactable = true;
        }
        else
        {
            _btnNext.interactable = false;
        }
    }

    void ShowPlayer()
    {
        for (int i = 0; i < _playerHeadList.Count; i++)
        {
            int index = _pageNumber * _playerHeadList.Count + i;
            if (index < _teamMembers.Count)
            {
                _playerHeadList[i].Show(_teamMembers[_pageNumber * _playerHeadList.Count + i]);
                string currentHead = _memberModifyDataListNew[_pageNumber * _playerHeadList.Count + i].figure;
                if(currentHead.Contains(".png"))
                {
                    _playerHeadList[i].ShowHeadIcon(currentHead);
                }
                _playerHeadList[i].gameObject.SetActive(true);
            }
            else
            {
                _playerHeadList[i].gameObject.SetActive(false);
            }
        }

        int headIndex = _currentPlayerIndex % _playerHeadList.Count;
        OnClickPlayer(_playerHeadList[headIndex].gameObject);
    }

    public void ApplyEdit()
    {
        // check for sensitive content
        bool containSensitive = false;
        for(int i=0;i< _teamMembers.Count;i++ )
        {
            if (Language.Instance.ContainSensitiveWords(_memberModifyDataListNew[i].nickname))
            {
                _nickName.text = Language.Instance.GetText("STRINGS.UI.LOGIN.CONTAINSENSITIVE");
                containSensitive = true;
            }
            if (Language.Instance.ContainSensitiveWords(_memberModifyDataListNew[i].fristname))
            {
                _firstName.text = Language.Instance.GetText("STRINGS.UI.LOGIN.CONTAINSENSITIVE");
                containSensitive = true;
            }
            if (Language.Instance.ContainSensitiveWords(_memberModifyDataListNew[i].lastname))
            {
                _lastName.text = Language.Instance.GetText("STRINGS.UI.LOGIN.CONTAINSENSITIVE");
                containSensitive = true;
            }
            if (containSensitive) return;

            EMTeamMember member = _teamMembers[i];
            member._data.nickName = _memberModifyDataListNew[i].nickname;
            member._data.firstName = _memberModifyDataListNew[i].fristname;
            member._data.lastName = _memberModifyDataListNew[i].lastname;
            member._data.name = member._data.lastName + " " + member._data.firstName;

            string continentName = LuaManager.Instance._continents[_memberModifyDataListNew[i].continentIndex];
            member._data.nation = LuaManager.Instance.GetContinentNations(continentName)[_memberModifyDataListNew[i].nationIndex].nation;

            member._data.customfigure = _memberModifyDataListNew[i].figure;
        }

        UIManager.Instance.RefreshActiveUI();
        Cancel();
    }

    public void Show(EMTeamMember member,int index)
    {
        _member = member;
        _nickName.text = _memberModifyDataListNew[index].nickname;
        _firstName.text = _memberModifyDataListNew[index].fristname;
        _lastName.text = _memberModifyDataListNew[index].lastname;
        _continent.value = _memberModifyDataListNew[index].continentIndex;
        _nation.value = _memberModifyDataListNew[index].nationIndex;

    }

    public void Cancel()
    {
        _nickName.text = "";
        _firstName.text = "";
        _lastName.text = "";
        UIManager.Instance.Command(UIOperation.Hide, this._modleName, this._canvasType);
    }


    void OnTextChangedNickName(string text)
    {
        _memberModifyDataListNew[_currentPlayerIndex].nickname = _nickName.text;
    }

    void OnTextChangedFirstName(string text)
    {
        _memberModifyDataListNew[_currentPlayerIndex].fristname = _firstName.text;
    }

    void OnTextChangedLastName(string text)
    {
        _memberModifyDataListNew[_currentPlayerIndex].lastname = _lastName.text;
    }

    void onNationChanged(int index)
    {
        _memberModifyDataListNew[_currentPlayerIndex].nationIndex = _nation.value;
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

        _nation.ClearOptions();
        _nation.AddOptions(dropData.options);

        _nation.value = 0;
        //onNationChanged(_nation.value);

        _memberModifyDataListNew[_currentPlayerIndex].continentIndex = _continent.value;
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if (argument.Length <= 0)
            return;

        int id = int.Parse(argument[0].ToString());

        _member = GameManager.Instance._game.GetTeamMember(id);

        _team = _member.GetTeam();

        if(_team!=null)
        {
            _pageNumber = 0;
            _teamMembers = _team.GetAllTeamMember();
        }
        else
        {
            _teamMembers = new List<EMTeamMember>();
            _teamMembers.Add(_member);
        }

        for (int i = 0; i < _teamMembers.Count; i++)
        {
            if (_teamMembers[i]._data.id == _member._data.id)
            {
                _currentPlayerIndex = i;
                break;
            }
        }

        _pageNumber = (_currentPlayerIndex - 1)/ _playerHeadList.Count;

        _memberModifyDataList = new List<MemberModifyData>();
        _memberModifyDataListNew = new List<MemberModifyData>();

        for (int i = 0; i < _teamMembers.Count; i++)
        {
            MemberModifyData data = new MemberModifyData();
            _memberModifyDataList.Add(data);

            data.nickname = _teamMembers[i]._data.nickName;
            data.fristname = _teamMembers[i]._data.firstName;
            data.lastname = _teamMembers[i]._data.lastName;
            data.figure = _teamMembers[i]._data.customfigure;

            for (int continenti = 0; continenti < LuaManager.Instance._continents.Count; continenti++)
            {
                List<LuaManager.CfgNationData> mNations = LuaManager.Instance.GetContinentNations(LuaManager.Instance._continents[continenti]);
                for (int j = 0; j < mNations.Count; j++)
                {
                    if (mNations[j].nation == _teamMembers[i]._data.nation)
                    {
                        data.continentIndex = continenti;
                        data.nationIndex = j;
                        break;
                    }
                }
            }

            _memberModifyDataListNew.Add(data.Clone() as MemberModifyData);
        }

        ShowPage();
        ShowPlayer();

        _headPath = new List<string>();
        _headSprite = new List<Sprite>();
        string PlayerDataDir = Path.Combine(Application.persistentDataPath, "GameSaveData/PlayerData");
        foreach (string path in Directory.GetFiles(PlayerDataDir))
        {
            //获取所有文件夹中包含后缀为 .prefab 的路径  
            if (System.IO.Path.GetExtension(path) == ".png")
            {
                _headPath.Add(System.IO.Path.GetFileName(path));
                Sprite sp = ResourceManager.GetPersistentDataTexture("PlayerData", path);
                if (sp != null)
                    _headSprite.Add(sp);
            }
        }

        _headScrollView.Reload( (_headSprite.Count -1) / UITeamMemberEditHeadItemBig._headCount + 1);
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
}
