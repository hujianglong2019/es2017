using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using XL.Game.Language;
using Photon.Pun;
using Photon.Realtime;
using Hashtable = ExitGames.Client.Photon.Hashtable;

public class UIMobaSimBattle : MonoBehaviour
{
    public Text _choiceDialog, _showDialog;

    public GameObject _choicePanel, _beginPanel, _battlePanel, _escapeFailPanel, _escapeSuccessPanel, _AIGiveupPanel;

    public Button _btnChoiceYes, _btnChoiceNo, _btnBack, _btnEscapeFail, _btnEscapeSuccess, _btnAIGiveup;

    public Button _btnQuickFinish, _btnStep;

    public List<UIMobaSimBattleOptionItem> _optionItems;

    public List<UIMobaSimBattleHero> _joinedChampions, _selfChampions, _opChampions;
    public List<UIMobaSimBattleItem> _selfBattleItems, _opBattleItems;

    public UIMobaSimBattleHeroDetail _detailPanel;
    public UIMobaSimBattleBuffDetail _buffDetailPanel;

    public ScrollRect _logScrollRect;
    public TextMeshProUGUI _logger;

    public UIMobaSimBattleOptionViewer _optionViewer;

    public GameObject _vsGameObject;
    public Text _vsTitle;

    public bool _stepByStep;

    private string _logText;

    public MobaCoreGame _game
    {
        private set;
        get;
    }
    public MobaEvent _mobaEvent
    {
        private set;
        get;
    }

    public float _escapeChance
    {
        private set;
        get;
    }
    public string _escapeChanceDetail
    {
        private set;
        get;
    }

    protected bool _isFightAndEscape;
    [HideInInspector]
    public int _fightAndEscapeRounds;

    [HideInInspector]
    public int _selfOptionIndex, _opOptionIndex;

    public List<MobaCorePlayer> _attackers
    {
        get
        {
            if (IsPlayerAttack)
                return _selfPlayers;
            else
                return _opPlayers;
        }
    }

    public List<MobaCorePlayer> _defenders
    {
        get
        {
            if (!IsPlayerAttack)
                return _selfPlayers;
            else
                return _opPlayers;
        }
    }

    public List<MobaCorePlayer> _selfPlayers, _opPlayers;
    protected bool _quickFinish;
    protected bool _stepFinish;
    private bool IsPlayerAttakAndEscape;

    public bool IsPlayerAttack
    {
        get
        {
            return _mobaEvent._team == _game._myTeamIndex;
        }
    }

    bool _battleEnd;
    bool IsBattleEnd
    {
        get
        {
            if (_battleEnd)
                return true;

            bool selfDefeat = true;
            foreach (var player in _selfPlayers)
            {
                if(!player.IsDead())
                {
                    selfDefeat = false;
                    break;
                }
            }

            bool opDefeat = true;
            foreach (var player in _opPlayers)
            {
                if (!player.IsDead())
                {
                    opDefeat = false;
                    break;
                }
            }

            return selfDefeat || opDefeat;
        }
    }

    private System.Random _random;

    void Awake()
    {
        _btnChoiceYes.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickChoiceYes);
        _btnChoiceNo.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickChoiceNo);
        _btnBack.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickBack);
        _btnQuickFinish.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickQuickFinish);
        _btnStep.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickStep);
        _btnEscapeFail.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Attack);
        _btnEscapeSuccess.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, Escape);
        _btnAIGiveup.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickBack);

        Utility.SetActive(_btnStep.gameObject, false);

#if UNITY_EDITOR
        Utility.SetActive(_btnStep.gameObject, true);
