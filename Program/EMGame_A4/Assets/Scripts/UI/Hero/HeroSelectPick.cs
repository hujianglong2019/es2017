using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class HeroSelectPick : UIBase
{
    public Image[] _heroLevelBgs;
    public ToggleGroup _heroLevel, _heroType;
    public UIScrollView3 _heroes;
    public UIHeroMemberScroll _heroDetail;
    public Transform _select;

    private Toggle[] _heroLevelToggles, _heroTypeToggles;

    private EMTeamMember _member;

    private List<EMTeamMember.MemberSkillData> _heroData, _currentHeroData;

    private int _currentHeroLevel;
    private EMCharacter _currentHeroType;

    private UIHeroBanPick _bp;
    private EMTeam _team;

    private bool _isPlayer;
    private int _currentPlayerIndex;
    private int[] _pickList;

    private int _selectedHeroID;
    public int selectedHeroID
    {
        get
        {
            return _selectedHeroID;
        }
    }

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
        for (int i = 0; i < _heroTypeToggles.Length; i++)
        {
            _heroTypeToggles[i].onValueChanged.AddListener(OnHeroTypeChanged);
            _heroTypeToggles[i].gameObject.name = Enum.GetName(typeof(EMCharacter), i);
        }

        _heroes.Init(new UIScrollView3.ItemUpdateDeleget(OnHeroUpdate));
    }

    void ShowSelectedHero()
    {
        for (int i = 0; i < 9; i++)
        {
            if(i >= _pickList.Length || _pickList[i] == 0)
            {
                _select.GetChild(i).GetChild(0).gameObject.SetActive(true);
                _select.GetChild(i).GetChild(1).gameObject.SetActive(false);
            }
            else
            {
                _select.GetChild(i).GetChild(0).gameObject.SetActive(false);
                _select.GetChild(i).GetChild(1).gameObject.SetActive(true);
                _select.GetChild(i).GetChild(1).GetComponent<HeroIcon>().Show(_pickList[i]);
            }
        }
    }

    public void OnHeroClick(int index)
    {
        if (index < _currentHeroData.Count)
        {
            _selectedHeroID = _currentHeroData[index].id;
            _heroDetail.Show(_member, _selectedHeroID);
        }
    }

    bool OnHeroUpdate(bool init, int index, GameObject item)
    {
        if (init)
        {
            item.GetComponent<UIHeroPoolItem>().RegisterClickCallback(OnHeroClick);
            return false;
        }

        if (null == _member || index >= _currentHeroData.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<UIHeroPoolItem>().Show(_currentHeroData[index]);
        item.GetComponent<HeroIcon>().Select(ContainHero(_currentHeroData[index].id));

        return true;
    }

    void OnHeroLevelChanged(bool value)
    {
        if (value)
        {
            string name = "";
            foreach (var t in _heroLevelToggles)
            {
                if (t.isOn)
                {
                    name = t.gameObject.name;
                    break;
                }
            }

            if (name.Equals("ALL"))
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

    void ResetCurrentSkill()
    {
        if (null != _member)
        {
            _currentHeroData = Utility.Clone(_heroData);
            if (_currentHeroLevel >= 0)
            {
                for (int i = _currentHeroData.Count - 1; i >= 0; i--)
                {
                    if (_currentHeroData[i].level != _currentHeroLevel)
                    {
                        _currentHeroData.RemoveAt(i);
                    }
                }
            }
            if (_currentHeroType != EMCharacter.NONE)
            {
                for (int i = _currentHeroData.Count - 1; i >= 0; i--)
                {
                    LuaManager.CfgChampions cfgHero = LuaManager.Instance._cfgGetHeroData(_currentHeroData[i].id);
                    if (null != cfgHero)
                    {
                        bool avaliable = false;
                        foreach (var character in cfgHero.role)
                        {
                            if (character.Equals(_currentHeroType.ToString()))
                            {
                                avaliable = true;
                                break;
                            }
                        }
                        if (!avaliable)
                            _currentHeroData.RemoveAt(i);
                    }
                    else
                    {
                        _currentHeroData.RemoveAt(i);
                    }
                }
            }
        }

        _heroes.Reload(_currentHeroData.Count);
    }

    bool ContainHero(int hero)
    {
        foreach (var item in _pickList)
        {
            if (item == hero)
                return true;
        }
        return false;
    }

    public int GetTargetHeroID(int index)
    {
        return _currentHeroData[index].id;
    }

    public void ReplacePick(int index, int hero)
    {
        if(index >= _pickList.Length)
        {
            Array.Resize(ref _pickList, index + 1);
        }

        if(index < _pickList.Length)
        {
            _pickList[index] = hero;

            ShowSelectedHero();
            _heroes.ReloadView();
        }
    }

    public void AddPick(int hero)
    {
        if(!ContainHero(hero))
        {
            bool resize = true;
            for (int i = 0; i < _pickList.Length; i++)
            {
                if(_pickList[i] == 0)
                {
                    _pickList[i] = hero;
                    resize = false;
                    break;
                }
            }

            if (resize)
            {
                Array.Resize(ref _pickList, _pickList.Length + 1);
                _pickList[_pickList.Length - 1] = hero;
            }

            ShowSelectedHero();
            _heroes.ReloadView();
        }
    }

    public void RemovePick(int index)
    {
        if(_pickList.Length > index)
        {
            _pickList[index] = 0;
            for (int i = index; i < _pickList.Length; i++)
            {
                if (_pickList[i] == 0)
                {
                    for (int j = i + 1; j < _pickList.Length; j++)
                    {
                        if(_pickList[j] != 0)
                        {
                            _pickList[i] = _pickList[j];
                            _pickList[j] = 0;
                            break;
                        }
                    }
                }
            }

            ShowSelectedHero();
            _heroes.ReloadView();
        }
    }

    public override void Open(params object[] argument)
    {
        if (argument.Length <= 0)
        {
            Utility.LogError("Argument requires TeamMember ID !!!");
            return;
        }

        base.Open(argument);

        _currentPlayerIndex = (int)argument[1];

        _team = GameManager.Instance._game.GetPlayerTeam();
        _member = GameManager.Instance._game.GetTeamMember(_team._data.members[_currentPlayerIndex]);

        switch(_currentPlayerIndex)
        {
            case 0:
                _pickList = _team._data.getTopPickList;
                break;
            case 1:
                _pickList = _team._data.getJunPickList;
                break;
            case 2:
                _pickList = _team._data.getMidPickList;
                break;
            case 3:
                _pickList = _team._data.getAdcPickList;
                break;
            case 4:
                _pickList = _team._data.getSupPickList;
                break;
            default:
                _pickList = _team._data.getBenchPickList(_currentPlayerIndex);
                break;
        }

        ShowSelectedHero();

        _isPlayer = _member.IsPlayerMember();

        _heroData = _member.HeroPool();
        _currentHeroData = Utility.Clone(_heroData);
        _heroes.Reload(_currentHeroData.Count);

        _heroLevelToggles[0].isOn = true;
        _heroTypeToggles[0].isOn = true;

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
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.HeroSelectPick, UIManager.CanvasType.top);
        UIManager.Instance.RefreshActiveUI();

        //if(_currentPlayerIndex >= 5)
        //{
            
        //}
    }
}
