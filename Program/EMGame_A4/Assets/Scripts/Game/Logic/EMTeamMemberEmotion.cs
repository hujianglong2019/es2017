using System;
using System.Collections.Generic;

/// <summary>
/// 情绪来源，一个选手有些多种的情绪表现
/// </summary>
public enum EmotionType
{
    All,
    Promotion,//联赛晋级
    Match,
    Salary,
    Endorsement,
    FriendLeave
}

public enum EmotionState
{
    Excited,
    Calm,
    Low,
    Sad,
}

public enum EventEmotionType
{
    Salary,         //工资太少
    MatchAmount,    //比赛场数不足
    Friend,         //为关系好的选手不平,内置
    SellPlayer,
}

/// <summary>
/// 不满情绪 观望状态需要完成的事情
/// </summary>
public enum EventEmotionHandleType
{
    None,
    GetExpectAppearanceRate,         //比赛场数足
    GetTeamMemberClaim,    //满足选手对应的对选手的要求
    GetCupChampion //得到某个杯赛冠军
}

public enum EventEmotionState
{
    Discontent,
    Angry,
}

/// <summary>
/// 选手的情绪
/// </summary>
public partial class EMTeamMember
{
    /// <summary>
    /// 选手最近几个月出场次数
    /// </summary>
    private int[] _appearanceTimes;
    public int[] AppearanceTimes
    {
        get
        {
            if (_appearanceTimes == null)
                _appearanceTimes = new int[12];

            return _appearanceTimes;
        }
    }
    public float LastMonthAppearanceRate
    {
        get
        {
            int totalMatch = GetTeam().LastMonthMatch;
            if (totalMatch == 0)
                return 1f;

            int month = GameManager.Instance._game.CurrentDate.Month;
            int appearanceTimes = AppearanceTimes[ (month - 2 + 12 )%12];

            return (float)appearanceTimes / totalMatch;
        }
    }

    public float CurrentMonthAppearanceRate
    {
        get
        {
            int totalMatch = GetTeam().CurrentMonthMatch;
            if (totalMatch == 0)
                return 0f;

            int month = GameManager.Instance._game.CurrentDate.Month;
            int appearanceTimes = AppearanceTimes[month - 1];

            return (float)appearanceTimes / totalMatch;
        }
    }

    /// <summary>
    /// 选手根据合同 需要特定的出场率
    /// </summary>
    public float ExpectAppearanceRate
    {
        get
        {
            if (null == CurrentContract) return 0;

            if (CurrentContract.lineUpType == TeamLineupType.starting)
                return LuaManager.Instance.memberStartApearRate;
            else
                return LuaManager.Instance.memberBenchAppearRate;
        }
    }

    public float _spirit;
    public float _spiritLimit;
    public float _stress;
    public float _stressLimit;

    [Serializable]
    public class EventEmotion
    {
        public int id;
        public EventEmotionType type;
        public EMDialogDataType dialogType;
        public EventEmotionState state;
        public bool waitAndSee;
        public EventEmotionHandleType waitAndSeeEvent;
        public List<string> waitAndSeeEventParam;

        public int waitTime;
        public string waitEventHint;//变成观望后的文字提示，由对话系统传入

        public int source; //不满的来源，0 自身 >0 对应id的选手
        public float param; //参数 

        private int discontentTime;
        public int DiscontentTime { get { return discontentTime; } }

        public EventEmotion(EventEmotionType type, int source)
        {
            this.type = type;
            state = EventEmotionState.Discontent;
            waitAndSee = false;
            waitTime = 0;
            discontentTime = 60; //不满会保留两个月
            this.source = source;
        }

        public void ChangeToWaitAndSee()
        {
            waitAndSee = true;
            waitTime = 60; //观望会持续两个月
        }

        public void ChangeToAngry(EMTeamMember me)
        {
            state = EventEmotionState.Angry; //转变为愤怒状态
                                             //EMTeam team = GameManager.Instance._game.GetTeam(me._data.teamId);
                                             //if (null != team)
                                             //{
                                             //    foreach (var m in team._data.members)
                                             //    {
                                             //        if (m != me._data.id)
                                             //        {
                                             //            EMTeamMember member = GameManager.Instance._game.GetTeamMember(m);
                                             //            if (null != member)
                                             //            {
                                             //                RelationState relation = member.GetTeamMemberRelationState(me);
                                             //                if (relation == RelationState.Friendly) //友好关系的队友获得一个愤怒
                                             //                {
                                             //                    member._data.GetDiscontent(EventEmotionType.Firend, me._data.id);
                                             //                }
                                             //                else if (relation == RelationState.Close) //亲密关系的队友获得一个愤怒
                                             //                {
                                             //                    member._data.GetDiscontent(EventEmotionType.Firend, me._data.id);
                                             //                }
                                             //            }
                                             //        }
                                             //    }
                                             //}
        }

