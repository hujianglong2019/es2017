using UnityEngine;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;
using XL.Game.Language;

[Serializable]
public class TrainingData
{
    public int _memberId;
    public float _trainingIntensity;//训练强度
    public float _physiologicalRecoveryIntensity;//生理强度
    public float _psychologicalRecoveryIntensity;//心理强度
    [Serializable]
    public class _trainingPlanItem
    {
        public int id;
        public DateTime startTime;
        public int days;
        public int coach;
        public float effect; // 训练效果
    }
    public _trainingPlanItem _trainingPlan;//技术训练//身体训练//文化课程
    public int _AItraningPlan;

    public float[] _trainPlanData;

    public float[] _latestWeekData;
    public float[] _latestMonthData;
    public float[] _latestYearData;

    public float[] _latestWeekDataAdd;
    public float[] _latestMonthDataAdd;
    public float[] _latestYearDataAdd;
    public bool _isChanged;

    public TrainingData(int memberId)
    {
        _memberId = memberId;
        EMTeamMember member = GameManager.Instance._game.GetTeamMember(_memberId);

        _trainingIntensity = 0.5f;
        _physiologicalRecoveryIntensity = 0.5f;
        _psychologicalRecoveryIntensity = 0.5f;
        _trainingPlan = new _trainingPlanItem();

        if (member.IsPlayerMember())
        {
            _trainingPlan.id = 0;
            _latestWeekData = new float[member._data.abilityNew.Length];
            _latestMonthData = new float[member._data.abilityNew.Length];
            _latestYearData = new float[member._data.abilityNew.Length];
            _latestWeekDataAdd = new float[member._data.abilityNew.Length];
            _latestMonthDataAdd = new float[member._data.abilityNew.Length];
            _latestYearDataAdd = new float[member._data.abilityNew.Length];
            _trainPlanData = new float[member._data.abilityNew.Length];

            for (int i = 0; i < member._data.abilityNew.Length; i++)
            {
                _latestWeekData[i] = member._data.abilityNew[i];
                _latestMonthData[i] = member._data.abilityNew[i];
                _latestYearData[i] = member._data.abilityNew[i];
                _latestWeekDataAdd[i] = 0;
                _latestMonthDataAdd[i] = 0;
                _latestYearDataAdd[i] = 0;
            }

        }
        else
        {
            if (member._data.teamId > 0)
            {
                if (member.GetTeam()._data.game == EMGameType.MOBA)
                    _AItraningPlan = LuaManager.Instance.GetAITrainingPlan(member.GetLeagueLevel()).mobaTrain;
                else
                    _AItraningPlan = LuaManager.Instance.GetAITrainingPlan(member.GetLeagueLevel()).fpsTrain;
                if (_AItraningPlan != 0)
                    _trainingPlan.id = _AItraningPlan;
            }

            _latestWeekData = null;
            _latestMonthData = null;
            _latestYearData = null;
            _latestWeekDataAdd = null;
            _latestMonthDataAdd = null;
            _latestYearDataAdd = null;
        }
    }

    /// <summary>
    /// 玩家选手 训练数据的记录
    /// </summary>
    void RecordData()
    {
        EMTeamMember member = GameManager.Instance._game.GetTeamMember(_memberId);

        if(_latestWeekData == null)
        {
            _latestWeekData = new float[member._data.abilityNew.Length];
            _latestMonthData = new float[member._data.abilityNew.Length];
            _latestYearData = new float[member._data.abilityNew.Length];
            _latestWeekDataAdd = new float[member._data.abilityNew.Length];
            _latestMonthDataAdd = new float[member._data.abilityNew.Length];
            _latestYearDataAdd = new float[member._data.abilityNew.Length];
            _trainPlanData = new float[member._data.abilityNew.Length];

            for (int i = 0; i < member._data.abilityNew.Length; i++)
            {
                _latestWeekData[i] = member._data.abilityNew[i];
                _latestMonthData[i] = member._data.abilityNew[i];
                _latestYearData[i] = member._data.abilityNew[i];
                _latestWeekDataAdd[i] = 0;
                _latestMonthDataAdd[i] = 0;
                _latestYearDataAdd[i] = 0;
            }
        }

        for (int i = 0; i < member._data.abilityNew.Length; i++)
        {
            _latestWeekDataAdd[i] = member._data.abilityNew[i] - _latestWeekData[i];
            _latestMonthDataAdd[i] = member._data.abilityNew[i] - _latestMonthData[i];
            _latestYearDataAdd[i] = member._data.abilityNew[i] - _latestYearData[i];
        }

        if (GameManager.Instance._game.CurrentDate.DayOfWeek == DayOfWeek.Friday)
        {
            for (int i = 0; i < member._data.abilityNew.Length; i++)
            {
                _latestWeekData[i] = member._data.abilityNew[i];
            }
        }

        if (GameManager.Instance._game.CurrentDate.Day == 1)
        {
            for (int i = 0; i < member._data.abilityNew.Length; i++)
            {
                _latestMonthData[i] = member._data.abilityNew[i];
            }
        }

        if (GameManager.Instance._game.CurrentDate.DayOfYear == 1)
        {
            for (int i = 0; i < member._data.abilityNew.Length; i++)
            {
                _latestYearData[i] = member._data.abilityNew[i];
            }
        }
    }

