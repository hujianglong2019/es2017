using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIHeroBanPick : UIBase
{
    private static UIHeroBanPick _instance;
    public static UIHeroBanPick BPManagerInstance
    {
        get
        {
            if(null == _instance)
            {
                _instance = UIManager.Instance.GetUI(UIModelName.BanPicksiMulation, UIManager.CanvasType.normal) as UIHeroBanPick;
            }
            return _instance;
        }
    }

    public class BPData
    {
        public EMTeamMember member;
        public int hero;
        public int skill;
        public int banLevel;
    }

    public class BanHintData
    {
        public int index;
        public int maxHeroLevel;
        public int maxHeroCount;
        public float heroSkillCost;
    }

    public enum BPState
    {
        Ban,
        Pick,
        Finish,
    }

    public int _bpRoundTime = 3;

    public UIClubIcon _teamIconBlue, _teamIconRed;
    public UIHeroBanPickMember _playerMember, _AIMember;
    public UIHeroMemberScroll _playerHeroDetail, _AIHeroDetail;
    public UIContentResize _playMemberScrollContent, _AIMemberScrollContent;
    public Text _textBlue, _textRed;
    public Image _bgBlue, _bgRed;
    public Text _timeText, _tips;
    public List<HeroIcon> _banHeroBlue, _banHeroRed;

    public Button _handBtn, _autoBtn, _customBtn, _stepBtn, _detailBtn;

    public UIHeroBanPickDialog _dialog;

    private EMMatch _match;

    public List<int> _banBlue { get; private set; }
    public List<int> _banRed { get; private set; }
    [HideInInspector]
    public List<BPData> _bpDataBlue, _bpDataRed;

    private List<UIHeroBanPickMember> _playerScrollMembers, _AIScrollMembers;
    private bool _ready;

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

        set
        {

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
        if(blueTeam)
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

    public bool isAutoBP { get { return (!_customBtn.interactable && _autoBtn.interactable) || (_customBtn.interactable && !_autoBtn.interactable) || !_stepBtn.interactable; } } //是否处于自动BP中 true 自动BP中 false 手动BP中

    public int[] teamID
    {
        get
        {
            return new int[] { _match.Team1Id, _match.Team2Id };
        }
    }

    public int BanCount;

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _deltaTime = 1;
        _stepBtn.GetComponentInChildren<Text>().ShowText("STRINGS.UI.MOBA_BP.PASS");
        _handBtn.gameObject.SetActive(true);
        _autoBtn.gameObject.SetActive(true);
        _customBtn.gameObject.SetActive(true);
        _handBtn.enabled = _autoBtn.enabled = _customBtn.enabled = true;
        _detailBtn.interactable = false;
        _dialog.Hide(true);

        _match = argument[0] as EMMatch;

        _ready = false;

        _teamIconBlue.ShowIcon(_match.Team1.GetClub());
        _teamIconRed.ShowIcon(_match.Team2.GetClub());

        InitialBPData(_match);
        InitialMemberScroll();
        ResetBanHeroImage();

        if (GameManager.Instance._gameMode == GameMode.Club)
        {
            if (GameManager.Instance._game._bpStep == BPStepType.FullAuto)
            {
                OnAutoButtonClick();
            }
            else if (GameManager.Instance._game._bpStep == BPStepType.CustomAuto)
            {
                OnCustomAutoButtonClick();
            }
            else
            {
                OnHandButtonClick();
            }
        }
        else
        {
            OnHandButtonClick();
        }

        BanCount = 3;
        //if (LuaManager.Instance._champions.Count >= 50)
        //    BanCount = 5;

        //if (LuaManager.Instance._champions.Count>=50)
        //    StartCoroutine("BanPick_B5");
        //else
            StartCoroutine("BanPick");
    }

    void InitialBPData(EMMatch match)
    {
        _banBlue = new List<int>();
        _banRed = new List<int>();

        _bpDataBlue = new List<BPData>();
        _bpDataRed = new List<BPData>();

        EMTeam team1 = match.Team1;
        EMTeam team2 = match.Team2;

        List<BanHintData> banHintData = new List<BanHintData>();
        for (int i = 0; i < 5; i ++)
        {
            BPData dataBlue = new BPData();
            dataBlue.member = GameManager.Instance.GetTeamMember(team1._data.members[i]);
            _bpDataBlue.Add(dataBlue);
            BPData dataRed = new BPData();
            dataRed.member = GameManager.Instance.GetTeamMember(team2._data.members[i]);
            _bpDataRed.Add(dataRed);
        }
    }

    void ResetBanHintData()
    {
        List<BanHintData> banHintData = new List<BanHintData>();
        for (int i = 0; i < 5; i++)
        {
            BanHintData data = new BanHintData();
            data.index = i;
            List<EMTeamMember.MemberSkillData> heroPool = _bpDataRed[i].member.HeroPool(SkillHideType.Random, _match._matchId * 100000 + _match.Team2Id * 10 + i);
            for(int j = heroPool.Count - 1; j >= 0; j --)
            {
                if (isHeroPicked(heroPool[j].id))
                    heroPool.RemoveAt(j);
            }
            if (heroPool.Count > 0)
            {
                heroPool.Sort((y, x) => (x.level.CompareTo(y.level)));
                data.maxHeroLevel = heroPool[0].level;
                for (int j = 0; j < heroPool.Count; j++)
                {
                    if (heroPool[j].level == data.maxHeroLevel)
                        data.maxHeroCount++;
                }
                data.heroSkillCost = _bpDataRed[i].member.MemberSkillCost;
            }
            banHintData.Add(data);
        }
        banHintData.Sort((y, x) =>
        {
            if (x.maxHeroLevel != y.maxHeroLevel)
                return x.maxHeroLevel.CompareTo(y.maxHeroLevel);
            else if (x.maxHeroCount != y.maxHeroCount)
                return x.maxHeroCount.CompareTo(y.maxHeroCount);
            else
                return x.heroSkillCost.CompareTo(y.heroSkillCost);
        });
        for (int i = 0; i < 3; i++)
        {
            _bpDataBlue[banHintData[i].index].banLevel = 1;
        }
        ResetScrollMember();
    }

    void InitialMemberScroll()
    {
        _blueScrollSelect = _redScrollSelect = -1;
        if (_playerScrollMembers == null)
        {
            _playerScrollMembers = new List<UIHeroBanPickMember>();
            for (int i = 0; i < _bpDataBlue.Count; i++)
            {
                UIHeroBanPickMember scrollMember = Instantiate(_playerMember);
                scrollMember._blueTeam = true;
                scrollMember.transform.SetParent(_playMemberScrollContent.transform);
                scrollMember.transform.localScale = Vector3.one;
                scrollMember.transform.localPosition = Vector3.zero;
                scrollMember.Show(_bpDataBlue[i], i);
                _playerScrollMembers.Add(scrollMember);
            }
            Utility.SetActive(_playerMember.gameObject, false);
            _playMemberScrollContent.Init();
        }

        if (null == _AIScrollMembers)
        {
            _AIScrollMembers = new List<UIHeroBanPickMember>();
            for (int i = 0; i < _bpDataRed.Count; i++)
            {
                UIHeroBanPickMember scrollMember = Instantiate(_AIMember);
                scrollMember._blueTeam = false;
                scrollMember.transform.SetParent(_AIMemberScrollContent.transform);
                scrollMember.transform.localScale = Vector3.one;
                scrollMember.transform.localPosition = Vector3.zero;
                scrollMember.Show(_bpDataRed[i],i);
                _AIScrollMembers.Add(scrollMember);
            }
            Utility.SetActive(_AIMember.gameObject, false);
            _AIMemberScrollContent.Init();
        }
    }

    public void OnClickBan()
    {
        _currentMemberIndex++;
        _currentMemberIndex = _currentMemberIndex % 5;
        _dialog.Show(_playerScrollMembers[currentMemberIndex]);
        ResetScrollMember();
    }

    IEnumerator BanPick()
    {
        int[] banList = new int[] { 0, 1, 0, 1, 0, 1 }; //TODO 根据赛制从配置表获取ban序列
        //Ban
        _textBlue.text = _textRed.text = "Ban";
        state = BPState.Ban;
        for (int i = 0; i < banList.Length; i++)
        {
            _currentBanIndex = banList[i];
            ResetBanHeroImage();
            _playerRoundDone = false;
            bool isBlueTeam = banList[i] == 0;

            if (isBlueTeam)
            {
                ResetBanHintData();
                _currentMemberIndex = 0;
                if(!isAutoBP)
                    _dialog.Show(_playerScrollMembers[currentMemberIndex]);
                ResetScrollMember();
            }

            if (!isBlueTeam || isAutoBP)
            {
                if(_dialog.gameObject.activeSelf)
                    _dialog.Hide(false);
                else
                    _dialog.Hide(true);
                ResetScrollMember();
            }


            _tips.ShowText(isBlueTeam ? "STRINGS.UI.MOBA_BP.BLUEBAN" : "STRINGS.UI.MOBA_BP.REDBAN");
            ResetTeamTextBg(isBlueTeam);

               
            _timeText.text = _bpRoundTime.ToString();
            for (int j = 0; j < _bpRoundTime; j++)
            {
                if (isBlueTeam && !isAutoBP) //手动时 阻塞协程直到玩家 切回自动 或 完成选择
                {
                    while(!isAutoBP && !_playerRoundDone)
                    {
                        yield return null;
                    }

                    if(_playerRoundDone)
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
                _timeText.text = (_bpRoundTime - j - 1).ToString();

                //决定自动Ban类型
                if (j == _bpRoundTime - 1)
                {
                    if (_customBtn.interactable || !isBlueTeam)
                        AutoSelectBan_OpHero(isBlueTeam);
                    else
                        AutoSelectBan_BanList(isBlueTeam);
                }
            }
        }
        ResetBanHeroImage();

        int[] pickList = new int[] { 0, 10, 11, 1, 2, 12, 13, 3, 4, 14 }; //TODO 根据赛制从配置表获取ban序列
                                                                          //Pick
        state = BPState.Pick;
        _textBlue.text = _textRed.text = "Pick";
        for (int i = 0; i < pickList.Length; i++)
        {
            _currentMemberIndex = pickList[i];
            bool isBlueTeam = pickList[i] / 10 == 0;

            if(isBlueTeam && !isAutoBP)
                _dialog.Show(_playerScrollMembers[currentMemberIndex]);

            if (!isBlueTeam || isAutoBP)
            {
                _dialog.Hide(false);
            }
            ResetScrollMember();
            _playerRoundDone = false;
            _tips.ShowText(string.Format(Language.Instance.GetText(isBlueTeam ? "STRINGS.UI.MOBA_BP.BLUEPICK_0S" : "STRINGS.UI.MOBA_BP.REDPICK_0S"), Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + Enum.GetNames(typeof(EMGamePositionMoba))[currentMemberIndex].ToUpper())));
            ResetTeamTextBg(isBlueTeam);
            _timeText.text = _bpRoundTime.ToString();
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
                _timeText.text = (_bpRoundTime - j - 1).ToString();

                //决定自动Pick类型
                if (j == _bpRoundTime - 1)
                {
                    if (_customBtn.interactable || !isBlueTeam)
                        AutoSelectPick_SelfHero(isBlueTeam ? _bpDataBlue[currentMemberIndex] : _bpDataRed[currentMemberIndex]);
                    else
                        AutoSelectPick_PickList(isBlueTeam ? _bpDataBlue[currentMemberIndex] : _bpDataRed[currentMemberIndex], currentMemberIndex);
                }
            }
        }
        ResetScrollMember();
        _stepBtn.GetComponentInChildren<Text>().ShowText("STRINGS.UI.MOBA_BP.STARTMATCH");
        _handBtn.gameObject.SetActive(false);
        _autoBtn.gameObject.SetActive(false);
        _customBtn.gameObject.SetActive(false);
        _stepBtn.interactable = true;
        _ready = true;
        _deltaTime = 1;
        yield break;
    }

    IEnumerator BanPick_B5()
    {
        int[] banList = new int[] { 0, 1, 0, 1, 0, 1 }; //TODO 根据赛制从配置表获取ban序列
                                                        //Ban
        state = BPState.Ban;
        _textBlue.text = _textRed.text = "Ban";
        for (int i = 0; i < banList.Length; i++)
        {
            _currentBanIndex = banList[i];
            ResetBanHeroImage();
            _playerRoundDone = false;
            bool isBlueTeam = banList[i] == 0;

            if (isBlueTeam)
            {
                ResetBanHintData();
                _currentMemberIndex = 0;
                if(!isAutoBP)
                    _dialog.Show(_playerScrollMembers[currentMemberIndex]);
                ResetScrollMember();
            }

            if (!isBlueTeam || isAutoBP)
            {
                if (_dialog.gameObject.activeSelf)
                    _dialog.Hide(false);
                else
                    _dialog.Hide(true);
                ResetScrollMember();
            }


            _tips.ShowText(isBlueTeam ? "STRINGS.UI.MOBA_BP.BLUEBAN" : "STRINGS.UI.MOBA_BP.REDBAN");
            ResetTeamTextBg(isBlueTeam);


            _timeText.text = _bpRoundTime.ToString();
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
                _timeText.text = (_bpRoundTime - j - 1).ToString();

                //决定自动Ban类型
                if (j == _bpRoundTime - 1)
                {
                    if (_customBtn.interactable || !isBlueTeam)
                        AutoSelectBan_OpHero(isBlueTeam);
                    else
                        AutoSelectBan_BanList(isBlueTeam);
                }
            }
        }
        ResetBanHeroImage();

        int[] pickList = new int[] { 0, 10, 11, 1, 2, 12 }; //TODO 根据赛制从配置表获取ban序列
                                                            //Pick
        state = BPState.Pick;
        _textBlue.text = _textRed.text = "Pick";
        for (int i = 0; i < pickList.Length; i++)
        {
            _currentMemberIndex = pickList[i];
            bool isBlueTeam = pickList[i] / 10 == 0;
            if (isBlueTeam && !isAutoBP)
                _dialog.Show(_playerScrollMembers[currentMemberIndex]);
            if (!isBlueTeam || isAutoBP)
            {
                _dialog.Hide(false);
            }
            ResetScrollMember();
            _playerRoundDone = false;
            _tips.ShowText(string.Format(Language.Instance.GetText(isBlueTeam ? "STRINGS.UI.MOBA_BP.BLUEPICK_0S" : "STRINGS.UI.MOBA_BP.REDPICK_0S"), Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + Enum.GetNames(typeof(EMGamePositionMoba))[currentMemberIndex].ToUpper())));
            ResetTeamTextBg(isBlueTeam);
            _timeText.text = _bpRoundTime.ToString();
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
                _timeText.text = (_bpRoundTime - j - 1).ToString();

                //决定自动Pick类型
                if (j == _bpRoundTime - 1)
                {
                    if (_customBtn.interactable || !isBlueTeam)
                        AutoSelectPick_SelfHero(isBlueTeam ? _bpDataBlue[currentMemberIndex] : _bpDataRed[currentMemberIndex]);
                    else
                        AutoSelectPick_PickList(isBlueTeam ? _bpDataBlue[currentMemberIndex] : _bpDataRed[currentMemberIndex], currentMemberIndex);
                }
            }
        }
        ResetScrollMember();


        banList = new int[] { 1, 0, 1, 0};  
        _textBlue.text = _textRed.text = "Ban";
        state = BPState.Ban;
        for (int i = 0; i < banList.Length; i++)
        {
            _currentBanIndex = banList[i];
            ResetBanHeroImage();
            _playerRoundDone = false;
            bool isBlueTeam = banList[i] == 0;

            if (isBlueTeam)
            {
                ResetBanHintData();
                _currentMemberIndex = 0;
                if(!isAutoBP)
                    _dialog.Show(_playerScrollMembers[currentMemberIndex]);
                ResetScrollMember();
            }

            if (!isBlueTeam || isAutoBP)
            {
                if (_dialog.gameObject.activeSelf)
                    _dialog.Hide(false);
                else
                    _dialog.Hide(true);
                ResetScrollMember();
            }


            _tips.ShowText(isBlueTeam ? "STRINGS.UI.MOBA_BP.BLUEBAN" : "STRINGS.UI.MOBA_BP.REDBAN");
            ResetTeamTextBg(isBlueTeam);


            _timeText.text = _bpRoundTime.ToString();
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
                _timeText.text = (_bpRoundTime - j - 1).ToString();

                //决定自动Ban类型
                if (j == _bpRoundTime - 1)
                {
                    if (_customBtn.interactable || !isBlueTeam)
                        AutoSelectBan_OpHero(isBlueTeam);
                    else
                        AutoSelectBan_BanList(isBlueTeam);
                }
            }
        }
        ResetBanHeroImage();



        pickList = new int[] { 13, 3, 14, 4 };
        state = BPState.Pick;
        _textBlue.text = _textRed.text = "Pick";
        for (int i = 0; i < pickList.Length; i++)
        {
            _currentMemberIndex = pickList[i];
            bool isBlueTeam = pickList[i] / 10 == 0;
            if (isBlueTeam && !isAutoBP)
                _dialog.Show(_playerScrollMembers[currentMemberIndex]);
            if (!isBlueTeam || isAutoBP)
            {
                _dialog.Hide(false);
            }
            ResetScrollMember();
            _playerRoundDone = false;
            _tips.ShowText(string.Format(Language.Instance.GetText(isBlueTeam ? "STRINGS.UI.MOBA_BP.BLUEPICK_0S" : "STRINGS.UI.MOBA_BP.REDPICK_0S"), Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + Enum.GetNames(typeof(EMGamePositionMoba))[currentMemberIndex].ToUpper())));
            ResetTeamTextBg(isBlueTeam);
            _timeText.text = _bpRoundTime.ToString();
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
                _timeText.text = (_bpRoundTime - j - 1).ToString();

                //决定自动Pick类型
                if (j == _bpRoundTime - 1)
                {
                    if (_customBtn.interactable || !isBlueTeam)
                        AutoSelectPick_SelfHero(isBlueTeam ? _bpDataBlue[currentMemberIndex] : _bpDataRed[currentMemberIndex]);
                    else
                        AutoSelectPick_PickList(isBlueTeam ? _bpDataBlue[currentMemberIndex] : _bpDataRed[currentMemberIndex], currentMemberIndex);
                }
            }
        }
        ResetScrollMember();

        _stepBtn.GetComponentInChildren<Text>().ShowText("STRINGS.UI.MOBA_BP.STARTMATCH");
        _handBtn.gameObject.SetActive(false);
        _autoBtn.gameObject.SetActive(false);
        _customBtn.gameObject.SetActive(false);
        _stepBtn.interactable = true;
        _ready = true;
        _deltaTime = 1;
        yield break;
    }

    void ResetTeamTextBg(bool isBlueTeam)
    {
        if (isBlueTeam) //Team Blue's Round
        {
            _textBlue.color = new Color(_textBlue.color.r, _textBlue.color.g, _textBlue.color.b, 1);
            _textRed.color = new Color(_textRed.color.r, _textRed.color.g, _textRed.color.b, 0.3f);
            _bgBlue.color = new Color(_bgBlue.color.r, _bgBlue.color.g, _bgBlue.color.b, 1);
            _bgRed.color = new Color(_bgRed.color.r, _bgRed.color.g, _bgRed.color.b, 0.3f);
        }
        else //Team Red's Round
        {
            _textBlue.color = new Color(_textBlue.color.r, _textBlue.color.g, _textBlue.color.b, 0.3f);
            _textRed.color = new Color(_textRed.color.r, _textRed.color.g, _textRed.color.b, 1);
            _bgBlue.color = new Color(_bgBlue.color.r, _bgBlue.color.g, _bgBlue.color.b, 0.3f);
            _bgRed.color = new Color(_bgRed.color.r, _bgRed.color.g, _bgRed.color.b, 1);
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
                _banHeroBlue[i].Show(_banBlue[i]);
                Utility.SetActive(_banHeroBlue[i].transform.Find("select").gameObject, false);
                _banHeroBlue[i].GetComponent<Button>().interactable = false;
            }
            else if(state == BPState.Ban)
            {
                Utility.SetActive(_banHeroBlue[i].Icon.gameObject, false);
                Utility.SetActive(_banHeroBlue[i].transform.Find("select").gameObject, i == _banBlue.Count && _currentBanIndex == 0);
                _banHeroBlue[i].GetComponent<Button>().interactable = true;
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
                _banHeroRed[i].Show(_banRed[i]);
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

    public void ResetScrollMember()
    {
        for(int i = 0; i < 5; i ++)
        {
            _playerScrollMembers[i].Show(_bpDataBlue[i],i);
            _AIScrollMembers[i].Show(_bpDataRed[i],i);
        }

        _dialog.Refresh();

        BPState s = state;
        if (s == BPState.Finish)
            _detailBtn.interactable = true;
        else if (BPManagerInstance.isAutoBP)
            _detailBtn.interactable = false;
        else if (s == BPState.Ban && currentBanIsBlue)
            _detailBtn.interactable = true;
        else if (s == BPState.Pick && currentMemberIsBlue)
            _detailBtn.interactable = true;
        else
            _detailBtn.interactable = false;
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
                if(!isHeroPicked(item))
                {
                    (isBlueTeam ? _banBlue : _banRed).Add(item);
                    return;
                }
            }
        }

        AutoSelectBan_OpHero(isBlueTeam);
    }

    //基于对手英雄熟练度来执行Ban操作
    void AutoSelectBan_OpHero(bool isBlueTeam)
    {
        List<int> targetList = isBlueTeam ? _banBlue : _banRed;
        List<BPData> opData = isBlueTeam ? _bpDataRed : _bpDataBlue;
        EMTeam team = isBlueTeam ? _match.Team1 : _match.Team2; 
        
        List<EMTeamMember.MemberSkillData> heroPool = new List<EMTeamMember.MemberSkillData>();
        for (int i = 0; i < opData.Count; i ++)
        {
            foreach (var hero in opData[i].member.HeroPool(SkillHideType.Random, _match._matchId * 100000 + _match.Team2Id * 10 + i))
            {
                if(null == (heroPool.Find((h)=>(h.id == hero.id && h.level == hero.level))))
                {
                    heroPool.Add(hero);
                }
            }
        }
        heroPool.Sort((y, x) => {
            if(y.level != x.level)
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
            if(!_banBlue.Contains(heroPool[i].id) && !_banRed.Contains(heroPool[i].id))
            {
                targetList.Add(heroPool[i].id);
                break;
            }
        }
    }

    //基于战队定义的Pick列表来执行Pick操作
    void AutoSelectPick_PickList(BPData memberData, int index)
    {
        List<int> pickList = isMemberBlueTeam(memberData) ? _match.Team1._data.GetPosHerosPick(index) : _match.Team2._data.GetPosHerosPick(index);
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

        List<EMTeamMember.MemberSkillData> heroPool = memberData.member.HeroPool();

        //英雄位置锁定检查
        for (int i = heroPool.Count - 1; i >= 0; i--)
        {
            LuaManager.CfgChampions cfg = LuaManager.Instance._cfgGetHeroData(heroPool[i].id);
            if(cfg.IsPositionLimited)
            {
                if(!cfg.positionLimit.Contains(index))
                {
                    heroPool.RemoveAt(i);
                }
            }
        }

        //全部被锁定时无视锁定
        if(heroPool.Count == 0)
        {
            heroPool = memberData.member.HeroPool();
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
            int baseLevel = memberData.member.GetHeroSkillLevel(avaliable[0]);
            for (int i = avaliable.Count - 1; i >= 0; i--)
            {
                if (memberData.member.GetHeroSkillLevel(avaliable[i]) < baseLevel)
                {
                    avaliable.RemoveAt(i);
                }
            }

            if(baseLevel <= opHeroLevel && op.hero > 0)
            {
                foreach (var hero in avaliable)
                {
                    LuaManager.CfgChampions cfg = LuaManager.Instance._cfgGetHeroData(hero);
                    if(null != cfg.restraintChampions && new List<int>(cfg.restraintChampions).Contains(op.hero))
                    {
                        memberData.hero = hero;
                        break;
                    }
                }
            }
            
            if(memberData.hero == 0)
                memberData.hero = avaliable[Utility.Random(GameManager.Instance._random, 0, avaliable.Count)];
        }

        AutoSelectSkill(memberData);
    }

    public void AutoSelectSkill(BPData memberData)
    {
        //默认选择最高级技巧
        List<EMTeamMember.MemberSkill> skills = memberData.member.GetHeroSkill(memberData.hero);
        if (skills.Count > 0)
        {
            skills.Sort((y, x) => (x.star.CompareTo(y.star)));
            memberData.skill = skills[0].index;
        }
        else
            memberData.skill = 0;
    }

    void StartGame()
    {
        EMTeam blueTeam = _match.Team1;
        EMTeam redTeam = _match.Team2;
        for (int i = 0; i < _bpDataBlue.Count; i++)
        {
            EMTeamMember member = GameManager.Instance.GetTeamMember(blueTeam._data.members[i]);
            member.mobaGameUseHero = _bpDataBlue[i].hero;
            member.mobaGameUseHeroSkill = 0;
            member.mobaGameUseHeroSkillIndex = _bpDataBlue[i].skill;
            if (member.GetSkill(_bpDataBlue[i].skill) != null)
                member.mobaGameUseHeroSkill = member.GetSkill(_bpDataBlue[i].skill).skill;
        }
        for (int i = 0; i < _bpDataRed.Count; i++)
        {
            EMTeamMember member = GameManager.Instance.GetTeamMember(redTeam._data.members[i]);
            member.mobaGameUseHero = _bpDataRed[i].hero;
            member.mobaGameUseHeroSkill = 0;
            member.mobaGameUseHeroSkillIndex = _bpDataRed[i].skill;
            if (member.GetSkill(_bpDataRed[i].skill) != null)
                member.mobaGameUseHeroSkill = member.GetSkill(_bpDataRed[i].skill).skill;
        }
        UIManager.Instance.GetUI(UIModelName.PerGame, UIManager.CanvasType.normal).GetComponent<UIPerGame>().StartTrueGame();
    }

    public void OnHandButtonClick()
    {
        if(GameManager.Instance._gameMode == GameMode.Club)
            GameManager.Instance._game._bpStep = BPStepType.Hand;
        _handBtn.interactable = false;
        _autoBtn.interactable = _customBtn.interactable = true;
        ResetScrollMember();
    }

    public void OnAutoButtonClick()
    {
        if (GameManager.Instance._gameMode == GameMode.Club)
            GameManager.Instance._game._bpStep = BPStepType.FullAuto;
        _autoBtn.interactable = false;
        _handBtn.interactable = _customBtn.interactable = true;
        ResetScrollMember();
    }

    public void OnCustomAutoButtonClick()
    {
        if (GameManager.Instance._gameMode == GameMode.Club)
            GameManager.Instance._game._bpStep = BPStepType.CustomAuto;
        _customBtn.interactable = false;
        _autoBtn.interactable = _handBtn.interactable = true;
        ResetScrollMember();
    }

    public void OnStepButtonClick()
    {
        if (!_ready)
        {
            _deltaTime = 0;
            //_handBtn.interactable = true;
            //_autoBtn.interactable = true;
            //_customBtn.interactable = true;
            _handBtn.enabled = false;
            _autoBtn.enabled = false;
            _customBtn.enabled = false;
            _stepBtn.interactable = false;
        }
        else
        {
            StartGame();
        }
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

    public void SelectMemberHeroSkill(BPData memberData, int skill)
    {
        memberData.skill = skill;

        ResetScrollMember();
    }

    public void ShowMemberHeroDetail(bool blueTeam, EMTeamMember member, int hero)
    {
        //if (blueTeam)
        //    _playerHeroDetail.Show(member, hero);
        //else
        //    _AIHeroDetail.Show(member, hero);
    }

    public void OpenBPDetail()
    {
        if(state == BPState.Finish || (!isAutoBP && (currentMemberIsBlue || currentBanIsBlue)))
            UIManager.Instance.Command(UIOperation.Show, UIModelName.BPDetial, UIManager.CanvasType.top, _match);
    }

    public void OpenRestraint()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.HeroSkillRestraint, UIManager.CanvasType.top);
    }
}