        public void Continue(EMTeamMember me)
        {
            if (state == EventEmotionState.Angry)
                return;

            switch (waitAndSeeEvent) //在观望状态下满足特定需求时会消除该不满
            {
                case EventEmotionHandleType.GetExpectAppearanceRate:
                    if (me.GetTeam().LastMonthMatch > 0 && me.LastMonthAppearanceRate >= me.ExpectAppearanceRate)
                    {
                        me.RemoveDiscontent(this);
                        return;
                    }

                    break;
                case EventEmotionHandleType.GetTeamMemberClaim:

                    int claimId = int.Parse(waitAndSeeEventParam[0]);
                    if (EMTeamMember.IsClaimAchieve(me, me.GetTeam(), claimId))
                    {
                        me.RemoveDiscontent(this);
                        return;
                    }

                    break;

                case EventEmotionHandleType.GetCupChampion:

                    int cupLevel = int.Parse(waitAndSeeEventParam[0]);

                    // 观望后是否有杯赛的冠军得到
                    DateTime now = GameManager.Instance._game.CurrentDate;
                    DateTime start = now.AddDays(waitTime - 60);
                    foreach (var cup in GameManager.Instance._game._cup)
                    {
                        int year = 0;
                        if ((int)cup.Const.type >= cupLevel && cup.isFinishDuringDate(start, now, ref year))
                        {
                            if (null != cup.PlayerHistory._recentRank && cup.PlayerHistory._recentRank._time.Year == year && cup.PlayerHistory._recentRank._rank == 1)
                            {
                                me.RemoveDiscontent(this);
                                return;
                            }
                        }
                    }

                    break;
            }

            if (waitAndSee)
            {
                waitTime--;
                if (waitTime <= 0)
                {
                    waitAndSee = false;
                    GameManager.Instance._game._dialogEventManager.SendWaitAndSeeToAngry(me._data.id, (int)type);
                    ChangeToAngry(me);
                }
            }
            else if (state == EventEmotionState.Discontent && source == 0)
            {
                discontentTime--;
                if (discontentTime <= 0)
                {
                    GameManager.Instance._game._dialogEventManager.SendDiscontentToAngry(me._data.id, (int)type);
                    ChangeToAngry(me);
                }
            }
        }
    }

    [Serializable]
    public class Emotion
    {
        public EmotionType type;
        public EmotionState state;
        public int keepTime;
        public string desc;
    }

    private int _emotionTime; //情绪持续时间
    public int emotionTime { get { return _emotionTime; } }

    private EmotionState _emotion; //常规情绪状态综合表现
    public EmotionState emotion {
        get {

            EmotionState emotion = EmotionState.Calm;

            int allEValue = 0;
            foreach(var e in AllEmotions)
            {
                if (e.Value.state == EmotionState.Excited)
                    allEValue += 2;
                else if (e.Value.state == EmotionState.Low)
                    allEValue += -1;
                if (e.Value.state == EmotionState.Sad)
                    allEValue += -2;
            }

            if (allEValue >= 2)
                emotion = EmotionState.Excited;
            else if (allEValue == -1)
                emotion = EmotionState.Low;
            else if (allEValue <= -2)
                emotion = EmotionState.Sad;

            return emotion;

        }
    }

    private Dictionary<EmotionType, Emotion> _allEmotions;//各个类型的情绪
    public Dictionary<EmotionType, Emotion> AllEmotions
    {
        get
        {
            if(_allEmotions==null)
                ResetEmotion();

            return _allEmotions;
        }
    }

    private string _emotionDesc; //情绪描述
    public string emotionDesc { get { return _emotionDesc; } }


    public List<EventEmotion> _eventEmotion; //事件特殊情绪状态


    public void ResetEmotion()
    {
        _eventEmotion = new List<EventEmotion>();
        _allEmotions = new Dictionary<EmotionType, Emotion>();
        foreach(var e in Enum.GetNames(typeof(EmotionType)))
        {
            EmotionType key = (EmotionType)Enum.Parse(typeof(EmotionType), e);
            Emotion em = new Emotion();
            em.keepTime = 0;
            em.type = key;
            em.state = EmotionState.Calm;
            _allEmotions.Add(key, em);
        }
    }