    public int Continue(bool isAI)
    {
        int trainFinish = 0;
        EMTeamMember member = GameManager.Instance._game.GetTeamMember(_memberId);
        if(!isAI)
        {
            RecordData();

            if (_trainingPlan.id > 0 && GameManager.Instance._game.CurrentDate >= _trainingPlan.startTime.AddDays(_trainingPlan.days))
            {
                trainFinish = _trainingPlan.id;
                _trainingPlan.id = 0;
                _trainingPlan.effect = 1;
                EMStaff coach = GameManager.Instance._game.GetStaff(_trainingPlan.coach);
                if (coach != null && coach is EMStaffCoach)
                {
                    if((coach as EMStaffCoach)._guideCount > 0)
                        (coach as EMStaffCoach)._guideCount -= 1;
                }
                _trainingPlan.coach = 0;
                member.LastTrainingDate = GameManager.Instance._game.CurrentDate;
            }
        }

        // 每天属性增长 = 百分比(训练强度) * 数值 / 365 
        member._todayTraining = false;//今天有没有训练，伤病计算用

        int planId = _trainingPlan.id;

        if (planId <= 0)
            return trainFinish;

        //if (_trainingIntensity >= 0.01f)
        //    member._todayTraining = true;

        LuaManager.CfgTrainingData data = LuaManager.Instance.GetTrainingPlanData(planId);

        for (int aindex = 0; aindex < data.factor.Length; aindex++)
        {
            if (member._data.abilityNew[aindex] >= 100) //单项能力上限限制100
            {
                member._data.abilityNew[aindex] = 100;
                continue;
            }

            float f = data.factor[aindex]/data.days;

            //伤病对训练的影响
            if (member.mentalInjuredId != 0)
            {
                f *= LuaManager.Instance.GetMentalInjure(member.mentalInjuredId).trainingFactor;
            }
            else if (member.bodyInjuredId != 0)
            {
                f *= LuaManager.Instance.GetPhysicalInjure(member.bodyInjuredId).trainingFactor;
            }

            ///三条最高属性
            List<float> myAbility = new List<float>();
            for (int i = 0; i < member._data.abilityNew.Length; i++)
            {
                myAbility.Add(member._data.abilityNew[i]);
            }
            myAbility.Sort((x, y) => -x.CompareTo(y));

            if (!isAI)
            {
                if(GetCoachAgeEffect(member))//如果年纪在对应教练特训区间内，优先使用对应的年龄系数
                    f = f * GetTopAbilityNum(myAbility[2]) * data.ageEffect * (1 + GetCharacterEffectForTrain(member) + GetCoachEffectNum(member));
                else
                    f = f * GetTopAbilityNum(myAbility[2]) * GetAgeCoefficient(member.Age) * (1 + GetCharacterEffectForTrain(member) + GetCoachEffectNum(member));

                f *= _trainingPlan.effect == 0 ? 1 : _trainingPlan.effect;  //训练效果
            }

            //f *= GetTopAbilityNum(myAbility[2]);//取三条中的第三条，即最小的。
            //f *= GetCharcterEffectNum(member);            ///队员性格参数
            //f *= _trainingIntensity;
            //f *= GetAgeCoefficient(member.Age);
            //f *= trainAdd; //训练效果加成

            if (isAI)
                f *= 0.5f;//AI的训练效果只有50%

            //如果潜力没有到达上线，则训练效果增加
            if (member._data.potential > member.OverallAbility)
                member._data.abilityNew[aindex] += f;
        }

        ////扣除消耗, AI不会有消耗
        //if (!isAI)
        //    member.BodyFitness -= data.cost * _trainingIntensity;
        return trainFinish; //完成的训练项目ID
    }

    private bool GetCoachAgeEffect(EMTeamMember member)
    {
        bool effect = false;
        if (_trainingPlan.id != 0)
        {
            LuaManager.CfgTrainingData data = LuaManager.Instance.GetTrainingPlanData(_trainingPlan.id);
            int[] age = data.age;
            if (member.Age >= age[0] && member.Age <= age[1])
                effect = true;
        }
        return effect;
    }

    private float GetAgeCoefficient(int age)
    {
        float coef = 1;

        for (int i = 0; i < LuaManager.Instance._trainingCoefAge.Count; i++)
        {
            if(age <= LuaManager.Instance._trainingCoefAge[i])
            {
                coef = LuaManager.Instance._trainingCoef[i];
                break;
            }
        }

        return coef;
    }

    private float GetTopAbilityNum(float max)
    {
        float num = 1;
        var dicSort = from objDic in LuaManager.Instance.GetThreeTopAbility() orderby objDic.Key select objDic;
        foreach (var item in dicSort)
        {
            if (max < item.Key)
            {
                num = item.Value.num;
                //Debug.Log("key  "+item.Key);
                break;
            }
        }
        return num;
    }

    private float GetCharacterEffectForTrain(EMTeamMember member)
    {
        float num = 1;
        List<object[]> param = member.GetTeamMemberEffect(EMTeamMemberEffect.trainingAdd);
        for (int i = 0; i < param.Count; i++)
        {
            num += float.Parse(param[i][0].ToString());
        }
        return num;
    }

