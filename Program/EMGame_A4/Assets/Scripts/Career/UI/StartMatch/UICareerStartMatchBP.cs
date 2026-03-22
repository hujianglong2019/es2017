using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XL.Game.Language;

public class UICareerStartMatchBP : MonoBehaviour
{
    public class BPData
    {
        public EMTeamMember member;
        public int hero;
        public int skill;
        public int banLevel;
    }

    public enum BPState
    {
        Ban,
        Pick,
        Finish,
    }

    public int _bpRoundTime = 3;

    public Text _tips;
    public GameObject _timerBlue, _timerRed;
    public UIClubIcon _clubBlue, _clubRed;
    public Toggle _fullAuto, _customAuto, _hand;
    public UICareerStartMatchBPSuggestion _suggestion;
    public List<HeroIcon> _banHeroBlue, _banHeroRed;
    public UIScrollViewLayoutGroup _teamBlue, _teamRed;
    public Button _switchCollocation, _switchHeroSelect, _detail;
    public GameObject _pickPanel, _collocationPanel;
    public UIScrollViewLayoutGroup _collocationBlue, _collocationRed;
    public GameObject _collocationBlueEmpty, _collocationRedEmpty;
    public Button _step, _start;
    public RectTransform _exchangePanel;
    public GameObject _cover;

    public List<int> _banBlue { get; private set; }
    public List<int> _banRed { get; private set; }
    [HideInInspector]
    public List<BPData> _bpDataBlue, _bpDataRed;

    public BPState state
    {
        get
        {
            if (null == _bpDataBlue.Find((n) => (n.hero == 0)) && null == _bpDataRed.Find((n) => (n.hero == 0)))
                return BPState.Finish;
            else if (_banBlue.Count >= BanCount && _banRed.Count >= BanCount)
                return BPState.Pick;
            else
                return BPState.Ban;
        }
    }

    public bool isMemberBlueTeam(BPData memberData)
    {
        return isMemberBlueTeam(memberData.member._data.id);
    }

    public bool isMemberBlueTeam(int member)
    {
        foreach (var item in _bpDataBlue)
        {
            if (item.member._data.id == member)
                return true;
        }
        return false;
    }

    public bool isHeroPicked(int hero)
    {
        if (_banBlue.Contains(hero))
            return true;
        if (_banRed.Contains(hero))
            return true;
        foreach (var item in _bpDataBlue)
        {
            if (item.hero == hero)
                return true;
        }
        foreach (var item in _bpDataRed)
        {
            if (item.hero == hero)
                return true;
        }
        return false;
    }

    public int _currentBanIndex { get; private set; } //当前正在Ban的队伍序号 blue 0 red 1
    public bool currentBanIsBlue { get { return _currentBanIndex == 0; } }
    private int _currentMemberIndex; //当前操作的选手序号 blue 0-4 red 10-14
    public int currentMemberIndex { get { return _currentMemberIndex % 10; } }
    public bool currentMemberIsBlue { get { return _currentMemberIndex / 10 == 0; } }

    public int GetBPDataIndex(bool blueTeam, BPData data)
    {
        if (blueTeam)
        {
            for (int i = 0; i < _bpDataBlue.Count; i++)
            {
                if (_bpDataBlue[i].member._data.id == data.member._data.id)
                    return i;
            }
        }
        else
        {
            for (int i = 0; i < _bpDataRed.Count; i++)
            {
                if (_bpDataRed[i].member._data.id == data.member._data.id)
                    return i;
            }
        }
        return 0;
    }

    public BPData GetOpponentData(bool blueTeam, int index) //获取对位信息
    {
        if (blueTeam)
            return _bpDataRed[index];
        else
            return _bpDataBlue[index];
    }

    private bool _playerRoundDone; //玩家本轮选择完成标记

    [HideInInspector]
    public int _blueScrollSelect, _redScrollSelect; //当前查看的选手序号
    public bool isMemberSelect(bool blueTeam, int index)
    {
        if (blueTeam)
            return _blueScrollSelect == index;
        else
            return _redScrollSelect == index;
    }

    public float _deltaTime { private set; get; }

    public bool isAutoBP { get { return !_hand.isOn || !_step.gameObject.activeSelf; } } //是否处于自动BP中 true 自动BP中 false 手动BP中

    public int[] teamID
    {
        get
        {
            return new int[] { _match.Team1Id, _match.Team2Id };
        }
    }

