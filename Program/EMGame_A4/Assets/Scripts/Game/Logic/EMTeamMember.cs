using UnityEngine;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;
using XL.Game.Language;



[Serializable]
public class TeamMemberData : EMData
{
    public int id;
    public int dataRandomId;//数据模板ID
    public EMGameType game;
    public string firstName;
    public string lastName;
    public string nickName;
    public string figure = "head2_hair1_glass1_bread0";
    public string customfigure = "";

    public string name = "hu jianglong";
    public string fullname = "hu 'sky' jianglong";

    public EMNation nation;
    public string region;
    public string birth = "1986.1.1";

    public int teamId;
    public int fans;
      
    public float bodyEndurance;//身体耐力
    public float mentalEndurance;//心理耐力

    protected float[] ability; //老版本能力

    private float[] _ability;
    public float[] abilityNew//新版本游戏能力
    {
        get
        {
            if(null == _ability)
            {
                _ability = new float[5];
                if (null != ability)
                {
                    for (int i = 0; i < _ability.Length; i++)
                    {
                        _ability[i] = ability[i];
                    }
                }
            }
            return _ability;
        }
        set
        {
            _ability = value;
        }
    }

    public string[] position;//位置
    public string[] style;//风格

    public int potential;//天赋
    public int experienceMax; //最大经验
    public int endurance; //总耐力值
    public float personality; //相性值
    public int[] characteristic; //特性
    public int patience; //谈判耐心值
    public int contractAttitude; //合同态度模板id
    public int[] teamClaim; //战队要求
    public int[] TeamClaim { get { if (null == teamClaim) teamClaim = new int[] { 100001 }; return teamClaim; } }
    public int[] upgradeClaim; //突破要求
    public int[] upgradePotential; //突破潜力
    public int conversationPoolID; //选手对话池id
    private int _skillLimit; //MOBA 英雄技巧潜力上限
    public int skillLimit
    {
        set
        {
            _skillLimit = value;
        }
        get
        {
            if(_skillLimit == 0) //旧存档 再次从配置获取
            {
                TeamMemberRandomTemplate template = null;
                GameManager.Instance._game._regenManager._teamMemberTemplate.TryGetValue(dataRandomId, out template);
                if (null != template && null != template.skillLimit && template.skillLimit.Length == 2)
                    _skillLimit = Utility.Random(GameManager.Instance._random, template.skillLimit[0], template.skillLimit[1]);
                else
                    _skillLimit = Utility.Random(GameManager.Instance._random, 50, 70);
            }
            return _skillLimit;
        }
    }

    /// <summary>
    /// 配置表 载入时做一些初始化处理
    /// </summary>
    public override void InitData()
    {
        if (this.figure == null || this.figure == "")
            this.figure = GameManager.Instance._game._regenManager.GetTeamMemberHead();

        if (this.region == null || this.region == "")
        {
            string[] regions = LuaManager.Instance.GetRegions(this.nation);
            int regionIndex = UnityEngine.Random.Range(0, regions.Length);
            string regionStr = regions[regionIndex];
            this.region = regionStr;
        }

        teamId = 0;
    }

    public void SetName(string first,string last,string nickname)
    {
        this.firstName = first;
        this.lastName = last;
        this.nickName = nickname;

        this.name = this.lastName + " " + this.firstName;
        this.fullname = this.lastName + " '" + this.nickName + "' " + this.firstName;
    }

}


[Serializable]
public partial class EMTeamMember
{
    public TeamMemberData _data;

    private DateTime _lastTrainingDate;
    public DateTime LastTrainingDate
    {
        get
        {
            if (_lastTrainingDate == null)
                _lastTrainingDate = new DateTime(1997, 1, 19);
            return _lastTrainingDate;
        }

        set
        {
            _lastTrainingDate = value;
        }
    }

    [NonSerialized]
    public EMCareerRole _role;

    public EMTeamMember()
    {
        _data = new TeamMemberData();
    }

    public void InitCustomPlayer(LuaManager.CfgCustomPlayer customPlayer)
    {
        this._data.SetName(customPlayer.firstName, customPlayer.lastName, customPlayer.nickName);
        this._data.birth = customPlayer.birth;
        this._data.nation = customPlayer.nation;
        this._data.region = customPlayer.region;
        this._data.customfigure = customPlayer.customfigure;


        //选手的能力值不改变，只是分布情况做一个类似分布
        float total = 0;
        foreach(var item in this._data.abilityNew)
        {
            total += item;
        }

        float total2 = 0;
        for (int i = 0; i <5; i++)
        {
            total2 += customPlayer.ability[i];
        }

        for (int i=0;i < this._data.abilityNew.Length;i++ )
        {
           float wight =  customPlayer.ability[i] / total2;
           this._data.abilityNew[i] = total * wight;
        }
    }

    public void InitNation(EMNation nation)
    {
        _data.nation = nation;

        //region
        string[] regions = LuaManager.Instance.GetRegions(_data.nation);
        int regionIndex =  UnityEngine.Random.Range(0, regions.Length);
        string regionStr = regions[regionIndex];
        _data.region = regionStr;
    }

    public void Reset()
    {
        ResetAbility();
        ResetEndurance();
        ResetContract();
        ResetEmotion();
        ResetTeamBuilding();
    }