    private float GetCoachEffectNum(EMTeamMember member)
    {
        float num = 0.0f;
        if (_trainingPlan.coach > 0)
        {
            EMStaffCoach coach = (EMStaffCoach)GameManager.Instance._game.GetStaff(_trainingPlan.coach);
            float coachAbility = 1;
            if (member._data.game == EMGameType.FPS)
                coachAbility = coach._data.ability[(int)member.FpsPositon[0]];
            else
                coachAbility = coach._data.ability[(int)member.MobaPosition];

            num = coachAbility * 0.003f - 0.06f * (coach._guideCount > 0 ? (coach._guideCount - 1) : 0);
            if (num < 0)
                num = 0;
            if (num > 0.3f)
                num = 0.3f;
        }
        
        return num;
    }

    public void IsChanged()
    {
        for (int i = 0; i < _latestMonthDataAdd.Length; i++)
        {
            if (Math.Abs(_latestMonthDataAdd[i]) >= 0.01f)
            {
                _isChanged = true;
            }
        }
    }

    /// <summary>
    /// 获取选手心理恢复值（最小）
    /// </summary>
    /// <returns></returns>
    public float GetMemberMentalRecovery()
    {
        LuaManager.CfgTrainingRecoverData recoverData = LuaManager.Instance.GetTrainingRecoverData(GameManager.Instance._game._trainingManager._recoverLevel);
        return recoverData.recoverMentalPerDay * _psychologicalRecoveryIntensity ;
    }

    /// <summary>
    /// 获取选手生理恢复值（最小且考虑训练消耗）
    /// </summary>
    /// <returns></returns>
    public float GetMemberPhysicalRecovery()
    {
        float value = 0;
        //int planId = _trainingPlan.id;

        //if (planId <= 0)
        //    return 0;

        //LuaManager.CfgTrainingData data = LuaManager.Instance.GetTrainingPlanData(planId);

        //value -= data.cost * _trainingIntensity;

        //LuaManager.CfgTrainingRecoverData recoverData = LuaManager.Instance.GetTrainingRecoverData(GameManager.Instance._game._trainingManager._recoverLevel);
        //float physicalAddValue = 1 + GameManager.Instance._game.GetRoomFuncValue(EMRoomAddType.bodyrecoveradd);
        //value += recoverData.recoverBodyPerDay * _physiologicalRecoveryIntensity * physicalAddValue;

        return value;
    }
}

[Serializable]
public class QuickTrainingData
{
    public int member;
    public int targetPosition;
    public int targetClub;
    public int trainPosition;
    public EMCharacter trainHeroCharacter;
    public int time;
    public int totalTime;
    public List<string> targetHeroes;

    public float expAdd;
    public List<EMTeamMember.MemberSkillItem> skillItems;
    public Dictionary<string, int> understands;

    public QuickTrainingData(int member, int pos, int club, int trainPosition, EMCharacter trainHeroCharacter, int time, List<string> heroes)
    {
        this.member = member;
        targetPosition = pos;
        targetClub = club;
        this.trainPosition = trainPosition;
        this.trainHeroCharacter = trainHeroCharacter;
        this.time = totalTime = time;
        targetHeroes = Utility.Clone(heroes);
    }
}

[Serializable]
public class EMTrainingManager
{
    //训练恢复
    public int _recoverLevel;
    public Dictionary<int, TrainingData> _trainingPlanData = new Dictionary<int, TrainingData>();
    public Dictionary<int, TrainingData> _AItrainingPlanData = new Dictionary<int, TrainingData>();
    public Dictionary<int, QuickTrainingData> _quickTrainingPlanData = new Dictionary<int, QuickTrainingData>();

    private List<List<string>> _quickTrainingRecord;
    public List<List<string>> _playerQuickTrainingRecord  //玩家最近一次快速集训的记录
    {
        get
        {
            if (null == _quickTrainingRecord)
            {
                _quickTrainingRecord = new List<List<string>>(5);
                for (int i = 0; i < 5; i++)
                {
                    _quickTrainingRecord.Add(null);
                }
            }

            return _quickTrainingRecord;
        }
    }

    public void NewGame()
    {
        _recoverLevel = 1;

        _trainingPlanData = new Dictionary<int, TrainingData>();

        _quickTrainingPlanData = new Dictionary<int, QuickTrainingData>();
        
        List<int> teams =  GameManager.Instance._game.GetPlayerTeams();
        for (int i = 0; i < teams.Count; i++)
        {
            EMTeam team = GameManager.Instance._game.GetTeam(teams[i]);
            List<EMTeamMember> members = team.GetAllTeamMember();
            foreach (var m in members)
            {
                _trainingPlanData.Add(m._data.id, new TrainingData(m._data.id));
            }
        }


        if (GameManager.Instance._simAITraning)
        {
            Dictionary<int, EMTeam> otherTeams = GameManager.Instance._game._team;
            foreach (var v in otherTeams)
            {
                EMTeam team = v.Value;
                if (!team.IsPlayerTeam())
                {
                    List<EMTeamMember> members = team.GetAllTeamMember();
                    foreach (var s in members)
                    {
                        _AItrainingPlanData.Add(s._data.id, new TrainingData(s._data.id));
                    }
                }
            }
        }
    }

