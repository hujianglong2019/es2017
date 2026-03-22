using UnityEngine;
using System;
using System.Collections.Generic;
using XL.Game.Language;

[Serializable]
public class EMMsgData
{
    public int personID;
    public string title;
    public string content;

    public EMDialogDataType dialogType;
}


[Serializable]
public class EMEventManager
{
    [Serializable]
    public class EventCoolDown
    {
        public EMEventID id;
        public int cd;

        public EventCoolDown(EMEventID id, int cd)
        {
            this.id = id;
            this.cd = cd;
        }
    }

    private List<EventCoolDown> _eventCooldown;

    [NonSerialized]
    private EMTeamMember _member;

    [NonSerialized]
    private EMTeam _team;

    public EMEventManager()
    {
        _eventCooldown = new List<EventCoolDown>();
    }

    public void ContinueTeam(EMTeam team)
    {
        _team = team;
        UpdateCoolDown();

        foreach (var e in LuaManager.Instance._cfgEvents)
        {
            if (null == _eventCooldown.Find((n) => (n.id == e.Key)) && e.Value.type == EMEventType.Team)
            {
                if (EventCheck(e.Value))
                {
                    if (_team.EventBegin(e.Value))
                    {
                        _eventCooldown.Add(new EventCoolDown(e.Key, e.Value.cooldown));
                        foreach (var item in LuaManager.Instance.GetCfgEventShareCD(e.Value))
                        {
                            _eventCooldown.Add(new EventCoolDown(item.id, e.Value.cooldown));
                        }
                    }
                }
            }
        }
    }

    public void ContinueMember(EMTeamMember member)
    {
        _member = member;
        UpdateCoolDown();

        foreach (var e in LuaManager.Instance._cfgEvents)
        {
            if (null == _eventCooldown.Find((n) => (n.id == e.Key)) && e.Value.type == EMEventType.Member)
            {
                if (EventCheck(e.Value))
                {
                    if (_member.EventBegin(e.Value))
                    {
                        _eventCooldown.Add(new EventCoolDown(e.Key, e.Value.cooldown));
                        foreach (var item in LuaManager.Instance.GetCfgEventShareCD(e.Value))
                        {
                            _eventCooldown.Add(new EventCoolDown(item.id, e.Value.cooldown));
                        }
                    }
                }
            }
        }
    }


    public void TriggleMemberEvent(EMTeamMember member, EMEventID eventID)
    {
        _member = member;
        UpdateCoolDown();

        foreach (var e in LuaManager.Instance._cfgEvents)
        {
            if (e.Value.id == eventID)
            {
                if (_member.EventBegin(e.Value))
                {
                    _eventCooldown.Add(new EventCoolDown(e.Key, e.Value.cooldown));
                    foreach (var item in LuaManager.Instance.GetCfgEventShareCD(e.Value))
                    {
                        _eventCooldown.Add(new EventCoolDown(item.id, e.Value.cooldown));
                    }
                }
            }
        }
    }

    public void TriggleAllMemberEvent(EMTeamMember member)
    {
        _member = member;
        UpdateCoolDown();

        foreach (var e in LuaManager.Instance._cfgEvents)
        {
            if (_member.EventBegin(e.Value))
            {
                _eventCooldown.Add(new EventCoolDown(e.Key, e.Value.cooldown));
                foreach (var item in LuaManager.Instance.GetCfgEventShareCD(e.Value))
                {
                    _eventCooldown.Add(new EventCoolDown(item.id, e.Value.cooldown));
                }
            }
        }
    }

    void UpdateCoolDown()
    {
        if (null == _eventCooldown)
            _eventCooldown = new List<EventCoolDown>();

        for (int i = _eventCooldown.Count - 1; i >= 0; i--)
        {
            _eventCooldown[i].cd--;
            if (_eventCooldown[i].cd < 0)
            {
                _eventCooldown.RemoveAt(i);
            }
        }
    }

    public void Continue(EMEventType eventType)
    {
        //世界事件
        UpdateCoolDown();

        foreach (var e in LuaManager.Instance._cfgEvents)
        {
            if (null == _eventCooldown.Find((n) => (n.id == e.Key)) && e.Value.type == eventType)
            {
                if (EventCheck(e.Value))
                {
                    //满足触发的话 开始计入CD 并发送对应事件邮件

                    SendEventEmail(e.Value);
                    _eventCooldown.Add(new EventCoolDown(e.Key, e.Value.cooldown));
                    foreach (var item in LuaManager.Instance.GetCfgEventShareCD(e.Value))
                    {
                        _eventCooldown.Add(new EventCoolDown(item.id, e.Value.cooldown));
                    }
                }
            }
        }

        //玩家队伍事件
        EMTeam team = GameManager.Instance._game.GetPlayerTeam();
        team.ContinueEvent();

        //玩家选手事件
        foreach (var m in team._data.members)
        {
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(m);
            member.ContinueEvent();
        }
    }