    public void Continue()
    {
        //去掉香港和台湾的国籍
        if (_data.nation == EMNation.TPE || _data.nation == EMNation.HKG)
            InitNation(EMNation.CHN);

        if (_contractStatus == ContractStatus.Retired)
            return;

        if (IsPlayerMember())
        {
            //成就判断
            if (Overall >= 92f)
            {
                GameManager.Instance._game._achivementManager.UnlockAchievement("achivement008"); //五星选手成就
                GameManager.Instance._achivementManager_Wegame.MakeAchievement("achivement008");//五星选手成就
            }

            ContinueTeamBuilding();
            ContinueEmotion();
            ContinueRelation();
            ContinueUpgradePotential();
        }

        ContinueAbility();
        ContinueContract();
        ContinueTransfer();
    }


    /// <summary>
    /// 比赛结束
    /// </summary>
    /// <param name="match"></param>
    public void EndMatch(EMMatch match)
    {
        if(IsPlayerMember())
        {
            AppearanceTimes[GameManager.Instance._game.CurrentDate.Month - 1] += 1;

            //1.比赛的消�?
            LuaManager.CfgMatchConsume data = LuaManager.Instance.GetMatchConsume(0);
            if (!match.IsFriendMatch && !match._isCup)
            {
                EMCompetition cp = GameManager.Instance._game.GetCompetition(match.CompetitionId);
                data = LuaManager.Instance.GetMatchConsume(cp.Const.level);
            }

            this.MentalFitness -= data.mentalConsumePerMatch[0] + (data.mentalConsumePerMatch[1] - data.mentalConsumePerMatch[0]) * (100f-this.FinalMentalEndurance)/100;
            this.BodyFitness -= data.bodyConsumePerMatch[0] + (data.bodyConsumePerMatch[1] - data.bodyConsumePerMatch[0]) * (100f - this.FinalBodyEndurance) / 100;
        }
        
    }


    /// <summary>
    /// 是否是战队首发
    /// </summary>
    /// <returns></returns>
    public TeamLineupType GetLineupType()
    {
        if(_data.teamId > 0 && !IsPlayerMember())
        {
            EMTeam team = GetTeam();
            if(null != team)
            {
                int index = 0;
                for(int i = 0; i < team._data.members.Count; i ++)
                {
                    if(team._data.members[i] == _data.id)
                    {
                        index = i;
                        break;
                    }
                }

                if (index < 5)
                    return TeamLineupType.starting;
                else
                    return TeamLineupType.bench;
            }
        }

        if(null != CurrentContract)
        {
            return CurrentContract.lineUpType;
        }

        return TeamLineupType.bench;
    }

    public bool IsFristLineup()
    {
        EMTeam team = GetTeam();
        if (team != null)
        {
            for (int i = 0; i < 5; i++)
            {
                if (_data.id == team._data.members[i])
                    return true;
            }
        }
        return false;
    }

    public string GetStyleHint(string style)
    {
        if (_data.game == EMGameType.MOBA)
        {
            LuaManager.CfgPlayerStyle playerStyle = LuaManager.Instance.GetPlayerStyleMOBA(style);

            return playerStyle.GetStyleHint();
        }
        else if(_data.game == EMGameType.FPS)
        {
            LuaManager.CfgPlayerStyle playerStyle = LuaManager.Instance.GetPlayerStyleFPS(style);

            return playerStyle.GetStyleHint();
        }

        return "";
    }

    public EMCompetition GetCompetition()
    {
        if (_data.teamId > 0)
            return GameManager.Instance._game.GetTeam(_data.teamId).GetCurrentLeague();

        foreach (var c in GameManager.Instance._game._competition)
        {
            if (c.Value.Const.level == leagueLevel && LuaManager.Instance.GetDivision(_data.game, _data.nation) == c.Value.Const.division)
            {
                return c.Value;
            }
        }

        Utility.LogError("Missing Competition !");
        return null;
    }

    public EMTeam GetTeam()
    {
        if(GameManager.Instance._game!=null)
            return GameManager.Instance._game.GetTeam(_data.teamId);
        return null;
    }

    public EMClub GetClub()
    {
        EMTeam team = GameManager.Instance._game.GetTeam(_data.teamId);
        if (team != null)
        {
            return team.GetClub();
        }
        return null;
    }

    public string GetClubName()
    {
        EMTeam team = GameManager.Instance._game.GetTeam(_data.teamId);
        if (team != null)
        {
            return team.GetClub()._data.name;
        }

        return "";
    }


    /// <summary>
    ///  //得到人物体型 1标准 2高瘦 3肥胖 4标准 6高瘦 5肥胖
    /// </summary>
    /// <returns></returns>
    public int GetBodyType()
    {
        string[] figure = this._data.figure.Split('_');
        for (int k = 0; k < figure.Length; k++)
        {
            if (figure[k].Contains("head"))
            {
               int index = int.Parse(figure[k].Substring(4));

               if(index==1 || index == 4)
                return 1;

                if (index == 2 || index == 6)
                    return 2;

                if (index == 3 || index == 5)
                    return 3;
            }
        }

        return 0;
    }

    public bool _isPlayerMember;

    /// <summary>
    /// 是否是玩家选手
    /// </summary>
    /// <returns></returns>
    public bool IsPlayerMember()
    {
        if (_isPlayerMember)
            return true;

        List<int> teams = GameManager.Instance._game.GetPlayerTeams();
        foreach (var t in teams)
        {
            EMTeam team = GameManager.Instance._game.GetTeam(t);
            foreach (var memberid in team._data.members)
            {
                if (_data.id == memberid)
                    return true;
            }
        }
        return false;
    }

}