#endif
    }

    void Update()
    {
        if (_battlePanel.activeSelf)
        {
            if (_logger.transform.parent.transform.GetComponent<RectTransform>().sizeDelta.y != _logger.transform.GetComponent<RectTransform>().sizeDelta.y)
            {
                _logger.transform.parent.transform.GetComponent<RectTransform>().sizeDelta = new Vector2(_logger.transform.parent.transform.GetComponent<RectTransform>().sizeDelta.x, _logger.transform.GetComponent<RectTransform>().sizeDelta.y);
                _logScrollRect.verticalNormalizedPosition = 0f;
            }
        }
    }

    void ClearLogger()
    {
        _logText = "";
        UpdateLogger("");
    }

    void UpdateLogger(string text)
    {
        if(!string.IsNullOrEmpty(text))
            _logText += "\n" + text;
        _logger.text = _logText;
        float y = _logger.GetComponent<RectTransform>().sizeDelta.y;
        _logger.transform.parent.GetComponent<RectTransform>().sizeDelta = new Vector2(_logger.transform.parent.GetComponent<RectTransform>().sizeDelta.x, y);
        _logScrollRect.verticalNormalizedPosition = 0f;
    }

    void ShowVSTitle(string title)
    {
        if(string.IsNullOrEmpty(title))
        {
            Utility.SetActive(_vsGameObject, true);
            _vsTitle.text = "";
        }
        else
        {
            Utility.SetActive(_vsGameObject, false);
            _vsTitle.text = title;
        }
    }

    void OnClickChoiceYes()
    {
        MobaGame.Instance.EventController.AddEventChoice(0);

        MobaGame.Instance._bPlay = true;

        gameObject.SetActive(false);

        MobaUIController.Instance.gameObject.SetActive(true);
    }

    void OnClickChoiceNo()
    {
        MobaGame.Instance.EventController.AddEventChoice(1);

        OnClickBack();
    }

    public void OnClickAttack()
    {
        _mobaEvent.SetTeamChoosed(0);

        //边打边退直接撤退
        if (_isFightAndEscape && _fightAndEscapeRounds == 0)
        {
            _battleEnd = true;
            if (MobaGame.Instance._tickNoWaitTime)
                OnClickBack();
            else
                Utility.SetActive(_escapeSuccessPanel, true);
            return;
        }

        //玩家做出战斗指令后 AI也需要做出战斗指令
        switch(_mobaEvent._type)
        {
            //团战时AI在3中作战方式中纯随即
            case MobaEventController.EventType.Combat:
                LuaManager.CfgMobaBattleOption cfgCombat = LuaManager.Instance.GetMobaBattleOption(MobaGame.Instance.EventController.PeriodIndex, MobaEventController.EventType.Combat, !IsPlayerAttack);
                _opOptionIndex = Utility.Random(_game._random, 0, 3);
                switch(_opOptionIndex)
                {
                    case 0:
                        FullOutput(false, cfgCombat);
                        break;
                    case 2:
                        CounterAttack(false, cfgCombat);
                        break;
                }
                break;
            case MobaEventController.EventType.Gank:
                //AI发起
                if(!IsPlayerAttack)
                {
                    //AI方所有参战英雄的总战力大于等于玩家方的总战力*0.5时攻击，否则放弃  移到事件开始之前判断
                    //if (GetTotalPower(false) < GetTotalPower(true) * 0.5f)
                    //{
                    //    if (MobaGame.Instance._tickNoWaitTime || _game._inReplay)
                    //        OnClickBack();
                    //    else
                    //        Utility.SetActive(_AIGiveupPanel, true);
                    //    return;
                    //}
                }
                else
                {
                    //AI方所有参战英雄的总战力大于等于玩家方的总战力*1.5时攻击，否则边打边退
                    if (GetTotalPower(false) < GetTotalPower(true) * 1.5f)
                    {
                        FightAndEscape(LuaManager.Instance.GetMobaBattleOption(MobaGame.Instance.EventController.PeriodIndex, MobaEventController.EventType.Gank, !IsPlayerAttack));
                        if (_fightAndEscapeRounds == 0)
                        {
                            _battleEnd = true;
                            if (MobaGame.Instance._tickNoWaitTime || _game._inReplay)
                                OnClickBack();
                            else
                                Utility.SetActive(_AIGiveupPanel, true);
                            return;
                        }
                        _opOptionIndex = 1;
                    }
                    else
                    {
                        _opOptionIndex = 0;
                    }
                }
                break;
            case MobaEventController.EventType.Kill:
                //AI发起
                if (!IsPlayerAttack)
                {
                    //AI方所有参战英雄的总战力大于等于玩家方的总战力*0.7时攻击，否则放弃  移到事件开始之前判断
                    //if (GetTotalPower(false) < GetTotalPower(true) * 0.7f)
                    //{
                    //    if (MobaGame.Instance._tickNoWaitTime || _game._inReplay)
                    //        OnClickBack();
                    //    else
                    //        Utility.SetActive(_AIGiveupPanel, true);
                    //    return;
                    //}
                }
                else
                {
                    //AI方所有参战英雄的总战力大于等于玩家方的总战力*0.7时攻击，否则边打边退
                    if (GetTotalPower(false) < GetTotalPower(true) * 0.7f)
                    {
                        FightAndEscape(LuaManager.Instance.GetMobaBattleOption(MobaGame.Instance.EventController.PeriodIndex, MobaEventController.EventType.Kill, !IsPlayerAttack));
                        if (_fightAndEscapeRounds == 0)
                        {
                            if (MobaGame.Instance._tickNoWaitTime || _game._inReplay)
                                OnClickBack();
                            else
                                Utility.SetActive(_AIGiveupPanel, true);
                            return;
                        }
                        _opOptionIndex = 1;
                    }
                    else
                    {
                        _opOptionIndex = 0;
                    }
                }
                break;
        }

        //进入战斗
        Attack();
    }

    void Attack()
    {
        if (!_isFightAndEscape)
            _fightAndEscapeRounds = -1;

        _optionViewer.Show(this);

        //进入战斗UI
        Utility.SetActive(_btnQuickFinish.gameObject, true);
        Utility.SetActive(_btnBack.gameObject, false);
        Utility.SetActive(_beginPanel, false);
        Utility.SetActive(_battlePanel, true);
        Utility.SetActive(_escapeFailPanel, false);
        Utility.SetActive(_escapeSuccessPanel, false);

        //显示参战单位信息
        for (int i = 0; i < _selfPlayers.Count; i++)
        {
            if (i >= _selfBattleItems.Count)
            {
                UIMobaSimBattleItem item = Instantiate(_selfBattleItems[0]);
                RectTransform template = _selfBattleItems[0].GetComponent<RectTransform>();
                item.transform.SetParent(template.parent);
                item.transform.localPosition = Vector3.zero;
                item.transform.localScale = Vector3.one;

                item.GetComponent<RectTransform>().anchoredPosition = new Vector2(template.anchoredPosition.x, template.anchoredPosition.y - (template.sizeDelta.y + 20) * i);
                _selfBattleItems.Add(item);
            }

            Utility.SetActive(_selfBattleItems[i].gameObject, true);
            _selfBattleItems[i].Show(_selfPlayers[i], _selfPlayers, _opPlayers, ShowPlayerDetail, HidePlayerDetail, ShowBuffDetail, HideBuffDetail);
        }
        for (int i = _selfPlayers.Count; i < _selfBattleItems.Count; i++)
        {
            Utility.SetActive(_selfBattleItems[i].gameObject, false);
        }

        for (int i = 0; i < _opPlayers.Count; i++)
        {
            if (i >= _opBattleItems.Count)
            {
                UIMobaSimBattleItem item = Instantiate(_opBattleItems[0]);
                RectTransform template = _opBattleItems[0].GetComponent<RectTransform>();
                item.transform.SetParent(template.parent);
                item.transform.localPosition = Vector3.zero;
                item.transform.localScale = Vector3.one;

                item.GetComponent<RectTransform>().anchoredPosition = new Vector2(template.anchoredPosition.x, template.anchoredPosition.y - (template.sizeDelta.y + 20) * i);
                _opBattleItems.Add(item);
            }

            Utility.SetActive(_opBattleItems[i].gameObject, true);
            _opBattleItems[i].Show(_opPlayers[i], _opPlayers, _selfPlayers, ShowPlayerDetail, HidePlayerDetail, ShowBuffDetail, HideBuffDetail);
        }
        for (int i = _opPlayers.Count; i < _opBattleItems.Count; i++)
        {
            Utility.SetActive(_opBattleItems[i].gameObject, false);
        }

        StartCoroutine(BattleCo());
    }

    public void OnClickEscape()
    {
        //计算概率 失败则开始战斗
        if (!Utility.RandomValid(_selfPlayers[0]._game._random, 0f, 1f, _escapeChance))
        {
            if (MobaGame.Instance._tickNoWaitTime)
                Attack();
            else
                Utility.SetActive(_escapeFailPanel, true);
            return;
        }

        if (MobaGame.Instance._tickNoWaitTime || MobaGame.Instance._inReplay)
            Escape();
        else
        {
            if (IsPlayerAttack)
                IsPlayerAttakAndEscape = true;
            Utility.SetActive(_escapeSuccessPanel, true);
        }
    }

    void PlayerEscape()
    {
        foreach (var player in _selfPlayers)
        {
            if (!player.IsDead())
            {
                player.SafeBackbase();
            }
        }

        //AI尝试强推
        if (_game._teams[0].GetPlayersOnLane(_mobaEvent._lane).Count == 0)
        {
            DebugManager.Log("1开始一个临时的强推任务");
            foreach (var player in _opPlayers)
            {
                if (!player.IsDead())
                {
                    DynamicTaskPushLane task = new DynamicTaskPushLane(player.Team);
                    task._taskData._excutePlayers.Add(player);
                    task._taskData._mannerType = MOBATaskExecuteMannerType.VeryHigh;
                    task._taskData._targetIndex = (int)_mobaEvent._lane;
                    player.AssignTempTask(task, 20);
                }
            }
        }

        //团战结束会改变场上局势
        if (_mobaEvent._type == MobaEventController.EventType.Combat)
        {
            //团战逃跑会被标记
            MobaGame.Instance.EventController.EscapeCombat(_selfPlayers.Count);

            if (MobaGame.Instance.EventController.InLate)
            {
                //如果后期团战防守方获胜会强制清除两格内的敌方小兵
                if (IsPlayerAttack)
                {
                    foreach (var player in _opPlayers)
                    {
                        if (!player.IsDead())
                        {
                            player._game._map._creepManager.ClearRangeCreep(player.Position, 2, player._sideD);
                            DebugManager.Log("如果后期团战防守方获胜会强制清除两格内的敌方小兵");
                            break;
                        }
                    }
                }
            }

            MobaGame.Instance.EventController.ChangeStrategy();
        }

        OnClickBack();
    }

    void Escape()
    {
        if(IsPlayerAttakAndEscape)
        {
            PlayerEscape();
        }
        else
        {
            //防守方撤退
            foreach (var player in _defenders)
            {
                if (!player.IsDead())
                {
                    player.SafeBackbase();
                }
            }

            //进攻方尝试强推
            if (_game._teams[1 - _mobaEvent._team].GetPlayersOnLane(_mobaEvent._lane).Count == 0 && _attackers.Count > 0)
            {
                DebugManager.Log(_attackers[0]._side + "开始一个临时的强推任务");
                foreach (var player in _attackers)
                {
                    if (!player.IsDead())
                    {
                        DynamicTaskPushLane task = new DynamicTaskPushLane(player.Team);
                        task._taskData._excutePlayers.Add(player);
                        task._taskData._mannerType = MOBATaskExecuteMannerType.VeryHigh;
                        task._taskData._targetIndex = (int)_mobaEvent._lane;
                        player.AssignTempTask(task, 20);
                    }
                }
            }
        }

        //团战结束会改变场上局势
        if (_mobaEvent._type == MobaEventController.EventType.Combat)
        {
            //团战逃跑会被标记
            MobaGame.Instance.EventController.EscapeCombat(_selfPlayers.Count);

            if (MobaGame.Instance.EventController.InLate)
            {
                //如果后期团战防守方获胜会强制清除两格内的敌方小兵
                if (IsPlayerAttack)
                {
                    foreach (var player in _opPlayers)
                    {
                        if (!player.IsDead())
                        {
                            player._game._map._creepManager.ClearRangeCreep(player.Position, 2, player._sideD);
                            DebugManager.Log("如果后期团战防守方获胜会强制清除两格内的敌方小兵");
                            break;
                        }
                    }
                }
            }

            MobaGame.Instance.EventController.ChangeStrategy();
        }

        OnClickBack();
    }

    public void OnClickBack()
    {
        if (_battleEnd)
        {
            _battleEnd = false;
            Escape();
        }
        else
        {
            _mobaEvent._state = MobaEvent.State.Finish;

            MobaGame.Instance._bPlay = true;

            StopCoroutine(BattleCo());

            gameObject.SetActive(false);

            MobaUIController.Instance.gameObject.SetActive(true);
        }
    }

    void OnClickQuickFinish()
    {
        _quickFinish = true;
    }

    void OnClickStep()
    {
        _stepFinish = true;
    }

    void ShowPlayerDetail(UIMobaSimBattleHero data)
    {
        _detailPanel.Show(data);
    }

    void HidePlayerDetail()
    {
        _detailPanel.Hide();
    }

    void ShowBuffDetail(UIMobaSimBattleBuff data)
    {
        _buffDetailPanel.Show(data);
    }

    void HideBuffDetail()
    {
        _buffDetailPanel.Hide();
    }

    void ShowOptions()
    {
        LuaManager.CfgMobaBattleOption optionCfg = LuaManager.Instance.GetMobaBattleOption(MobaGame.Instance.EventController.PeriodIndex, _mobaEvent._type, IsPlayerAttack);
        for (int i = 0; i < optionCfg.option.Length; i++)
        {
            if(i >= _optionItems.Count)
            {
                UIMobaSimBattleOptionItem item = Instantiate(_optionItems[0]);
                item.transform.SetParent(_optionItems[0].transform.parent);
                item.transform.localScale = Vector3.one;
                item.transform.localPosition = Vector3.zero;
                _optionItems.Add(item);
            }

            Utility.SetActive(_optionItems[i].gameObject, true);
            _optionItems[i].Show(this, optionCfg, i);
        }

        for (int i = optionCfg.option.Length; i < _optionItems.Count; i++)
        {
            Utility.SetActive(_optionItems[i].gameObject, false);
        }
    }

    /// <summary>
    /// 防守方逃跑概率
    /// </summary>
    /// <returns></returns>
    float GetDefencerEscapeChance()
    {
        float baseChance = 0;

        if(IsPlayerAttack && _mobaEvent._type != MobaEventController.EventType.Combat)
        {
            _escapeChanceDetail = string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.ESCAPECHANCE_BASE"), "+100%");
            return 1;
        }

        MobaEventController.EventType type = _selfPlayers[0].mobaEvent._type;

        //基础概率
        switch (MobaGame.Instance.EventController.period)
        {
            case MobaEventController.Period.Early:
                if (type == MobaEventController.EventType.Kill)
                    baseChance = 0.6f;
                else if (type == MobaEventController.EventType.Gank)
                    baseChance = 0.4f;
                else if (type == MobaEventController.EventType.Combat)
                    baseChance = 0.8f;
                break;
            case MobaEventController.Period.Middle:
                baseChance = 0.8f;
                break;
            case MobaEventController.Period.Late:
            case MobaEventController.Period.AdvantageDefence:
                baseChance = 0.2f;
                break;
        }

        _escapeChanceDetail = string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.ESCAPECHANCE_BASE"), "+" + baseChance.ToString("0%")) + "\n";

        //GANK属性影响
        //	意识属性的影响：A = -（进攻方最高 gank值 - 防御方最低 gank值）/ 100 * 100%。 A取值范围为[-25%, 25%]
        float attackGank = float.MinValue, defenceGank = float.MaxValue;
        if(IsPlayerAttack)
        {
            foreach (var player in _selfPlayers)
            {
                float gank = player.GetPlayerAttribute(EMGameAblilityMoba.consciousness);
                if (gank > attackGank)
                    attackGank = gank;
            }
            foreach (var player in _opPlayers)
            {
                float gank = player.GetPlayerAttribute(EMGameAblilityMoba.consciousness);
                if (gank < defenceGank)
                    defenceGank = gank;
            }
        }
        else
        {
            foreach (var player in _opPlayers)
            {
                float gank = player.GetPlayerAttribute(EMGameAblilityMoba.consciousness);
                if (gank > attackGank)
                    attackGank = gank;
            }
            foreach (var player in _selfPlayers)
            {
                float gank = player.GetPlayerAttribute(EMGameAblilityMoba.consciousness);
                if (gank < defenceGank)
                    defenceGank = gank;
            }
        }
        float gankChance = -Mathf.Clamp((attackGank - defenceGank) / 100, -0.25f, 0.25f);
        _escapeChanceDetail += string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.ESCAPECHANCE_CONSCIOUSNESS"), (gankChance > 0 ? "+" : "") + gankChance.ToString("0%")) + "\n";

        //态度影响
        float attitudeChance = 0;
        if(type == MobaEventController.EventType.Kill || type == MobaEventController.EventType.Gank)
        {
            int lane = (int)_selfPlayers[0].mobaEvent._lane;
            int attitudeIndex = lane + 2;

            if (_selfPlayers[0].Team._team._data.mobaLineupData.teamInstruction.Length <= attitudeIndex)
                System.Array.Resize(ref _selfPlayers[0].Team._team._data.mobaLineupData.teamInstruction, attitudeIndex + 1);
            if (_opPlayers[0].Team._team._data.mobaLineupData.teamInstruction.Length <= attitudeIndex)
                System.Array.Resize(ref _opPlayers[0].Team._team._data.mobaLineupData.teamInstruction, attitudeIndex + 1);

            if (IsPlayerAttack)
            {
                //进攻方激进 则 防守方逃跑概率-30%
                if (_selfPlayers[0].Team._team._data.mobaLineupData.teamInstruction[attitudeIndex] == 2)
                {
                    attitudeChance = -0.3f;
                }
                //防守方保守 则 逃跑概率+30%
                if(_opPlayers[0].Team._team._data.mobaLineupData.teamInstruction[attitudeIndex] == 0)
                {
                    attitudeChance = 0.3f;
                }
            }
            else
            {
                //进攻方激进 则 防守方逃跑概率-30%
                if (_opPlayers[0].Team._team._data.mobaLineupData.teamInstruction[attitudeIndex] == 2)
                {
                    attitudeChance = -0.3f;
                    _escapeChanceDetail += string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.ESCAPECHANCE_ATTITUDE_OP"), attitudeChance.ToString("0%")) + "\n";
                }
                //防守方保守 则 逃跑概率+30%
                if (_selfPlayers[0].Team._team._data.mobaLineupData.teamInstruction[attitudeIndex] == 0)
                {
                    attitudeChance = 0.3f;
                    _escapeChanceDetail += string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.ESCAPECHANCE_ATTITUDE_SELF"), "+" + attitudeChance.ToString("0%")) + "\n";
                }
            }
        }

        return baseChance + gankChance + attitudeChance;
    }

    UIMobaSimBattleItem GetBattleItem(MobaCorePlayer player)
    {
        foreach (var item in _selfBattleItems)
        {
            if (item._player._side == player._side && item._player._playerPosition == player._playerPosition)
                return item;
        }

        foreach (var item in _opBattleItems)
        {
            if (item._player._side == player._side && item._player._playerPosition == player._playerPosition)
                return item;
        }

        return null;
    }

    float GetTotalPower(bool isPlayer)
    {
        float power = 0;
        if(isPlayer)
        {
            foreach (var player in _selfPlayers)
            {
                power += player.BattlePower;
            }
        }
        else
        {
            foreach (var player in _opPlayers)
            {
                power += player.BattlePower;
            }
        }
        return power;
    }

    #region Option Effect
    public void FightAndEscape(LuaManager.CfgMobaBattleOption cfg)
    {
        string[] _param = null;
        foreach(var effect in cfg.effect)
        {
            if(effect.Contains("FightAndEscape"))
            {
                _param = effect.Split('_');
                break;
            }
        }

        if (null == _param)
        {
            Debug.LogError("Cannot find FightAndEscape in " + cfg.period + " " + cfg.type + " " + cfg.side);
            return;
        }

        //给player添加buff
        foreach (var player in _defenders)
        {
            MobaCombatBuff b = new MobaCombatBuff() { buff = EMCombatBuffType.AddDamage, values = new List<float>() { -float.Parse(_param[1]) } };
            player.AddOptionBuff(EMMobaBattleOptionEffect.FightAndEscape, b, -1);
        }

        _isFightAndEscape = true;
    }

    public void FullOutput(bool isPlayer,LuaManager.CfgMobaBattleOption cfg)
    {
        string[] _param = null;
        foreach (var effect in cfg.effect)
        {
            if (effect.Contains("FullOutput"))
            {
                _param = effect.Split('_');
                break;
            }
        }

        if (null == _param)
        {
            Debug.LogError("Cannot find FullOutput in " + cfg.period + " " + cfg.type + " " + cfg.side);
            return;
        }

        List<MobaCorePlayer> players = isPlayer ? _selfPlayers : _opPlayers;
        foreach (var player in players)
        {
            //MID和ADC无视吸引攻击对面MID和ADC概率增加
            if (player._playerPosition == MobaPlayerPosition.adc || player._playerPosition == MobaPlayerPosition.mid)
            {
                MobaCombatBuff ingnoreBuff = new MobaCombatBuff() { buff = EMCombatBuffType.IgnoreAttractToPosition, targets = new List<MobaPlayerPosition>() { MobaPlayerPosition.mid, MobaPlayerPosition.adc }, values = new List<float>() { float.Parse(_param[1]) } };
                player.AddOptionBuff(EMMobaBattleOptionEffect.FightAndEscape, ingnoreBuff, int.Parse(_param[2]));
            }
            //受伤增加
            MobaCombatBuff b = new MobaCombatBuff() { buff = EMCombatBuffType.Protect, values = new List<float>() { -float.Parse(_param[3]) } };
            player.AddOptionBuff(EMMobaBattleOptionEffect.FightAndEscape, b, -1);
        }
    }

    public void CounterAttack(bool isPlayer, LuaManager.CfgMobaBattleOption cfg)
    {
        string[] _param = null;
        foreach (var effect in cfg.effect)
        {
            if (effect.Contains("CounterAttack"))
            {
                _param = effect.Split('_');
                break;
            }
        }

        if (null == _param)
        {
            Debug.LogError("Cannot find CounterAttack in " + cfg.period + " " + cfg.type + " " + cfg.side);
            return;
        }

        List<MobaCorePlayer> players = isPlayer ? _selfPlayers : _opPlayers;
        foreach (var player in players)
        {
            //TOP和JUNGLE吸引攻击概率增加
            if (player._playerPosition == MobaPlayerPosition.top || player._playerPosition == MobaPlayerPosition.mid)
            {
                MobaCombatBuff attrackBuff = new MobaCombatBuff() { buff = EMCombatBuffType.AttractDamage, values = new List<float>() { float.Parse(_param[1]) } };
                player.AddOptionBuff(EMMobaBattleOptionEffect.FightAndEscape, attrackBuff, int.Parse(_param[2]));
            }
            //伤害减少
            MobaCombatBuff b = new MobaCombatBuff() { buff = EMCombatBuffType.AddDamage, values = new List<float>() { -float.Parse(_param[3]) } };
            player.AddOptionBuff(EMMobaBattleOptionEffect.FightAndEscape, b, int.Parse(_param[4]));
        }
    }
    #endregion

    public void ShowChoice(MobaCoreGame game, MobaEvent mobaEvent)
    {
        _game = game;
        _mobaEvent = mobaEvent;

        _choiceDialog.text = string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.COMBAT_CHOICE_CONTENT"), Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE." + mobaEvent._lane.ToString()));

        Utility.SetActive(_choicePanel, true);
        Utility.SetActive(_beginPanel, false);
        Utility.SetActive(_battlePanel, false);
        Utility.SetActive(_escapeFailPanel, false);
        Utility.SetActive(_escapeSuccessPanel, false);

        StopCoroutine(BattleCo());

        List<MobaCorePlayer> players = new List<MobaCorePlayer>();
        foreach (var player in mobaEvent._membersAttack)
        {
            players.Add(game._teams[0]._players[(int)player]);
        }

        //显示集结英雄
        for (int i = 0; i < players.Count; i++)
        {
            Utility.SetActive(_joinedChampions[i].gameObject, true);
            _joinedChampions[i].Show(players[i], ShowPlayerDetail, HidePlayerDetail);
        }
        for (int i = players.Count; i < 5; i++)
        {
            Utility.SetActive(_joinedChampions[i].gameObject, false);
        }

        if (MobaGame.Instance._inReplay)
        {
            if (null != MobaGame.Instance._recordData._eventChoice && MobaGame.Instance._recordData._eventChoice.Count > MobaGame.Instance.EventController._eventChoiceIndex)
            {
                int choice = MobaGame.Instance._recordData._eventChoice[MobaGame.Instance.EventController._eventChoiceIndex];
                if (choice == 0)
                    OnClickChoiceYes();
                else
                    OnClickChoiceNo();
            }
            else
            {
                OnClickChoiceYes();
            }
        }
        else
        {
            if (MobaGame.Instance._tickNoWaitTime)
            {
                OnClickChoiceYes();
            }
        }
    }

    public void Show(MobaCoreGame game, MobaEvent mobaEvent)
    {
        _game = game;
        _mobaEvent = mobaEvent;

        _selfPlayers = new List<MobaCorePlayer>();
        _opPlayers = new List<MobaCorePlayer>();

        _showDialog.text = string.Format((IsPlayerAttack ? Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.BATTLETITLE_SELF") : Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.BATTLETITLE_OP")), 
            Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE." + mobaEvent._lane.ToString()), Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE." + mobaEvent._type.ToString()));

        if (IsPlayerAttack)
        {
            foreach (var member in mobaEvent._membersAttack)
            {
                _selfPlayers.Add(game._teams[0]._players[(int)member]);
            }
            foreach (var member in mobaEvent._membersDefence)
            {
                _opPlayers.Add(game._teams[1]._players[(int)member]);
            }
        }
        else
        {
            foreach (var member in mobaEvent._membersDefence)
            {
                _selfPlayers.Add(game._teams[0]._players[(int)member]);
            }
            foreach (var member in mobaEvent._membersAttack)
            {
                _opPlayers.Add(game._teams[1]._players[(int)member]);
            }
        }

        //TODO 显示选手的精神和压力属性,并参与战斗计算

        //

        //显示参战英雄
        for (int i = 0; i < _selfPlayers.Count; i++)
        {
            Utility.SetActive(_selfChampions[i].gameObject, true);
            _selfChampions[i].Show(_selfPlayers[i], ShowPlayerDetail, HidePlayerDetail);

            _selfPlayers[i].InitOptionBuffs();
        }
        for (int i = _selfPlayers.Count; i < 5; i++)
        {
            Utility.SetActive(_selfChampions[i].gameObject, false);
        }

        for (int i = 0; i < _opPlayers.Count; i++)
        {
            Utility.SetActive(_opChampions[i].gameObject, true);
            _opChampions[i].Show(_opPlayers[i], ShowPlayerDetail, HidePlayerDetail);

            _opPlayers[i].InitOptionBuffs();
        }
        for (int i = _opPlayers.Count; i < 5; i++)
        {
            Utility.SetActive(_opChampions[i].gameObject, false);
        }

        _escapeChance = GetDefencerEscapeChance();
        if (_escapeChance < 0) _escapeChance = 0;

        Utility.SetActive(_choicePanel, false);
        Utility.SetActive(_beginPanel, true);
        Utility.SetActive(_battlePanel, false);
        Utility.SetActive(_escapeFailPanel, false);
        Utility.SetActive(_escapeSuccessPanel, false);
        Utility.SetActive(_AIGiveupPanel, false);

        //重置相关参数
        _battleEnd = false;
        IsPlayerAttakAndEscape = false;
        _selfOptionIndex = _opOptionIndex = 0;
        //计算逃跑回合数
        _isFightAndEscape = false;
        if (_mobaEvent._type == MobaEventController.EventType.Gank || _mobaEvent._type == MobaEventController.EventType.Kill)
        {
            float attackerCons = 0, defenderCons = 0;
            foreach (var player in _attackers)
            {
                attackerCons += player.GetPlayerAttribute(EMGameAblilityMoba.consciousness);
            }
            foreach (var player in _defenders)
            {
                defenderCons += player.GetPlayerAttribute(EMGameAblilityMoba.consciousness);
            }

            _fightAndEscapeRounds = (int)((attackerCons / _attackers.Count - defenderCons / _defenders.Count) / 4) + (_mobaEvent._type == MobaEventController.EventType.Gank ? 2 : 3);
            if (Utility.RandomValid(_game._random, 0f, 1f, 0.1f))
                _fightAndEscapeRounds += 1;
            _fightAndEscapeRounds = Mathf.Clamp(_fightAndEscapeRounds, 0, 7);
        }

        ShowOptions();

        _quickFinish = false;

        StopCoroutine(BattleCo());

        if (MobaGame.Instance._inReplay)
        {
            if (MobaGame.Instance._tickNoWaitTime)
            {
                _quickFinish = true;
            }

            if (null != MobaGame.Instance._recordData._eventChoice && MobaGame.Instance._recordData._eventChoice.Count > MobaGame.Instance.EventController._eventChoiceIndex)
            {
                int choice = MobaGame.Instance._recordData._eventChoice[MobaGame.Instance.EventController._eventChoiceIndex];
                //switch(choice)
                //{
                //    case 0: OnClickAttack(); break;
                //    case 1: OnClickEscape(); break;
                //    case 2: OnClickBack(); break;
                //    case 3: Debug.LogError("missing"); break;
                //    case 4: FightAndEscape(LuaManager.Instance.GetMobaBattleOption(MobaGame.Instance.EventController.PeriodIndex, _mobaEvent._type, IsPlayerAttack)); break;
                //    case 5: FullOutput(true, LuaManager.Instance.GetMobaBattleOption(MobaGame.Instance.EventController.PeriodIndex, _mobaEvent._type, IsPlayerAttack)); OnClickAttack(); break;
                //    case 6: CounterAttack(true, LuaManager.Instance.GetMobaBattleOption(MobaGame.Instance.EventController.PeriodIndex, _mobaEvent._type, IsPlayerAttack)); OnClickAttack(); break;
                //}
                _optionItems[choice].Invoke();
            }
            else
            {
                OnClickAttack();
            }
        }
        else
        {
            if (MobaGame.Instance._tickNoWaitTime)
            {
                _quickFinish = true;

                if (null == _random)
                    _random = new System.Random();

                int index = Utility.Random(_random, 0, LuaManager.Instance.GetMobaBattleOption(MobaGame.Instance.EventController.PeriodIndex, _mobaEvent._type, IsPlayerAttack).option.Length);
                _optionItems[index].Invoke();
            }
        }
    }

    IEnumerator BattleCo()
    {
        ClearLogger();
        UpdateLogger(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.LOG_BATTLESTART"));

        ShowVSTitle("");

        //记录经验数和金币数
        List<List<float>> expAndGold = new List<List<float>>();
        for (int i = 0; i < 5; i++)
        {
            expAndGold.Add(new List<float>() { 0, 0});
        }

        if (!MobaGame.Instance._tickNoWaitTime)
            yield return new WaitForSeconds(0.5f);

        //GANK攻击方优先攻击一轮
        #region Gank first attack
        if (_mobaEvent._type == MobaEventController.EventType.Gank)
        {
            UpdateLogger(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.LOG_GANKROUND_START"));
            ShowVSTitle(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.GANKROUND"));

            List<MobaCorePlayer> selfPlayersAvaliable = new List<MobaCorePlayer>();
            List<MobaCorePlayer> opPlayersAvaliable = new List<MobaCorePlayer>();

            foreach (var player in _selfPlayers)
            {
                if (!player.IsDead())
                    selfPlayersAvaliable.Add(player);
            }

            foreach (var player in _opPlayers)
            {
                if (!player.IsDead())
                    opPlayersAvaliable.Add(player);
            }

            //回合开始时刷新buff
            foreach (var p in selfPlayersAvaliable)
            {
                GetBattleItem(p).ShowBuff(selfPlayersAvaliable, opPlayersAvaliable);
            }
            foreach (var p in opPlayersAvaliable)
            {
                GetBattleItem(p).ShowBuff(opPlayersAvaliable, selfPlayersAvaliable);
            }

            foreach (var player in _mobaEvent._team == 0 ? _selfPlayers : _opPlayers)
            {
                if (player._side == 0)
                {
                    if (opPlayersAvaliable.Count == 0)
                        break;
                }
                else
                {
                    if (selfPlayersAvaliable.Count == 0)
                        break;
                }

                //原先线路上的不参与首轮gank
                if (player.CurrentRealTask != null && player.CurrentRealTask._taskData._targetIndex == (int)_mobaEvent._lane)
                    continue;

                if(!_quickFinish)
                    yield return new WaitForSeconds(GetBattleItem(player).PlayAnim("attack"));

                MobaCorePlayer target;
                float damage;
                if (player._side == 0)
                {
                    player.Attack(opPlayersAvaliable, selfPlayersAvaliable, out target, out damage, _mobaEvent._type);
                }
                else
                {
                    player.Attack(selfPlayersAvaliable, opPlayersAvaliable, out target, out damage, _mobaEvent._type);
                }

                UpdateLogger(string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.LOG_ATTACK"), player.GetPlayerNameWithPosition(), target.GetPlayerNameWithPosition(), damage.ToString("0")));

                if (target.IsDead())
                {
                    UpdateLogger(string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.LOG_KILL"), player.GetPlayerNameWithPosition(), target.GetPlayerNameWithPosition()));

                    float exp = MobaDataConfig._expHaveKill;
                    if (player._side == 0)
                    {
                        //平分经验
                        exp = exp / selfPlayersAvaliable.Count;
                        foreach (var item in selfPlayersAvaliable)
                        {
                            item.AddExprience(exp);
                            expAndGold[(int)item._playerPosition][0] += exp;
                        }

                        //击杀者金钱
                        player.AddGoldHave(MobaDataConfig._goldHaveKill);
                        expAndGold[(int)player._playerPosition][1] += MobaDataConfig._goldHaveKill;

                        //助攻者金钱
                        foreach(var a in target._attacksDamage)
                        {
                            MobaCorePlayer attacker = (MobaCorePlayer)a.Key;
                            if(null != attacker && attacker._playerPosition != player._playerPosition && _selfPlayers.Contains(attacker))
                            {
                                attacker.AddGoldHave(MobaDataConfig._goldHaveAssist);
                                expAndGold[(int)attacker._playerPosition][1] += MobaDataConfig._goldHaveAssist;
                            }
                        }
                    }
                    else
                    {
                        exp = exp / opPlayersAvaliable.Count;
                        foreach (var item in opPlayersAvaliable)
                        {
                            item.AddExprience(exp);
                        }

                        //击杀者金钱
                        player.AddGoldHave(MobaDataConfig._goldHaveKill);

                        //助攻者金钱
                        foreach (var a in target._attacksDamage)
                        {
                            MobaCorePlayer attacker = (MobaCorePlayer)a.Key;
                            if (null != attacker && attacker._playerPosition != player._playerPosition && _opPlayers.Contains(attacker))
                            {
                                attacker.AddGoldHave(MobaDataConfig._goldHaveAssist);
                            }
                        }
                    }

                    if (target._side == 0)
                        selfPlayersAvaliable.Remove(target);
                    else
                        opPlayersAvaliable.Remove(target);

                    //有英雄死亡时刷新buff
                    foreach (var p in selfPlayersAvaliable)
                    {
                        GetBattleItem(p).ShowBuff(selfPlayersAvaliable, opPlayersAvaliable);
                    }
                    foreach (var p in opPlayersAvaliable)
                    {
                        GetBattleItem(p).ShowBuff(opPlayersAvaliable, selfPlayersAvaliable);
                    }
                }

                UIMobaSimBattleItem targetItem = GetBattleItem(target);
                targetItem.ShowHP();
                if (!_quickFinish)
                {
                    if(player._mobaPlayerChampion.BeRestrain(target) != null)
                    {
                        targetItem.PlayEffect(UIMobaSimBattleItem.Effect.BeRestraint);
                    }
                    else if(target._mobaPlayerChampion.BeRestrain(player) != null)
                    {
                        targetItem.PlayEffect(UIMobaSimBattleItem.Effect.Restraint);
                    }
                    else
                        targetItem.PlayEffect(UIMobaSimBattleItem.Effect.Normal);
                    //targetItem.PlayEffect(player.GetChampionSkillLevelBuff(target) + player.GetChampionSkillRestraintBuff(target) < 0 ? UIMobaSimBattleItem.Effect.BeRestraint : UIMobaSimBattleItem.Effect.Normal);
                    yield return new WaitForSeconds(targetItem.PlayAnim("hit"));
                }
            }

            UpdateLogger(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.LOG_GANKROUND_END"));
        }
        #endregion

        #region Attack

        ShowVSTitle("");

        while (!IsBattleEnd)
        {
            List<MobaCorePlayer> players = new List<MobaCorePlayer>();

            List<MobaCorePlayer> selfPlayersAvaliable = new List<MobaCorePlayer>();
            List<MobaCorePlayer> opPlayersAvaliable = new List<MobaCorePlayer>();

            foreach (var player in _selfPlayers)
            {
                if (!player.IsDead())
                    selfPlayersAvaliable.Add(player);
            }

            foreach (var player in _opPlayers)
            {
                if (!player.IsDead())
                    opPlayersAvaliable.Add(player);
            }

            //回合开始时刷新buff
            foreach (var p in selfPlayersAvaliable)
            {
                GetBattleItem(p).ShowBuff(selfPlayersAvaliable, opPlayersAvaliable);
            }
            foreach (var p in opPlayersAvaliable)
            {
                GetBattleItem(p).ShowBuff(opPlayersAvaliable, selfPlayersAvaliable);
            }

            players.AddRange(selfPlayersAvaliable);
            players.AddRange(opPlayersAvaliable);

            players.Sort((x, y) => x.GetAgility().CompareTo(y.GetAgility()));
            
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].IsDead())
                    continue;

                if(players[i]._side == 0)
                {
                    if (opPlayersAvaliable.Count == 0)
                        break;
                }
                else
                {
                    if (selfPlayersAvaliable.Count == 0)
                        break;
                }

                //Play攻击
                if (!_quickFinish)
                    yield return new WaitForSeconds(GetBattleItem(players[i]).PlayAnim("attack"));

                MobaCorePlayer target;
                float damage;
                if (players[i]._side == 0)
                {
                    players[i].Attack(opPlayersAvaliable, selfPlayersAvaliable, out target, out damage, _mobaEvent._type == MobaEventController.EventType.Gank ? MobaEventController.EventType.None : _mobaEvent._type);
                }
                else
                {
                    players[i].Attack(selfPlayersAvaliable, opPlayersAvaliable, out target, out damage, _mobaEvent._type == MobaEventController.EventType.Gank ? MobaEventController.EventType.None : _mobaEvent._type);
                }

                UpdateLogger(string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.LOG_ATTACK"), players[i].GetPlayerNameWithPosition(), target.GetPlayerNameWithPosition(), damage.ToString("0")));

                if (target.IsDead())
                {
                    UpdateLogger(string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.LOG_KILL"), players[i].GetPlayerNameWithPosition(), target.GetPlayerNameWithPosition()));

                    float exp = 0;

                    //击杀经验为被杀英雄当前等级升到下一等级所需经验的75%
                    if (target._mobaPlayerChampion.Level < MobaDataConfig._levelUpExperience.Length)
                        exp = (MobaDataConfig._levelUpExperience[target._mobaPlayerChampion.Level] - MobaDataConfig._levelUpExperience[target._mobaPlayerChampion.Level - 1]) * 0.75f; //MobaDataConfig._expHaveKill;
                    else
                        exp = (MobaDataConfig._levelUpExperience[MobaDataConfig._levelUpExperience.Length - 1] - MobaDataConfig._levelUpExperience[MobaDataConfig._levelUpExperience.Length - 2]) * 0.75f;
                    if (players[i]._side == 0)
                    {
                        //平分经验
                        exp = exp / selfPlayersAvaliable.Count;
                        foreach (var item in selfPlayersAvaliable)
                        {
                            item.AddExprience(exp);
                            expAndGold[(int)item._playerPosition][0] += exp;
                        }

                        //击杀者金钱
                        players[i].AddGoldHave(MobaDataConfig._goldHaveKill);
                        expAndGold[(int)players[i]._playerPosition][1] += MobaDataConfig._goldHaveKill;

                        //助攻者金钱
                        foreach (var a in target._attacksDamage)
                        {
                            MobaCorePlayer attacker = (MobaCorePlayer)a.Key;
                            if (null != attacker && attacker._playerPosition != players[i]._playerPosition && _selfPlayers.Contains(attacker))
                            {
                                attacker.AddGoldHave(MobaDataConfig._goldHaveAssist);
                                expAndGold[(int)attacker._playerPosition][1] += MobaDataConfig._goldHaveAssist;
                            }
                        }
                    }
                    else
                    {
                        exp = exp / opPlayersAvaliable.Count;
                        foreach (var item in opPlayersAvaliable)
                        {
                            item.AddExprience(exp);
                        }

                        //击杀者金钱
                        players[i].AddGoldHave(MobaDataConfig._goldHaveKill);

                        //助攻者金钱
                        foreach (var a in target._attacksDamage)
                        {
                            MobaCorePlayer attacker = (MobaCorePlayer)a.Key;
                            if (null != attacker && attacker._playerPosition != players[i]._playerPosition && _opPlayers.Contains(attacker))
                            {
                                attacker.AddGoldHave(MobaDataConfig._goldHaveAssist);
                            }
                        }
                    }

                    if (target._side == 0)
                        selfPlayersAvaliable.Remove(target);
                    else
                        opPlayersAvaliable.Remove(target);

                    //有英雄死亡时刷新buff
                    foreach (var p in selfPlayersAvaliable)
                    {
                        GetBattleItem(p).ShowBuff(selfPlayersAvaliable, opPlayersAvaliable);
                    }
                    foreach (var p in opPlayersAvaliable)
                    {
                        GetBattleItem(p).ShowBuff(opPlayersAvaliable, selfPlayersAvaliable);
                    }
                }

                UIMobaSimBattleItem targetItem = GetBattleItem(target);
                targetItem.ShowHP();
                if (!_quickFinish)
                {
                    if (players[i]._mobaPlayerChampion.BeRestrain(target) != null)
                    {
                        targetItem.PlayEffect(UIMobaSimBattleItem.Effect.BeRestraint);
                    }
                    else if (target._mobaPlayerChampion.BeRestrain(players[i]) != null)
                    {
                        targetItem.PlayEffect(UIMobaSimBattleItem.Effect.Restraint);
                    }
                    else
                        targetItem.PlayEffect(UIMobaSimBattleItem.Effect.Normal);
                    //targetItem.PlayEffect(players[i].GetChampionSkillLevelBuff(target) + players[i].GetChampionSkillRestraintBuff(target) < 0 ? UIMobaSimBattleItem.Effect.BeRestraint : UIMobaSimBattleItem.Effect.Normal);
                    yield return new WaitForSeconds(targetItem.PlayAnim("hit"));
                }

                if (!MobaGame.Instance._tickNoWaitTime && _stepByStep)
                {
                    while (!_stepFinish)
                    {
                        yield return null;
                    }

                    _stepFinish = false;
                }
            }

            //回合结束
            if (!IsBattleEnd && _fightAndEscapeRounds > 0)
            {
                _fightAndEscapeRounds--;
                if (_fightAndEscapeRounds <= 0)
                {
                    _battleEnd = true;
                    if (!IsPlayerAttack)
                    {
                        UpdateLogger(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.SELFESCAPED"));
                    }
                    else
                    {
                        UpdateLogger(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.OPESCAPED"));
                    }
                }
            }
            foreach (var player in _opPlayers)
            {
                player.RefreshOptionBuffPerRound();
            }
            foreach (var player in _selfPlayers)
            {
                player.RefreshOptionBuffPerRound();
            }
            _optionViewer.Refresh();
        }
        #endregion

        bool playerWin = true;
        if (!_battleEnd)
        {
            foreach (var player in _opPlayers)
            {
                if (!player.IsDead())
                {
                    playerWin = false;
                    break;
                }
            }
        }
        else
        {
            playerWin = IsPlayerAttack;
        }

        _optionViewer.EndBattle();

        //显示结算
        ShowVSTitle(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.SIMBATTLE.BATTLERESULT"));
        foreach (var player in _selfPlayers)
        {
            List<float> result = expAndGold[(int)player._playerPosition];
            GetBattleItem(player).ShowResult((int)result[0], (int)result[1]);
        }

        //如果胜利方剩余3人以上 开始一个临时的强推任务
        if (MobaGame.Instance.EventController.period == MobaEventController.Period.Middle || (MobaGame.Instance.EventController.InLate && !MobaGame.Instance.EventController.DeepLate))
        {
            int left = 0;
            if (MobaGame.Instance.EventController.inferiority == 1)
            {
                foreach (var player in _selfPlayers)
                {
                    if (!player.IsDead())
                        left++;
                }
                if (left >= 3)
                {
                    DebugManager.Log(_selfPlayers[0]._side + "开始一个临时的强推任务");
                    foreach (var player in _selfPlayers)
                    {
                        if (!player.IsDead())
                        {
                            DynamicTaskPushLane task = new DynamicTaskPushLane(player.Team);
                            task._taskData._excutePlayers.Add(player);
                            task._taskData._mannerType = MOBATaskExecuteMannerType.VeryHigh;
                            task._taskData._targetIndex = (int)_mobaEvent._lane;
                            player.AssignTempTask(task, 20);
                        }
                    }
                }
            }
            else
            {
                foreach (var player in _opPlayers)
                {
                    if (!player.IsDead())
                        left++;
                }
                if (left >= 3)
                {
                    DebugManager.Log(_opPlayers[0]._side + "开始一个临时的强推任务");
                    foreach (var player in _opPlayers)
                    {
                        if (!player.IsDead())
                        {
                            DynamicTaskPushLane task = new DynamicTaskPushLane(player.Team);
                            task._taskData._excutePlayers.Add(player);
                            task._taskData._mannerType = MOBATaskExecuteMannerType.VeryHigh;
                            task._taskData._targetIndex = (int)_mobaEvent._lane;
                            player.AssignTempTask(task, 20);
                        }
                    }
                }
            }
        }

        //团战结束会改变场上局势
        if (_mobaEvent._type == MobaEventController.EventType.Combat)
        {
            if(MobaGame.Instance.EventController.InLate)
            {
                //如果后期团战防守方获胜会强制清除两格内的敌方小兵
                if ((IsPlayerAttack && !playerWin) || (!IsPlayerAttack && playerWin))
                {
                    foreach (var player in playerWin ? _selfPlayers : _opPlayers)
                    {
                        if (!player.IsDead())
                        {
                            player._game._map._creepManager.ClearRangeCreep(player.Position, 2, player._sideD);
                            DebugManager.Log("如果后期团战防守方获胜会强制清除两格内的敌方小兵");
                            break;
                        }
                    }
                }
            }

            MobaGame.Instance.EventController.ChangeStrategy();
        }

        Utility.SetActive(_btnQuickFinish.gameObject, false);
        Utility.SetActive(_btnBack.gameObject, true);

        if (MobaGame.Instance._tickNoWaitTime)
        {
            OnClickBack();
        }

        yield break;
    }
}