    bool EventCheck(LuaManager.CfgEvent eventData)
    {
        //条件检查
        for (int i = 0; i < eventData.conditions.Count; i++)
        {
            switch (eventData.conditions[i].condition)
            {
                case EMEventCondition.ClubMoneyLess:
                    float value = float.Parse(eventData.conditions[i].para[0]);
                    if (GameManager.Instance._game._finance.CirculatingFund >= value)
                        return false;
                    break;
                case EMEventCondition.MemberIsEndorsing:
                    if (null == _member || GameManager.Instance._game._peripheralProductManager.GetEndsoringProductByMember(_member._data.id) == null)
                    {
                        return false;
                    }
                    break;
                case EMEventCondition.OnCupWay://TODO: Complete ME
                    Debug.LogError("TODO: Complete Me OnCupWay");
                    return false;
                    break;
                case EMEventCondition.TeamCompetitionCountMoreE://TODO: Complete ME
                    Debug.LogError("TODO: Complete Me TeamCompetitionCountMoreE");
                    return false;
                    break;
                case EMEventCondition.TeamLeagueRankLessE://TODO: Complete ME
                    Debug.LogError("TODO: Complete Me TeamLeagueRankLessE");
                    return false;
                    break;
                case EMEventCondition.TeamLosestreakMoreE://TODO: Complete ME
                    Debug.LogError("TODO: Complete Me TeamLosestreakMoreE");
                    return false;
                    break;
                case EMEventCondition.MemberAgeMoreE:
                    if (null == _member || _member.Age < int.Parse(eventData.conditions[i].para[0]))
                        return false;
                    break;
                case EMEventCondition.TeamMemberCountLess:
                    int p1 = int.Parse(eventData.conditions[i].para[0]);
                    if (null == _team || _team._data.members.Count >= p1)
                        return false;
                    break;
                case EMEventCondition.TeamMemberStateBad://TODO: Complete ME
                    Debug.LogError("TODO: Complete Me TeamMemberStateBad");
                    return false;
                    break;
                case EMEventCondition.MemberSalaryLow:
                    float a = float.Parse(eventData.conditions[i].para[0]);
                    if (null == _member || _member.HaveAngryEmotion() || _member.CurrentContract.salary > _member.MinExpectSalary * a)
                    {
                        return false;
                    }
                    break;
                case EMEventCondition.MemberLowAppearance:
                    if (null == _member || _member.HaveAngryEmotion())
                        return false;

                    if (_member.LastMonthAppearanceRate >= _member.ExpectAppearanceRate)
                        return false;

                    break;

                case EMEventCondition.MemberDisappointSellPlayer:
                    if (_member == null || _member.HaveAngryEmotion())
                        return false;

                    List<LuaManager.CfgTeamMemberClaim> teamMemberClaim = new List<LuaManager.CfgTeamMemberClaim>();
                    for (int k = 0; k < _member._data.TeamClaim.Length; k++)
                    {
                        LuaManager.CfgTeamMemberClaim claim = LuaManager.Instance.GetTeamMemberClaim(_member._data.TeamClaim[k]);
                        if (claim.type == EMTeamMemberClaimType.TeamMember)
                            teamMemberClaim.Add(LuaManager.Instance.GetTeamMemberClaim(_member._data.TeamClaim[k]));
                    }

                    bool discontentForMember = false;
                    foreach (var claim in teamMemberClaim)
                    {
                        if (!EMTeamMember.IsClaimAchieve(_member, _member.GetTeam(), claim) && null == _member._eventEmotion.Find((n) => (n.param == claim.id)))
                        {
                            discontentForMember = true;
                            break;
                        }
                    }

                    if (!discontentForMember)
                        return false;

                    break;
                case EMEventCondition.MemberPotentialIsFull:
                    if (null == _member || !_member.PotentialIsFull)
                    {
                        return false;
                    }
                    break;
                case EMEventCondition.MemberPotentialAvaliable:
                    if (null == _member || _member.upgradeData.state != MemberUpgradeState.Avaliable)
                    {
                        return false;
                    }
                    break;
                case EMEventCondition.MemberPotentialMade:
                    if (null == _member || _member.upgradeData.state != MemberUpgradeState.Success)
                    {
                        return false;
                    }
                    break;
                case EMEventCondition.MemberJoinedInDays:
                    if (null == _member)
                        return false;
                    if ((GameManager.Instance._game.CurrentDate - _member.CurrentContract.StartDate).Days < int.Parse(eventData.conditions[i].para[0]))
                        return false;
                    break;
                case EMEventCondition.DayRequire:
                    int day = int.Parse(eventData.conditions[i].para[0]);
                    if (GameManager.Instance._game.CurrentDate.Day != day)
                        return false;
                    break;
                case EMEventCondition.MonthRequire:
                    int month = int.Parse(eventData.conditions[i].para[0]);
                    if (GameManager.Instance._game.CurrentDate.Month != month)
                        return false;
                    break;
                case EMEventCondition.MemberHaveDiscontent:
                    if (null == _member || !_member.HaveNoWaitAndSeeDiscontent())
                    {
                        return false;
                    }
                    break;
                case EMEventCondition.MemberHaveDiscontentMonth:
                    if (null == _member || !_member.HaveNoWaitAndSeeDiscontent())
                    {
                        return false;
                    }
                    else
                    {
                        DateTime now = GameManager.Instance._game.CurrentDate;
                        int randomDay = Utility.Random(new System.Random(_member._data.id + now.Month + (int)EMEventCondition.MemberHaveDiscontentMonth), 1, DateTime.DaysInMonth(now.Year, now.Month) + 1);
                        if (now.Day != randomDay)
                            return false;
                    }
                    break;
                case EMEventCondition.MemberHaveAngry:
                    if (null == _member || !_member.HaveAngryEmotion())
                    {
                        return false;
                    }
                    break;
                case EMEventCondition.MemberHaveAngryMonth:
                    if (null == _member || !_member.HaveAngryEmotion())
                    {
                        return false;
                    }
                    else
                    {
                        DateTime now = GameManager.Instance._game.CurrentDate;
                        int randomDay = Utility.Random(new System.Random(_member._data.id + now.Month + (int)EMEventCondition.MemberHaveAngryMonth), 1, DateTime.DaysInMonth(now.Year, now.Month) + 1);
                        if (now.Day != randomDay)
                            return false;
                    }
                    break;
                case EMEventCondition.MemberNotBadRelationAndIs:
                    if (null == _member)
                        return false;

                    if (_member._badRelationFlag > 0)
                        return false;

                    EMTeam team = _member.GetTeam();
                    if (null == team)
                        return false;

                    bool enable = false;
                    int relationParam = int.Parse(eventData.conditions[i].para[0]);
                    foreach (var m in team._data.members)
                    {
                        if (m != _member._data.id)
                        {
                            EMTeamMember member = GameManager.Instance._game.GetTeamMember(m);
                            if (member._badRelationFlag == 0 && (int)member.GetTeamMemberRelationState(_member) == relationParam)
                            {
                                enable = true;
                                break;
                            }
                        }
                    }

                    if (!enable)
                        return false;

                    break;
                case EMEventCondition.MemberNotBadRelationAndIsMonth:
                    if (null == _member)
                        return false;

                    if (_member._badRelationFlag > 0)
                        return false;

                    EMTeam teamMonth = _member.GetTeam();
                    if (null == teamMonth)
                        return false;

                    DateTime nowMonth = GameManager.Instance._game.CurrentDate;
                    int randomDayMonth = Utility.Random(new System.Random(_member._data.id + nowMonth.Month + (int)EMEventCondition.MemberNotBadRelationAndIsMonth), 1, DateTime.DaysInMonth(nowMonth.Year, nowMonth.Month) + 1);
                    if (nowMonth.Day != randomDayMonth)
                        return false;

                    bool enableMonth = false;
                    int relationParamMonth = int.Parse(eventData.conditions[i].para[0]);
                    foreach (var m in teamMonth._data.members)
                    {
                        if (m != _member._data.id)
                        {
                            EMTeamMember member = GameManager.Instance._game.GetTeamMember(m);
                            if (member._badRelationFlag == 0 && (int)member.GetTeamMemberRelationState(_member) == relationParamMonth)
                            {
                                enableMonth = true;
                                break;
                            }
                        }
                    }

                    if (!enableMonth)
                        return false;

                    break;
                case EMEventCondition.MemberSalaryLowMonth:
                    if (null == _member)
                    {
                        return false;
                    }
                    else
                    {
                        float param = float.Parse(eventData.conditions[i].para[0]);
                        if (_member.CurrentContract.salary > _member.MinExpectSalary * param)
                            return false;

                        DateTime now = GameManager.Instance._game.CurrentDate;
                        int randomDay = Utility.Random(new System.Random(_member._data.id + now.Month + (int)EMEventCondition.MemberSalaryLowMonth), 1, DateTime.DaysInMonth(now.Year, now.Month) + 1);
                        if (now.Day != randomDay)
                            return false;
                    }
                    break;
                case EMEventCondition.MemberHaveTargetDiscontent:
                    if (null == _member)
                        return false;
                    else
                    {
                        if (!_member.IsHaveDiscontent((EventEmotionType)Enum.Parse(typeof(EventEmotionType), eventData.conditions[i].para[0])))
                        {
                            return false;
                        }
                    }
                    break;
                case EMEventCondition.MemberNotHaveTargetDiscontent:
                    if (null == _member)
                        return false;
                    else
                    {
                        if (_member.IsHaveDiscontent((EventEmotionType)Enum.Parse(typeof(EventEmotionType), eventData.conditions[i].para[0])))
                        {
                            return false;
                        }
                    }
                    break;
                case EMEventCondition.MemberHaveCharacteristic:
                    if (null == _member)
                        return false;
                    else
                    {
                        if(!_member.IsHaveTargetCharacteristic(int.Parse(eventData.conditions[i].para[0])))
                        {
                            return false;
                        }
                    }
                    break;
                case EMEventCondition.MemberIsTraining:
                    if (null == _member)
                        return false;
                    else
                    {
                        if (!GameManager.Instance._game._trainingManager.IsMemberTraining(_member._data.id))
                        {
                            return false;
                        }
                    }
                    break;
                case EMEventCondition.DayBeforeCup:
                    DateTime dayBeforeCupDate = GameManager.Instance._game.CurrentDate;
                    bool isDayBeforeCup = false;
                    foreach (var cup in GameManager.Instance._game._cup)
                    {
                        if(cup.playerJoin && cup.isFirstDay(dayBeforeCupDate.AddDays(1)))
                        {
                            isDayBeforeCup = true;
                            break;
                        }
                    }
                    if(!isDayBeforeCup)
                        return false;
                    break;
                case EMEventCondition.TeamHaveCharacteristic:
                    if (null == _team)
                    {
                        return false;
                    }

                    bool teamHaveCharacteristic = false;
                    foreach (var m in _team._data.members)
                    {
                        EMTeamMember member = GameManager.Instance._game.GetTeamMember(m);
                        if(member.IsHaveTargetCharacteristic(int.Parse(eventData.conditions[i].para[0])))
                        {
                            teamHaveCharacteristic = true;
                            break;
                        }
                    }

                    if (!teamHaveCharacteristic)
                        return false;

                    break;
                case EMEventCondition.TeamHaveCharacteristicLessE:
                    if (null == _team)
                    {
                        return false;
                    }

                    int teamHaveCharacteristicLessECount = 0;
                    foreach (var m in _team._data.members)
                    {
                        EMTeamMember member = GameManager.Instance._game.GetTeamMember(m);
                        if (member.IsHaveTargetCharacteristic(int.Parse(eventData.conditions[i].para[0])))
                        {
                            teamHaveCharacteristicLessECount++;
                        }
                    }

                    if (teamHaveCharacteristicLessECount > int.Parse(eventData.conditions[i].para[1]))
                        return false;

                    break;
                case EMEventCondition.TeamHaveCharacteristicMoreE:
                    if (null == _team)
                    {
                        return false;
                    }

                    int teamHaveCharacteristicMoreECount = 0;
                    foreach (var m in _team._data.members)
                    {
                        EMTeamMember member = GameManager.Instance._game.GetTeamMember(m);
                        if (member.IsHaveTargetCharacteristic(int.Parse(eventData.conditions[i].para[0])))
                        {
                            teamHaveCharacteristicMoreECount++;
                        }
                    }

                    if (teamHaveCharacteristicMoreECount < int.Parse(eventData.conditions[i].para[1]))
                        return false;

                    break;
            }
        }

        //触发判定
        if (Utility.RandomValid(GameManager.Instance._random, 0, 1, eventData.probability))
        {
            //处理立刻生效的Effect
            for (int i = 0; i < eventData.immediateEffects.Count; i++)
            {
                TakeEffect(eventData, eventData.immediateEffects[i], null, _member);
            }
            return true;
        }

        return false;
    }