    public void Continue()
    {
        //发送训练报告
        //bool _isSendTraningReport = false;
        //foreach (var plan in _trainingPlanData)
        //{
        //    if ((GameManager.Instance._game.CurrentDate - plan.Value._trainingPlan.startTime).Days == plan.Value._trainingPlan.days)
        //    {
        //        _isSendTraningReport = true;
        //        break;
        //    }
        //    if (_isSendTraningReport)
        //        break;
        //}

        //if (_isSendTraningReport)
        //{
        //    List<TrainingData> ds = new List<TrainingData>();
        //    foreach (var plan in _trainingPlanData)
        //    {
        //        plan.Value.IsChanged();
        //        ds.Add(Utility.Clone(plan.Value));
        //    }
        //    ds.Sort((x, y) => y._isChanged.CompareTo(x._isChanged));

        //    if(ds.Count>0)
        //    {
        //        List<EmailData.AttributeData> AttData = new List<EmailData.AttributeData>();
        //        foreach (var data in ds)
        //        {
        //            EmailData.AttributeData myData = new EmailData.AttributeData();
        //            myData.playerID = data._memberId;
        //            EMTeamMember member = GameManager.Instance._game.GetTeamMember(myData.playerID);
        //            if (member._todayTraining)
        //                myData.haveTrain = true;
        //            myData.OriAttribute = data._latestMonthData;
        //            myData.LastMonthAdd = data._latestMonthDataAdd;

        //            if (member._data.teamId > 0 && member.GetTeam().IsPlayerTeam())
        //                AttData.Add(myData);
        //        }                
        //        if(AttData.Count>0)
        //           GameManager.Instance._game._emailManager.SendPlayerTrainingResult(AttData);
        //    }
        //}

        DateTime now = GameManager.Instance._game.CurrentDate;

        //训练计划模拟
        List<EmailData.AttributeData> AttData = new List<EmailData.AttributeData>();
        int count = 0;
        foreach (var plan in _trainingPlanData)
        {
            EmailData.AttributeData data = new EmailData.AttributeData();
            data.playerID = plan.Key;
            data.trainingPlanID = plan.Value.Continue(false);
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(data.playerID);
            data.LastMonthReduce = new float[member._data.abilityNew.Length];

            if (null == plan.Value._trainPlanData)
            {
                plan.Value._trainPlanData = new float[member._data.abilityNew.Length];
                for (int i = 0; i < member._data.abilityNew.Length; i++)
                {
                    plan.Value._trainPlanData[i] = member._data.abilityNew[i];
                }
            }

            if (data.trainingPlanID != 0)
            {
                //如果训练项目跨16号 需要显示减少量
                DateTime start = plan.Value._trainingPlan.startTime;
                DateTime end = plan.Value._trainingPlan.startTime.AddDays(plan.Value._trainingPlan.days);
                bool reduce = ((start.Day < 16 && end.Day >= 16) || (start.Day >= 16 && end.Day >= 16 && start.Month < end.Month));

                #region Room Function

                data.OriAttribute = Utility.Clone(plan.Value._trainPlanData);
                data.LastMonthAdd = new float[data.OriAttribute.Length];
                for (int i = 0; i < member._data.abilityNew.Length; i++)
                {
                    data.LastMonthAdd[i] = member._data.abilityNew[i] - data.OriAttribute[i];
                }

                //选手特训后有概率获得额外增长
                LuaManager.CfgRoomFuncData roomData = GameManager.Instance._game.GetRoomFuncValue(EMRoomAddType.TraningEffectChanceAdd);
                if(null != roomData)
                {
                    if(Utility.RandomValid(new System.Random(),0,1,roomData.chance))
                    {
                        for(int aindex = 0; aindex < member._data.abilityNew.Length; aindex++)
                        {
                            float add = data.LastMonthAdd[aindex] * roomData.value;

                            //如果潜力没有到达上线，则训练效果增加
                            if (member._data.potential > member.OverallAbility)
                                member._data.abilityNew[aindex] += add;

                            DebugManager.Log("选手特训后有概率获得额外增长");
                        }
                    }
                }
                #endregion

                data.OriAttribute = Utility.Clone(plan.Value._trainPlanData);
                data.LastMonthAdd = new float[data.OriAttribute.Length];
                data.LastMonthReduce = new float[member._data.abilityNew.Length];
                for (int i = 0; i < member._data.abilityNew.Length; i++)
                {
                    data.LastMonthAdd[i] = member._data.abilityNew[i] - data.OriAttribute[i];
                    if(reduce && member.abilityAgingLast != null)
                    {
                        data.LastMonthReduce[i] = member.abilityAgingLast[i];
                    }
                    else
                    {
                        data.LastMonthReduce[i] = 0;
                    }
                }
                data.haveTrain = true;
                count++;
            }
            else
            {
                data.OriAttribute = new float[plan.Value._trainPlanData.Length];
                data.LastMonthAdd = new float[data.OriAttribute.Length];
                for (int i = 0; i < member._data.abilityNew.Length; i++)
                {
                    data.OriAttribute[i] = member._data.abilityNew[i];
                }
                data.haveTrain = false;
            }
            AttData.Add(data);
        }

        if(count > 0)
        {
            GameManager.Instance._game._emailManager.SendPlayerTrainingResult(AttData);
        }

        if (_AItrainingPlanData.Count != 0)
        {
            foreach (var aiPlan in _AItrainingPlanData)
            {
                aiPlan.Value.Continue(true);
            }
        }


        //快速训练模拟
        if (null == _quickTrainingPlanData)
            _quickTrainingPlanData = new Dictionary<int, QuickTrainingData>();

        List<int> finishQuickTrainingList = new List<int>();
        foreach (var item in _quickTrainingPlanData)
        {
            item.Value.time -= 1;
            if(item.Value.time <= 0)
            {
                finishQuickTrainingList.Add(item.Key);
            }
        }

        //快速训练结果
        if(finishQuickTrainingList.Count > 0)
        {
            Dictionary<int, List<QuickTrainingData>> results = new Dictionary<int, List<QuickTrainingData>>();
            foreach (var m in finishQuickTrainingList)
            {
                QuickTrainingData data = _quickTrainingPlanData[m];

                List<QuickTrainingData> list = null;
                if (!results.TryGetValue(data.targetClub, out list))
                {
                    list = new List<QuickTrainingData>();
                    results.Add(data.targetClub, list);
                }

                list.Add(Utility.Clone(data));

                _quickTrainingPlanData.Remove(m);
            }

            int level = 2;
            try
            {
                level = GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().Const.level;
            }
            catch(Exception e)
            {
                Debug.LogError(e.Message);
            }
            System.Random random = GameManager.Instance._random;

            foreach (var item in results)
            {
                /** 旧集训结算
                //结算
                EMClub club = GameManager.Instance._game.GetClub(item.Key);
                LuaManager.CfgCommunication cfg = club.GetCommunication();
                LuaManager.CfgCommunicationExp cfgExp = LuaManager.Instance.GetCfgCommunicationExp(cfg.exp);
                LuaManager.CfgCommunicationSkill cfgSkill = LuaManager.Instance.GetCfgCommunicationSkill(cfg.skill);
                foreach (var train in item.Value)
                {
                    train.skillItems = new List<EMTeamMember.MemberSkillItem>();
                    EMTeamMember member = GameManager.Instance._game.GetTeamMember(train.member);

                    List<LuaManager.CfgCommunicationSkill.CfgCommunicationSkillItem> cfgSkillHero = new List<LuaManager.CfgCommunicationSkill.CfgCommunicationSkillItem>();
                    List<LuaManager.CfgCommunicationSkill.CfgCommunicationSkillItem> cfgSkillOther = new List<LuaManager.CfgCommunicationSkill.CfgCommunicationSkillItem>();
                    List<LuaManager.CfgCommunicationSkill.CfgCommunicationSkillItem> cfgSkillCategory = new List<LuaManager.CfgCommunicationSkill.CfgCommunicationSkillItem>();
                    foreach (var skill in cfgSkill.skillItems[train.targetPosition])
                    {
                        if(skill.type[0] == EMMobaUnderstandType.HeroCharacter)
                        {
                            cfgSkillHero.Add(skill);
                        }
                        else if(skill.type[0] == EMMobaUnderstandType.NONE)
                        {
                            cfgSkillOther.Add(skill);
                        }
                        else
                        {
                            cfgSkillCategory.Add(skill);
                        }
                    }

                    //英雄 定位理解
                    if(train.targetHeroes ==null || train.targetHeroes.Count == 0)
                    {
                        //英雄 由AI的同位置的选手的周产出范围*集训天数/7
                        foreach (var skill in cfgSkillHero)
                        {
                            int weekNumHero = Utility.Random(GameManager.Instance._random, skill.num[0], skill.num[1] + 1) * train.totalTime / 7;
                            if (weekNumHero > 0)
                            {
                                List<string> heroCharacher = new List<string>();
                                for (int h = 0; h < skill.param.Count; h++)
                                {
                                    heroCharacher.Add(skill.param[h]);
                                }
                                if (heroCharacher.Count > 0)
                                {
                                    List<int> avaliableHeroes = LuaManager.Instance.GetTargetTypeHeroes(heroCharacher);
                                    LuaManager.CfgMobaSkillMatchOutput cfgOutput = LuaManager.Instance.GetCfgMobaSkillMatchOutput(member.Overall / 20);
                                    float heroWeightValue = member.Overall / 20 - cfgOutput.star;
                                    heroWeightValue = Mathf.Clamp(heroWeightValue, 0, 0.5f);

                                    List<int> weightBase = cfgOutput.weight[(int)(heroWeightValue / 0.1f)];
                                    int heroWeightTotal = weightBase[0] + weightBase[1] + weightBase[2];
                                    int[] heroWeight = new int[] { weightBase[0], weightBase[0] + weightBase[1], heroWeightTotal };

                                    for (int j = 0; j < weekNumHero; j++)
                                    {
                                        int hero = avaliableHeroes[Utility.Random(GameManager.Instance._random, 0, avaliableHeroes.Count)];
                                        int baseLevel = member.GetHeroSkillLevel(hero);
                                        int weight = Utility.Random(GameManager.Instance._random, 0, heroWeightTotal);
                                        if (weight < heroWeight[0]) //同英雄同星级理解
                                        {
                                            member.AddSkillUnderstanding(EMMobaUnderstandType.HeroSpecified, Mathf.Clamp(baseLevel, 1, cfgOutput.materialLevel), hero.ToString());
                                            train.skillItems.Add(new EMTeamMember.MemberSkillItem(EMMobaUnderstandType.HeroSpecified, Mathf.Clamp(baseLevel, 1, cfgOutput.materialLevel), hero.ToString()));
                                        }
                                        else if (weight < heroWeight[1]) //同英雄+1星级理解
                                        {
                                            member.AddSkillUnderstanding(EMMobaUnderstandType.HeroSpecified, Mathf.Clamp(baseLevel + 1, 1, cfgOutput.materialLevel), hero.ToString());
                                            train.skillItems.Add(new EMTeamMember.MemberSkillItem(EMMobaUnderstandType.HeroSpecified, Mathf.Clamp(baseLevel + 1, 1, cfgOutput.materialLevel), hero.ToString()));
                                        }
                                        else //同英雄-1星级通用定位理解
                                        {
                                            string character = heroCharacher[Utility.Random(GameManager.Instance._random, 0, heroCharacher.Count)];
                                            member.AddSkillUnderstanding(EMMobaUnderstandType.HeroCharacter, Mathf.Clamp(baseLevel - 1, 1, cfgOutput.materialLevel > 3 ? 3 : cfgOutput.materialLevel), character);
                                            train.skillItems.Add(new EMTeamMember.MemberSkillItem(EMMobaUnderstandType.HeroCharacter, Mathf.Clamp(baseLevel - 1, 1, cfgOutput.materialLevel > 3 ? 3 : cfgOutput.materialLevel), character));
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        foreach(var memberHero in train.targetHeroes)
                        {
                            int heroId = 0;
                            List<string> heroCharacter = new List<string>();
                            if (int.TryParse(memberHero, out heroId))
                            {
                                LuaManager.CfgChampions cfgHero = LuaManager.Instance._cfgGetHeroData(heroId);
                                heroCharacter = new List<string>(cfgHero.role);
                            }
                            else
                            {
                                heroCharacter.Add(memberHero);
                            }

                            bool add = false;
                            foreach (var skill in cfgSkillHero)
                            {
                                List<string> heroCharacher = new List<string>();
                                for (int h = 0; h < skill.param.Count; h++)
                                {
                                    heroCharacher.Add(skill.param[h]);
                                }
                                if (heroCharacher.Count > 0)
                                {
                                    bool match = false;
                                    foreach (var idle in heroCharacter)
                                    {
                                        if (heroCharacher.Contains(idle))
                                        {
                                            match = true;
                                            break;
                                        }
                                    }

                                    if (match)
                                    {
                                        int num = Utility.Random(GameManager.Instance._random, skill.num[0], skill.num[1] + 1) * train.totalTime / 7 / train.targetHeroes.Count;
                                        if (num > 0)
                                        {
                                            LuaManager.CfgMobaSkillMatchOutput cfgOutput = LuaManager.Instance.GetCfgMobaSkillMatchOutput(member.Overall / 20);
                                            float heroWeightValue = member.Overall / 20 - cfgOutput.star;
                                            heroWeightValue = Mathf.Clamp(heroWeightValue, 0, 0.5f);
                                            int level = 0;
                                            List<int> weightBase = cfgOutput.weight[(int)(heroWeightValue / 0.1f)];
                                            int heroWeightTotal = weightBase[0] + weightBase[1] + weightBase[2];
                                            int[] heroWeight = new int[] { weightBase[0], weightBase[0] + weightBase[1], heroWeightTotal };
                                            if (heroId > 0)
                                            {
                                                int baseLevel = member.GetHeroSkillLevel(heroId);
                                                if(!Utility.RandomValid(GameManager.Instance._random, 0, heroWeight[1], heroWeight[0]))
                                                {
                                                    baseLevel++;
                                                }
                                                level = Mathf.Clamp(baseLevel, 1, cfgOutput.materialLevel);
                                            }
                                            else
                                            {
                                                List<int> avaliableHero = LuaManager.Instance.GetTargetTypeHeroes(new List<string>() { memberHero });
                                                if (avaliableHero.Count > 0)
                                                {
                                                    int hero = avaliableHero[Utility.Random(GameManager.Instance._random, 0, avaliableHero.Count)];
                                                    level = member.GetHeroSkillLevel(hero) - 1;
                                                }
                                                else
                                                    level = 0;
                                                level = Mathf.Clamp(level, 1, cfgOutput.materialLevel > 3 ? 3 : cfgOutput.materialLevel);
                                            }
                                            string param = heroId > 0 ? heroId.ToString() : memberHero;
                                            member.AddSkillUnderstanding(heroId > 0 ? EMMobaUnderstandType.HeroSpecified : EMMobaUnderstandType.HeroCharacter, level, param);
                                            train.skillItems.Add(new EMTeamMember.MemberSkillItem(heroId > 0 ? EMMobaUnderstandType.HeroSpecified : EMMobaUnderstandType.HeroCharacter, level, param));
                                        }
                                        add = true;
                                    }
                                }
                            }
                            if(!add) //保底
                            {
                                int num = (int)(Utility.Random(GameManager.Instance._random, -3f, 1f) * train.totalTime) / 7 / train.targetHeroes.Count;
                                if(num > 0)
                                {
                                    LuaManager.CfgMobaSkillMatchOutput cfgOutput = LuaManager.Instance.GetCfgMobaSkillMatchOutput(member.Overall / 20);
                                    float heroWeightValue = member.Overall / 20 - cfgOutput.star;
                                    heroWeightValue = Mathf.Clamp(heroWeightValue, 0, 0.5f);

                                    List<int> weightBase = cfgOutput.weight[(int)(heroWeightValue / 0.1f)];
                                    int heroWeightTotal = weightBase[0] + weightBase[1] + weightBase[2];
                                    int[] heroWeight = new int[] { weightBase[0], weightBase[0] + weightBase[1], heroWeightTotal };
                                    int level = 0;
                                    if (heroId > 0)
                                    {
                                        int baseLevel = member.GetHeroSkillLevel(heroId);
                                        if (!Utility.RandomValid(GameManager.Instance._random, 0, heroWeight[1], heroWeight[0]))
                                        {
                                            baseLevel++;
                                        }
                                        level = Mathf.Clamp(baseLevel, 1, cfgOutput.materialLevel);
                                    }
                                    else
                                    {
                                        List<int> avaliableHero = LuaManager.Instance.GetTargetTypeHeroes(new List<string>() { memberHero });
                                        if (avaliableHero.Count > 0)
                                        {
                                            int hero = avaliableHero[Utility.Random(GameManager.Instance._random, 0, avaliableHero.Count)];
                                            level = member.GetHeroSkillLevel(hero) - 1;
                                        }
                                        else
                                            level = 0;
                                        level = Mathf.Clamp(level, 1, cfgOutput.materialLevel > 3 ? 3 : cfgOutput.materialLevel);
                                    }
                                    string param = heroId > 0 ? heroId.ToString() : memberHero;
                                    member.AddSkillUnderstanding(heroId > 0 ? EMMobaUnderstandType.HeroSpecified : EMMobaUnderstandType.HeroCharacter, level, param);
                                    train.skillItems.Add(new EMTeamMember.MemberSkillItem(heroId > 0 ? EMMobaUnderstandType.HeroSpecified : EMMobaUnderstandType.HeroCharacter, level, param));
                                }
                            }
                        }
                    }

                    //其他理解
                    if(cfgSkillOther.Count > 0)
                    {
                        foreach (var skill in cfgSkillOther)
                        {
                            int weekNumOther = Utility.Random(GameManager.Instance._random, skill.num[0], skill.num[1] + 1) * train.totalTime / 7;
                            if (weekNumOther > 0)
                            {
                                List<EMMobaUnderstandType> otherTypes = LuaManager.Instance.GetMobaUnderstandTypeOther();
                                for (int i = 0; i < weekNumOther; i++)
                                {
                                    EMMobaUnderstandType type = otherTypes[Utility.Random(GameManager.Instance._random, 0, otherTypes.Count)];
                                    member.AddSkillUnderstanding(type, 1);
                                    train.skillItems.Add(new EMTeamMember.MemberSkillItem(type, 1));
                                }
                            }
                        }
                    }

                    //经验
                    float exp = Utility.Random(GameManager.Instance._random, cfgExp.expAdd[train.targetPosition][0], cfgExp.expAdd[train.targetPosition][1]) * train.totalTime / 7;
                    if (exp < 0) exp = Utility.Random(GameManager.Instance._random, -2f, 1f); //保底经验
                    if (exp < 0) exp = 0;
                    if (exp > 0) exp = Mathf.Clamp(exp, 0, member._data.experienceMax - member.experienceCurrent);
                    member.AddExperience(exp);
                    train.expAdd = exp;
                }
                **/

                foreach (var train in item.Value)
                {
                    EMTeamMember member = GameManager.Instance._game.GetTeamMember(train.member);

                    //经验
                    bool focus = (int)member.MobaPosition == train.trainPosition;
                    int exp = LuaManager.Instance.GetCfgCommunicationTrainExpOutput(level, focus, random) * train.totalTime / 7;
                    if (exp < 1) exp = 1;   //保底产出1经验
                    train.expAdd = exp;
                    member.AddExperience(exp);

                    //理解
                    train.understands = new Dictionary<string, int>();
                    foreach (var hero in train.targetHeroes)
                    {
                        focus = false;
                        if (hero == train.trainHeroCharacter.ToString())
                            focus = true;
                        else
                        {
                            int heroId = 0;
                            if (int.TryParse(hero, out heroId))
                            {
                                LuaManager.CfgChampions cfgHero = LuaManager.Instance._cfgGetHeroData(heroId);
                                if (null != cfgHero)
                                {
                                    foreach (var role in cfgHero.role)
                                    {
                                        if(role == train.trainHeroCharacter.ToString())
                                        {
                                            focus = true;
                                            break;
                                        }
                                    }
                                }
                            }
                        }

                        int understand = LuaManager.Instance.GetCfgCommunicationTrainHeroOutput(level, focus, random) / train.targetHeroes.Count * train.totalTime / 7;
                        train.understands.Add(hero, understand);
                        member.ChangeTargetHeroUnderstandExp(hero, understand);
                    }
                }

                //发邮件
                GameManager.Instance._game._emailManager.SendQuickTrainingEnd(item.Value);
            }
        }
    }

