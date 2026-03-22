using UnityEngine;
using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;


public class MobaGameData : MonoBehaviour
{
    public EMTeam _team1;
    public EMTeam _team2;

    public EMTeamMember[] _teamMember1;
    public EMTeamMember[] _teamMember2;

    public bool _useTemplate;
    public int _team1TemplateId;
    public int _team2TemplateId;
    public EMGameType _gameType = EMGameType.MOBA;

    void Awake()
    {
        if(!GameManager.Exists)
        {
            if (_useTemplate)
            {
                _teamMemberTemplate = CreateTemplateTeamMember();
                _teamTemplate = CreateTemplateTeam();
                _teamMember = CreateTeamMember();

                _team1 = CreateTeam(_gameType, _team1TemplateId);
                _team2 = CreateTeam(_gameType, _team2TemplateId);

                InitTeam(_team1);
                InitTeam(_team2);

                _teamMember1 = new EMTeamMember[5];
                for (int i = 0; i < _teamMember1.Length; i++)
                {
                    _teamMember1[i] = GetTeamMember(_team1._data.members[i]);
                }

                _teamMember2 = new EMTeamMember[5];
                for (int i = 0; i < _teamMember2.Length; i++)
                {
                    _teamMember2[i] = GetTeamMember(_team2._data.members[i]);
                }
            }
            else
            {
                if(CSGameManager.Exists)
                {
                    _team1._data.fpsLineupData._fpsTactics = new Dictionary<int, FpsTacticData>();
                    _team2._data.fpsLineupData._fpsTactics = new Dictionary<int, FpsTacticData>();
                    foreach (var item in LuaManager.Instance.GetAllFPSTactic())
                    {
                        FpsTacticData data = new FpsTacticData();
                        data._id = item.Value.id;
                        data._name = item.Value.name;
                        data._tacticExperience = 0;
                        data._used = true;
                        data._tacticSetting = new List<FpsTacticSetting>();
                        //TODO Get Tactic Detail From Cfg
                        data._tacticSetting.Add(new FpsTacticSetting(0));
                        data._tacticSetting.Add(new FpsTacticSetting(1));
                        data._tacticSetting.Add(new FpsTacticSetting(2));
                        data._tacticSetting.Add(new FpsTacticSetting(3));
                        data._tacticSetting.Add(new FpsTacticSetting(4));
                        _team1._data.fpsLineupData._fpsTactics.Add(item.Value.id, data);
                        _team2._data.fpsLineupData._fpsTactics.Add(item.Value.id, data);
                    }
                }
            }
        }
    }


    [NonSerialized]
    public Dictionary<int, TeamMemberRandomTemplate> _teamMemberTemplate = new Dictionary<int, TeamMemberRandomTemplate>();
    [NonSerialized]
    public Dictionary<int, TeamRandomTemplate> _teamTemplate = new Dictionary<int, TeamRandomTemplate>();
    [NonSerialized]
    public Dictionary<int, EMTeamMember> _teamMember = new Dictionary<int, EMTeamMember>();


    Dictionary<int, TeamMemberRandomTemplate> CreateTemplateTeamMember()
    {
        LuaManager.Instance.DoFile("CfgTeamMember.lua");

        LuaDictTable members = LuaManager.Instance.GetTable("CfgTeamMemberRandom").ToDictTable();

        Dictionary<int, TeamMemberRandomTemplate> tp = new Dictionary<int, TeamMemberRandomTemplate>();
        foreach (var member in members)
        {
            LuaTable memberTable = (LuaTable)member.Value;
            int memberTemplateId = Convert.ToInt32(memberTable["id"]);

            TeamMemberRandomTemplate tm = new TeamMemberRandomTemplate();
            tm.LoadCfg(memberTable);
            tp.Add(memberTemplateId, tm);
        }

        return tp;

    }