    public void TakeEffect(LuaManager.CfgEvent eventData, LuaManager.CfgEvent.Effect effect, System.Random random = null, EMTeamMember member = null)
    {
        if (null == _team)
            _team = GameManager.Instance._game.GetPlayerTeam();

        if (null == random)
            random = GameManager.Instance._random;

        switch (effect.effect)
        {
            case EMEventEffect.AddMemberMorale:
                if (null != member)
                {
                    member.AddBaseMorale(Utility.Random(random, float.Parse(effect.para[0]), float.Parse(effect.para[1])), eventData.name);
                }
                break;
            case EMEventEffect.AddMemberPotential:
                Debug.LogError("TODO: Complete Me AddMemberPotential");
                break;
            case EMEventEffect.AllMemberFansCount:
                foreach (var m in _team._data.members)
                {
                    EMTeamMember mem = GameManager.Instance._game.GetTeamMember(m);
                    int memberFansCount = (int)(mem._data.fans * Utility.Random(random, float.Parse(effect.para[0]), float.Parse(effect.para[1])));
                    mem._data.fans += memberFansCount;
                }
                break;
            case EMEventEffect.AllMemberState:
                Debug.LogError("TODO: Complete Me AllMemberState");
                break;
            case EMEventEffect.ClubFavorability:
                GameManager.Instance._game._mediaPublicityManager._mediaImpression[2] += Utility.Random(random, int.Parse(effect.para[0]), int.Parse(effect.para[1]) + 1);
                break;
            case EMEventEffect.FansFavorability:
                GameManager.Instance._game._mediaPublicityManager._mediaImpression[3] += Utility.Random(random, int.Parse(effect.para[0]), int.Parse(effect.para[1]) + 1);
                break;
            case EMEventEffect.MediaFavorability:
                GameManager.Instance._game._mediaPublicityManager._mediaImpression[0] += Utility.Random(random, int.Parse(effect.para[0]), int.Parse(effect.para[1]) + 1);
                break;
            case EMEventEffect.FriendlyMatch:
                Debug.LogError("TODO: Complete Me FriendlyMatch");
                break;
            case EMEventEffect.Loan:
                Debug.LogError("TODO: Complete Me Loan");
                break;
            case EMEventEffect.LoanRate:
                Debug.LogError("TODO: Complete Me LoanRate");
                break;
            case EMEventEffect.MemberFansCount:
                if (null != member)
                {
                    int memberFansCount = (int)(member._data.fans * Utility.Random(random, float.Parse(effect.para[0]), float.Parse(effect.para[1])));
                    member._data.fans += memberFansCount;
                }
                break;
            case EMEventEffect.MemberState:
                Debug.LogError("TODO: Complete Me MemberState");
                break;
            case EMEventEffect.MoneyBaseOnCurrent:
                float moneyCurrent = GameManager.Instance._game._finance.CirculatingFund * Utility.Random(random, float.Parse(effect.para[0]), float.Parse(effect.para[1]));
                if (moneyCurrent > 0)
                    GameManager.Instance._game._finance.Income(GameManager.Instance._game.CurrentDate, eventData.name, Convert.ToInt64(moneyCurrent), TransactionItem.IncomeType.OtherIn);
                else if (moneyCurrent < 0)
                    GameManager.Instance._game._finance.Expense(GameManager.Instance._game.CurrentDate, eventData.name, Convert.ToInt64(moneyCurrent), TransactionItem.ExpensesType.OtherOut);
                break;
            case EMEventEffect.MoneyBaseOnLeagueLevel:
                float moneyLeague = GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().Const.level * Utility.Random(random, float.Parse(effect.para[0]), float.Parse(effect.para[1]));
                if (moneyLeague > 0)
                    GameManager.Instance._game._finance.Income(GameManager.Instance._game.CurrentDate, eventData.name, Convert.ToInt64(moneyLeague), TransactionItem.IncomeType.OtherIn);
                else if (moneyLeague < 0)
                    GameManager.Instance._game._finance.Expense(GameManager.Instance._game.CurrentDate, eventData.name, Convert.ToInt64(moneyLeague), TransactionItem.ExpensesType.OtherOut);
                break;
            case EMEventEffect.NewMemberJoin:
                if (_team._data.members.Count < 10)
                {
                    EMTeamMember newMember = GameManager.Instance._game._regenManager.CreateTeamMember(_team._data.game, _team.GetCurrentLeague().Const.division, _team._data.randomMembers[Utility.Random(random, 0, _team._data.randomMembers.Length)]);
                    newMember.TransferToTeam(_team._data.id, 2, true);
                }
                break;
            case EMEventEffect.RandomMemberPhysicalHurt:
                Debug.LogError("TODO: Complete Me RandomMemberPhysicalHurt");
                break;
            case EMEventEffect.StartDialog:
                break;
            case EMEventEffect.StopEndorsement:
                Debug.LogError("TODO: Complete Me StopEndorsement");
                break;
            case EMEventEffect.AllMemberMorale:
                if (null != member)
                {
                    EMTeam t = member.GetTeam();
                    if (null != t)
                    {
                        foreach (var m in t._data.members)
                        {
                            EMTeamMember mem = GameManager.Instance._game.GetTeamMember(m);
                            mem.AddBaseMorale(Utility.Random(random, float.Parse(effect.para[0]), float.Parse(effect.para[1])), eventData.name);
                        }
                    }
                }
                else
                {
                    foreach (var m in _team._data.members)
                    {
                        EMTeamMember mem = GameManager.Instance._game.GetTeamMember(m);
                        mem.AddBaseMorale(Utility.Random(random, float.Parse(effect.para[0]), float.Parse(effect.para[1])), eventData.name);
                    }
                }
                break;
            case EMEventEffect.MemberBadRelationAndMorale:
                if (null != member)
                {
                    EMTeam t = member.GetTeam();
                    if (null != t)
                    {
                        int param = -10;
                        foreach (var item in eventData.conditions)
                        {
                            if (item.condition == EMEventCondition.MemberNotBadRelationAndIs || item.condition == EMEventCondition.MemberNotBadRelationAndIsMonth)
                            {
                                param = int.Parse(item.para[0]);
                                break;
                            }
                        }

                        foreach (var m in t._data.members)
                        {
                            if (m != member._data.id)
                            {
                                EMTeamMember mem = GameManager.Instance._game.GetTeamMember(m);
                                if (mem._badRelationFlag == 0 && (int)mem.GetTeamMemberRelationState(member) == param)
                                {
                                    mem._badRelationFlag = int.Parse(effect.para[2]);
                                    mem._badRelationTarget = member._data.id;
                                    member._badRelationFlag = mem._badRelationFlag;
                                    member._badRelationTarget = m;
                                    int morale = Utility.Random(random, int.Parse(effect.para[0]), int.Parse(effect.para[1]) + 1);
                                    mem.AddBaseMorale(morale, eventData.name);
                                    member.AddBaseMorale(morale, eventData.name);
                                    break;
                                }
                            }
                        }
                    }
                }
                break;
            case EMEventEffect.AddMemberEndurance:
                if (null != member)
                {
                    member.AddEndurance(Utility.Random(random, int.Parse(effect.para[0]), int.Parse(effect.para[1]) + 1));
                }
                break;
            case EMEventEffect.MemberEmotion:
                if (null != member)
                {
                    member.EmotionChange(EmotionType.All, (EmotionState)Enum.Parse(typeof(EmotionState), effect.para[0]), int.Parse(effect.para[1]), eventData.name);
                }
                break;
            case EMEventEffect.StopTraining:
                if (null != member)
                {
                    GameManager.Instance._game._trainingManager.StopPlayerTrainingPlan(member._data.id);
                }
                break;
            case EMEventEffect.StopTrainingAndRecover:
                if (null != member)
                {
                    TrainingData dataTrain = GameManager.Instance._game._trainingManager.GetTraningData(member._data.id);
                    LuaManager.CfgTrainingData cfgTrain = LuaManager.Instance.GetTrainingPlanData(dataTrain._trainingPlan.id);
                    if(null != cfgTrain)
                    {
                        member.AddEndurance(Mathf.FloorToInt(cfgTrain.enduranceCost * (1 - (GameManager.Instance._game.CurrentDate - dataTrain._trainingPlan.startTime).Days / (float)dataTrain._trainingPlan.days)));
                    }

                    GameManager.Instance._game._trainingManager.StopPlayerTrainingPlan(member._data.id);
                }
                break;
            case EMEventEffect.PlusTraining:
                if(null != member)
                {
                    TrainingData dataTrain = GameManager.Instance._game._trainingManager.GetTraningData(member._data.id);
                    if(dataTrain._trainingPlan.id > 0)
                    {
                        dataTrain._trainingPlan.effect = float.Parse(effect.para[0]);
                    }
                }
                break;
            case EMEventEffect.Condition: //TODO ???
                Debug.LogError("TODO: Complete Me Condition");
                break;
            case EMEventEffect.AddAllMemberEndurance:
                if (null != member)
                {
                    EMTeam t = member.GetTeam();
                    if (null != t)
                    {
                        foreach (var m in t._data.members)
                        {
                            EMTeamMember mem = GameManager.Instance._game.GetTeamMember(m);
                            mem.AddEndurance(Utility.Random(random, int.Parse(effect.para[0]), int.Parse(effect.para[1]) + 1));
                        }
                    }
                }
                else
                {
                    foreach (var m in _team._data.members)
                    {
                        EMTeamMember mem = GameManager.Instance._game.GetTeamMember(m);
                        mem.AddEndurance(Utility.Random(random, int.Parse(effect.para[0]), int.Parse(effect.para[1]) + 1));
                    }
                }
                break;
            case EMEventEffect.RandomMemberAbility:
                if (null != member)
                {
                    List<int> abilityIndex = new List<int>();
                    for (int i = 0; i < member._data.abilityNew.Length; i++)
                    {
                        abilityIndex.Add(i);
                    }

                    for (int i = 0; i < int.Parse(effect.para[0]); i++)
                    {
                        int index = abilityIndex[Utility.Random(random, 0, abilityIndex.Count)];
                        abilityIndex.Remove(index);
                        member._data.abilityNew[index] += Utility.Random(random, float.Parse(effect.para[1]), float.Parse(effect.para[2]));
                        member._data.abilityNew[index] = Mathf.Clamp(member._data.abilityNew[index], 0, 100);
                    }
                }
                break;
            case EMEventEffect.RandomMemberTakeEffect:
                int randomCount = Utility.Random(random, int.Parse(effect.para[0]), int.Parse(effect.para[1]) + 1);
                List<int> randomMembers = new List<int>();
                
                randomMembers.AddRange(_team._data.members);

                for (int i = randomCount; i < _team._data.members.Count; i++)
                {
                    randomMembers.RemoveAt(Utility.Random(random, 0, randomMembers.Count));
                }

                LuaManager.CfgEvent.Effect newEffect = new LuaManager.CfgEvent.Effect();
                newEffect.effect = (EMEventEffect)Enum.Parse(typeof(EMEventEffect), effect.para[2]);
                newEffect.para = new List<string>();
                for (int i = 3; i < effect.para.Count; i++)
                    newEffect.para.Add(effect.para[i]);

                foreach (var mem in randomMembers)
                {
                    EMTeamMember randomMember = GameManager.Instance._game.GetTeamMember(mem);

                    TakeEffect(eventData, newEffect, random, randomMember);
                }
                
                break;
        }

    }