    public void ContinueEmotion()
    {
        ///情绪
        for (int i = 0; i < _eventEmotion.Count; i++)
        {
            _eventEmotion[i].Continue(this);
        }

        //新增新情绪后，自动增加
        foreach (var e in Enum.GetNames(typeof(EmotionType)))
        {
            EmotionType key = (EmotionType)Enum.Parse(typeof(EmotionType), e);

            if(!AllEmotions.ContainsKey(key))
            {
                Emotion em = new Emotion();
                em.keepTime = 0;
                em.type = key;
                em.state = EmotionState.Calm;
                _allEmotions.Add(key, em);
            }
        }

        foreach (var em in AllEmotions)
        {
            if( em.Value.keepTime > 0)
            {
                em.Value.keepTime--;
            }

            if (em.Value.keepTime <= 0)
            {
                em.Value.keepTime = 0;
                em.Value.state = EmotionState.Calm;
                em.Value.desc = "";
            }
        }


    }

    public void RemoveDiscontentBySource(int source, bool removeAll)
    {
        if (source > 0)
        {
            for (int i = _eventEmotion.Count - 1; i >= 0; i--)
            {
                if (_eventEmotion[i].source == source)
                {
                    _eventEmotion.RemoveAt(i);
                    if (!removeAll)
                        break;
                }
            }
        }
    }

    public void RemoveDiscontent(EventEmotion emotion)
    {
        for (int i = 0; i < _eventEmotion.Count; i++)
        {
            if (_eventEmotion[i] == emotion)
            {
                if (emotion.type == EventEmotionType.Salary)
                    _teamMemberEventManager.AddCooldown(EMEventID.MemberSalaryLow, 90); //工资不满消除时 给下次工资不满检定添加冷却时间

                if(emotion.type == EventEmotionType.SellPlayer)
                    _teamMemberEventManager.AddCooldown(EMEventID.MemberDisappointSellPlayer, 99999); //卖出选手不满消除时 给下次工资不满检定添加冷却时间

                GameManager.Instance._game._dialogEventManager.SendEliminateDiscontent(_data.id, (int)emotion.type);
                _eventEmotion.RemoveAt(i);
                break;
            }
        }

        if (_eventEmotion.Count == 0)
        {
            //重置情绪团建记录
            emotionTeamBuildingJoined = new List<int>();
        }


        //if (emotion.source == 0) //自发不满消除时 会影响队友
        //{
        //    EMTeam team = GameManager.Instance._game.GetTeam(teamId);
        //    if (null != team)
        //    {
        //        foreach (var m in team._data.members)
        //        {
        //            if (m != id)
        //            {
        //                EMTeamMember member = GameManager.Instance._game.GetTeamMember(m);
        //                for (int i = member._data._eventEmotion.Count - 1; i >= 0; i --)
        //                {
        //                    if(member._data._eventEmotion[i].source == id)
        //                    {
        //                        member._data.RemoveDiscontent(member._data._eventEmotion[i]);
        //                    }
        //                }
        //            }
        //        }
        //    }
        //}
    }

    public void RemoveDiscontent(EventEmotionType type)
    {
        for (int i = 0; i < _eventEmotion.Count; i++)
        {
            if (_eventEmotion[i].type == type)
            {
                RemoveDiscontent(_eventEmotion[i]);
                break;
            }
        }
    }

    public EventEmotion GetDiscontent(EventEmotionType type, int source)
    {
        EventEmotion e = new EventEmotion(type, source);
        if (_eventEmotion.Count == 0)
            e.id = 0;
        else e.id = _eventEmotion[_eventEmotion.Count - 1].id + 1;

        _eventEmotion.Add(e);

        //if(source == 0) //自发不满时 会影响队友
        //{
        //    EMTeam team = GameManager.Instance._game.GetTeam(teamId);
        //    if (null != team)
        //    {
        //        foreach (var m in team._data.members)
        //        {
        //            if(m != id)
        //            {
        //                EMTeamMember member = GameManager.Instance._game.GetTeamMember(m);
        //                if(null != member)
        //                {
        //                    RelationState state = member.GetTeamMemberRelationState(id);
        //                    if(state == RelationState.Close) //亲密关系的获得一个不满
        //                    {
        //                        member._data.GetDiscontent(EventEmotionType.Firend, id);
        //                    }
        //                    else if(state == RelationState.Friendly) //友好关系的队友士气-3
        //                    {
        //                        member._data.MoraleChange(-3);
        //                    }
        //                }
        //            }
        //        }
        //    }
        //}
        return e;
    }

    public bool IsHaveDiscontent(EventEmotionType type)
    {
        foreach (var e in _eventEmotion)
        {
            if (e.type == type)
                return true;
        }
        return false;
    }