    Dictionary<int, TeamRandomTemplate> CreateTemplateTeam()
    {
        LuaManager.Instance.DoFile("CfgTeamRandom.lua");
        Dictionary<int, TeamRandomTemplate> tp = new Dictionary<int, TeamRandomTemplate>();
        LuaDictTable teams = LuaManager.Instance.GetTable("CfgTeamRandom").ToDictTable();
        foreach (var team in teams)
        {
            LuaTable teamTable = (LuaTable)team.Value;

            int teamTemplateId = Convert.ToInt32(teamTable["id"]);

            TeamRandomTemplate tm = new TeamRandomTemplate();
            tm.LoadCfg(teamTable);
            tp.Add(teamTemplateId, tm);
        }
        return tp;
    }

    Dictionary<int, EMTeamMember> CreateTeamMember()
    {
        LuaManager.Instance.DoFile("CfgTeamMember.lua");
        Dictionary<int, EMTeamMember> m = new Dictionary<int, EMTeamMember>();
        LuaDictTable members = LuaManager.Instance.GetTable("CfgTeamMember").ToDictTable();

        foreach (var member in members)
        {
            LuaTable memberTable = (LuaTable)member.Value;
            int memberId = Convert.ToInt32(memberTable["id"]);

            if (_teamMember.ContainsKey(memberId))
            {
                DebugManager.DebugError("LoadTeamMemberCfg => _teamMember has the same key.");
                continue;
            }

            EMTeamMember tm = new EMTeamMember();
            tm.freeAgentRecyleTime = UnityEngine.Random.Range(30, 90);//选手生成时随机一个回收时长值
            tm._data.LoadCfg(memberTable);
            m.Add(memberId, tm);
        }

        return m;
    }

    public void InitTeam(EMTeam t)
    {
        //创建随机队员
        if (t._data.fixedMembers != null)
        {
            for (int ti = 0; ti < t._data.fixedMembers.Length; ti++)
            {
                if (ti < t._data.members.Count)
                {
                    EMTeamMember member = GetTeamMember(t._data.fixedMembers[ti]);
                    if (member._data.teamId == 0)
                    {
                        t._data.members[ti] = t._data.fixedMembers[ti];
                    }
                    else
                    {
                        Utility.LogError("member already has team.");
                    }
                }

                else break;
            }
        }

        int beginIndex = 0;
        if (t._data.fixedMembers != null)
        {
            beginIndex = t._data.fixedMembers.Length;
        }

        for (int ti = beginIndex; ti < t._data.members.Count; ti++)
        {
            int index = ti - beginIndex;

            int teamMemberTemplateId = 0;
            if (index < t._data.randomMembers.Length)
                teamMemberTemplateId = t._data.randomMembers[index];
            else teamMemberTemplateId = t._data.randomMembers[t._data.randomMembers.Length - 1];

            EMTeamMember member = CreateTeamMember(_gameType, EMDivision.AFME, teamMemberTemplateId);
            member._data.id = _teamMember.Count;
            _teamMember.Add(member._data.id, member);
            t._data.members[ti] = member._data.id;
        }

    }

    public EMTeamMember GetTeamMember(int memberId)
    {
        if (!this._teamMember.ContainsKey(memberId))
        {
            Utility.LogError("GetTeamMember have no teammember" + memberId.ToString());
            return null;
        }

        EMTeamMember t = this._teamMember[memberId];
        return t;
    }

    #region Create Teammember
    public EMTeamMember CreateTeamMember(EMGameType game, EMDivision division, int teamMemberTemplateId)
    {
        TeamMemberRandomTemplate memberTemplate = _teamMemberTemplate[teamMemberTemplateId];
        EMTeamMember member = memberTemplate.CreateTeamMemberRandom(division, game,false);
        return member;
    }

    public EMTeamMember CreateTeamMember(EMTeamMember member)
    {
        return CreateTeamMember(member._data.game, member.GetCompetition().Const.division, member._data.dataRandomId);
    }

    #endregion

    #region Create Team
    public EMTeam CreateTeam(EMGameType game, int teamTemplateId)
    {

        TeamRandomTemplate teamTemplate = _teamTemplate[teamTemplateId];
        EMTeam team = teamTemplate.CreateTeamRandom(game);
        return team;
    }
    #endregion
}