    public void SendEventEmail(LuaManager.CfgEvent eventData)
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = eventData.name;
        em.category = EmailCategory.Team;
        em.tpye = EmailType.Event;
        em.bMustResponed = true;
        em.content = "";
        object[] data = new object[4];
        data[0] = Utility.Clone(eventData);
        data[1] = DateTime.UtcNow.Millisecond;
        data[2] = _member;
        data[3] = null;
        em.data = data;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    public void AddCooldown(EMEventID id, int cd)
    {
        if (null == _eventCooldown)
        {
            _eventCooldown = new List<EventCoolDown>();
        }
        EventCoolDown cooldown = _eventCooldown.Find((c) => (c.id == id));
        if (cooldown != null)
        {
            cooldown.cd = cd > cooldown.cd ? cd : cooldown.cd;
        }
        else
        {
            _eventCooldown.Add(new EventCoolDown(id, cd));
        }
    }


    public static string GetEffectDesc(LuaManager.CfgEvent eventData, LuaManager.CfgEvent.Effect effect, System.Random random = null, EMTeamMember member = null, EMTeam _team = null)
    {
        string value = "";

        if (null == _team)
            _team = GameManager.Instance._game.GetPlayerTeam();

        if (null == random)
            random = GameManager.Instance._random;

        switch (effect.effect)
        {
            case EMEventEffect.AddMemberMorale:
                if (null != member)
                {
                    float change = Utility.Random(random, float.Parse(effect.para[0]), float.Parse(effect.para[1]));
                    value = Language.Instance.GetText("STRINGS.GAME_EVENT.EFFECT.MORALE_0S") + "    " + (change > 0 ? "+" : "") + change.ToString("0.0");
                }
                break;
            case EMEventEffect.AddMemberPotential:
                Debug.LogError("TODO: Complete Me AddMemberPotential");
                break;
            case EMEventEffect.AllMemberFansCount:
                value = float.Parse(effect.para[0]) > 0 ? Language.Instance.GetText("STRINGS.GAME_EVENT.EFFECT.ALLTEAMMEMBER_FANS_ADD") : Language.Instance.GetText("STRINGS.GAME_EVENT.EFFECT.ALLTEAMMEMBER_FANS_REDUCE");
                break;
            case EMEventEffect.AllMemberState:
                Debug.LogError("TODO: Complete Me AllMemberState");
                break;
            case EMEventEffect.ClubFavorability:
                float clubFavorability = Utility.Random(random, int.Parse(effect.para[0]), int.Parse(effect.para[1]) + 1);
                value = Language.Instance.GetText("STRINGS.GAME_EVENT.EFFECT.CLUB_FAVORABILITY") + "    " + (clubFavorability > 0 ? "+" : "") + clubFavorability;
                break;
            case EMEventEffect.FansFavorability:
                float fansFavorability = Utility.Random(random, int.Parse(effect.para[0]), int.Parse(effect.para[1]) + 1);
                value = Language.Instance.GetText("STRINGS.GAME_EVENT.EFFECT.FANS_FAVORABILITY") + "    " + (fansFavorability > 0 ? "+" : "") + fansFavorability;
                break;
            case EMEventEffect.MediaFavorability:
                float mediaFavorability = Utility.Random(random, int.Parse(effect.para[0]), int.Parse(effect.para[1]) + 1);
                value = Language.Instance.GetText("STRINGS.GAME_EVENT.EFFECT.MEDIA_FAVORABILITY") + "    " + (mediaFavorability > 0 ? "+" : "") + mediaFavorability;
                break;
            case EMEventEffect.FriendlyMatch:
                Debug.LogError("TODO: Complete Me FriendlyMatch");
                break;
            case EMEventEffect.Loan:
                Debug.LogError("TODO: Complete Me Loan");
                break;
            case EMEventEffect.LoanRate:
                Debug.LogError("TODO: Complete Me LoanRate");
                break;
            case EMEventEffect.MemberFansCount:
                int memberFansCount = (int)(member._data.fans * Utility.Random(random, float.Parse(effect.para[0]), float.Parse(effect.para[1])));
                //value = Language.Instance.GetText("word.followers") + "    " + (memberFansCount > 0 ? "+" : "") + memberFansCount;
                value = Language.Instance.GetText("STRINGS.GAME_EVENT.EFFECT.FANS") + "    " + (memberFansCount > 0 ? "↑" : "↓");
                break;
            case EMEventEffect.MemberState:
                Debug.LogError("TODO: Complete Me MemberState");
                break;
            case EMEventEffect.MoneyBaseOnCurrent:
                value = Language.Instance.GetText("STRINGS.GAME_EVENT.EFFECT.FUNDS") + "    " + Utility.GetMoneyWithSymbol((long)(GameManager.Instance._game._finance.CirculatingFund * Utility.Random(random, float.Parse(effect.para[0]), float.Parse(effect.para[1]))), GameConst.CurrencyType());
                break;
            case EMEventEffect.MoneyBaseOnLeagueLevel:
                value = Language.Instance.GetText("STRINGS.GAME_EVENT.EFFECT.FUNDS") + "    " + Utility.GetMoneyWithSymbol((long)(GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().Const.level * Utility.Random(random, float.Parse(effect.para[0]), float.Parse(effect.para[1]))), GameConst.CurrencyType());
                break;
            case EMEventEffect.NewMemberJoin:
                Debug.LogError("TODO: Complete Me NewMemberJoin");
                break;
            case EMEventEffect.RandomMemberPhysicalHurt:
                Debug.LogError("TODO: Complete Me RandomMemberPhysicalHurt");
                break;
            case EMEventEffect.StartDialog:
                break;
            case EMEventEffect.StopEndorsement:
                Debug.LogError("TODO: Complete Me StopEndorsement");
                break;
            case EMEventEffect.AllMemberMorale:
                float allMemberMorale = Utility.Random(random, int.Parse(effect.para[0]), int.Parse(effect.para[1]) + 1);
                value = Language.Instance.GetText("STRINGS.GAME_EVENT.EFFECT.ALLMORALE") + "    " + (allMemberMorale > 0 ? "+" : "") + allMemberMorale;
                break;
            case EMEventEffect.MemberBadRelationAndMorale:
                if (null != member)
                {
                    EMTeam t = member.GetTeam();
                    if (null != t)
                    {
                        float morale = Utility.Random(random, float.Parse(effect.para[0]), float.Parse(effect.para[1]));
                        value = string.Format(Language.Instance.GetText("STRINGS.GAME_EVENT.EFFECT.MORALE_0S"), member._data.nickName) + "    " + (morale > 0 ? "+" : "") + morale.ToString("0.0") + "\n";
                        int param = -10;
                        foreach (var item in eventData.conditions)
                        {
                            if (item.condition == EMEventCondition.MemberNotBadRelationAndIs || item.condition == EMEventCondition.MemberNotBadRelationAndIsMonth)
                            {
                                param = int.Parse(item.para[0]);
                                break;
                            }
                        }

                        foreach (var m in t._data.members)
                        {
                            if (m != member._data.id)
                            {
                                EMTeamMember mem = GameManager.Instance._game.GetTeamMember(m);
                                if (mem._badRelationFlag == 0 && (int)mem.GetTeamMemberRelationState(member) == param)
                                {
                                    value += string.Format(Language.Instance.GetText("STRINGS.GAME_EVENT.EFFECT.MORALE_0S"), mem._data.nickName) + "    " + (morale > 0 ? "+" : "") + morale.ToString("0.0");
                                    break;
                                }
                            }
                        }
                    }
                } 
                break;
            case EMEventEffect.AddMemberEndurance:
                int addMemberEndurance = Utility.Random(random, int.Parse(effect.para[0]), int.Parse(effect.para[1]) + 1);
                value = Language.Instance.GetText("STRINGS.GAME_EVENT.EFFECT.ENDURANCE_0S") + "    " + (addMemberEndurance > 0 ? "+" : "") + addMemberEndurance;
                break;
            case EMEventEffect.MemberEmotion:
                value = Language.Instance.GetText("STRINGS.GAME_EVENT.EFFECT.EMOTION_0S") + "    " + Language.Instance.GetText("STRINGS.CONFIG.EMOTION." + effect.para[0].ToUpper());
                break;
            case EMEventEffect.StopTraining:
                value = Language.Instance.GetText("STRINGS.GAME_EVENT.EFFECT.STOPTRAINING_0S");
                break;
            case EMEventEffect.StopTrainingAndRecover:
                value = Language.Instance.GetText("STRINGS.GAME_EVENT.EFFECT.STOPTRAINING_RECOVER_0S");
                break;
            case EMEventEffect.PlusTraining:
                value = string.Format(Language.Instance.GetText("STRINGS.GAME_EVENT.EFFECT.TRAINEFFECT_0S"), effect.para[0]);
                break;
            case EMEventEffect.Condition: //TODO ???
                break;
            case EMEventEffect.AddAllMemberEndurance:
                int addAllMemberEndurance = Utility.Random(random, int.Parse(effect.para[0]), int.Parse(effect.para[1]) + 1);
                value = Language.Instance.GetText("STRINGS.GAME_EVENT.EFFECT.ALLENDURANCE") + "    " + (addAllMemberEndurance > 0 ? "+" : "") + addAllMemberEndurance;
                break;
            case EMEventEffect.RandomMemberAbility:
                if (null != member)
                {
                    List<int> abilityIndex = new List<int>();
                    for (int i = 0; i < member._data.abilityNew.Length; i++)
                    {
                        abilityIndex.Add(i);
                    }

                    int count = int.Parse(effect.para[0]);
                    for (int i = 0; i < count; i++)
                    {
                        int index = abilityIndex[Utility.Random(random, 0, abilityIndex.Count)];
                        abilityIndex.Remove(index);
                        string ability = "";
                        if (GameManager.Instance._game.gameType == EMGameType.MOBA)
                        {
                            ability = ((EMGameAblilityMoba)(index + 1)).ToString();
                            float change = Utility.Random(random, float.Parse(effect.para[1]), float.Parse(effect.para[2]));
                            value += Language.Instance.GetText("STRINGS.CONFIG.MOBA_ABILITY." + ability) + "    " + (change > 0 ? "+" : "") + change + ((i == count - 1) ? "" : "\n");
                        }
                       
                        else
                        {
                            ability = ((EMGameAblilityFps)(index + 1)).ToString();
                            float change = Utility.Random(random, float.Parse(effect.para[1]), float.Parse(effect.para[2]));
                            value += Language.Instance.GetText("STRINGS.CONFIG.FPS_ABILITY." + ability) + "    " + (change > 0 ? "+" : "") + change + ((i == count - 1) ? "" : "\n");
                        }
                    }
                }
                break;

            case EMEventEffect.RandomMemberTakeEffect:
                int randomCount = Utility.Random(random, int.Parse(effect.para[0]), int.Parse(effect.para[1]) + 1);
                List<int> randomMembers = new List<int>();

                randomMembers.AddRange(_team._data.members);

                for (int i = randomCount; i < _team._data.members.Count; i++)
                {
                    randomMembers.RemoveAt(Utility.Random(random, 0, randomMembers.Count));
                }

                LuaManager.CfgEvent.Effect newEffect = new LuaManager.CfgEvent.Effect();
                newEffect.effect = (EMEventEffect)Enum.Parse(typeof(EMEventEffect), effect.para[2]);
                newEffect.para = new List<string>();
                for (int i = 3; i < effect.para.Count; i++)
                    newEffect.para.Add(effect.para[i]);

                foreach (var mem in randomMembers)
                {
                    EMTeamMember randomMember = GameManager.Instance._game.GetTeamMember(mem);

                    value += string.Format(GetEffectDesc(eventData, newEffect, random, randomMember), randomMember._data.nickName) + "\n";
                }

                break;
        }
        return value;
    }
}