    public int BanCount;

    private EMMatch _match;

    protected bool _inited;

    public bool _ready
    {
        private set;
        get;
    }

    protected int _exchangeIndex;

    void Awake()
    {
        _switchHeroSelect.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnHeroSelectClick);
        _switchCollocation.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.Career_UI_Click, OnCollocationClick);
        _hand.onValueChanged.AddListener(OnHandToggleChange);
    }

    public void Reset()
    {
        _inited = false;
    }

    void Init()
    {
        _ready = false;

        _match = GameManager.Instance.GetCurrentMatch();

        _hand.transform.parent.gameObject.SetActive(true);
        _fullAuto.isOn = _customAuto.isOn = _hand.isOn = false;
        switch (GameManager.Instance._careerGame._bpStep)
        {
            case BPStepType.FullAuto:
                _fullAuto.isOn = true;
                break;
            case BPStepType.CustomAuto:
                _customAuto.isOn = true;
                break;
            case BPStepType.Hand:
                _hand.isOn = true;
                break;
        }

        _clubBlue.ShowIcon(_match.Team1.GetClub());
        _clubRed.ShowIcon(_match.Team2.GetClub());

        InitialBPData(_match);

        Utility.SetActive(gameObject, true);
        Utility.SetActive(_step.gameObject, true);
        Utility.SetActive(_start.gameObject, false);
        Utility.SetActive(_pickPanel, true);
        Utility.SetActive(_collocationPanel, false);
        Utility.SetActive(_switchCollocation.gameObject, true);
        Utility.SetActive(_switchHeroSelect.gameObject, false);

        _cover.SetActive(false);

        _deltaTime = 1;
        StartCoroutine(BanPick());

        _inited = true;
    }

    void InitialBPData(EMMatch match)
    {
        _banBlue = new List<int>();
        _banRed = new List<int>();

        _bpDataBlue = new List<BPData>();
        _bpDataRed = new List<BPData>();

        EMTeam team1 = match.Team1;
        EMTeam team2 = match.Team2;

        //List<BanHintData> banHintData = new List<BanHintData>();
        for (int i = 0; i < 5; i++)
        {
            BPData dataBlue = new BPData();
            dataBlue.member = GameManager.Instance.GetTeamMember(team1._data.members[i]);
            _bpDataBlue.Add(dataBlue);
            BPData dataRed = new BPData();
            dataRed.member = GameManager.Instance.GetTeamMember(team2._data.members[i]);
            _bpDataRed.Add(dataRed);
        }
    }

    void ResetBanHeroImage()
    {
        for (int i = 0; i < _banHeroBlue.Count; i++)
        {
            if (i >= BanCount)
            {
                Utility.SetActive(_banHeroBlue[i].gameObject, false);
            }
            else
            {
                Utility.SetActive(_banHeroBlue[i].gameObject, true);
            }

            if (i < _banBlue.Count)
            {
                Utility.SetActive(_banHeroBlue[i].Icon.gameObject, true);
                _banHeroBlue[i].Show((uint)_banBlue[i]);
                Utility.SetActive(_banHeroBlue[i].transform.Find("select").gameObject, false);
               // _banHeroBlue[i].GetComponent<Button>().interactable = false;
            }
            else if (state == BPState.Ban)
            {
                Utility.SetActive(_banHeroBlue[i].Icon.gameObject, false);
                Utility.SetActive(_banHeroBlue[i].transform.Find("select").gameObject, i == _banBlue.Count && _currentBanIndex == 0);
                //_banHeroBlue[i].GetComponent<Button>().interactable = true;
            }
        }

        for (int i = 0; i < _banHeroRed.Count; i++)
        {
            if (i >= BanCount)
            {
                Utility.SetActive(_banHeroRed[i].gameObject, false);
            }
            else
            {
                Utility.SetActive(_banHeroRed[i].gameObject, true);
            }

            if (i < _banRed.Count)
            {
                Utility.SetActive(_banHeroRed[i].Icon.gameObject, true);
                _banHeroRed[i].Show((uint)_banRed[i]);
                Utility.SetActive(_banHeroRed[i].transform.Find("select").gameObject, false);
            }
            else
            {
                Utility.SetActive(_banHeroRed[i].Icon.gameObject, false);
                Utility.SetActive(_banHeroRed[i].transform.Find("select").gameObject, i == _banRed.Count && _currentBanIndex == 1);
            }
        }

        ResetScrollMember();
    }

    void ShowTimer(bool isBlueTeam, string text)
    {
        if (isBlueTeam)
        {
            _timerBlue.SetActive(true);
            _timerRed.SetActive(false);

            _timerBlue.GetComponentInChildren<Text>().text = text;
        }
        else
        {
            _timerBlue.SetActive(false);
            _timerRed.SetActive(true);

            _timerRed.GetComponentInChildren<Text>().text = text;
        }

        if (_deltaTime > 0)
            AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Clock, false, 0);
    }

    bool OnBluePlayerUpdate(int index, GameObject item)
    {
        if (index >= 5)
            return false;

        item.name = index.ToString();
        item.GetComponent<UICareerStartMatchBPPlayer>().Show(_bpDataBlue[index], index, true);

        return true;
    }

    bool OnRedPlayerUpdate(int index, GameObject item)
    {
        if (index >= 5)
            return false;

        item.name = index.ToString();
        item.GetComponent<UICareerStartMatchBPPlayer>().Show(_bpDataRed[index], index, false);
        item.GetComponent<UICareerStartMatchBPPlayer>()._exchange.gameObject.SetActive(false);

        return true;
    }

    bool OnExchangeItemUpdate(int index, GameObject item)
    {
        if (index >= 5)
            return false;

        item.name = index.ToString();
        item.GetComponentInChildren<UICareerChampionItem>().Show((uint)_bpDataBlue[index].hero, _bpDataBlue[_exchangeIndex].member._role.GetHeroSkillLevel(_bpDataBlue[index].hero));

        return true;
    }

    void OnHandToggleChange(bool active)
    {
        if (!_inited)
            return;

        if(active)
        {
            BPState s = state;
            if ((s == BPState.Ban && currentBanIsBlue) || (s == BPState.Pick && currentMemberIsBlue))
                Utility.SetActive(_detail.gameObject, true);
        }
        else
        {
            Utility.SetActive(_detail.gameObject, false);
        }
    }

    #region Collocation
    protected List<List<object>> _collocationBlueData, _collocationRedData;

    void RefreshCollocation()
    {
        GenerateCollocationData(_bpDataBlue, ref _collocationBlueData);
        GenerateCollocationData(_bpDataRed, ref _collocationRedData);

        Utility.SetActive(_collocationBlueEmpty, _collocationBlueData.Count == 0);
        Utility.SetActive(_collocationRedEmpty, _collocationRedData.Count == 0);

        _collocationBlue.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OCollocationBlueUpdate), _collocationBlueData.Count);
        _collocationRed.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OCollocationRedUpdate), _collocationRedData.Count);
    }

    void OnCollocationClick()
    {
        _pickPanel.SetActive(false);
        _collocationPanel.SetActive(true);
        _switchHeroSelect.gameObject.SetActive(true);
        _switchCollocation.gameObject.SetActive(false);
    }

    void OnHeroSelectClick()
    {
        _pickPanel.SetActive(true);
        _collocationPanel.SetActive(false);
        _switchHeroSelect.gameObject.SetActive(false);
        _switchCollocation.gameObject.SetActive(true);
    }

    bool OCollocationBlueUpdate(int index, GameObject item)
    {
        if (index >= _collocationBlueData.Count)
            return false;

        item.GetComponentInChildren<UICareerChampionItem>().Show(_collocationBlueData[index][0].ToString(), (int)_collocationBlueData[index][1]);
        item.transform.Find("Desc").GetComponent<Text>().text = string.Format(Language.Instance.GetText("STRINGS.UI.CAREERUI.STARTMATCH.TEAMCHAMPIONBUFF"),
                        Language.Instance.GetText(GameManager.Instance._careerGame._championManager.GetChampion((uint)_collocationBlueData[index][2])._name),
                        EMCareerUtility.GetTalentEffectDescription((CfgCareerTalent.CfgCareerTalentEffect)_collocationBlueData[index][3]));

        return true;
    }

    bool OCollocationRedUpdate(int index, GameObject item)
    {
        if (index >= _collocationRedData.Count)
            return false;

        item.GetComponentInChildren<UICareerChampionItem>().Show(_collocationRedData[index][0].ToString(), (int)_collocationRedData[index][1]);
        item.transform.Find("Desc").GetComponent<Text>().text = string.Format(Language.Instance.GetText("STRINGS.UI.CAREERUI.STARTMATCH.TEAMCHAMPIONBUFF"),
                        Language.Instance.GetText(GameManager.Instance._careerGame._championManager.GetChampion((uint)_collocationRedData[index][2])._name),
                        EMCareerUtility.GetTalentEffectDescription((CfgCareerTalent.CfgCareerTalentEffect)_collocationRedData[index][3]));

        return true;
    }

    void GenerateCollocationData(List<BPData> bpData, ref List<List<object>> data)
    {
        data = new List<List<object>>();
        for (int i = 0; i < bpData.Count; i++)
        {
            if (bpData[i].hero > 0)
            {
                CfgChampionNew cfg = GameManager.Instance._careerGame._championManager.GetChampion((uint)bpData[i].hero);
                for (int j = 0; j < bpData.Count; j++)
                {
                    if (j == i)
                        continue;

                    CfgChampionNew.ChampionRelation relation = cfg._relationTeam.Find((n) => (n._champion == bpData[j].hero));
                    if (relation != null)
                    {
                        List<object> d = new List<object>() { bpData[i].hero, bpData[i].member._role.GetHeroSkillLevel(bpData[i].hero), (uint)bpData[j].hero, relation._buff._effect };
                        data.Add(d);
                    }
                }
            }
        }
    }
    #endregion

    public void ResetScrollMember()
    {
        _teamBlue.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnBluePlayerUpdate), 5);
        _teamRed.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnRedPlayerUpdate), 5);

        _teamBlue.SelectedIndex = TeamBlueIndex;

        _suggestion.Refresh();

        RefreshCollocation();

        BPState s = state;
        bool interactable = false;
        if (s == BPState.Finish)
            interactable = true;
        else if (isAutoBP)
            interactable = false;
        else if (s == BPState.Ban && currentBanIsBlue)
            interactable = true;
        else if (s == BPState.Pick && currentMemberIsBlue)
            interactable = true;
        else
            interactable = false;

        Utility.SetActive(_detail.gameObject, interactable);
    }

    //基于战队定义的Ban列表来执行Ban操作
    void AutoSelectBan_BanList(bool isBlueTeam)
    {
        int[] banList = isBlueTeam ? _match.Team1._data.getBanList : _match.Team2._data.getBanList;
        List<int> GMban = new List<int>();
        for (int i = 0; i < banList.Length; i++)
        {
            GMban.Add(banList[i]);
        }
        if (GMban.Count > 0)
        {
            foreach (var item in GMban)
            {
                if (!isHeroPicked(item))
                {
                    (isBlueTeam ? _banBlue : _banRed).Add(item);
                    return;
                }
            }
        }

        AutoSelectBan_OpHero(isBlueTeam);

        if (_deltaTime > 0)
            AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Ban, false, 0);
    }

    //基于对手英雄熟练度来执行Ban操作
    void AutoSelectBan_OpHero(bool isBlueTeam)
    {
        List<int> targetList = isBlueTeam ? _banBlue : _banRed;
        List<BPData> selfData = isBlueTeam ? _bpDataBlue : _bpDataRed;
        List<BPData> opData = isBlueTeam ? _bpDataRed : _bpDataBlue;
        EMTeam team = isBlueTeam ? _match.Team1 : _match.Team2;

        List<EMTeamMember.MemberSkillData> heroPool = new List<EMTeamMember.MemberSkillData>();
        for (int i = 0; i < opData.Count; i++)
        {
            foreach (var hero in opData[i].member._role.GetHeroPool())
            {
                if (null == (heroPool.Find((h) => (h.id == hero.id && h.level == hero.level))))
                {
                    heroPool.Add(hero);
                }
            }
        }
        heroPool.Sort((y, x) => {
            if (y.level != x.level)
                return x.level.CompareTo(y.level);
            else
            {
                //对于同熟练度的英雄，A = （英雄ID的个位数 + 自己战队的创立年份的个位数）， B = A的个位数，计算B来 从大到小排序
                int numX = (x.id % 10 + team._data.id % 10) % 10;
                int numY = (y.id % 10 + team._data.id % 10) % 10;
                return numX.CompareTo(numY);
            }
        });

        //所有英雄排名最高的前3位的英雄被ban的概率是A，A=0.75。4~5位被ban的概率是B，B=0.6
        int index = 0;
        bool done = false;
        while (index < 3 && !done)
        {
            if (Utility.RandomValid(GameManager.Instance._random, 0f, 1f, 0.75f))
            {
                done = true;
                break;
            }

            index++;
        }

        while (index < 5 && !done)
        {
            if (Utility.RandomValid(GameManager.Instance._random, 0f, 1f, 0.6f))
            {
                done = true;
                break;
            }

            index++;
        }

        for (int i = index; i < heroPool.Count; i++)
        {
            if (!_banBlue.Contains(heroPool[i].id) && !_banRed.Contains(heroPool[i].id))
            {
                //目标英雄不能是本队选手前2熟练度的
                bool disabled = false;
                foreach (var data in selfData)
                {
                    List<PlayerHeroData> heroes = data.member.GetHeroListSortedByLevel();
                    for (int j = 0; j < 2; j++)
                    {
                        if(heroes[j].hero == heroPool[i].id)
                        {
                            disabled = true;
                            break;
                        }
                    }

                    if (disabled)
                        break;
                }

                if (!disabled)
                {
                    targetList.Add(heroPool[i].id);
                    break;
                }
            }
        }

        if (_deltaTime > 0)
            AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Ban, false, 0);
    }

    //基于战队定义的Pick列表来执行Pick操作
    void AutoSelectPick_PickList(BPData memberData, int index)
    {
        if (isMemberBlueTeam(memberData))
        {

            List<int> pickList = new List<int>();
            EMTeamMember member = GameManager.Instance.GetTeamMember(_match.Team1._data.members[index]);
            if (null != member && null != member._role)
            {
                foreach (var item in member._role._pickList)
                {
                    pickList.Add((int)item);
                }
            }
            List<int> GMpick = new List<int>();
            for (int i = 0; i < pickList.Count; i++)
            {
                GMpick.Add(pickList[i]);
            }
            if (GMpick.Count > 0)
            {
                for (int i = 0; i < GMpick.Count; i++)
                {
                    if (!isHeroPicked(GMpick[i]))
                    {
                        memberData.hero = GMpick[i];
                        break;
                    }
                }
            }

            if (memberData.hero <= 0)
                AutoSelectPick_SelfHero(memberData);
            else
                AutoSelectSkill(memberData);
        }
        else
        {
            AutoSelectPick_SelfHero(memberData);
        }

        if(_deltaTime > 0)
            AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Pick, false, 0);
    }

    //基于自身英雄熟练度来执行Pick操作
    void AutoSelectPick_SelfHero(BPData memberData)
    {
        bool blue = isMemberBlueTeam(memberData);
        EMTeam team = blue ? _match.Team1 : _match.Team2;
        int index = GetBPDataIndex(blue, memberData);
        BPData op = GetOpponentData(blue, index);
        int opHeroLevel = 0;
        if (op.hero > 0)
            opHeroLevel = op.member.GetHeroSkillLevelRandom(op.hero, new System.Random(_match._matchId * 100000 + (blue ? _match.Team2Id : _match.Team1Id) * 10 + index));

        List<EMTeamMember.MemberSkillData> heroPool = memberData.member._role.GetHeroPool();

        //英雄位置锁定检查
        //for (int i = heroPool.Count - 1; i >= 0; i--)
        //{
        //    LuaManager.CfgChampions cfg = LuaManager.Instance._cfgGetHeroData(heroPool[i].id);
        //    if (cfg.IsPositionLimited)
        //    {
        //        if (!cfg.positionLimit.Contains(index))
        //        {
        //            heroPool.RemoveAt(i);
        //        }
        //    }
        //}

        //全部被锁定时无视锁定
        if (heroPool.Count == 0)
        {
            heroPool = memberData.member._role.GetHeroPool();
        }

        List<EMCharacter> require = new List<EMCharacter>();
        foreach (var item in memberData.member._role._talents)
        {
            CfgCareerTalent talent = GameManager.Instance._careerGame._talentManager.GetTalent(item);
            if (null != talent)
            {
                foreach (var character in talent._heroRequire)
                {
                    if (!require.Contains(character))
                        require.Add(character);
                }
            }
        }

        heroPool.Sort((y, x) => {
            if (y.level != x.level)
                return x.level.CompareTo(y.level);
            else
            {
                CfgChampionNew cfgHeroX = GameManager.Instance._careerGame._championManager.GetChampion((uint)x.id);
                CfgChampionNew cfgHeroY = GameManager.Instance._careerGame._championManager.GetChampion((uint)y.id);
                if (null != cfgHeroX && null != cfgHeroY)
                {
                    if (cfgHeroX._role.Find((n) => (require.Contains(n._role))) != null)
                        return 1;
                    else if (cfgHeroY._role.Find((n) => (require.Contains(n._role))) != null)
                        return -1;
                }
            }

            //对于同熟练度的英雄，A = （英雄ID的个位数 + 自己战队的创立年份的个位数）， B = A的个位数，计算B来 从大到小排序
            int numX = (x.id % 10 + team._data.id % 10) % 10;
            int numY = (y.id % 10 + team._data.id % 10) % 10;
            return numX.CompareTo(numY);
        });

        List<int> avaliable = new List<int>();
        foreach (var hero in heroPool)
        {
            if (!isHeroPicked(hero.id))
            {
                //memberData.hero = hero.id;
                avaliable.Add(hero.id);
                break;
            }
        }

        if (avaliable.Count > 0)
        {
            int baseLevel = memberData.member._role.GetHeroSkillLevel(avaliable[0]);
            for (int i = avaliable.Count - 1; i >= 0; i--)
            {
                if (memberData.member._role.GetHeroSkillLevel(avaliable[i]) < baseLevel)
                {
                    avaliable.RemoveAt(i);
                }
            }

            if (baseLevel <= opHeroLevel && op.hero > 0)
            {
                foreach (var hero in avaliable)
                {
                    CfgChampionNew cfg = GameManager.Instance._careerGame._championManager.GetChampion((uint)hero);
                    if (null != cfg._relationFight && cfg._relationFight.Find((n) => (n._champion == (uint)op.hero)) != null)
                    {
                        memberData.hero = hero;
                        break;
                    }
                }
            }

            if (memberData.hero == 0)
                memberData.hero = avaliable[Utility.Random(GameManager.Instance._random, 0, avaliable.Count)];
        }

        AutoSelectSkill(memberData);

        if (_deltaTime > 0)
            AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Pick, false, 0);
    }

    void AutoSelectSkill(BPData memberData)
    {
        //默认选择最高级技巧
        List<EMTeamMember.MemberSkill> skills = memberData.member._role.GetHeroSkill(memberData.hero);
        if (skills.Count > 0)
        {
            skills.Sort((y, x) => (x.star.CompareTo(y.star)));

            memberData.skill = skills[0].index;

            //根据英雄是物理或魔法选 择技巧类型
            CfgChampionNew cfg = GameManager.Instance._careerGame._championManager.GetChampion((uint)memberData.hero);

            for (int i = 0; i < skills.Count; i++)
            {
                bool find = false;
                CfgCareerTalent cfgTalent = null;
                if(GameManager.Instance._careerGame._talentSkillManager._valuesDic.TryGetValue((uint)skills[i].attack, out cfgTalent))
                {
                    if(cfgTalent._tag == cfg._tag)
                    {
                        find = true;
                        break;
                    }
                }
            }
        }
        else
            memberData.skill = 0;
    }

    public void Show()
    {
        if (!_inited)
        {
            Init();
        }

        gameObject.SetActive(true);
    }

    public void Hide()
    {

        Utility.SetActive(gameObject, false);
    }

    public int TeamBlueIndex
    {
        get;
        set;
    }

    public void BanMemberHero(int hero)
    {
        _banBlue.Add(hero);

        _playerRoundDone = true;
    }

    public void PickMemberHero(int hero)
    {
        if (_currentMemberIndex < 0 || _currentMemberIndex >= _bpDataBlue.Count)
            return;

        _bpDataBlue[_currentMemberIndex].hero = hero;

        //默认选择最高级技巧
        AutoSelectSkill(_bpDataBlue[_currentMemberIndex]);

        _playerRoundDone = true;
    }

    public void SelectMemberHeroSkill(int skill)
    {
        _bpDataBlue[TeamBlueIndex].skill = skill;

        ResetScrollMember();
    }

    public void PlayClickSound()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Click, false, 0);
    }

    public void OnStepButtonClick()
    {
        _deltaTime = 0;
        _hand.transform.parent.gameObject.SetActive(false);
        _step.gameObject.SetActive(false);
    }

    public void OnStartButtonClick()
    {
        if (!_ready)
        {
            _ready = true;

            _cover.SetActive(true);

            EMTeam blueTeam = _match.Team1;
            EMTeam redTeam = _match.Team2;
            for (int i = 0; i < _bpDataBlue.Count; i++)
            {
                EMTeamMember member = GameManager.Instance.GetTeamMember(blueTeam._data.members[i]);
                member.mobaGameUseHero = _bpDataBlue[i].hero;
                member.mobaGameUseHeroSkill = 0;
                member.mobaGameUseHeroSkillIndex = _bpDataBlue[i].skill;
                if (null != member._role)
                    member._role._mobaGameUseHero = member.mobaGameUseHero.ToString();
                if (member.GetSkill(_bpDataBlue[i].skill) != null)
                    member.mobaGameUseHeroSkill = member._role.GetSkill(_bpDataBlue[i].skill).skill;
            }
            for (int i = 0; i < _bpDataRed.Count; i++)
            {
                EMTeamMember member = GameManager.Instance.GetTeamMember(redTeam._data.members[i]);
                member.mobaGameUseHero = _bpDataRed[i].hero;
                member.mobaGameUseHeroSkill = 0;
                member.mobaGameUseHeroSkillIndex = _bpDataRed[i].skill;
                if (null != member._role)
                    member._role._mobaGameUseHero = member.mobaGameUseHero.ToString();
                if (member.GetSkill(_bpDataRed[i].skill) != null)
                    member.mobaGameUseHeroSkill = member._role.GetSkill(_bpDataRed[i].skill).skill;
            }
        }

        (UIManager.Instance.GetUI(UIModelName.CareerStartMatch) as UICareerStartMatch).OnNextClick();
    }

    public void OpenBPDetail()
    {
        if (state == BPState.Finish || (!isAutoBP && (currentMemberIsBlue || currentBanIsBlue)))
            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerBanPickDetail, UIManager.CanvasType.top, this);
    }

    public void OnChangeSkillClick(GameObject item)
    {
        int index = int.Parse(item.name);

        TeamBlueIndex = index;

        ResetScrollMember();

        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
    }

    public void OnExchangeClick(GameObject item)
    {
        int index = int.Parse(item.name);

        _exchangeIndex = index;
        _exchangePanel.gameObject.SetActive(true);

        _exchangePanel.SetParent(item.transform.Find("Exchange"));
        _exchangePanel.anchoredPosition = Vector2.zero;
        _exchangePanel.SetParent(transform);

        UIScrollViewLayoutGroup scroll = _exchangePanel.GetComponentInChildren<UIScrollViewLayoutGroup>();
        scroll.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnExchangeItemUpdate), 5);
        scroll.SelectedIndex = index;

        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
    }

    public void OnExchangeItemClick(GameObject item)
    {
        int sourceIndex = _exchangeIndex;
        int targetIndex = int.Parse(item.name);
        int heroTemp = _bpDataBlue[sourceIndex].hero;
        _bpDataBlue[sourceIndex].hero = _bpDataBlue[targetIndex].hero;
        _bpDataBlue[targetIndex].hero = heroTemp;

        AutoSelectSkill(_bpDataBlue[sourceIndex]);
        AutoSelectSkill(_bpDataBlue[targetIndex]);

        _exchangePanel.gameObject.SetActive(false);
        ResetScrollMember();

        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
    }

    IEnumerator BanPick()
    {
        int[] banList = new int[] { 0, 1, 0, 1, 0, 1 }; //TODO 根据赛制从配置表获取ban序列
        for (int i = 0; i < banList.Length; i++)
        {
            _currentBanIndex = banList[i];
            ResetBanHeroImage();
            _playerRoundDone = false;
            bool isBlueTeam = banList[i] == 0;

            if (isBlueTeam)
            {
                //ResetBanHintData();
                _currentMemberIndex = 0;
                if (!isAutoBP)
                    _suggestion.Show();
            }

            if (!isBlueTeam || isAutoBP)
            {
                _suggestion.Hide();
            }


            _tips.ShowText(isBlueTeam ? "STRINGS.UI.MOBA_BP.BLUEBAN" : "STRINGS.UI.MOBA_BP.REDBAN");

            ShowTimer(isBlueTeam, _bpRoundTime.ToString());

            for (int j = 0; j < _bpRoundTime; j++)
            {
                if (isBlueTeam && !isAutoBP) //手动时 阻塞协程直到玩家 切回自动 或 完成选择
                {
                    while (!isAutoBP && !_playerRoundDone)
                    {
                        yield return null;
                    }

                    if (_playerRoundDone)
                    {
                        break;
                    }
                }

                float time = 0;
                while (time < _deltaTime)
                {
                    yield return null;
                    time += Time.deltaTime;
                }

                ShowTimer(isBlueTeam, (_bpRoundTime - j - 1).ToString());

                //决定自动Ban类型
                if (j == _bpRoundTime - 1)
                {
                    if (!_customAuto.isOn || !isBlueTeam)
                        AutoSelectBan_OpHero(isBlueTeam);
                    else
                        AutoSelectBan_BanList(isBlueTeam);
                }
            }
        }
        ResetBanHeroImage();

        int[] pickList = new int[] { 0, 10, 11, 1, 2, 12, 13, 3, 4, 14 }; //TODO 根据赛制从配置表获取ban序列

        for (int i = 0; i < pickList.Length; i++)
        {
            _currentMemberIndex = pickList[i];
            bool isBlueTeam = pickList[i] / 10 == 0;

            if (isBlueTeam && !isAutoBP)
                _suggestion.Show();

            if (!isBlueTeam || isAutoBP)
            {
                _suggestion.Hide();
            }
            ResetScrollMember();
            _playerRoundDone = false;
            _tips.ShowText(string.Format(Language.Instance.GetText(isBlueTeam ? "STRINGS.UI.MOBA_BP.BLUEPICK_0S" : "STRINGS.UI.MOBA_BP.REDPICK_0S"), Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + Enum.GetNames(typeof(EMGamePositionMoba))[currentMemberIndex].ToUpper())));

            ShowTimer(isBlueTeam, _bpRoundTime.ToString());
            for (int j = 0; j < _bpRoundTime; j++)
            {
                if (isBlueTeam && !isAutoBP) //手动时 阻塞协程直到玩家 切回自动 或 完成选择
                {
                    while (!isAutoBP && !_playerRoundDone)
                    {
                        yield return null;
                    }

                    if (_playerRoundDone)
                    {
                        break;
                    }
                }

                float time = 0;
                while (time < _deltaTime)
                {
                    yield return null;
                    time += Time.deltaTime;
                }
                ShowTimer(isBlueTeam, (_bpRoundTime - j - 1).ToString());

                //决定自动Pick类型
                if (j == _bpRoundTime - 1)
                {
                    if (!_customAuto.isOn || !isBlueTeam)
                        AutoSelectPick_SelfHero(isBlueTeam ? _bpDataBlue[currentMemberIndex] : _bpDataRed[currentMemberIndex]);
                    else
                        AutoSelectPick_PickList(isBlueTeam ? _bpDataBlue[currentMemberIndex] : _bpDataRed[currentMemberIndex], currentMemberIndex);
                }
            }
        }

        TeamBlueIndex = 0;
        ResetScrollMember();
        //_stepBtn.GetComponentInChildren<Text>().ShowText("STRINGS.UI.MOBA_BP.STARTMATCH");
        _hand.transform.parent.gameObject.SetActive(false);
        _step.gameObject.SetActive(false);
        _start.gameObject.SetActive(true);
        _deltaTime = 1;

        _timerBlue.SetActive(false);
        _timerRed.SetActive(false);
        _tips.ShowText("STRINGS.UI.MOBA_BP.BPEND_TIP");

        yield break;
    }

    void Update()
    {
        if (UIManager.Instance._UIListTop.Count > 0)
        {
            if (UIManager.Instance._UIListTop[UIManager.Instance._UIListTop.Count - 1] != this.transform.parent.GetComponent<UIBase>())
            {
                return;
            }
        }

        if (Input.GetKeyDown(KeyCode.Return) && _step.gameObject.activeSelf)
        {
            OnStepButtonClick();
        }
        else if (Input.GetKeyDown(KeyCode.Return) && _start.gameObject.activeSelf)
        {
            OnStartButtonClick();
        }
        else if (Input.GetKeyDown(KeyCode.A) && _switchCollocation.gameObject.activeSelf)
        {
            OnCollocationClick();
        }
        else if (Input.GetKeyDown(KeyCode.A) && _switchHeroSelect.gameObject.activeSelf)
        {
            OnHeroSelectClick();
        }
        else if (Input.GetKeyDown(KeyCode.Space) && _detail.gameObject.activeSelf)
        {
            OpenBPDetail();
        }
    }
}
