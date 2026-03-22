using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class EMStaffManager
{
    private int maxCoaches;
    private int _coachPositionNum; //教练位置解锁情况二进制数
    public int MaxCoaches { get { return maxCoaches; } } //已解锁教练位置数�?
    public bool IsCoachPositionUnlocked(int index) { return Utility.ContainBinary(_coachPositionNum, index); } //判断某一教练位置是否解锁
    private int maxObserver;
    private int _observerPositionNum; //观察员位置解锁情况二进制数
    public int MaxObserver { get { return maxObserver; } } //已解锁观察员位置数量
    public bool IsObserverPositionUnlocked(int index) { return Utility.ContainBinary(_observerPositionNum, index); } //判断某一观察员位置是否解锁
    public int GetRealObserverIndex(int baseIndex)
    {
        int index = -1;
        for (int i = 0; i < 5; i++)
        {
            if(IsObserverPositionUnlocked(i))
            {
                index++;
            }
            if(i == baseIndex)
            {
                return index;
            }
        }
        return 0;
    }

    public List<int> coaches; //已签约的教练
    public void AddCoach(int id)
    {
        if (!coaches.Contains(id))
            coaches.Add(id);
    }
    public List<int> observers; //已签约的观察�?
    public void AddObserver(int id)
    {
        if (!observers.Contains(id))
            observers.Add(id);
    }

    private int _coachRecruitWayNum;
    public int coachRecruitWayNum { get { return _coachRecruitWayNum; } } //教练招募方式数量
    private int _observerRecruitWayNum;
    public int observerRecruitWayNum { get { return _observerRecruitWayNum; } } //观察员招募方式数量

    public bool StaffIsRecruited(int id) { return coaches.Contains(id) || observers.Contains(id); }

    public bool MemberIsInvestigating(int member)
    {
        foreach (var item in observers)
        {
            EMStaff staff = GameManager.Instance._game.GetStaff(item);
            if (null != staff && staff is EMStaffObserver)
            {
                EMStaffObserver ob = staff as EMStaffObserver;
                foreach (var task in ob._investigateTask)
                {
                    if (task.target == member)
                        return true;
                }
            }
        }
        return false;
    }

    public bool CanRecruitCoach { get { return coaches.Count < MaxCoaches; } }
    public bool CanRecruitObserver { get { return observers.Count < MaxObserver; } }

    private int _observerRecruitID;
    public int ObserverRecruitID { get { return _observerRecruitID; } }
    private int _observerRecruitTime;
    public int ObserverRecruitTime { get { return _observerRecruitTime; } }

    private int _coachRecruitID;
    public int CoachRecruitID { get { return _coachRecruitID; } }
    private int _coachRecruitTime;
    public int CoachRecruitTime { get { return _coachRecruitTime; } }

    public void Init()
    {
        maxCoaches = 1;
        _coachPositionNum += 1 << 0;
        coaches = new List<int>();
        maxObserver = 1;
        _observerPositionNum += 1 << 0;
        observers = new List<int>();

        _coachRecruitWayNum = 1;
        _observerRecruitWayNum = 1;

        _teamBuildingPlan = new List<TeamBuildingPlan>();
        _teamBuildingAvaliable = new List<int>();
        _teamBuildingAvaliable.AddRange(LuaManager.Instance.GetInitialTeamBuilding());
        _defaultTeamBuildingCount = _teamBuildingAvaliable.Count;
    }

    public void RefreshNameList()
    {
        GameManager.Instance._game.RefreshFixedStaff();
    }

    public void Continue()
    {
        //职员栏位解锁判断
        List<int> coachPositionUnlock = new List<int>(), observerPositionUnlock = new List<int>();
        for (int i = 0; i < 2; i++) //教练
        {
            if (!IsCoachPositionUnlocked(i))
            {
                LuaManager.CfgTeamMemberClaim claim = LuaManager.Instance.GetTeamMemberClaim(LuaManager.Instance.GetStaffPositionUnlockClaim(EMStaffType.Coach).claim[i]);
                if (EMTeamMember.IsClaimAchieve(null, GameManager.Instance._game.GetPlayerTeam(), claim))
                {
                    maxCoaches += 1;
                    _coachPositionNum += 1 << i;
                    coachPositionUnlock.Add(i);
                }
            }
        }
        if (coachPositionUnlock.Count > 0)
            GameManager.Instance._game._emailManager.SendStaffPositionUnlock(EMStaffType.Coach, coachPositionUnlock);
        for (int i = 0; i < 5; i++) //观察员
        {
            if (!IsObserverPositionUnlocked(i))
            {
                LuaManager.CfgTeamMemberClaim claim = LuaManager.Instance.GetTeamMemberClaim(LuaManager.Instance.GetStaffPositionUnlockClaim(EMStaffType.Observer).claim[i]);
                if (EMTeamMember.IsClaimAchieve(null, GameManager.Instance._game.GetPlayerTeam(), claim))
                {
                    maxObserver += 1;
                    _observerPositionNum += 1 << i;
                    observerPositionUnlock.Add(i);
                }
            }
        }
        if(observerPositionUnlock.Count > 0)
            GameManager.Instance._game._emailManager.SendStaffPositionUnlock(EMStaffType.Observer, observerPositionUnlock);

        //招募方式解锁判断
        List<LuaManager.CfgStaffRecruit> coachRecruits = LuaManager.Instance.GetStaffRecruitList(GameManager.Instance._game.gameType, EMStaffType.Coach);
        for (int i = coachRecruitWayNum; i < coachRecruits.Count; i++)
        {
            if(EMTeamMember.IsClaimAchieve(null, GameManager.Instance._game.GetPlayerTeam(), coachRecruits[i].unlockWay))
            {
                _coachRecruitWayNum = i + 1;
                GameManager.Instance._game._emailManager.SendStaffRecruitUnlock(coachRecruits[i].id);
            }
        }
        List<LuaManager.CfgStaffRecruit> observerRecruits = LuaManager.Instance.GetStaffRecruitList(GameManager.Instance._game.gameType, EMStaffType.Observer);
        for (int i = observerRecruitWayNum; i < observerRecruits.Count; i++)
        {
            if (EMTeamMember.IsClaimAchieve(null, GameManager.Instance._game.GetPlayerTeam(), observerRecruits[i].unlockWay))
            {
                _observerRecruitWayNum = i + 1;
                GameManager.Instance._game._emailManager.SendStaffRecruitUnlock(observerRecruits[i].id);
            }
        }

        //观察员招�?
        if (_observerRecruitTime > 0)
        {
            _observerRecruitTime--;
            if(_observerRecruitTime <= 0)
            {
                RecruitResult(_observerRecruitID);
            }
        }

        //教练招募
        if (_coachRecruitTime > 0)
        {
            _coachRecruitTime--;
            if (_coachRecruitTime <= 0)
            {
                RecruitResult(_coachRecruitID);
            }
        }

        //职员个人模拟
        bool enterTransfer = GameManager.Instance._game.TransferDay() == 0;
        foreach (var staff in GameManager.Instance._game._staff)
        {
            if(!staff.Value.retire)
                staff.Value.Continue(enterTransfer);
            else
                staff.Value.ContinueRetire();
        }

        //年底时做退休检�?
        if(GameManager.Instance._game.CurrentDate.DayOfYear == 365)
        {
            HandleRetire();
        }

        //团建进行
        for (int i = _teamBuildingPlan.Count - 1; i >= 0; i--)
        {
            _teamBuildingPlan[i].time--;
            if(_teamBuildingPlan[i].time <= 0)
            {
                TeamBuildingComplete(_teamBuildingPlan[i]);
            }
        }
    }

    void HandleRetire()
    {
        foreach (var staff in GameManager.Instance._game._staff)
        {
            if(!staff.Value.retire && staff.Value._data.Age >= 75)
            {
                if (staff.Value.CurrentContract != null)
                    staff.Value.Terminate();
                staff.Value.Retire();
                //发职员退休邮�?
            }
        }
    }

    public void StartRecruit(LuaManager.CfgStaffRecruit recruit)
    {
        if(recruit.type == EMStaffType.Coach)
        {
            _coachRecruitID = recruit.id;
            _coachRecruitTime = recruit.time;
        }
        else if(recruit.type == EMStaffType.Observer)
        {
            _observerRecruitID = recruit.id;
            _observerRecruitTime = recruit.time;
        }
    }

    void RecruitResult(int id)
    {
        LuaManager.CfgStaffRecruit recruit = LuaManager.Instance.GetStaffRecruit(id);
        if(null != recruit)
        {
            List<int> staff = new List<int>();

            int mount = Utility.Random(GameManager.Instance._random, recruit.min, recruit.max);
            if(mount >= recruit.staffPool.Length)
            {
                staff.AddRange(recruit.staffPool);
                for(int i = staff.Count - 1; i >= 0; i --)
                {
                    EMStaff s = GameManager.Instance._game.GetStaff(staff[i]);
                    if (StaffIsRecruited(staff[i]) || s.retire)
                        staff.RemoveAt(i);
                }
            }
            else
            {
                List<int> pool = new List<int>(recruit.staffPool);
                for (int i = 0; i < mount; i++)
                {
                    int value = pool[Utility.Random(GameManager.Instance._random, 0, pool.Count)];
                    EMStaff s = GameManager.Instance._game.GetStaff(value);
                    if (!StaffIsRecruited(value) && !s.retire)
                        staff.Add(value);
                    else
                    {
                        if (mount < pool.Count)
                            mount++;
                    }
                    pool.Remove(value);
                }
            }

            GameManager.Instance._game._emailManager.SendStaffRecruitResult(staff);
        }
    }

    public static EMDivision GetObserverDivision(EMGameType game, int index)
    {
        if(game == EMGameType.MOBA)
        {
            return new EMDivision[] { EMDivision.CN, EMDivision.KR, EMDivision.EU, EMDivision.NA, EMDivision.WC }[index];
        }
        else if(game == EMGameType.FPS)
        {
            return new EMDivision[] { EMDivision.AS, EMDivision.EU, EMDivision.NASA, EMDivision.AFME }[index];
        }

        return EMDivision.CN;
    }

    public int GetObserverIndex(EMStaff staff)
    {
        for (int i = 0; i < observers.Count; i++)
        {
            if(observers[i] == staff._data.id)
            {
                return i;
            }
        }
        return -1;
    }

    #region TeamBuilding

    [Serializable]
    public class TeamBuildingPlan
    {
        public int id;
        public List<int> members;
        public int time;
        public TeamBuildingPlan(int id, List<int> members, int time)
        {
            this.id = id;
            this.members = members;
            this.time = time;
        }
    }

    public List<TeamBuildingPlan> _teamBuildingPlan;

    public List<int> _teamBuildingAvaliable;

    private int _defaultTeamBuildingCount;

    public bool IsMemberInTeamBuilding(int member)
    {
        foreach (var item in _teamBuildingPlan)
        {
            if (item.members.Contains(member))
                return true;
        }
        return false;
    }

    public void AddAvaliableTeamBuilding(int id)
    {
        if(!_teamBuildingAvaliable.Contains(id))
            _teamBuildingAvaliable.Add(id);
    }

    public void RemoveAvaliableTeamBuilding(EMStaff coach, int id)
    {
        if (LuaManager.Instance.GetInitialTeamBuilding().Contains(id)) //基础团建无法移除
            return;

        foreach (var c in coaches)
        {
            if(c != coach._data.id)
            {
                EMStaff other = GameManager.Instance._game.GetStaff(c);
                foreach (var act in other._data.functionPool)
                {
                    if (act == id) //其他在职教练有该团建时无法移除
                        return;
                }
            }
        }

        if (_teamBuildingAvaliable.Count > _defaultTeamBuildingCount)
            _teamBuildingAvaliable.Remove(id);
    }

    public void StartTeamBuildingPlan(int id, List<int> members, int time)
    {
        TeamBuildingPlan plan = new TeamBuildingPlan(id, members, time);
        _teamBuildingPlan.Add(plan);
    }

    private void TeamBuildingComplete(TeamBuildingPlan plan)
    {
        LuaManager.CfgTeamBuilding cfg = LuaManager.Instance.GetCfgTeamBuilding(plan.id);
        if(null != cfg)
        {
            EMTeamMember organizer = GameManager.Instance._game.GetTeamMember(plan.members[0]);
            TeamBuildingPlan myPlan = Utility.Clone(plan);
            if (null != organizer)
            {
                switch (cfg.type)
                {
                    case EMTeamBuildingType.Normal: //本类的团建活动会改变参与的选手的综合性格�? 其它人向组织者的综合性格值靠�? 失败则反�?
                        int successNoraml = Utility.RandomValid(GameManager.Instance._random, 0, 1, cfg.risk / 20) ? 1 : -1; //失败触发概率 = 风险系数 / A , A = 20
                        float personalityValue = (cfg.effect * 3 + 3) * successNoraml;
                        int memberCount = 0;
                        for (int i = 0; i < plan.members.Count; i++)
                        {
                            EMTeamMember member = GameManager.Instance._game.GetTeamMember(plan.members[i]);
                            if (null != member)
                            {
                                memberCount++;
                                foreach (var m in plan.members)
                                {
                                    if(m != member._data.id)
                                    {
                                        EMTeamMember teammate = GameManager.Instance._game.GetTeamMember(m);
                                        if(null != teammate)
                                        {
                                            teammate.ChangeRelationValue(member, personalityValue);
                                            member.ChangeRelationValue(teammate, personalityValue);
                                        }
                                    }
                                }
                            }
                        }
                        //发送结果邮�?
                        if(memberCount > 1)
                            GameManager.Instance._game._emailManager.SendCharacterMission(myPlan, personalityValue, successNoraml < 0);
                        break;
                    case EMTeamBuildingType.Emotion: //本类的团建活动会影响被调解选手的不满情�?
                        if (plan.members.Count > 1)
                        {
                            EMTeamMember member = GameManager.Instance._game.GetTeamMember(plan.members[1]);
                            EMTeamMember.EventEmotion emotion = null;
                            foreach (var item in member._eventEmotion)
                            {
                                if(item.waitAndSee)
                                {
                                    emotion = item;
                                    break;
                                }
                            }
                            if (null != member)
                            {
                                bool successEmotion = false, successEmotionBig = false;
                                if (null != emotion)
                                {
                                    float successChance = 1 - cfg.risk * 0.2f;

                                    successEmotion = Utility.RandomValid(GameManager.Instance._random, 0, 1, 1 - cfg.risk * 0.2f);
                                    if (successEmotion)
                                    {
                                        RelationState state = member.GetTeamMemberRelationState(organizer);
                                        if (state == RelationState.Close)
                                        {
                                            successEmotionBig = Utility.RandomValid(GameManager.Instance._random, 0, 1, 0.1f);
                                        }
                                        else if (state == RelationState.Friendly)
                                        {
                                            successEmotionBig = Utility.RandomValid(GameManager.Instance._random, 0, 1, 0.05f);
                                        }
                                        else if (state == RelationState.Normal)
                                        {
                                            successEmotionBig = Utility.RandomValid(GameManager.Instance._random, 0, 1, 0.02f);
                                        }
                                    }
                                }
                                EMTeamMember.EventEmotion myEmotion = null;
                                if (emotion != null)
                                     myEmotion = Utility.Clone(emotion);
                                if (successEmotionBig)
                                {
                                    member.emotionTeamBuildingJoined.Add(0);
                                    member.RemoveDiscontent(emotion);//消除不满
                                    //发送大成功邮件
                                    GameManager.Instance._game._emailManager.SendMoodMission(myPlan, myEmotion, 0, true, true);
                                }
                                else if(successEmotion)
                                {
                                    int param = 0;

                                    if (emotion.type == EventEmotionType.Salary)//选手要求的薪水会降低�? A = B * 团建效果系数 + D - 该选手在撤销所有观望情绪前被成功调解的次数 * C，B = 0.025, C = 0.06， D = 0.075, A取值[0, 0.5], 选手要求的新薪水 = 旧要求薪�? * (1 �? A)
                                    {
                                        float a = 0.025f * cfg.effect + 0.075f - member.emotionTeamBuildingJoined.Count * 0.06f;
                                        if (a > 0.5f) a = 0.5f;
                                        if (a < 0) a = 0;
                                        param = (int)emotion.param;
                                        emotion.param = emotion.param * (1 - a);
                                        param -= (int)emotion.param;
                                    }
                                    else //情绪观望延迟A�? A = B * 团建效果系数 + D - 该选手在撤销所有观望情绪前被成功调解的次数 * C，B = 2, C = 4，D = 10, A最�? >= 0
                                    {
                                        float a = 2 * cfg.effect + 10 - member.emotionTeamBuildingJoined.Count * 4;
                                        if (a < 0) a = 0;
                                        emotion.waitTime += (int)a; //观望态度延长a�?
                                        param = emotion.waitTime;
                                    }
                                    member.emotionTeamBuildingJoined.Add(0);
                                    //发送成功邮�?
                                    GameManager.Instance._game._emailManager.SendMoodMission(myPlan, myEmotion, param, true, false);
                                }
                                else
                                {
                                    bool bAngry = true;

                                    #region Room Function 降低选手情绪差时，团建失败引起愤怒的概率
                                    LuaManager.CfgRoomFuncData roomData = GameManager.Instance._game.GetRoomFuncValue(EMRoomAddType.TeambuildAngryChanceReduce);
                                    if (null != roomData)
                                    {
                                        if (Utility.RandomValid(new System.Random(), 0, 1, roomData.chance))
                                        {
                                            if (Utility.RandomValid(new System.Random(), 0, 1, roomData.value))
                                                bAngry = false;
                                            DebugManager.Log("降低选手情绪差时，团建失败引起愤怒的概率");
                                        }
                                    }
                                    #endregion

                                    if (emotion != null && bAngry)
                                        emotion.ChangeToAngry(null);

                                    //发送失败邮�?
                                    GameManager.Instance._game._emailManager.SendMoodMission(myPlan, myEmotion, 0, false, false);
                                }
                            }
                        }
                        break;
                    case EMTeamBuildingType.Morale: //本类的团建活动会改变参与的选手的士气�?

                        RelationState min = RelationState.Close;
                        EMTeamMember memberFirst = GameManager.Instance._game.GetTeamMember(plan.members[0]);
                        if (null != memberFirst)
                        {
                            for (int i = 1; i < plan.members.Count; i++)
                            {
                                EMTeamMember member = GameManager.Instance._game.GetTeamMember(plan.members[i]);
                                if (null != member)
                                {
                                    RelationState relation = member.GetTeamMemberRelationState(memberFirst);
                                    if ((int)relation < (int)min)
                                        min = relation;
                                }
                            }
                        }
                        else
                        {
                            min = RelationState.Bad;
                        }

                        bool successMorale = false;
                        //成功概率 = 基本成功�? - 风险系数 * A, A = 0.06
                        //if(min == RelationState.Close)
                        //{
                        //    successMorale = Utility.RandomValid(GameManager.Instance._random, 0, 1, 0.65f - cfg.risk * 0.06f);
                        //}
                        //else if(min == RelationState.Friendly)
                        //{
                        //    successMorale = Utility.RandomValid(GameManager.Instance._random, 0, 1, 0.5f - cfg.risk * 0.06f);
                        //}
                        //else if(min == RelationState.Normal)
                        //{
                        //    successMorale = Utility.RandomValid(GameManager.Instance._random, 0, 1, 0.3f - cfg.risk * 0.06f);
                        //}
                        successMorale = Utility.RandomValid(GameManager.Instance._random, 0, 1, 1 - cfg.risk * 0.1f);
                        List<MoraleState> before = new List<MoraleState>();
                        List<MoraleState> after = new List<MoraleState>();
                        List<int> decay = new List<int>();
                        for (int i = 0; i < plan.members.Count; i++)
                        {
                            EMTeamMember member = GameManager.Instance._game.GetTeamMember(plan.members[i]);
                            if (null != member)
                            {
                                before.Add(member.moraleState);
                                //当选手有不满情绪时，无�?
                                if (!member.HaveDiscontentEmotion())
                                {
                                    //选手士气增长A = (B*团建效果系数 + D - 该选手在最近Z天内通过团建成功提高士气的次�? * C) * P，B = 0.25, D = 0.75, C = 0.4, Z = 5, P = 士气<良好?2:0.5
                                    float value = (0.25f * cfg.effect + 0.75f - member.moraleTeamBuildingJoined.Count * 0.4f) * ((int)member.moraleState <= 0 ? 2 : 0.5f);
                                    if (value < 0) value = 0;
                                    if (successMorale)
                                    {
                                        //当选手的士气值已�? >= A时，无效，A = 4
                                        if ((int)member.moraleState <= 1)
                                        {
                                            member.AddBaseMorale(value, "STRINGS.CONFIG.MORALE.TEAMBUILDINGACTIVITIES");
                                            member.moraleTeamBuildingJoined.Add(0);
                                            if (member.moraleTeamBuildingJoined.Count > 1)
                                                decay.Add(member._data.id);
                                        }
                                    }
                                    else
                                    {
                                        member.AddBaseMorale(-value, "STRINGS.CONFIG.MORALE.TEAMBUILDINGACTIVITIES");
                                    }
                                }
                                after.Add(member.moraleState);
                            }
                        }

                        if(successMorale)
                        {
                           GameManager.Instance._game._emailManager.SendMoralission(myPlan, true, before, after, decay);
                        }
                        else
                        {
                            GameManager.Instance._game._emailManager.SendMoralission(myPlan, false, before, after);
                        }

                        break;
                }
            }
        }

        _teamBuildingPlan.Remove(plan);
    }

    public void InflunceFromTransfer(EMTeamMember member)
    {
        for (int i = _teamBuildingPlan.Count - 1; i >= 0; i--)
        {
            LuaManager.CfgTeamBuilding cfg = LuaManager.Instance.GetCfgTeamBuilding(_teamBuildingPlan[i].id);
            for (int j = _teamBuildingPlan[i].members.Count - 1; j >= 0 ; j--)
            {
                if (_teamBuildingPlan[i].members[j] == member._data.id)
                {
                    if(j == 0 || cfg.type == EMTeamBuildingType.Emotion) //组织者离队或者团建类型为情绪团建的 直接终止该团建
                    {
                        _teamBuildingPlan.RemoveAt(i);
                        break;
                    }
                    else
                    {
                        _teamBuildingPlan[i].members.RemoveAt(j);
                    }
                }
            }
        }
    }

    #endregion
}
