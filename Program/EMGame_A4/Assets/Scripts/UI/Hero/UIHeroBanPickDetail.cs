using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UIHeroBanPickDetail : UIBase
{

    public class HeroSelected
    {
        public int teamIndex;
        public int heroID;
    }

    public Text _title;
    public UIHeroBanPickMember _targetMember;
    public HeroIcon _targetBan;
    public UIClubIcon _clubBlue, _clubRed;
    public List<HeroIcon> _banBlue, _banRed;
    public UIHeroBanPickMember[] _currentMember;
    public Dropdown[] _level, _character;
    public GameObject _allPlayer, _allAI;
    public List<UIHeroBanPickMember> _allMemberPlayer, _allMemberAI;
    public UIScrollView3[] _scroll;
    public UIHeroMemberScroll[] _heroDetail;
    public Button _confirm;

    private bool _init = false;
    private UIHeroBanPick.BPState _state;
    private HeroSelected _heroSelect;
    private int[] _currentMemberIndex;
    private int[] _currentLevel;
    private EMCharacter[] _currentType;
    private List<List<EMTeamMember.MemberSkillData>> _heroData, _currentHeroData;

    void Init()
    {
        if(!_init)
        {
            _init = true;

            _level[0].onValueChanged.RemoveAllListeners();
            _level[1].onValueChanged.RemoveAllListeners();
            Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
            dropData.options = new List<Dropdown.OptionData>();
            for (int i = 0; i <= 6; i++)
            {
                if(i == 0)
                    dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.MOBA_BP.ALL")));
                else
                    dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.MOBA_BP.HEROLEVEL" + (i - 1))));
            }
            _level[0].ClearOptions();
            _level[0].AddOptions(dropData.options);
            _level[1].ClearOptions();
            _level[1].AddOptions(dropData.options);
            _level[0].onValueChanged.AddListener(OnLevelPlayerChanged);
            _level[1].onValueChanged.AddListener(OnLevelAIChanged);

            _character[0].onValueChanged.RemoveAllListeners();
            _character[1].onValueChanged.RemoveAllListeners();
            dropData = new Dropdown.OptionDataList();
            dropData.options = new List<Dropdown.OptionData>();
            string[] names = Enum.GetNames(typeof(EMCharacter));
            for (int i = 0; i < names.Length; i++)
            {
                if (names[i] == "NONE")
                    dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.MOBA_BP.ALL")));
                else
                    dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.MOBA_BP.MCM_" + names[i].ToUpper())));
            }
            _character[0].ClearOptions();
            _character[0].AddOptions(dropData.options);
            _character[1].ClearOptions();
            _character[1].AddOptions(dropData.options);
            _character[0].onValueChanged.AddListener(OnCharacterPlayerChanged);
            _character[1].onValueChanged.AddListener(OnCharacterAIChanged);

            _scroll[0].Init(new UIScrollView3.ItemUpdateDeleget(OnScrollMemberUpdate));
            _scroll[1].Init(new UIScrollView3.ItemUpdateDeleget(OnScrollAIUpdate));
        }
    }

    protected override void Update()
    {
        base.Update();

        _confirm.interactable = _state == UIHeroBanPick.BPState.Finish || _heroSelect.heroID > 0;
    }

    bool OnScrollMemberUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _currentHeroData[0].Count)
            return false;

        item.name = "0_" + index;

        bool disable = UIHeroBanPick.BPManagerInstance.isHeroPicked(_currentHeroData[0][index].id);
        UIHeroPoolItem hero = item.GetComponent<UIHeroPoolItem>();
        hero.Show(_currentHeroData[0][index], true, UIHeroBanPick.BPManagerInstance._bpDataBlue[_currentMemberIndex[0]].member);
        hero.Select(_heroSelect.teamIndex == 0 && _heroSelect.heroID == _currentHeroData[0][index].id);
        Utility.SetActive(hero.transform.Find("disable").gameObject, disable);

        return true;
    }

    bool OnScrollAIUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _currentHeroData[1].Count)
            return false;

        item.name = "1_" + index;

        bool disable = UIHeroBanPick.BPManagerInstance.isHeroPicked(_currentHeroData[1][index].id);
        UIHeroPoolItem hero = item.GetComponent<UIHeroPoolItem>();
        hero.Show(_currentHeroData[1][index]);
        hero.Select(_heroSelect.teamIndex == 1 && _heroSelect.heroID == _currentHeroData[1][index].id);
        Utility.SetActive(hero.transform.Find("disable").gameObject, disable);

        return true;
    }

    void OnLevelPlayerChanged(int value)
    {
        _currentLevel[0] = value - 1;
        ResetHero(0);
    }

    void OnLevelAIChanged(int value)
    {
        _currentLevel[1] = value - 1;
        ResetHero(1);
    }

    void OnCharacterPlayerChanged(int value)
    {
        _currentType[0] = (EMCharacter)value;
        ResetHero(0);
    }

    void OnCharacterAIChanged(int value)
    {
        _currentType[1] = (EMCharacter)value;
        ResetHero(1);
    }

    void ResetBanHeroImage()
    {
        List<int> banBlue = UIHeroBanPick.BPManagerInstance._banBlue;
        List<int> banRed = UIHeroBanPick.BPManagerInstance._banRed;
        for (int i = 0; i < _banBlue.Count; i++)
        {
            if (i < banBlue.Count)
            {
                Utility.SetActive(_banBlue[i].Icon.gameObject, true);
                _banBlue[i].Show(banBlue[i]);
                Utility.SetActive(_banBlue[i].transform.Find("select").gameObject, false);
            }
            else
            {
                Utility.SetActive(_banBlue[i].Icon.gameObject, false);
                Utility.SetActive(_banBlue[i].transform.Find("select").gameObject, i == _banBlue.Count && UIHeroBanPick.BPManagerInstance._currentBanIndex == 0);
            }
        }

        for (int i = 0; i < _banRed.Count; i++)
        {
            if (i < banRed.Count)
            {
                Utility.SetActive(_banRed[i].Icon.gameObject, true);
                _banRed[i].Show(banRed[i]);
                Utility.SetActive(_banRed[i].transform.Find("select").gameObject, false);
            }
            else
            {
                Utility.SetActive(_banRed[i].Icon.gameObject, false);
                Utility.SetActive(_banRed[i].transform.Find("select").gameObject, i == _banRed.Count && UIHeroBanPick.BPManagerInstance._currentBanIndex == 1);
            }
        }
    }

    void ResetHero(int teamIndex)
    {
        _currentHeroData[teamIndex] = Utility.Clone(_heroData[teamIndex]);

        if(_currentLevel[teamIndex] >= 0)
        {
            for (int i = _currentHeroData[teamIndex].Count - 1; i >= 0; i--)
            {
                if (_currentHeroData[teamIndex][i].level != _currentLevel[teamIndex])
                {
                    _currentHeroData[teamIndex].RemoveAt(i);
                }
            }
        }

        if(_currentType[teamIndex] != EMCharacter.NONE)
        {
            for (int i = _currentHeroData[teamIndex].Count - 1; i >= 0; i--)
            {
                LuaManager.CfgChampions cfgHero = LuaManager.Instance._cfgGetHeroData(_currentHeroData[teamIndex][i].id);
                if (null != cfgHero)
                {
                    bool avaliable = false;
                    foreach (var character in cfgHero.role)
                    {
                        if (character.Equals(_currentType[teamIndex].ToString()))
                        {
                            avaliable = true;
                            break;
                        }
                    }
                    if (!avaliable)
                        _currentHeroData[teamIndex].RemoveAt(i);
                }
                else
                {
                    _currentHeroData[teamIndex].RemoveAt(i);
                }
            }
        }

        _scroll[teamIndex].Reload(_currentHeroData[teamIndex].Count);
    }

    void ShowMember(int teamIndex)
    {
        int memberIndex = _currentMemberIndex[teamIndex];
        UIHeroBanPick.BPData data = teamIndex == 0 ? UIHeroBanPick.BPManagerInstance._bpDataBlue[memberIndex] : UIHeroBanPick.BPManagerInstance._bpDataRed[memberIndex];

        _currentMember[teamIndex].Show(data, memberIndex);
        _heroData[teamIndex] = Utility.Clone(data.member.HeroPool(teamIndex == 0 ? SkillHideType.Real : SkillHideType.Fade));

        _level[teamIndex].value = 0;
        _character[teamIndex].value = 0;

        _currentLevel[teamIndex] = -1;
        _currentType[teamIndex] = EMCharacter.NONE;

        ResetHero(teamIndex);
    }

    void ShowTargetMember(int memberIndex)
    {
        _targetMember.Show(UIHeroBanPick.BPManagerInstance._bpDataBlue[memberIndex], memberIndex);

        if(_state == UIHeroBanPick.BPState.Pick && _heroSelect.heroID > 0)
        {
            _targetMember._heroInfo.Show(new EMTeamMember.MemberSkillData(_heroSelect.heroID, UIHeroBanPick.BPManagerInstance._bpDataBlue[memberIndex].member.GetHeroSkillLevel(_heroSelect.heroID)), true, UIHeroBanPick.BPManagerInstance._bpDataBlue[memberIndex].member);
            Utility.SetActive(_targetMember._heroInfo.gameObject, true);
        }

        Utility.SetActive(_targetMember.gameObject, true);
    }

    void HideTargetMember()
    {
        Utility.SetActive(_targetMember.gameObject, false);
    }

    void ShowTargetBan()
    {
        if (_heroSelect.heroID > 0)
        {
            _targetBan.Show(_heroSelect.heroID);
            Utility.SetActive(_targetBan.transform.Find("select").gameObject, false);
        }
        else
        {
            Utility.SetActive(_targetBan.transform.Find("select").gameObject, true);
        }
        Utility.SetActive(_targetBan.gameObject, true);
    }

    void HideTargetBan()
    {
        Utility.SetActive(_targetBan.gameObject, false);
    }

    void OnSkillSelect(int skillIndex)
    {
        UIHeroBanPick.BPManagerInstance._bpDataBlue[_currentMemberIndex[0]].skill = skillIndex;
        UIHeroBanPick.BPManagerInstance.ResetScrollMember();
        ShowTargetMember(_currentMemberIndex[0]);
    }

    public override void Open(params object[] argument)
    {
        Init();

        _heroSelect = new HeroSelected();
        _heroSelect.teamIndex = -1;

        base.Open(argument);

        EMMatch match = argument[0] as EMMatch;

        _clubBlue.ShowIcon(match.Club1);
        _clubRed.ShowIcon(match.Club2);

        ResetBanHeroImage();

        for (int i = 0; i < 5; i++)
        {
            _allMemberPlayer[i].Show(UIHeroBanPick.BPManagerInstance._bpDataBlue[i],i);
            _allMemberAI[i].Show(UIHeroBanPick.BPManagerInstance._bpDataRed[i],i);
        }

        _state = UIHeroBanPick.BPManagerInstance.state;

        _currentMemberIndex = new int[] { 0, 0};

        _currentLevel = new int[] { -1, -1 };
        _currentType = new EMCharacter[] { EMCharacter.NONE, EMCharacter.NONE };
        _heroData = new List<List<EMTeamMember.MemberSkillData>>();
        _heroData.Add(null);
        _heroData.Add(null);
        _currentHeroData = new List<List<EMTeamMember.MemberSkillData>>();
        _currentHeroData.Add(null);
        _currentHeroData.Add(null);

        _heroDetail[0].Hide();
        _heroDetail[1].Hide();

        if (_state == UIHeroBanPick.BPState.Ban)
        {
            _title.ShowText("STRINGS.UI.MOBA_BP.BPDETAILBAN");
            ShowTargetBan();
            HideTargetMember();
        }
        else if(_state == UIHeroBanPick.BPState.Pick)
        {
            _title.ShowText("STRINGS.UI.MOBA_BP.BPDETAILPICK");
            _currentMemberIndex[0] = _currentMemberIndex[1] = UIHeroBanPick.BPManagerInstance.currentMemberIndex;
            ShowTargetMember(_currentMemberIndex[0]);
            HideTargetBan();
        }
        else
        {
            _title.ShowText("STRINGS.UI.MOBA_BP.BPDETAILSKILL");
            _heroDetail[0].Show(UIHeroBanPick.BPManagerInstance._bpDataBlue[0].member, UIHeroBanPick.BPManagerInstance._bpDataBlue[0].hero);
            ShowTargetMember(0);
            HideTargetBan();
        }

        ShowMember(0);
        ShowMember(1);

        Utility.SetActive(_allPlayer, false);
        Utility.SetActive(_allAI, false);
    }

    public void Close()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.BPDetial, UIManager.CanvasType.top);
    }

    public void Confirm()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.BPDetial, UIManager.CanvasType.top);

        if(_state == UIHeroBanPick.BPState.Ban)
        {
            UIHeroBanPick.BPManagerInstance.BanMemberHero(_heroSelect.heroID);
        }
        else if(_state == UIHeroBanPick.BPState.Pick)
        {
            UIHeroBanPick.BPManagerInstance.PickMemberHero(_heroSelect.heroID);
        }
    }

    public void OnHeroClick(GameObject hero)
    {
        string[] param = hero.name.Split('_');
        int teamIndex = int.Parse(param[0]);
        int heroIndex = int.Parse(param[1]);

        UIHeroBanPick.BPData data = teamIndex == 0 ? UIHeroBanPick.BPManagerInstance._bpDataBlue[_currentMemberIndex[teamIndex]] : UIHeroBanPick.BPManagerInstance._bpDataRed[_currentMemberIndex[teamIndex]];

        int heroID = _currentHeroData[teamIndex][heroIndex].id;

        _heroDetail[teamIndex].Show(data.member, heroID, _state == UIHeroBanPick.BPState.Finish && teamIndex == 0 && data.hero == heroID, OnSkillSelect);

        if (UIHeroBanPick.BPManagerInstance.isHeroPicked(heroID))
            return;

        _heroSelect.teamIndex = teamIndex;
        _heroSelect.heroID = _currentHeroData[teamIndex][heroIndex].id;

        _scroll[0].Refresh();
        _scroll[1].Refresh();

        if (_state == UIHeroBanPick.BPState.Pick)
            ShowTargetMember(_currentMemberIndex[teamIndex]);
        else if(_state == UIHeroBanPick.BPState.Ban)
            ShowTargetBan();
    }

    public void OnMemberClick(string param)
    {
        string[] split = param.Split('_');
        int teamIndex = int.Parse(split[0]);
        int memberIndex = int.Parse(split[1]);

        _currentMemberIndex[teamIndex] = memberIndex;
        ShowMember(teamIndex);

        if(_state == UIHeroBanPick.BPState.Finish)
        {
            ShowTargetMember(memberIndex);
        }

        Utility.SetActive(_allPlayer, false);
        Utility.SetActive(_allAI, false);
    }

    public void OnMemberListButtonClick(int teamIndex)
    {
        Utility.SetActive(_allPlayer, teamIndex == 0);
        Utility.SetActive(_allAI, teamIndex == 1);
    }
}
