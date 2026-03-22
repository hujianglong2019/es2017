using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UIMemberHeroPool : UIBase
{
    public UITeamMemberHead _memberHead;
    public Text _memberText;
    public Image[] _heroLevelBgs;
    public ToggleGroup _heroLevel, _heroType;
    public UIScrollView3 _heroes;
    public UIHeroMemberScroll _heroDetail;
    public UICommunicationTrainHeroCharacterDetail _characterDetail;

    public GameObject _btnConfirm;

    public GameObject _bpPanel;
    public GameObject _btnBPBan, _btnBPPick, _btnBPConfirm;
    public Dropdown _dropDownMember, _dropDownTeam;
    public UIClubIcon _teamIcon;

    private Toggle[] _heroLevelToggles, _heroTypeToggles;

    private EMTeamMember _member;

    private List<string> _characterData;
    private List<EMTeamMember.MemberSkillData> _heroData, _currentHeroData;

    private int _currentHeroLevel;
    private EMCharacter _currentHeroType;

    private UIHeroBanPick _bp;
    private EMTeam _team;

    private bool _isPlayer;

    private int _selectedHeroID;
    public int selectedHeroID
    {
        get
        {
            return _selectedHeroID;
        }
    }

    public Action<int> _onCloseEvent;

    protected override void Awake()
    {
        base.Awake();

        _currentHeroLevel = -1;
        _currentHeroType = EMCharacter.NONE;

        for (int i = 0; i < _heroLevelBgs.Length; i++)
        {
            _heroLevelBgs[i].color = UIHeroPoolItem.GetColorByHeroLevel(i);
        }

        _heroLevelToggles = _heroLevel.GetComponentsInChildren<Toggle>();
        foreach (var t in _heroLevelToggles)
        {
            t.onValueChanged.AddListener(OnHeroLevelChanged);
        }
        _heroTypeToggles = _heroType.GetComponentsInChildren<Toggle>();
        for(int i = 0; i < _heroTypeToggles.Length; i ++)
        {
            _heroTypeToggles[i].onValueChanged.AddListener(OnHeroTypeChanged);
            _heroTypeToggles[i].gameObject.name = Enum.GetName(typeof(EMCharacter), i);
        }

        _heroes.Init(new UIScrollView3.ItemUpdateDeleget(OnHeroUpdate));
    }

    void OnHeroClick(int index)
    {
        if (_characterData.Count <= 0)
        {
            if (index < _currentHeroData.Count)
            {
                _selectedHeroID = _currentHeroData[index].id;
                _heroDetail.Show(_member, _selectedHeroID);
            }
        }
        else
        {
            if (index < _characterData.Count)
            {
                _selectedHeroID = 0;
                _characterDetail.Show(_characterData[index]);
                _heroDetail.Hide();
            }
            else if (index < _currentHeroData.Count + _characterData.Count)
            {
                _selectedHeroID = _currentHeroData[index - _characterData.Count].id;
                _heroDetail.Show(_member, _currentHeroData[index - _characterData.Count].id);
                _characterDetail.Hide();
            }
        }
    }

    bool OnHeroUpdate(bool init, int index, GameObject item)
    {
        if(init)
        {
            item.GetComponent<UIHeroPoolItem>().RegisterClickCallback(OnHeroClick);
            return false;
        }

        if (null == _member || index >= _currentHeroData.Count + _characterData.Count)
            return false;

        item.name = index.ToString();

        if (index < _characterData.Count)
        {
            item.GetComponent<UIHeroPoolItem>().Show(null, true, _member, _characterData[index], true);
        }
        else
        {
            if (_isPlayer)
                item.GetComponent<UIHeroPoolItem>().Show(_currentHeroData[index - _characterData.Count], true, _member, null, true);
            else
                item.GetComponent<UIHeroPoolItem>().Show(_currentHeroData[index]);
        }

        return true;
    }

    void OnHeroLevelChanged(bool value)
    {
        if(value)
        {
            string name = "";
            foreach (var t in _heroLevelToggles)
            {
                if(t.isOn)
                {
                    name = t.gameObject.name;
                    break;
                }
            }

            if(name.Equals("ALL"))
            {
                _currentHeroLevel = -1;
            }
            else
            {
                _currentHeroLevel = int.Parse(name);
            }
            ResetCurrentSkill();
        }
    }

    void OnHeroTypeChanged(bool value)
    {
        if (value)
        {
            string name = "";
            foreach (var t in _heroTypeToggles)
            {
                if (t.isOn)
                {
                    name = t.gameObject.name;
                    break;
                }
            }

            _currentHeroType = (EMCharacter)Enum.Parse(typeof(EMCharacter), name);
            ResetCurrentSkill();
        }
    }

    void OnBPMemberChanged(int value)
    {
        Open(_team._data.members[value], _bp);
    }

    void OnBPTeamChanged(int value)
    {
        int pos = _dropDownMember.value;
        Open(GameManager.Instance._game.GetTeam(_bp.teamID[value])._data.members[pos], _bp);
    }

    void ResetCurrentSkill()
    {
        if(null != _member)
        {
            _currentHeroData = Utility.Clone(_heroData);
            if(_currentHeroLevel >= 0)
            {
                for(int i = _currentHeroData.Count - 1; i >= 0; i --)
                {
                    if(_currentHeroData[i].level != _currentHeroLevel)
                    {
                        _currentHeroData.RemoveAt(i);
                    }
                }
            }
            if(_currentHeroType != EMCharacter.NONE)
            {
                for (int i = _currentHeroData.Count - 1; i >= 0; i--)
                {
                    LuaManager.CfgChampions cfgHero = LuaManager.Instance._cfgGetHeroData(_currentHeroData[i].id);
                    if(null != cfgHero)
                    {
                        bool avaliable = false;
                        foreach(var character in cfgHero.role)
                        {
                            if(character.Equals(_currentHeroType.ToString()))
                            {
                                avaliable = true;
                                break;
                            }
                        }
                        if(!avaliable)
                            _currentHeroData.RemoveAt(i);
                    }
                    else
                    {
                        _currentHeroData.RemoveAt(i);
                    }
                }
            }
        }

        _characterData = new List<string>();
        if (_isPlayer && null == _bp)
        {
            if (_currentHeroType == EMCharacter.NONE)
            {
                string[] names = Enum.GetNames(typeof(EMCharacter));
                for (int i = 1; i < names.Length; i++)
                    _characterData.Add(names[i]);
            }
            else
                _characterData.Add(_currentHeroType.ToString());
        }

        _heroes.Reload(_characterData.Count + _currentHeroData.Count);
    }

    void ShowBPInfo()
    {
        if (null == _bp)
            return;

        _team = _member.GetTeam();

        _teamIcon.ShowIcon(_team.GetClub());

        UIHeroBanPick.BPState state = _bp.state;
        if (state == UIHeroBanPick.BPState.Ban)
        {
            Utility.SetActive(_btnBPBan, true);
            Utility.SetActive(_btnBPPick, false);
            Utility.SetActive(_btnBPConfirm, false);
        }
        else if (state == UIHeroBanPick.BPState.Pick)
        {
            Utility.SetActive(_btnBPBan, true);
            Utility.SetActive(_btnBPPick, false);
            Utility.SetActive(_btnBPConfirm, false);
        }
        else
        {
            Utility.SetActive(_btnBPBan, false);
            Utility.SetActive(_btnBPPick, false);
            Utility.SetActive(_btnBPConfirm, true);
        }

        _dropDownMember.onValueChanged.RemoveAllListeners();
        Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();
        string[] names = Enum.GetNames(typeof(EMGamePositionMoba));
        for (int i = 0; i < names.Length; i++)
        {
            dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("moba." + names[i])));
        }
        _dropDownMember.ClearOptions();
        _dropDownMember.AddOptions(dropData.options);
        for(int i = 0; i < _team._data.members.Count; i ++)
        {
            if(_team._data.members[i] == _member._data.id)
            {
                _dropDownMember.value = i;
                break;
            }
        }
        _dropDownMember.onValueChanged.AddListener(OnBPMemberChanged);

        _dropDownTeam.onValueChanged.RemoveAllListeners();
        dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();
        foreach (var t in _bp.teamID)
        {
            dropData.options.Add(new Dropdown.OptionData(GameManager.Instance._game.GetTeam(t).GetClub()._data.name));
        }
        _dropDownTeam.ClearOptions();
        _dropDownTeam.AddOptions(dropData.options);
        for (int i = 0; i < _bp.teamID.Length; i++)
        {
            if(_team._data.id == _bp.teamID[i])
            {
                _dropDownTeam.value = i;
                break;
            }
        }
        _dropDownTeam.onValueChanged.AddListener(OnBPTeamChanged);
    }

    public override void Open(params object[] argument)
    {
        if (argument.Length <= 0)
        {
            Utility.LogError("Argument requires TeamMember ID !!!");
            return;
        }

        base.Open(argument);

        _onCloseEvent = null;

        _member = GameManager.Instance._game.GetTeamMember((int)argument[0]);

        _isPlayer = _member.IsPlayerMember();

        if (argument.Length > 1)
        {
            _bp = argument[1] as UIHeroBanPick;
            Utility.SetActive(_bpPanel, true);
            Utility.SetActive(_btnConfirm, false);
            ShowBPInfo();
            _memberText.text = "";
        }
        else
        {
            _bp = null;
            Utility.SetActive(_bpPanel, false);
            Utility.SetActive(_btnConfirm, true);
            _memberText.text = string.Format(Language.Instance.GetText("STRINGS.UI.TRAINING.SKILL.HEROPOOL"), _member._data.nickName);
        }

        _memberHead.Show(_member);

        _heroData = _member.HeroPool(_member.IsPlayerMember() ? SkillHideType.Real : SkillHideType.Fade);
        _currentHeroData = Utility.Clone(_heroData);

        _currentHeroLevel = -1;
        _currentHeroType = EMCharacter.NONE;
        ResetCurrentSkill();

        _heroLevelToggles[0].isOn = true;
        _heroTypeToggles[0].isOn = true;

        _characterDetail.Hide();
        if (_currentHeroData.Count > 0)
        {
            _selectedHeroID = _currentHeroData[0].id;
            _heroDetail.Show(_member, _selectedHeroID);
        }
        else
        {
            _selectedHeroID = 0;
            Utility.SetActive(_heroDetail.gameObject, false);
        }
    }

    public void Close()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        UIManager.Instance.Command(UIOperation.Hide, UIModelName.MemberHeroPool, UIManager.CanvasType.top);

        if (null != _onCloseEvent)
            _onCloseEvent(_selectedHeroID);
    }

    public void OnBPBanClick()
    { 
        if(null != _bp)
        {
            if (_heroDetail.gameObject.activeSelf)
            {
                _bp.BanMemberHero(_heroDetail.heroID);
            }
        }
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.MemberHeroPool, UIManager.CanvasType.top);
    }

    public void OnBPPickClick()
    {
        if (null != _bp)
        {
            if (_heroDetail.gameObject.activeSelf)
            {
                _bp.PickMemberHero(_heroDetail.heroID);
            }
        }
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.MemberHeroPool, UIManager.CanvasType.top);
    }
}