    public void StartPlayerTrainingPlan(EMTeamMember member, int plan, int coach, DateTime date)
    {
        TrainingData._trainingPlanItem TrainItem = new TrainingData._trainingPlanItem();
        TrainItem.id = plan;
        TrainItem.coach = coach;
        TrainItem.startTime = date;
        LuaManager.CfgTrainingData MyTrainingData = LuaManager.Instance.GetTrainingPlanData(TrainItem.id);
        TrainItem.days = MyTrainingData.days;
        member.AddEndurance(-MyTrainingData.enduranceCost);
        member.AddExperience(-MyTrainingData.expCost);
        TrainingData trainPlan = GetTraningData(member._data.id);
        trainPlan._trainingPlan = TrainItem;
        if (trainPlan._trainingPlan.coach != 0)
            ((EMStaffCoach)GameManager.Instance._game.GetStaff(trainPlan._trainingPlan.coach))._guideCount += 1;

        trainPlan._trainPlanData = new float[member._data.abilityNew.Length];
        for (int i = 0; i < member._data.abilityNew.Length; i++)
        {
            trainPlan._trainPlanData[i] = member._data.abilityNew[i];
        }
    }

    public void StopPlayerTrainingPlan(int member)
    {
        TrainingData data = GetTraningData(member);
        data._trainingPlan.id = 0;
        data._trainingPlan.effect = 1;
        EMStaff coach = GameManager.Instance._game.GetStaff(data._trainingPlan.coach);
        if (coach != null && coach is EMStaffCoach)
        {
            if ((coach as EMStaffCoach)._guideCount > 0)
                (coach as EMStaffCoach)._guideCount -= 1;
        }
        data._trainingPlan.coach = 0;
        GameManager.Instance._game.GetTeamMember(member).LastTrainingDate = GameManager.Instance._game.CurrentDate;
    }

