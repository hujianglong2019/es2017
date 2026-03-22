using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UICommunicationTrainHeroSelect : UIBase
{

    public UITeamMemberHead _memberHead;
    public Text _memberText;
    public Image[] _heroLevelBgs;
    public ToggleGroup _heroLevel, _heroType;
    public UIScrollView3 _heroes;
    public UICommunicationTrainHeroCharacterDetail _characterDetail;
    public UIHeroMemberScroll _heroDetail;

    private Toggle[] _heroLevelToggles, _heroTypeToggles;

    private EMTeamMember _member;

    private List<string> _characterData;
    private List<EMTeamMember.MemberSkillData> _heroData, _currentHeroData;

    private int _currentHeroLevel;
    private EMCharacter _currentHeroType;

    private string _selectHero;

    private UICommunicationTrainPlayerItem _train;
    protected UIHeroSkillResearch _research;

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

    void OnHeroClick(int index)
    {
        if(index < _characterData.Count)
        {
            _characterDetail.Show(_characterData[index]);
            _heroDetail.Hide();
            _selectHero = _characterData[index];
        }
        else if (index < _currentHeroData.Count + _characterData.Count)
        {
            _heroDetail.Show(_member, _currentHeroData[index - _characterData.Count].id);
            _characterDetail.Hide();
            _selectHero = _currentHeroData[index - _characterData.Count].id.ToString();
        }

        _heroes.Refresh();
    }

    bool OnHeroUpdate(bool init, int index, GameObject item)
    {
        if (init)
        {
            item.GetComponent<UICommunicationTrainHeroSelectItem>().RegisterClickCallback(OnHeroClick);
            return false;
        }

        if (null == _member || index >= (_characterData.Count + _currentHeroData.Count))
            return false;

        item.name = index.ToString();

        bool disable = false;

        if (index < _characterData.Count)
        {
            disable = (null != _train && _train._selectedHeroes.Contains(_characterData[index]));
            item.GetComponent<UICommunicationTrainHeroSelectItem>().Show(null, _member, _characterData[index], disable, _selectHero == _characterData[index]);
        }
        else
        {
            disable = (null != _train && _train._selectedHeroes.Contains(_currentHeroData[index - _characterData.Count].id.ToString()));
            item.GetComponent<UICommunicationTrainHeroSelectItem>().Show(_currentHeroData[index - _characterData.Count], _member, null, disable, _selectHero == _currentHeroData[index - _characterData.Count].id.ToString());
        }

        item.GetComponent<Button>().enabled = !disable;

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

        _characterData = new List<string>();
        if (_currentHeroType == EMCharacter.NONE)
        {
            string[] names = Enum.GetNames(typeof(EMCharacter));
            for (int i = 1; i < names.Length; i++)
                _characterData.Add(names[i]);
        }
        else
            _characterData.Add(_currentHeroType.ToString());

        _heroes.Reload(_characterData.Count + _currentHeroData.Count);
    }

    public override void Open(params object[] argument)
    {
        if (argument.Length <= 0)
        {
            Utility.LogError("Argument requires TeamMember ID !!!");
            return;
        }

        if(argument.Length > 0)
        {
            if (argument[1] is UICommunicationTrainPlayerItem)
            {
                _train = argument[1] as UICommunicationTrainPlayerItem;
                _research = null;
            }
            else if(argument[1] is UIHeroSkillResearch)
            {
                _train = null;
                _research = (UIHeroSkillResearch)argument[1];
            }
        }
        else
        {
            _train = null;
            _research = null;
        }

        base.Open(argument);

        _member = GameManager.Instance._game.GetTeamMember((int)argument[0]);

        _memberHead.Show(_member);
        _memberText.text = string.Format(Language.Instance.GetText("STRINGS.UI.TRAINING.SKILL.HEROPOOL"), _member._data.nickName);

        _heroData = _member.HeroPool();
        _currentHeroData = Utility.Clone(_heroData);

        _currentHeroLevel = -1;
        _currentHeroType = EMCharacter.NONE;
        ResetCurrentSkill();

        _heroLevelToggles[0].isOn = true;
        _heroTypeToggles[0].isOn = true;

        string[] characterNames = Enum.GetNames(typeof(EMCharacter));
        for (int i = 0; i < 4; i++)
        {
            if(null == _train || !_train._selectedHeroes.Contains(characterNames[i + 1].ToString()))
            {
                OnHeroClick(i);
                break;
            }
        }
        _heroes.Refresh();
    }

    public void Close()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CommunicationTrainHeroSelect, UIManager.CanvasType.top);
    }

    public void Confirm()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        if (null != _train)
            _train.OnSelectFinish(_selectHero);

        if (null != _research)
            _research.OnHeroSelected(_selectHero);

        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CommunicationTrainHeroSelect, UIManager.CanvasType.top);
    }
}
