using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerChampionScroll : MonoBehaviour
{
    public UIDropdownImage _dropdownFilter, _dropdownSort, _dropdownCharacter;
    public RectTransform _selectedCharacter;
    public Button[] _charaterBtns;
    public UIScrollViewLayoutGroup _heroes;

    public Action<string> _onHeroSelect;
    public Action<string> _onHeroClick;

    protected EMCareerRole _role;
    protected bool _showCommon;
    protected int _filterIndex, _sortIndex;
    protected EMCharacter _curCharacter = EMCharacter.NONE;
    [HideInInspector]
    public List<EMTeamMember.MemberSkillData> _heroData, _currentHeroData;
    [HideInInspector]
    public List<string> _characterData;

    /// <summary>
    /// 鼠标悬停对象序号
    /// </summary>
    public int PointerIndex
    {
        set;
        get;
    }

    public string CurrentHero
    {
        private set;
        get;
    }

    protected List<int> _disableHeroes;    //不可选英雄
    protected List<int> _dontShowHeroes;   //不显示的英雄
    protected List<string> _dontShowCharacters; //不显示的定位

    private bool _inited;

    void Awake()
    {
        if (!_inited)
            Init();
    }

    public void Init()
    {
        _inited = true;

        _dropdownFilter._onShown += OnFilterShown;
        _dropdownSort._onShown += OnSortShown;
        _dropdownFilter.onValueChanged.AddListener(OnFilterChanged);
        _dropdownSort.onValueChanged.AddListener(OnSortChanged);

        Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();
        dropData.options.Add(new Dropdown.OptionData(XL.Game.Language.Language.Instance.GetText("STRINGS.WORD.ALL")));
        for (int i = 5; i >= 0; i--)
        {
            dropData.options.Add(new Dropdown.OptionData(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.MOBA_BP.HEROLEVEL" + i)));
        }
        _dropdownFilter.ClearOptions();
        _dropdownFilter.AddOptions(dropData.options);

        dropData.options = new List<Dropdown.OptionData>();
        dropData.options.Add(new Dropdown.OptionData(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.HEROPOOL.DEFAULTSORT")));
        dropData.options.Add(new Dropdown.OptionData(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.HEROPOOL.PROFICIENCY")));
        dropData.options.Add(new Dropdown.OptionData(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CAREERUI.HEROPOOL.UNDERSTANDING")));
        _dropdownSort.ClearOptions();
        _dropdownSort.AddOptions(dropData.options);

        if(null != _dropdownCharacter)
        {
            _dropdownCharacter.onValueChanged.AddListener(OnCharacterChanged);
            _dropdownCharacter._onShown += OnCharacterShown;

            dropData.options = new List<Dropdown.OptionData>();
            dropData.options.Add(new Dropdown.OptionData(XL.Game.Language.Language.Instance.GetText("STRINGS.WORD.ALL")));
            for (int i = 1; i <= 6; i++)
            {
                dropData.options.Add(new Dropdown.OptionData(XL.Game.Language.Language.Instance.GetText("STRINGS.UI.MOBA_BP.MCM_" + ((EMCharacter)i).ToString())));
            }

            _dropdownCharacter.ClearOptions();
            _dropdownCharacter.AddOptions(dropData.options);
        }
    }

    void OnFilterShown(RectTransform template)
    {
        RectTransform drop = _dropdownFilter.transform.Find("Dropdown List").GetComponent<RectTransform>();
        drop.sizeDelta = new Vector2(drop.sizeDelta.x, drop.sizeDelta.y + 10);
        RectTransform content = drop.GetComponent<ScrollRect>().content;
        int index = 0;
        for (int i = 0; i < content.childCount; i++)
        {
            Transform child = content.GetChild(i);
            if (child.gameObject.activeSelf)
            {
                if (index > 0)
                {
                    Color color = UIHeroPoolItem.GetColorByHeroLevel(6 - index);
                    if (index == 6)
                        color = new Color(160f / 255, 131f / 255, 123f / 255);
                    color.a = 151f / 255;
                    child.Find("Item Background").GetComponent<Image>().color = color;
                }

                index++;
            }
        }
    }

    void OnSortShown(RectTransform template)
    {
        RectTransform drop = _dropdownSort.transform.Find("Dropdown List").GetComponent<RectTransform>();
        drop.sizeDelta = new Vector2(drop.sizeDelta.x, drop.sizeDelta.y + 10);
    }

    void OnCharacterShown(RectTransform template)
    {
        RectTransform drop = _dropdownCharacter.transform.Find("Dropdown List").GetComponent<RectTransform>();
        drop.sizeDelta = new Vector2(drop.sizeDelta.x, drop.sizeDelta.y + 10);
    }

    void OnFilterChanged(int index)
    {
        if (_filterIndex == index)
            return;

        _filterIndex = index;
        ShowPool();
    }

    void OnSortChanged(int index)
    {
        if (_sortIndex == index)
            return;

        _sortIndex = index;
        ShowPool();
    }

    void OnCharacterChanged(int index)
    {
        _curCharacter = (EMCharacter)index;
        ShowPool();
    }

    bool OnPoolItemUpdate(int index, GameObject item)
    {
        if (index >= _currentHeroData.Count + _characterData.Count)
            return false;

        item.name = index.ToString();

        UICareerChampionItem champion = item.GetComponent<UICareerChampionItem>();
        if (index < _characterData.Count)
        {
            champion.Show(_characterData[index], 0, _role);
            return true;
        }

        champion.Show(_currentHeroData[index - _characterData.Count].id.ToString(), _currentHeroData[index - _characterData.Count].level, _role);
        champion.SetDisable(_disableHeroes.Contains(_currentHeroData[index - _characterData.Count].id));

        return true;
    }

    void ShowCurHero(string current)
    {
        CurrentHero = current;

        if (null != _onHeroSelect)
            _onHeroSelect(current);
    }

    void ShowPool()
    {
        _heroes.SelectedIndex = -1;

        //if (null != _member)
        {
            _currentHeroData = Utility.Clone(_heroData);

            if(_dontShowHeroes.Count > 0)
            {
                for (int i = _currentHeroData.Count - 1; i >= 0; i--)
                {
                    if (_dontShowHeroes.Contains(_currentHeroData[i].id))
                    {
                        _currentHeroData.RemoveAt(i);
                    }
                }
            }

            int _currentHeroLevel = _filterIndex == 0 ? -1 : 6 - _filterIndex;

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
            if (_curCharacter != EMCharacter.NONE)
            {
                for (int i = _currentHeroData.Count - 1; i >= 0; i--)
                {
                    CfgChampionNew cfgHero = GameManager.Instance._careerGame._championManager.GetChampion((uint)_currentHeroData[i].id);
                    if (null != cfgHero)
                    {
                        bool avaliable = false;
                        foreach (var character in cfgHero._role)
                        {
                            if (character._role == _curCharacter)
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

        if (_sortIndex == 1)
        {
            _currentHeroData.Sort((y, x) => {
                int levelX = _role.GetHeroSkillLevel(x.id);
                int levelY = _role.GetHeroSkillLevel(y.id);
                if (levelX != levelY)
                    return levelX.CompareTo(levelY);
                else
                    return y.id.CompareTo(x.id);
            });
        }
        else if (_sortIndex == 2)
        {
            _currentHeroData.Sort((y, x) =>
            {
                int countX = _role.GetHeroUnderstand(x.id.ToString());
                int countY = _role.GetHeroUnderstand(y.id.ToString());
                if (countX != countY)
                    return countX.CompareTo(countY);
                else
                    return y.id.CompareTo(x.id);
            });
        }
        else
        {
            _currentHeroData.Sort((x, y) => (x.id.CompareTo(y.id)));
        }

        _characterData = new List<string>();
        if (_showCommon)
        {
            if (_curCharacter == EMCharacter.NONE)
            {
                string[] names = Enum.GetNames(typeof(EMCharacter));
                for (int i = 1; i < names.Length; i++)
                    _characterData.Add(names[i]);
            }
            else
                _characterData.Add(_curCharacter.ToString());

            if(_dontShowCharacters.Count > 0)
            {
                for (int i = _characterData.Count - 1; i >= 0; i--)
                {
                    if (_dontShowCharacters.Contains(_characterData[i]))
                        _characterData.RemoveAt(i);
                }
            }
        }

        RefreshSelectIndex(CurrentHero);

        _heroes.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnPoolItemUpdate), _characterData.Count + _currentHeroData.Count);
    }

    public void Show(EMCareerRole role, bool showCommon)
    {
        PointerIndex = -1;
        _role = role;
        _showCommon = showCommon;

        _disableHeroes = new List<int>();
        _dontShowHeroes = new List<int>();
        _dontShowCharacters = new List<string>();

        if (null != _charaterBtns && _charaterBtns.Length > 0)
        {
            for (int i = 0; i < _charaterBtns.Length; i++)
            {
                _charaterBtns[i].interactable = (i != 0);
            }
            _selectedCharacter.anchoredPosition = _charaterBtns[0].GetComponent<RectTransform>().anchoredPosition;
        }

        _heroData = role.GetHeroPool();

        _curCharacter = EMCharacter.NONE;
        _filterIndex = _sortIndex = 0;
        _dropdownFilter.value = _dropdownSort.value = 0;

        ShowPool();

        _heroes.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
    }

    public void SetDisableHero(List<int> heroes)
    {
        _disableHeroes = heroes;
        ShowPool();
    }

    public void SetDontShowHero(List<string> characters, List<int> heroes)
    {
        _dontShowCharacters = characters;
        _dontShowHeroes = heroes;
        ShowPool();
    }

    public void RefreshSelectIndex(string hero)
    {
        for (int i = 0; i < _characterData.Count; i++)
        {
            if (_characterData[i] == hero)
            {
                _heroes.SelectedIndex = i;
                break;
            }
        }
        for (int i = 0; i < _currentHeroData.Count; i++)
        {
            if (_currentHeroData[i].id.ToString() == hero)
            {
                _heroes.SelectedIndex = i + _characterData.Count;
                break;
            }
        }
    }

    public void OnBtnCharacterClick(GameObject go)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_HeroTypeClick, false, 0);

        foreach (var btn in _charaterBtns)
        {
            btn.interactable = (btn.name != go.name);
        }

        _selectedCharacter.anchoredPosition = go.GetComponent<RectTransform>().anchoredPosition;

        _curCharacter = (EMCharacter)Enum.Parse(typeof(EMCharacter), go.name);
        ShowPool();
    }

    public void OnHeroItemClick(GameObject go)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_HeroClick, false, 0);

        int index = int.Parse(go.name);

        _heroes.SelectedIndex = index;

        string current;

        if (index < _characterData.Count)
            current = (_characterData[index]);
        else
            current = (_currentHeroData[index - _characterData.Count].id.ToString());

        if (null != _onHeroClick)
            _onHeroClick(current);

        ShowCurHero(current);
    }

    public void OnHeroPointIn(GameObject go)
    {
        int index = int.Parse(go.name);
        PointerIndex = index;
    }

    public void OnHeroPointExit()
    {
        PointerIndex = -1;
    }
}