    public void AddPlayerTraningData(int member)
    {
        if (!_trainingPlanData.ContainsKey(member))
        {
            _trainingPlanData.Add(member, new TrainingData(member));
        }
    }

    public void AddAITraningData(int member)
    {
        if (!_AItrainingPlanData.ContainsKey(member))
        {
            _AItrainingPlanData.Add(member, new TrainingData(member));
        }
    }

    public void AddQuickTrainingData(int member, int targetPosition, int club, EMCommunication.CommunicationTrain train, int time, List<string> heroes)
    {
        if (null == _quickTrainingPlanData)
            _quickTrainingPlanData = new Dictionary<int, QuickTrainingData>();

        if (!_quickTrainingPlanData.ContainsKey(member))
        {
            QuickTrainingData data = new QuickTrainingData(member, targetPosition, club, train._trainPosition, train._trainHero, time, heroes);
            _quickTrainingPlanData.Add(member, data);

            _playerQuickTrainingRecord[targetPosition] = Utility.Clone(heroes);
        }
    }

    public TrainingData GetTraningData(int memberId)
    {
        if (!_trainingPlanData.ContainsKey(memberId))
        {
            _trainingPlanData.Add(memberId, new TrainingData(memberId));
        }
        return _trainingPlanData[memberId];
    }