    public bool IsWaitAndSee()
    {
        if (_eventEmotion.Count > 0)
        {
            bool result = true;
            foreach (var item in _eventEmotion)
            {
                if (item.state == EventEmotionState.Angry || !item.waitAndSee)
                {
                    result = false;
                    break;
                }
            }
            return result;
        }
        return false;
    }

    public bool HaveWaitAndSee()
    {
        foreach (var item in _eventEmotion)
        {
            if (item.waitAndSee)
                return true;
        }
        return false;
    }

    public EventEmotion GetEventEmotion(int id)
    {
        foreach (var item in _eventEmotion)
        {
            if (item.id == id)
                return item;
        }
        return null;
    }

    public bool HaveNoWaitAndSeeDiscontent()
    {
        foreach (var item in _eventEmotion)
        {
            if (item.state == EventEmotionState.Discontent && !item.waitAndSee)
                return true;
        }
        return false;
    }

    public bool HaveDiscontentEmotion()
    {
        return _eventEmotion.Count > 0;
    }

    public bool HaveAngryEmotion()
    {
        foreach (var item in _eventEmotion)
        {
            if (item.state == EventEmotionState.Angry)
                return true;
        }
        return false;
    }

    public void ChangeDiscontentToWaitAndSee(EventEmotion emotion)
    {
        //基于某些不满，玩家可以做出某种承诺，情绪状态会变成 观望，该状态有限时，如果在给定时间内无法让选手满意，则会转化为愤怒，强烈要求转会

        emotion.ChangeToWaitAndSee();

        bool allSee = true;
        for (int i = 0; i < _eventEmotion.Count; i++)
        {
            if (_eventEmotion[i].state == EventEmotionState.Discontent && !_eventEmotion[i].waitAndSee)
            {
                allSee = false;
                break;
            }

            if (_eventEmotion[i].state == EventEmotionState.Angry)
            {
                allSee = false;
                break;
            }
        }
    }

    public bool EmotionChange(EmotionType type, EmotionState state, int time, string emotionSource = "")
    {
        Emotion currentEmotion = AllEmotions[type];

        if ((_eventEmotion.Count > 0 && null != _eventEmotion.Find((n) => (!n.waitAndSee)))) //处于不满或愤怒状态时，选手无法转化到兴奋状态 或 低落状态
        {
            DebugManager.Log("处于不满或愤怒状态时，选手无法转化到兴奋状态 或 低落状态");
            return false;
        }

        if (state != currentEmotion.state)
        {
            currentEmotion.keepTime = 0;
        }

        if (state == EmotionState.Excited && _eventEmotion.Count > 0 && null != _eventEmotion.Find((n) => (n.waitAndSee))) //存在观望情绪时 兴奋状态持续时间减半
        {
            time = time / 2;
        }

        currentEmotion.state = state;

        if (currentEmotion.keepTime == 0 || currentEmotion.keepTime < time)
        {
            currentEmotion.keepTime = time;
            currentEmotion.desc = emotionSource;
        }

        return true;
    }

    public static string GetMemberEmotionIconAndName(EMTeamMember member, UnityEngine.UI.Image image)
    {
        string name = "";

        //显示对应情绪图标
        if (member.HaveDiscontentEmotion() && !member.IsWaitAndSee())
        {
            //if (member.IsWaitAndSee())
            //{
            //    //平静
            //    image.sprite = ResourceManager.FindSprite("UI/common", "face_7");
            //    name = "emotion.calm";
            //}
            //else
            {
                if (member.HaveAngryEmotion())
                {
                    //愤怒
                    image.sprite = ResourceManager.FindSprite("UI/common", "face_10");
                    name = "STRINGS.CONFIG.EMOTION.ANGRY";
                }
                else
                {
                    //不满
                    image.sprite = ResourceManager.FindSprite("UI/common", "face_9");
                    name = "STRINGS.CONFIG.EMOTION.DISCONTENT";
                }
            }
        }
        else
        {
            if (member.emotion == EmotionState.Calm)
            {
                //平静
                image.sprite = ResourceManager.FindSprite("UI/common", "face_7");
                name = "STRINGS.CONFIG.EMOTION.CALM";
            }
            else if (member.emotion == EmotionState.Excited)
            {
                //兴奋
                image.sprite = ResourceManager.FindSprite("UI/common", "face_6");
                name = "STRINGS.CONFIG.EMOTION.EXCITED";
            }
            else
            {
                //低落
                image.sprite = ResourceManager.FindSprite("UI/common", "face_8");
                name = "STRINGS.CONFIG.EMOTION.LOW";
            }
        }

        return name;
    }
}