    public bool IsMemberTraining(int memberId)
    {
        return GetTraningData(memberId)._trainingPlan.id > 0;
    }

    public bool IsMemberHaveQuickTrainingData(int member)
    {
        if (null == _quickTrainingPlanData)
            _quickTrainingPlanData = new Dictionary<int, QuickTrainingData>();

        return _quickTrainingPlanData.ContainsKey(member);
    }

    public bool IsClubHaveQuickTrainingData(int club)
    {
        if (null == _quickTrainingPlanData)
            _quickTrainingPlanData = new Dictionary<int, QuickTrainingData>();

        foreach (var item in _quickTrainingPlanData)
        {
            if (item.Value.targetClub == club)
                return true;
        }

        return false;
    }

    public QuickTrainingData GetQuickTrainingDataByClub(int club)
    {
        if (null == _quickTrainingPlanData)
            _quickTrainingPlanData = new Dictionary<int, QuickTrainingData>();

        foreach (var item in _quickTrainingPlanData)
        {
            if (item.Value.targetClub == club)
                return item.Value;
        }

        return null;
    }

    public void RemoveTrainingDataByTransfer(EMTeamMember member, bool isPlayer)
    {
        if (isPlayer && _trainingPlanData.ContainsKey(member._data.id))
        {
            int coachID = _trainingPlanData[member._data.id]._trainingPlan.coach;
            if(coachID > 0)
            {
                EMStaffCoach coach = GameManager.Instance._game.GetStaff(coachID) as EMStaffCoach;
                if (coach._guideCount > 0)
                    coach._guideCount--;
            }
            _trainingPlanData.Remove(member._data.id);
        }
        else if (!isPlayer && _AItrainingPlanData.ContainsKey(member._data.id))
        {
            _AItrainingPlanData.Remove(member._data.id);
        }

        if(null != _quickTrainingPlanData && _quickTrainingPlanData.ContainsKey(member._data.id))
        {
            _quickTrainingPlanData.Remove(member._data.id);
        }
    }

    public void RemoveTrainingDataByRetire(EMTeamMember member)
    {
        if (_trainingPlanData.ContainsKey(member._data.id))
        {
            _trainingPlanData.Remove(member._data.id);
        }
        else if (_AItrainingPlanData.ContainsKey(member._data.id))
        {
            _AItrainingPlanData.Remove(member._data.id);
        }

        if (null != _quickTrainingPlanData && _quickTrainingPlanData.ContainsKey(member._data.id))
        {
            _quickTrainingPlanData.Remove(member._data.id);
        }
    }
}

