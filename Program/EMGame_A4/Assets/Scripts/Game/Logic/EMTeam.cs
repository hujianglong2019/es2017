using UnityEngine;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;
using XL.Game.Language;

[Serializable]
public class TeamRandomTemplate : EMData
{
    public int id;
    public int[] count;
    public int[] fixedMembers;
    public int[] randomMembers;
    public int clubTemplateId;
    public int[] teamInstruction;//Moba:  FPS:0节奏1强起2残局
    public int[] memberInstruction;
    public int[] banList;
    public int[] topPickList;
    public int[] jugPickList;
    public int[] midPickList;
    public int[] adcPickList;
    public int[] supPickList;
    public string[] mobaTatic;
    public EMTeam CreateTeamRandom(EMGameType gameType)
    {
        EMTeam team = new EMTeam();
        team._data.game = gameType;
        team._data.count = count;
        team._data.fixedMembers = fixedMembers;
        team._data.randomMembers = randomMembers;
        team._data.banList = banList;
        team._data.topPickList = topPickList;
        team._data.jugPickList = jugPickList;
        team._data.midPickList = midPickList;
        team._data.adcPickList = adcPickList;
        team._data.supPickList = supPickList;
        team._data.tactics = new List<string>();
        if (null != mobaTatic)
        {
            for (int i = 0; i < mobaTatic.Length; i++)
            {
                team._data.tactics.Add(mobaTatic[i]);
            }
        }

        if (GameManager.Exists)
        {
            int typeMaxId = 0;
            int maxId = int.MinValue;
            if (gameType == EMGameType.FPS)
            {
                typeMaxId = 9999;
                maxId = 0;
            }
            else if (gameType == EMGameType.MOBA)
            {
                typeMaxId = 19999;
                maxId = 10000;
            }

            var teams = GameManager.Instance._game._team.Where(n => n.Value._data.id <= typeMaxId);

            foreach (var t in teams)
            {
                if (maxId < t.Value._data.id)
                    maxId = t.Value._data.id;
            }

            team._data.id = maxId + 1;
        }

        team._data.InitData();

        if(team._data.game == EMGameType.MOBA)
            SetTacticMoba(ref team._data);

        return team;
    }

    void SetTacticMoba(ref TeamData teamData)
    {
        //如果配置表没有配置 ，则默认设置
        if (teamInstruction == null || teamInstruction.Length == 0)
        {
            teamInstruction = new int[5] {1,1,1,1,1};
        }

        if(memberInstruction == null || memberInstruction.Length == 0)
        {
            memberInstruction = new int[teamData.members.Count];
        }
       
        teamData.mobaLineupData = new MobaLineupData();
        teamData.mobaLineupData.teamInstruction = new int[teamInstruction.Length];
        for (int i = 0; i < teamInstruction.Length; i++)
        {
            if (i == 1 && teamInstruction[i] == 0)  //中单不进行中路gank
                teamData.mobaLineupData.teamInstruction[i] = 1;
            else
                teamData.mobaLineupData.teamInstruction[i] = teamInstruction[i];
        }

        teamData.mobaLineupData.lineup = new int[5];
        teamData.mobaLineupData.lineup[0] = 0;
        teamData.mobaLineupData.lineup[1] = 1;
        teamData.mobaLineupData.lineup[2] = 2;
        teamData.mobaLineupData.lineup[3] = 3;
        teamData.mobaLineupData.lineup[4] = 4;

        teamData.mobaLineupData.tacticSetting = new MobaTacticSetting[teamData.members.Count];
        for (int i = 0; i < teamData.members.Count; i++)
        {
            teamData.mobaLineupData.tacticSetting[i] = new MobaTacticSetting();

            if(i< memberInstruction.Length)
            {
                teamData.mobaLineupData.tacticSetting[i].mentality = memberInstruction[i];
            }
            else
            {
                teamData.mobaLineupData.tacticSetting[i].mentality = memberInstruction[memberInstruction.Length-1];
            }
        }
    }
}

[Serializable]
public class TeamData : EMData
{
    public int id;
    public string founded;
    public int clubId;
    public EMGameType game;
    public int leagueId;
    public int[] count;
    public int[] fixedMembers;
    public int[] randomMembers;
    public int[] banList;
    public int[] getBanList
    {
        get
        {
            if(banList==null)
            {
                banList = new int[0];
            }
            return banList;
        }
    }

    public int[] topPickList;
    public int[] getTopPickList
    {
        get
        {
            if (topPickList == null)
            {
                topPickList = new int[0];
            }
            return topPickList;
        }
    }
    public int[] jugPickList;
    public int[] getJunPickList
    {
        get
        {
            if (jugPickList == null)
            {
                jugPickList = new int[0];
            }
            return jugPickList;
        }
    }
    public int[] midPickList;
    public int[] getMidPickList
    {
        get
        {
            if (midPickList == null)
            {
                midPickList = new int[0];
            }
            return midPickList;
        }
    }
    public int[] adcPickList;
    public int[] getAdcPickList
    {
        get
        {
            if (adcPickList == null)
            {
                adcPickList = new int[0];
            }
            return adcPickList;
        }
    }
    public int[] supPickList;
    public int[] getSupPickList
    {
        get
        {
            if (supPickList == null)
            {
                supPickList = new int[0];
            }
            return supPickList;
        }
    }
    public List<int[]> benchPickList;
    public int[] getBenchPickList(int index)
    {
        if(null == benchPickList)
        {
            benchPickList = new List<int[]>();
            for (int i = 0; i < 5; i++)
            {
                benchPickList.Add(new int[9]);
            }
        }

        if (index - 5 < benchPickList.Count)
            return benchPickList[index - 5];
        return new int[0];
    }

    public List<string> tactics;
    public List<int> members;
    public int points;

    public int notBuyMember; //未成功买入选手次数, 达到两次后强制退役添加新人
    public int forceRetireLimit; ///队伍强制退役次数限制 一个队一个赛季最多强制退役两人

    public void RestBanList(List<int> list)
    {
        banList = new int[6];
        for (int i = 0; i < list.Count; i++)
        {
            banList[i] = list[i];
        }
    }

    public void ResrtPickDic(int posKey, List<int> list)
    {
        if (posKey < 5)
        {
            switch ((EMGamePositionMoba)posKey)
            {
                case EMGamePositionMoba.Top:
                    {
                        topPickList = new int[9];
                        for (int j = 0; j < list.Count; j++)
                        {
                            topPickList[j] = list[j];
                        }
                    }
                    break;
                case EMGamePositionMoba.Jungle:
                    {
                        jugPickList = new int[9];
                        for (int j = 0; j < list.Count; j++)
                        {
                            jugPickList[j] = list[j];
                        }
                    }
                    break;
                case EMGamePositionMoba.Mid:
                    {
                        midPickList = new int[9];
                        for (int j = 0; j < list.Count; j++)
                        {
                            midPickList[j] = list[j];
                        }
                    }
                    break;
                case EMGamePositionMoba.Adc:
                    {
                        adcPickList = new int[9];
                        for (int j = 0; j < list.Count; j++)
                        {
                            adcPickList[j] = list[j];
                        }
                    }
                    break;
                case EMGamePositionMoba.Support:
                    {
                        supPickList = new int[9];
                        for (int j = 0; j < list.Count; j++)
                        {
                            supPickList[j] = list[j];
                        }
                    }
                    break;
            }
        }
        else
        {
            int[] benchList = getBenchPickList(posKey);
            for (int i = 0; i < list.Count; i++)
            {
                benchList[i] = list[i];
            }
            for (int i = list.Count; i < 9; i++)
            {
                benchList[i] = 0;
            }
        }
    }

    public List<int> GetPosHerosPick(int posKey)
    {
        List<int> temp = new List<int>();
        if (posKey < 5)
        {
            switch ((EMGamePositionMoba)posKey)
            {
                case EMGamePositionMoba.Top:
                    for (int i = 0; i < getTopPickList.Length; i++)
                    {
                        temp.Add(getTopPickList[i]);
                    }
                    break;
                case EMGamePositionMoba.Jungle:
                    for (int i = 0; i < getJunPickList.Length; i++)
                    {
                        temp.Add(getJunPickList[i]);
                    }
                    break;
                case EMGamePositionMoba.Mid:
                    for (int i = 0; i < getMidPickList.Length; i++)
                    {
                        temp.Add(getMidPickList[i]);
                    }
                    break;
                case EMGamePositionMoba.Adc:
                    for (int i = 0; i < getAdcPickList.Length; i++)
                    {
                        temp.Add(getAdcPickList[i]);
                    }
                    break;
                case EMGamePositionMoba.Support:
                    for (int i = 0; i < getSupPickList.Length; i++)
                    {
                        temp.Add(getSupPickList[i]);
                    }
                    break;
                default:
                    Debug.LogError("here is don`t have this position");
                    break;
            }
        }
        else
        {
            foreach (var item in getBenchPickList(posKey))
            {
                if (item > 0)
                    temp.Add(item);
            }
        }
        return temp;
    }

    void ResetPickList(int source, List<int> targetList)
    {
        if (source < 5)
        {
            switch ((EMGamePositionMoba)source)
            {
                case EMGamePositionMoba.Top:
                    topPickList = new int[9];
                    for (int i = 0; i < targetList.Count; i++)
                    {
                        topPickList[i] = targetList[i];
                    }
                    break;
                case EMGamePositionMoba.Jungle:
                    jugPickList = new int[9];
                    for (int i = 0; i < targetList.Count; i++)
                    {
                        jugPickList[i] = targetList[i];
                    }
                    break;
                case EMGamePositionMoba.Mid:
                    midPickList = new int[9];
                    for (int i = 0; i < targetList.Count; i++)
                    {
                        midPickList[i] = targetList[i];
                    }
                    break;
                case EMGamePositionMoba.Adc:
                    adcPickList = new int[9];
                    for (int i = 0; i < targetList.Count; i++)
                    {
                        adcPickList[i] = targetList[i];
                    }
                    break;
                case EMGamePositionMoba.Support:
                    supPickList = new int[9];
                    for (int i = 0; i < targetList.Count; i++)
                    {
                        supPickList[i] = targetList[i];
                    }
                    break;
            }
        }
        else
        {
            int[] list = getBenchPickList(source);
            for (int i = 0; i < targetList.Count; i++)
            {
                list[i] = targetList[i];
            }
            for (int i = targetList.Count; i < 9; i++)
            {
                list[i] = 0;
            }
        }
    }

    public void ExchangePickList(int source, int target)
    {
        List<int> sourceList = GetPosHerosPick(source);
        List<int> targetList = GetPosHerosPick(target);

        ResetPickList(source, targetList);
        ResetPickList(target, sourceList);
    }

    public void RemovePickList(int index)
    {
        if (index == members.Count - 1)
        {
            ResetPickList(index, new List<int>());
        }

        else
        {
            List<List<int>> list = new List<List<int>>();
            for (int i = index + 1; i < members.Count; i++)
            {
                list.Add(GetPosHerosPick(i));
            }

            for (int i = index; i < members.Count - 1; i++)
            {
                ResetPickList(i, list[i - index]);
            }

            ResetPickList(members.Count - 1, new List<int>());
        }
    }

    public MobaLineupData mobaLineupData;

    #region Moba tactic settings

    public int Gank_Mid
    {
        get
        {
            if (mobaLineupData.teamInstruction == null) mobaLineupData.teamInstruction = new int[2];
            if (mobaLineupData.teamInstruction.Length < 2) Array.Resize(ref mobaLineupData.teamInstruction, 2);
            if (mobaLineupData.teamInstruction[1] == 0) mobaLineupData.teamInstruction[1] = 3;
            return mobaLineupData.teamInstruction[1];
        }
        set
        {
            if (mobaLineupData.teamInstruction == null) mobaLineupData.teamInstruction = new int[2];
            if (mobaLineupData.teamInstruction.Length < 2) Array.Resize(ref mobaLineupData.teamInstruction, 2);
            mobaLineupData.teamInstruction[1] = value;
        }
    }

    public int Gank_Jungle
    {
        get
        {
            if (mobaLineupData.teamInstruction == null) mobaLineupData.teamInstruction = new int[1];
            if (mobaLineupData.teamInstruction.Length < 1) Array.Resize(ref mobaLineupData.teamInstruction, 1);
            return mobaLineupData.teamInstruction[0];
        }
        set
        {
            if (mobaLineupData.teamInstruction == null) mobaLineupData.teamInstruction = new int[1];
            if (mobaLineupData.teamInstruction.Length < 1) Array.Resize(ref mobaLineupData.teamInstruction, 1);
            mobaLineupData.teamInstruction[0] = value;
        }
    }

    public int Attitude_Top
    {
        get
        {
            if (mobaLineupData.teamInstruction == null) mobaLineupData.teamInstruction = new int[3];
            if (mobaLineupData.teamInstruction.Length < 3) Array.Resize(ref mobaLineupData.teamInstruction, 3);
            return mobaLineupData.teamInstruction[2];
        }
        set
        {
            if (mobaLineupData.teamInstruction == null) mobaLineupData.teamInstruction = new int[3];
            if (mobaLineupData.teamInstruction.Length < 3) Array.Resize(ref mobaLineupData.teamInstruction, 3);
            mobaLineupData.teamInstruction[2] = value;
        }
    }

    public int Attitude_Mid
    {
        get
        {
            if (mobaLineupData.teamInstruction == null) mobaLineupData.teamInstruction = new int[4];
            if (mobaLineupData.teamInstruction.Length < 4) Array.Resize(ref mobaLineupData.teamInstruction, 4);
            return mobaLineupData.teamInstruction[3];
        }
        set
        {
            if (mobaLineupData.teamInstruction == null) mobaLineupData.teamInstruction = new int[4];
            if (mobaLineupData.teamInstruction.Length < 4) Array.Resize(ref mobaLineupData.teamInstruction, 4);
            mobaLineupData.teamInstruction[3] = value;
        }
    }

    public int Attitude_Bot
    {
        get
        {
            if (mobaLineupData.teamInstruction == null) mobaLineupData.teamInstruction = new int[5];
            if (mobaLineupData.teamInstruction.Length < 5) Array.Resize(ref mobaLineupData.teamInstruction, 5);
            return mobaLineupData.teamInstruction[4];
        }
        set
        {
            if (mobaLineupData.teamInstruction == null) mobaLineupData.teamInstruction = new int[5];
            if (mobaLineupData.teamInstruction.Length < 5) Array.Resize(ref mobaLineupData.teamInstruction, 5);
            mobaLineupData.teamInstruction[4] = value;
        }
    }

    public bool IsCustomLane
    {
        get
        {
            if (mobaLineupData.teamInstruction == null) mobaLineupData.teamInstruction = new int[6];
            if (mobaLineupData.teamInstruction.Length < 6) Array.Resize(ref mobaLineupData.teamInstruction, 6);
            return mobaLineupData.teamInstruction[5] == 1;
        }
        set
        {
            if (mobaLineupData.teamInstruction == null) mobaLineupData.teamInstruction = new int[6];
            if (mobaLineupData.teamInstruction.Length < 6) Array.Resize(ref mobaLineupData.teamInstruction, 6);
            mobaLineupData.teamInstruction[5] = value ? 1 : 0;
        }
    }

    public List<int> CustomLane
    {
        get
        {
            List<int> reslut = new List<int>() { 0, 1, 1, 2, 2};
            if (IsCustomLane)
            {
                if (mobaLineupData.teamInstruction == null) mobaLineupData.teamInstruction = new int[7];
                if (mobaLineupData.teamInstruction.Length < 7) Array.Resize(ref mobaLineupData.teamInstruction, 7);
                bool[] bools = new bool[15];
                for (int i = 0; i < bools.Length; i++)
                {
                    bools[i] = (mobaLineupData.teamInstruction[6] & (1 << i)) != 0;
                }
                for (int i = 0; i < 5; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        if(bools[5 * j + i])
                        {
                            reslut[i] = j;
                            break;
                        }
                    }
                }
            }
            return reslut;
        }
        set
        {
            if (mobaLineupData.teamInstruction == null) mobaLineupData.teamInstruction = new int[7];
            if (mobaLineupData.teamInstruction.Length < 7) Array.Resize(ref mobaLineupData.teamInstruction, 7);
            mobaLineupData.teamInstruction[6] = 0;
            for (int i = 0; i < 5; i++)
            {
                if(value[i] >= 0 && i < value.Count)
                {
                    mobaLineupData.teamInstruction[6] += (1 << (value[i] * 5 + i));
                }
            }
        }
    }

    public int Attitude_Defense
    {
        get
        {
            if (mobaLineupData.teamInstruction == null) mobaLineupData.teamInstruction = new int[8];
            if (mobaLineupData.teamInstruction.Length < 8) Array.Resize(ref mobaLineupData.teamInstruction, 8);
            return mobaLineupData.teamInstruction[7];
        }
        set
        {
            if (mobaLineupData.teamInstruction == null) mobaLineupData.teamInstruction = new int[8];
            if (mobaLineupData.teamInstruction.Length < 8) Array.Resize(ref mobaLineupData.teamInstruction, 8);
            mobaLineupData.teamInstruction[7] = value;
        }
    }

    public int Key_Period
    {
        get
        {
            if (mobaLineupData.teamInstruction == null) mobaLineupData.teamInstruction = new int[9];
            if (mobaLineupData.teamInstruction.Length < 9) Array.Resize(ref mobaLineupData.teamInstruction, 9);
            return mobaLineupData.teamInstruction[8];
        }
        set
        {
            if (mobaLineupData.teamInstruction == null) mobaLineupData.teamInstruction = new int[9];
            if (mobaLineupData.teamInstruction.Length < 9) Array.Resize(ref mobaLineupData.teamInstruction, 9);
            mobaLineupData.teamInstruction[8] = value;
        }
    }

    public int Control_Setting
    {
        get
        {
            if (mobaLineupData.teamInstruction == null) mobaLineupData.teamInstruction = new int[10];
            if (mobaLineupData.teamInstruction.Length < 10) Array.Resize(ref mobaLineupData.teamInstruction, 10);
            return mobaLineupData.teamInstruction[9];
        }
        set
        {
            if (mobaLineupData.teamInstruction == null) mobaLineupData.teamInstruction = new int[10];
            if (mobaLineupData.teamInstruction.Length < 10) Array.Resize(ref mobaLineupData.teamInstruction, 10);
            mobaLineupData.teamInstruction[9] = value;
        }
    }

    #endregion

    public FpsLineupData fpsLineupData;

    private List<FpsTacticsData> fpsMapTacticData;
    public List<FpsTacticsData> FpsMapTacticData
    {
        get
        {
            if(fpsMapTacticData == null)
            {
                fpsMapTacticData = new List<FpsTacticsData>();
                for(int i=0;i<GameManager.Instance._game.FpsMapDatasList.Count;i++)
                {
                    UIFpsMapEditorSelect.CfgFpsMap mapData = GameManager.Instance._game.FpsMapDatasList[i];
                    int ctCount = Mathf.Min( 2, mapData.mapData._ctTactics.Count);
                    int tCount = Mathf.Min( 3, mapData.mapData._tTactics.Count);

                    List<CSTeamTactic> ctTactics = new List<CSTeamTactic>();
                    for(int j = 0;j < mapData.mapData._ctTactics.Count;j++)
                    {
                        ctTactics.Add(mapData.mapData._ctTactics[j]);
                    }

                    for(int ctIndex =0;ctIndex < ctCount; ctIndex++)
                    {
                        FpsTacticsData data = new FpsTacticsData();
                        data.mapId = GameManager.Instance._game.FpsMapDatasList[i].mapID;
                        data.tactic = Utility.Clone(ctTactics[ctIndex]);
                        data.InitTacticData();
                        fpsMapTacticData.Add(data);
                    }

                    List<CSTeamTactic> tTactics = new List<CSTeamTactic>();
                    for (int j = 0; j < mapData.mapData._tTactics.Count; j++)
                    {
                        tTactics.Add(mapData.mapData._tTactics[j]);
                    }

                    for (int tIndex = 0; tIndex < tCount; tIndex++)
                    {
                        FpsTacticsData data = new FpsTacticsData();
                        data.mapId = GameManager.Instance._game.FpsMapDatasList[i].mapID;
                        data.tactic = Utility.Clone(tTactics[tIndex]);
                        data.InitTacticData();
                        fpsMapTacticData.Add(data);
                    }
                }
            }

            return fpsMapTacticData;
        }
    }

    private List<FpsTacticDataPower> fpsMapTacticDataPower;
    public List<FpsTacticDataPower> FpsMapTacticDataPower
    {
        get
        {
            if (fpsMapTacticDataPower == null)
            {
                fpsMapTacticDataPower = new List<FpsTacticDataPower>();

                float overall = 0;
                foreach (var id in members)
                {
                    EMTeamMember member = GameManager.Instance._game.GetTeamMember(id);
                    overall += member.Overall;
                }
                overall /= members.Count;

                for (int i = 0; i < GameManager.Instance._game.FpsMapDatasList.Count; i++)
                {
                    UIFpsMapEditorSelect.CfgFpsMap mapData = GameManager.Instance._game.FpsMapDatasList[i];
                    int ctCount = Mathf.Min(5, mapData.mapData._ctTactics.Count);
                    int tCount = Mathf.Min(5, mapData.mapData._tTactics.Count);

                    List<CSTeamTactic> ctTactics = new List<CSTeamTactic>();
                    for (int j = 0; j < mapData.mapData._ctTactics.Count; j++)
                    {
                        ctTactics.Add(mapData.mapData._ctTactics[j]);
                    }

                    for (int ctIndex = 0; ctIndex < ctCount; ctIndex++)
                    {
                        FpsTacticDataPower data = new FpsTacticDataPower();
                        data.mapID = GameManager.Instance._game.FpsMapDatasList[i].mapID;
                        data.tacticID = ctTactics[ctIndex]._id;

                        float totalPower = overall * UnityEngine.Random.Range(0.5f, 1.5f);
                        if (totalPower > 100)
                            totalPower = 100;

                        data.power = totalPower / 100f ;
                        data.cost = (float)ctTactics[ctIndex]._cost / 100; 
                        fpsMapTacticDataPower.Add(data);
                    }

                    List<CSTeamTactic> tTactics = new List<CSTeamTactic>();
                    for (int j = 0; j < mapData.mapData._tTactics.Count; j++)
                    {
                        tTactics.Add(mapData.mapData._tTactics[j]);
                    }

                    for (int tIndex = 0; tIndex < tCount; tIndex++)
                    {
                        FpsTacticDataPower data = new FpsTacticDataPower();
                        data.mapID = GameManager.Instance._game.FpsMapDatasList[i].mapID;
                        data.tacticID = tTactics[tIndex]._id;

                        float totalPower = overall * UnityEngine.Random.Range(0.5f, 1.5f);
                        if (totalPower > 100)
                            totalPower = 100;
                        data.power = totalPower / 100f;
                        data.cost = (float)tTactics[tIndex]._cost/100;
                        fpsMapTacticDataPower.Add(data);
                    }
                }
            }

            return fpsMapTacticDataPower;
        }
    }

    protected int followers;
    public int Followers
    {
        get
        {
            int followers = 0;
            foreach(var member in members)
            {
                followers += GameManager.Instance._game.GetTeamMember(member).Followers;
            }
            return followers;
        }
        set
        {
            followers = value;
        }
    }

    public string nation
    {
        get
        {
             return GameManager.Instance._game.GetClub(clubId)._data.nation.ToString();
        }
    }
    public override void InitData()
    {
        int memberCount = UnityEngine.Random.Range(count[0], count[1]);

        members = new List<int>();
        for(int i=0;i< memberCount;i++)
        {
            members.Add(0);
        }

        if (fixedMembers != null)
        {
            for (int i = 0; i < fixedMembers.Length; i++)
            {
                if (i < members.Count)
                {
                    members[i] = fixedMembers[i];
                }
                else break;
            }
        }

        if(game == EMGameType.FPS)
        {
            fpsLineupData = new FpsLineupData();
            fpsLineupData.teamInstruction = new int[3];
            fpsLineupData.teamInstruction = new int[3];
            //fps not set the teamInstruction in cfg file,need fixed
            fpsLineupData.teamInstruction[0] = UnityEngine.Random.Range(0, 5);
            fpsLineupData.teamInstruction[1] = UnityEngine.Random.Range(0, 5);
            fpsLineupData.teamInstruction[2] = UnityEngine.Random.Range(0, 5);

            fpsLineupData.lineup = new int[5];
            fpsLineupData.lineup[0] = 0;
            fpsLineupData.lineup[1] = 1;
            fpsLineupData.lineup[2] = 2;
            fpsLineupData.lineup[3] = 3;
            fpsLineupData.lineup[4] = 4;

            fpsLineupData.InitTactic();
            fpsLineupData.InitPositionSetting();
        }
        else if(game == EMGameType.MOBA)
        {
            mobaLineupData = new MobaLineupData();
            mobaLineupData.teamInstruction = new int[5];
            mobaLineupData.teamInstruction[0] = 0;
            mobaLineupData.teamInstruction[1] = 1;
            mobaLineupData.teamInstruction[2] = 2;
            mobaLineupData.teamInstruction[3] = 1;
            mobaLineupData.teamInstruction[4] = 1;

            mobaLineupData.lineup = new int[5];
            mobaLineupData.lineup[0] = 0;
            mobaLineupData.lineup[1] = 1;
            mobaLineupData.lineup[2] = 2;
            mobaLineupData.lineup[3] = 3;
            mobaLineupData.lineup[4] = 4;

            mobaLineupData.tacticSetting = new MobaTacticSetting[members.Count];
            for(int i=0;i<members.Count; i++)
            {
                mobaLineupData.tacticSetting[i] = new MobaTacticSetting();
                mobaLineupData.tacticSetting[i].mentality = 0;
            }
        }
    }

    public void ExchangeMember(int i1,int i2)
    {
        int memberId1 = members[i1];
        int memberId2 = members[i2];
        members[i1] = memberId2;
        members[i2] = memberId1;

        if(i1 < 5 && i2 < 5)
        {
            MobaTacticSetting s1 = mobaLineupData.tacticSetting[i1];
            MobaTacticSetting s2 = mobaLineupData.tacticSetting[i2];
            mobaLineupData.tacticSetting[i1] = s2;
            mobaLineupData.tacticSetting[i2] = s1;
        }

        ExchangePickList(i1, i2);
    }
}

[Serializable]
public class MobaLineupData
{
    public int[] teamInstruction;//0 gank_jungle 1 gank_mid 2 attitude_top 3 attitude_mid 4 attitude_bot 5 customlane_enable 6 customlane_list 7 attitude_defense 8 key_period
    public int[] lineup;
    public MobaTacticSetting[] tacticSetting;
}

[Serializable]
public class MobaTacticSetting
{
    public int mentality;
}

[Serializable]
public class FpsLineupData
{
    public int[] teamInstruction;
    public int[] lineup;
    public Dictionary<EMGamePositionFPS, FpsPositionSetting> _positionSetitng;
    public Dictionary<int, FpsTacticData> _fpsTactics;//not use

    public Dictionary<EMGamePositionFPS, FpsPositionSetting> PositionSetitng
    {
        get
        {
            if (_positionSetitng == null)
                InitPositionSetting();

            return _positionSetitng;
        }
    }

    public void InitTactic()//not use
    {
        _fpsTactics = new Dictionary<int, FpsTacticData>();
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
            _fpsTactics.Add(item.Value.id, data);
        }
    }

    public void InitPositionSetting()
    {
        _positionSetitng = new Dictionary<EMGamePositionFPS, FpsPositionSetting>();
        for (int i = 0; i < 5; i++)
        {
            EMGamePositionFPS pos = (EMGamePositionFPS)i;
            FpsPositionSetting pSetting = new FpsPositionSetting(pos);
            _positionSetitng.Add(pos, pSetting);
        }
    }

    public void AddTacticExperience(int id, float ex)
    {
        _fpsTactics[id].TacticExperience += ex;
    }
}


[Serializable]//not use
public class FpsPositionSetting
{
    public EMGamePositionFPS pos;
    public int[] posSetting;

    public FpsPositionSetting(EMGamePositionFPS p)
    {
        pos = p;
        posSetting = new int[6];
        for (int i = 0; i < 6; i++)
        {
            posSetting[i] = 1;
        }
    }
}

[Serializable]//not use
public class FpsTacticData
{
    public int _id;
    public string _name;
    public float _tacticExperience;
    public bool _used;
    public List<int> _playerIndexList;//not used
    public List<FpsTacticSetting> _tacticSetting;//not used

    public FpsTacticData()
    {
        _playerIndexList = new List<int>();
    }

    public float TacticExperience
    {
        get
        {
            return _tacticExperience;
        }

        set
        {
            _tacticExperience = value;
            if (_tacticExperience > 1)
                _tacticExperience = 1;
        }
    }
}

[Serializable]//not use
public class FpsTacticSetting
{
    public int playerIndex;//人员
    public int position;//位置
    public int area;
    public int weapon;
    public int duty;
    public int mentality;
    public int fireStyle;
    public int pushStyle;

    public FpsTacticSetting(int p)
    {
        playerIndex = p;
        position = UnityEngine.Random.Range(0, 3);
        area = UnityEngine.Random.Range(0, 3);
        weapon = UnityEngine.Random.Range(0, 3);
        duty = UnityEngine.Random.Range(0, 3);
        mentality = UnityEngine.Random.Range(0, 3);
        fireStyle = UnityEngine.Random.Range(0, 3);
        pushStyle = UnityEngine.Random.Range(0, 3);
    }
}


public enum FpsTacticSeting
{
    Active,
    PistolRound,
    EcoRound,
    ForceBuyRound,
    FullBuyRound,
    //KeyRound,
    //Deficit,
    Count,
}

[Serializable]
public class FpsTacticsData
{
    public int mapId;
    public CSTeamTactic tactic;
    public List<string> tacticData;
    public List<bool> tacticSettings;

    public CSTeamTactic GetTactic()
    {
        return tactic;
    }

    public float GetTacticProficiency()
    {
        if (tacticData == null)
            InitTacticData();

        float Proficiency = 0;
        if (!float.TryParse(tacticData[0], out Proficiency))
        {
            tacticData[0] = "0";
        }

        return Proficiency;
    }

    public void AddProficiency(float count)
    {
        if (tacticData == null)
            InitTacticData();

        float Proficiency = 0;
        if (!float.TryParse(tacticData[0], out Proficiency))
        {
            tacticData[0] = "0";
        }

        tacticData[0] = (Proficiency + count).ToString();
    }

    public float GetTacticWinRate()
    {
        if (tacticData == null)
            InitTacticData();

        int wintimes = 0;
        if (!int.TryParse(tacticData[1], out wintimes))
        {
            tacticData[1] = "0";
        }

        int alltimes = GetTacticUsedTimes();
        if (alltimes > 0)
        {
            return (float)wintimes / alltimes;
        }

        return 0;
    }

    public void AddWinTimes(int count)
    {
        if (tacticData == null)
            InitTacticData();

        int wintimes = 0;
        if (!int.TryParse(tacticData[1], out wintimes))
        {
            tacticData[1] = "0";
        }

        tacticData[1] = (wintimes + count).ToString();
    }

    public int GetTacticUsedTimes()
    {
        if (tacticData == null)
            InitTacticData();

        int times = 0;
        if (!int.TryParse(tacticData[2], out times))
        {
            tacticData[2] = "0";
        }
        return times;
    }

    public void AddTacticUsedTimes(int count)
    {
        if (tacticData == null)
            InitTacticData();

        int times = 0;
        if (!int.TryParse(tacticData[2], out times))
        {
            tacticData[2] = "0";
        }

        tacticData[2] = (times + count).ToString();
    }

    public bool GetSetting(FpsTacticSeting setting)
    {
        if (tacticSettings == null)
            InitTacticData();

        return tacticSettings[(int)setting];
    }

    public void SetSetting(FpsTacticSeting setting,bool value)
    {
        if (tacticSettings == null)
            InitTacticData();

        tacticSettings[(int)setting] = value;
    }

    public void InitTacticData()
    {
        tacticData = new List<string>();
        tacticData.Add("0");
        tacticData.Add("0");
        tacticData.Add("0");

        tacticSettings = new List<bool>();
        for (int i = 0; i < (int)FpsTacticSeting.Count; i++)
        {
            tacticSettings.Add(true);
        }
    }
}

[Serializable]
public class FpsTacticDataPower
{
    public int mapID;
    public int tacticID;
    public float power;
    public float cost;
    public float currentPower;

    public float UpdateValue()
    {
        return currentPower;
    }
}

[Serializable]
public class TeamMemberHistory //离队选手记录
{
    public int id;
    public int time;

    public TeamMemberHistory(int id, int time)
    {
        this.id = id;
        this.time = time;
    }
}

[Serializable]
public class EMTeam
{
    public TeamData _data;

    public EMEventManager _teamEventManager;

    /// <summary>
    /// 最近几个月的比赛胜场
    /// </summary>
    private int[] _matchesWinCount;
    public int[] MatchesWinCount
    {
        get
        {
            if (_matchesWinCount == null)
                _matchesWinCount = new int[12];

            return _matchesWinCount;
        }
    }

    /// <summary>
    /// 最近几个月的比赛场次
    /// </summary>
    private int[] _matchesCount;
    public int[] MatchesCount
    {
        get
        {
            if (_matchesCount == null)
                _matchesCount = new int[12];

            return _matchesCount;
        }
    }

    public int LastMonthMatch
    {
        get
        {
            int month = GameManager.Instance._game.CurrentDate.Month;
            if (month == 1)
                return MatchesCount[11];
            return MatchesCount[month - 2];
        }
    }

    public int CurrentMonthMatch
    {
        get
        {
            int month = GameManager.Instance._game.CurrentDate.Month;
            return MatchesCount[month - 1];
        }
    }

    private List<TeamMemberHistory> _teammemberHistory;
    public List<TeamMemberHistory> teammemberHistory
    {
        get
        {
            if (null == _teammemberHistory)
                _teammemberHistory = new List<TeamMemberHistory>();
            return _teammemberHistory;
        }
    }

    [NonSerialized]
    public EMClub _club;

    public int _transferCount { private set; get; }//转会期交易人数，原则上转会期卖出的人数=买入的人数

    //moba 5个位置的模板
    public Dictionary<EMGamePositionMoba,TeamMemberData> _templateMember;

    protected List<EMMatch> _pastRecordMatches;
    public enum TransferResponseType
    {
        Interested,
        NotInterested,
    }

    public TransferResponseType GetTransferResponse(EMTeam team)
    {
        return TransferResponseType.Interested;
    }

    public EMTeam()
    {
        _data = new TeamData();
    }

    public void LoadCfg(LuaTable p)
    {
        _data.LoadCfg(p);
    }

    public void EndMatch(EMMatch match, bool win)
    {
        MatchesCount[GameManager.Instance._game.CurrentDate.Month - 1] += 1;
        if(win)
            MatchesWinCount[GameManager.Instance._game.CurrentDate.Month - 1] += 1;

        for (int i=0;i<5;i++)
        {
            EMTeamMember member =GameManager.Instance._game.GetTeamMember( _data.members[i]);
            member.EndMatch(match);
        }
    }

    #region Fps Tactic

    public void RemoveTactic(FpsTacticsData tacticData)
    {
        _data.FpsMapTacticData.Remove(tacticData);
    }

    public FpsTacticsData AddNewTactic(int mapId, CSTeamSide side)
    {
        List<FpsTacticsData> datas = GetAllFpsMapTacticData(mapId, side);
        if (datas != null && datas.Count > 30)
            return null;

        FpsTacticsData data = new FpsTacticsData();
        data.mapId = mapId;
        data.tactic = new CSTeamTactic(side, side.ToString() + " new tactic");

        int tacticID = 10001;
        if (side == CSTeamSide.T)
        {
            tacticID = 1;
        }

        if (datas != null)
        {
            foreach (var item in datas)
            {
                if (item.tactic._id > tacticID)
                    tacticID = item.tactic._id;
            }
        }
        data.tactic._id = tacticID+1;
        _data.FpsMapTacticData.Add(data);
        return data;
    }

    public FpsTacticsData GetFpsMapTacticData(int mapId, int id)
    {
        foreach(var item in _data.FpsMapTacticData)
        {
            if (item.mapId == mapId && item.tactic._id == id)
                return item;
        }

        return null;
    }

    public List<FpsTacticsData> GetAllFpsMapTacticData(int mapId,CSTeamSide side)
    {
        if(side == CSTeamSide.CT)
        {
            return _data.FpsMapTacticData.Where(x => x.mapId == mapId && x.tactic._id >= 10000).ToList();
        }

        if (side == CSTeamSide.T)
        {
            return _data.FpsMapTacticData.Where(x => x.mapId == mapId && x.tactic._id < 10000).ToList();
        }

        return _data.FpsMapTacticData.Where(x => x.mapId == mapId).ToList();
    }


    public List<FpsTacticDataPower> GetAllFpsMapTacticDataPower(int mapId, CSTeamSide side)
    {
        if (side == CSTeamSide.CT)
        {
            return _data.FpsMapTacticDataPower.Where(x => x.mapID == mapId && x.tacticID >= 10000).ToList();
        }

        if (side == CSTeamSide.T)
        {
            return _data.FpsMapTacticDataPower.Where(x => x.mapID == mapId && x.tacticID < 10000).ToList();
        }

        return _data.FpsMapTacticDataPower.Where(x => x.mapID == mapId).ToList();
    }

    public List<FpsTacticDataPower> GetAllFpsMapTacticDataPower(int mapId)
    {
        return _data.FpsMapTacticDataPower.Where(x => x.mapID == mapId).ToList();
    }


    public void AddFpsMapTacticDataPower(int mapId, int tacticId,float addPower)
    {
        foreach(var item in _data.FpsMapTacticDataPower)
        {
            if(item.mapID == mapId && item.tacticID == tacticId)
            {
                item.power += addPower;
                break;
            }
        }
    }

    #endregion

    public bool IsPlayerTeam()
    {
        if (!GameManager.Exists)
            return false;

        if(GameManager.Instance._gameMode == GameMode.Career)
        {
            return _data.id == 0;
        }

        if (GameManager.Instance._game == null)
            return false;

        if(GameManager.Instance._game.GetPlayerClub()._data.id == _data.clubId)
        {
            return true;
        }

        return false;
    }

    public string GetName()
    {
        if (GameManager.Exists && GameManager.Instance._game!=null)
        {
            EMClub c = GameManager.Instance._game.GetClub(_data.clubId);
            return c._data.name;
        }
        return "";
    }
    public EMClub GetClub()
    {
        if (GameManager.Exists)
        {
            EMClub c = GameManager.Instance.GetClub(_data.clubId);
            return c;
        }
        return _club;
    }

    public EMCompetition GetCurrentLeague()
    {
        EMCompetitionType cpType = EMCompetitionType.FPSLEAGUE;
        if (_data.game == EMGameType.MOBA)
            cpType = EMCompetitionType.MOBALEAGUE;

        if (!GameManager.Exists || GameManager.Instance._game == null)
            return null;

       var cp =  GameManager.Instance._game._competition.Where(n => n.Value.Const.game == _data.game && n.Value.Const.type == cpType
                                                        && ((n.Value.GetCurrentSeason() != null && n.Value.GetCurrentSeason()._teams.Contains(_data.id))  //当前赛季所属联赛
                                                        || (n.Value.LastSeason != null && n.Value.LastSeason._teams.Contains(_data.id)))); //当前未开始赛季时 尝试拿前一赛季所属联赛

        if(cp != null)
        {
           foreach (var p in cp)
           {
                return p.Value;
           }
        }

        return null;
    }

    public int GetCurrentLeagueRank()
    {
        foreach (var r in GetCurrentLeague().GetCurrentSeason()._rankData)
        {
            if (r.teamId == _data.id)
                return r.rank;
        }

        return 0;
    }

    public Dictionary<int, List<EMMatch>> GetMonthSchedule(DateTime date)
    {

        Dictionary<int, List<EMMatch>> result = new Dictionary<int, List<EMMatch>>();

        //队伍参加的所有赛事 
        var competitions = GameManager.Instance._game._competition.Where(n => n.Value.Const.game == _data.game && null != n.Value.GetSeason(date) && n.Value.GetSeason(date).IsPlayerCompetition());

        if (competitions != null)
        {
            //返回赛事中，有参与比赛的赛程安排
            foreach (var competition in competitions)
            {
                EMSeason season = competition.Value.GetSeason(date);

                if (season == null)
                    continue;

                //常规赛
                List<EMMatch> matches = season.GetAllMatchs(_data.id);

                //已进入晋级赛阶段
                if (null != season._promotionGameTeams && season._promotionGameTeams.Count > 0)
                {
                    if (season._promotionGameTeams.Contains(_data.id)) //队伍参加晋级赛 从上一级联赛获取比赛信息
                    {
                        EMCompetition upperCp = GameManager.Instance._game.GetCompetition(competition.Value.Const.nextId);
                        if (null != upperCp)
                        {
                            List<EMMatch> promotionMatches = upperCp.GetSeason(date).GetRelegationMatches(_data.id);
                            if (null != promotionMatches)
                            {
                                matches.AddRange(promotionMatches);
                            }
                        }
                    }
                }

                //已进入保级赛阶段
                if (null != season._relegationGameTeams && season._relegationGameTeams.Count > 0)
                {
                    if (season._relegationGameTeams.Contains(_data.id)) //队伍参加降级赛
                    {
                        List<EMMatch> relegationMatches = season.GetRelegationMatches(_data.id);
                        if (null != relegationMatches)
                        {
                            matches.AddRange(relegationMatches);
                        }
                    }
                }

                foreach (var match in matches)
                {
                    if (result.ContainsKey(match._date.DayOfYear))
                    {
                        result[match._date.DayOfYear].Add(match);
                    }
                    else
                    {
                        List<EMMatch> mas = new List<EMMatch>();
                        mas.Add(match);
                        result.Add(match._date.DayOfYear, mas);
                    }
                }

            }
        }

        //友谊赛
        if (GameManager.Instance._game._friendlyMatch.ContainsKey(_data.game))
        {
            foreach (var match in GameManager.Instance._game._friendlyMatch[_data.game])
            {
                if (result.ContainsKey(match._date.DayOfYear))
                {
                    result[match._date.DayOfYear].Add(match);
                }
                else
                {
                    List<EMMatch> mas = new List<EMMatch>();
                    mas.Add(match);
                    result.Add(match._date.DayOfYear, mas);
                }
            }
        }

        return result;
    }

    public EMMatch GetNextMatch()
    {
        EMMatch match = null;

        DateTime nowDate =  GameManager.Instance._game.CurrentDate;
        Dictionary<int, List<EMMatch>> matches = GetMonthSchedule(nowDate);

        int month = nowDate.Month;

        //31天内最近的比赛
        for (int i = 0; i < 31; i++)
        {
            DateTime time = nowDate.AddDays(i);

            //联赛和友谊赛
            if (matches.ContainsKey(time.DayOfYear))
                match = matches[time.DayOfYear][0];

            //杯赛
            if(time.Month == month)
            {
                match = GameManager.Instance._game.GetPlayerTeamMatch(time);
            }

            if (null != match && !match.IsEnd)
                return match;
        }

        //Dictionary<int, List<EMMatch>> dic1Asc = matches.OrderBy(o => o.Key).ToDictionary(o => o.Key, p => p.Value);

        //foreach(var m in dic1Asc)
        //{
        //    if (nowDate.DayOfYear <= m.Key)
        //        return m.Value[0];
        //}

        return match;
    }

    public EMMatch GetTodayMatch(DateTime nowDate)
    {
        Dictionary<int, List<EMMatch>> matches = GetMonthSchedule(nowDate);

        if(matches.ContainsKey(nowDate.DayOfYear))
        {
            return matches[nowDate.DayOfYear][0];
        }

        return null;
    }

    public List<EMMatch> GetPastRecordMatch()
    {
        if (_pastRecordMatches == null)
            _pastRecordMatches = new List<EMMatch>();

        for(int i=_pastRecordMatches.Count-1;i >= 0;i--)
        {
            EMSeason season = GameManager.Instance._game.GetSeason(_pastRecordMatches[i]._seasonId);
            if(season==null)
            {
                _pastRecordMatches.RemoveAt(i);
            }
        }

        return _pastRecordMatches;
    }

    public List<EMMatch> GetPastRecordMatch(int teamId)
    {
        if (_pastRecordMatches == null)
            _pastRecordMatches = new List<EMMatch>();

        for (int i = _pastRecordMatches.Count - 1; i >= 0; i--)
        {
            EMSeason season = GameManager.Instance._game.GetSeason(_pastRecordMatches[i]._seasonId);
            if (season == null)
            {
                _pastRecordMatches.RemoveAt(i);
            }
        }

        List<EMMatch> ms = new List<EMMatch>();

        foreach(var m in _pastRecordMatches)
        {
            if(m.Team1Id == teamId || m.Team2Id ==  teamId)
            {
                ms.Add(m);
            }
        }

        return ms;
    }

    public void AddPastRecordMatch(EMMatch match)
    {
        if (_pastRecordMatches == null)
            _pastRecordMatches = new List<EMMatch>();

        EMMatch d = match.Clone() as EMMatch;
        _pastRecordMatches.Add(d);

        if (_pastRecordMatches.Count > 50)
            _pastRecordMatches.RemoveAt(0);
    }

    public List<EMMatch> GetLastFriendMatch()
    {
        EMTeam team = GameManager.Instance._game.GetPlayerTeam();
        EMSeason cpData = GameManager.Instance._game.GetCompetition((int)team._data.game).GetCurrentSeason();
      
        return cpData.GetAllMatchs();
    }


    public List<EMMatch> GetLastCup()
    {
        List<EMMatch> result = new List<EMMatch>();
        return result;
    }

    public List<EMSeason.RankData> GetCurrentLeagueRankData()
    {
        return GetCurrentLeague().GetCurrentSeason()._rankData;
    }


    public int GetLastRank()
    {
        EMSeason LastSeason = null;
 
        if (GetCurrentLeague().season.Count > 2)//至少有两个赛季，即有上赛季
            LastSeason = GetCurrentLeague().season[GetCurrentLeague().season.Count - 2];

        if (LastSeason != null)
        {
            EMSeason.RankData rankData = LastSeason.GetTeamRankData(_data.id);
            if(rankData!=null)
            {
                return rankData.rank;
            }
        }

        return -1;
    }

    public int CheakWiningStreak()
    {
        int streak = 0;
        List<EMMatch> myMatch = GameManager.Instance._game.GetPlayerTeam().GetPastRecordMatch();
        if (myMatch.Count == 0)
            return 0;
        for (int i = myMatch.Count - 1; i >=0; i--)
        {
            if (myMatch[i].Team1.IsPlayerTeam())
            {
                if (myMatch[i].Result.scroe[0] > myMatch[i].Result.scroe[1])
                {
                    streak++;
                }
                else
                    return streak;
            }
            else
            {
                if (myMatch[i].Result.scroe[0] < myMatch[i].Result.scroe[1])
                {
                    streak++;
                }
                else
                    return streak;
            }
        }

        return streak;
    }

    public EMMatch GetLongestWinStreakMatch(out int a)
    {
        int streak = 0;
        int lastStreak = 0;
        EMMatch LastStreakMatch = new EMMatch();
        List<EMMatch> myMatch = GameManager.Instance._game.GetPlayerTeam().GetPastRecordMatch();
        if (myMatch.Count == 0)
        {
            a = 0;
            return null;
        }

        for (int i = myMatch.Count - 1; i >= 0; i--)
        {
            if (myMatch[i].Team1.IsPlayerTeam())
            {
                if (myMatch[i].Result.scroe[0] > myMatch[i].Result.scroe[1])
                {
                    streak++;
                    if (streak > lastStreak)
                    {
                        LastStreakMatch = myMatch[i];
                        lastStreak = streak;
                    }
                }
                else
                {
                    streak = 0;
                }
            }
            else
            {
                if (myMatch[i].Result.scroe[0] < myMatch[i].Result.scroe[1])
                {
                    streak++;
                    if (streak > lastStreak)
                    {
                        LastStreakMatch = myMatch[i];
                        lastStreak = streak;
                    }
                }
                else
                {
                    streak = 0;
                }
            }

        }
        a = lastStreak;
        return LastStreakMatch;
    }

    //public bool CheakWiningStreakOver()
    //{
    //    int streak = 0;
    //    List<EMMatch> myMatch = GameManager.Instance._game.GetPlayerTeam().GetPastRecordMatch();
    //    if (myMatch.Count == 0)
    //        return false;

    //    for (int i = myMatch.Count - 2; i >= 0; i--)
    //    {
    //        if (myMatch[i].Team1.IsPlayerTeam())
    //        {
    //            if (myMatch[i].Result.scroe[0] > myMatch[i].Result.scroe[1])//前面的比赛赢了
    //            {
    //                streak++;
    //            }
    //            else
    //            {
    //                if (streak >= 2)
    //                    return true;
    //                else
    //                    return false;
    //            }
    //        }
    //        else
    //        {
    //            if (myMatch[i].Result.scroe[0] < myMatch[i].Result.scroe[1])//前面的比赛赢了
    //            {
    //                streak++;
    //            }
    //            else
    //            {
    //                if (streak >= 2)
    //                    return true;
    //                else
    //                    return false;
    //            }
    //        }
    //    }

    //    return false;
    //}

    public List<EMTeamMember> GetAllTeamMember()
    {
        List<EMTeamMember> member = new List<EMTeamMember>();
        for(int i=0;i< _data.members.Count;i++)
        {
            EMTeamMember me = GameManager.Instance.GetTeamMember(_data.members[i]);
            member.Add(me);
        }
        return member;
    }

    //TODO moba不是考虑5个人而是5个位置
    //除去待交易/交易离队/退休选手外的队内人数
    public int GetAvailableMemberCount()
    {
        int count = _data.members.Count;
        foreach (var m in _data.members)
        {
            EMTeamMember me = GameManager.Instance._game.GetTeamMember(m);
            if(me._contractStatus == ContractStatus.Listing || me._contractStatus == ContractStatus.Traded || me._contractStatus == ContractStatus.WillRetire)
            {
                count--;
            }
        }
        return count;
    }

    /// <summary>
    /// 可交易队员数量(排除履行第一个赛季合同的选手）
    /// </summary>
    /// <returns></returns>
    public int GetTradableMembercount()
    {
        int count = 0;

        DateTime now = GameManager.Instance._game.CurrentDate;
        int endDay = GetCurrentLeague().season[GetCurrentLeague().season.Count - 1].SeasonEndDay;

        foreach (var m in _data.members)
        {
            if(now.Year == 2017 && now.DayOfYear <= 188) //开档第一个赛季例外 全部可交易
            {
                count ++;
                continue;
            }

            EMTeamMember me = GameManager.Instance._game.GetTeamMember(m);
            if(me.CurrentContract.StartDate.Year == now.Year && endDay - me.CurrentContract.StartDate.DayOfYear <= 188) //刚签一个赛季内不可交易
            {
                //
            }
            else
            {
                count++;
            }
        }

        return count;
    }

    public void AddTeamMember(int memberId)
    {
        _data.members.Add(memberId);
    }

    public void RemoveTeamMember(int memberId)
    {
        if(IsPlayerTeam())
        {
            int index = 0;
            for (int i = 0; i < _data.members.Count; i++)
            {
                if(_data.members[i] == memberId)
                {
                    index = i;
                    break;
                }
            }

            _data.RemovePickList(index);
        }

        _data.members.Remove(memberId);
    }

    //得到队伍的综合实力
    public float GetTeamOverall()
    {
        float overall = 0;
        for (int i = 0; i < Mathf.Min(5, _data.members.Count); i++)
        {
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(this._data.members[i]);
            overall += member.OverallAbility;
        }
        return overall;
    }

    public float GetTeamSingleAbilityAll(int abilityIndex)
    {
        float all = 0;
        for (int i = 0; i < 5; i++)
        {
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(this._data.members[i]);
            all += member._data.abilityNew[abilityIndex];
        }
        return all;
    }

    //关键选手的选择规则？？1.身价 2.总评
    public EMTeamMember GetKeyPlayer(out string keyplayerdescription)
    {
        LuaManager.CfgKeyPlayerData keyData = LuaManager.Instance.GetKeyPlayerData(_data.id+GameManager.Instance._game.CurrentDate.DayOfYear);
        keyplayerdescription = keyData.description;

        
        List<EMTeamMember> members = GetAllTeamMember();
        if (keyData.type == 1)
        {
            members.Sort((x, y) => y.OverallAbility.CompareTo(x.OverallAbility));
        }
        else
        {
            members.Sort((x, y) => y.PlayerValue.CompareTo(x.PlayerValue));
        }

        return members[0];
    }

    public EMTeamMember GetTeamMemberByValueRank(int rank)
    {
        if(rank > 0 && rank <= _data.members.Count)
        {
            List<EMTeamMember> members = GetAllTeamMember();
            members.Sort((x, y) => y.PlayerValue.CompareTo(x.PlayerValue));
            return members[rank - 1];
        }

        return null;
    }

    public int GetTeamMemberRank(EMTeamMember m)
    {
        List<EMTeamMember> members = GetAllTeamMember();
        members.Sort((x, y) => y.PlayerValue.CompareTo(x.PlayerValue));
        for (int i = 0; i < members.Count; i++)
        {
            if (m._data.id == members[i]._data.id)
                return i;
        }
        return 9;
    }



    public void HandleStartOfSeason()
    {
        HandListingTeammemberReqiure();
        HandBuyTeammemberRequire();
    }

    public void HandleEndOfSeason()
    {
        HandleRetirements(); //选手退役判断逻辑转移到transfer逻辑里 
    }

    public void HandleRetirements()
    {
        bool isPlayerTeam = IsPlayerTeam();
        for (int i=0;i<_data.members.Count;i++)
        {
            int teammemberId = _data.members[i];
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(teammemberId);

            if (null != member)
            {
                if (isPlayerTeam)
                {
                    if (EMDataFunctionTeamMember.WantsToRetire(member))
                    {
                        HandleDriverRetirementRequest(member, true);
                    }
                }
                else
                {
                    if (member._contractStatus == ContractStatus.WillRetire)
                    {
                        HandleDriverRetirementRequest(member, false);
                    }
                }
            }
            else
            {
                Utility.LogError("HandleRetirements : Cannot find member " + teammemberId);
            }
        }
    }
    public void HandleDriverRetirementRequest(EMTeamMember member, bool isPlayer)
    {
        if (isPlayer) //玩家选手正常退役
        {
            if(!EMAutoTestManager.Exists)
                member.Retire();
            else
            {
                EMTeamMember newMember = member.Retire(true);
                newMember.TransferToTeam(_data.id);
            }
        }
        else  //AI选手退役后立刻产生新选手补充进来 保持10人
        {
            EMTeamMember newMember = member.Retire(true);
            newMember.TransferToTeam(_data.id);
        }
    }


    //AI挂牌选手 计算
    protected List<int> _listingMember = new List<int>();

    public void HandListingTeammemberReqiure()
    {

    }

    public List<int> HandListingTeammember()
    {
        //修改卖出规则
        //foreach(var t in _data.members)
        //{
        //    if (GetAvailableMemberCount() <= 5) break; //可操作总人数不超过5人时 不进行卖出操作
        //    EMTeamMember member = GameManager.Instance._game.GetTeamMember(t);
        //    if(!member.IsListing() && !member.IsWaitToTransfer() && member.CanTransfer())
        //    {
        //        int rank = EMDataFunctionTeamMember.GetPlaterValueRankInTeam(member);
        //        float pro =  EMDataFunctionTeamMember.GetListingPro(member, rank);
        //        if (pro > UnityEngine.Random.Range(0, 1f))
        //        {
        //            member.Listing(rank);
        //            //GameManager.Instance._game._transferManager.AddTransfer(member, null);
        //        }   
        //    }
        //}

        List<int> sellMembers = new List<int>();

        //随机卖出队伍可交易人数
        //int count = (int)(GetTradableMembercount() * Utility.Random(GameManager.Instance._random, 0.1f, 0.7f));
        int count = (int)(_data.members.Count * Utility.Random(GameManager.Instance._random, LuaManager.Instance.GetAIListingAmount()[0], LuaManager.Instance.GetAIListingAmount()[1]));

        if (count > _data.members.Count - 5) count = _data.members.Count - 5;

        _transferCount = count; //记录卖出人数

        while (count > 0)
        {
            int member = _data.members[Utility.Random(GameManager.Instance._random, 5, _data.members.Count)];
            while (sellMembers.Contains(member))
            {
                member = _data.members[Utility.Random(GameManager.Instance._random, 5, _data.members.Count)];
            }
            sellMembers.Add(member);
            count--;
        }

        return sellMembers;
    }

    //AI购买选手 需求 

    protected List<int> _buyingMember = new List<int>();
    protected int _buyCount = 3;

    public void HandBuyTeammemberRequire()
    {

    }

    public void HandBuyTeammember(bool isTransferDate)
    {
        List<EMTeamMember> buyMembers = new List<EMTeamMember>();

        //if (_buyingMember.Count < _buyCount)
        //{
        //FIXME 现在AI产生购买需求只有一种情况：现有选手一级属性不佳 寻找类似替代对象
        List<EMTeamMember> changeList = new List<EMTeamMember>();

        for (int i = 0; i < _data.members.Count; i++)
        {
            EMTeamMember m = GameManager.Instance._game.GetTeamMember(_data.members[i]);

            if (m._contractStatus == ContractStatus.WillRetire) continue;

            float change = m.OverallAbility - m.OverallAbilityBase;

            if (i < 5) //现有首发选手属性不佳 寻找替代
            {
                float chance = 0;

                if (change < 0)
                {
                    change = -change / m._data.abilityNew.Length; //平均减少值
                    for (int j = 0; j < LuaManager.Instance._cfgTransferBuyNew.Count; j++)
                    {
                        if (change <= LuaManager.Instance._cfgTransferBuyNew[j].maxAvgReduce)
                        {
                            chance = LuaManager.Instance._cfgTransferBuyNew[j].probability;
                            break;
                        }
                    }
                }

                //chance = 1; //Test

                if (chance > 0 && Utility.RandomValid(new System.Random(), 0f, 1f, chance)) //有满足条件的 尝试新招
                {
                    changeList.Add(m);
                }
            }
            else
            {
                if (change < 0 && GetAvailableMemberCount() > 5)
                {
                    if (EMDataFunctionTeamMember.WantsToRetire(m)) //判断选手是否自然退役
                    {
                        m._contractStatus = ContractStatus.WillRetire;
                    }
                }
            }
        }

        if (changeList.Count > 0)
        {
            //可交易选手
            List<EMTeamMember> members = new List<EMTeamMember>();
            int playerlevel = GetCurrentLeague().Const.level;

            //foreach (var t in GameManager.Instance._game._transferManager._transferData) //挂牌选手
            //{
            //    if (t.Value.finished)
            //        continue;
            //    EMTeamMember m = GameManager.Instance._game.GetTeamMember(t.Value.memberId);
            //    if (m._data.game == _data.game && m.GetLeagueLevel() == playerlevel)
            //        members.Add(m);
            //}

            foreach (var t in GameManager.Instance._game._transferManager._transferPool[(int)_data.game * 1000 + playerlevel])
            {
                EMTeamMember m = GameManager.Instance._game.GetTeamMember(t);
                if(m._contractStatus == ContractStatus.FreeAgent) //只从自由选手里购买
                {
                    members.Add(m);
                }
            }

            if (members.Count > 0)
            {
                //寻找类似替代对象
                for (int i = 0; i < changeList.Count; i++)
                {
                    EMTeamMember buyMember = null;
                    for (int j = 0; j < members.Count; j++)
                    {
                        if(members[j]._data.position[0].Equals(changeList[i]._data.position[0]))
                        {
                            if (!buyMembers.Contains(members[j]))
                            {
                                if (null != buyMember)
                                {
                                    if (EMDataFunctionTeamMember.GetDifference(members[j], changeList[i]) > EMDataFunctionTeamMember.GetDifference(buyMember, changeList[i]))
                                    {
                                        buyMember = members[j];
                                    }
                                }
                                else
                                {
                                    if (EMDataFunctionTeamMember.GetDifference(members[j], changeList[i]) >= LuaManager.Instance._minTransferCompareValue) //满足最小差异值
                                    {
                                        buyMember = members[j];
                                    }
                                }
                            }
                        }
                    }
                    if(null != buyMember)
                    {
                        buyMembers.Add(buyMember);
                    }
                }
            }
        }
        //}

        //暂时取消报价 直接购买
        /**for (int i = 0; i < buyMembers.Count; i++)
        {
            if (buyMembers[i].IsPlayerMember())
            {
                //AI报价 玩家选手
                if (GameManager.Instance._game._transferManager._playerTransferDataOut.Contains(buyMembers[i]._data.id))
                {
                    TransferOfferData offer = new TransferOfferData(_data.id, buyMembers[i], 1, TransferDateType.endofseason, GameManager.Instance._game.CurrentDate);
                    GameManager.Instance._game._transferManager.AddTransfer(buyMembers[i], offer);
                }
            }
            else
            {
                TransferOfferData offer = new TransferOfferData(_data.id, buyMembers[i], 1, TransferDateType.endofseason, GameManager.Instance._game.CurrentDate);
                GameManager.Instance._game._transferManager.AddTransfer(buyMembers[i], offer);
            }
        }**/

        if (buyMembers.Count > 0) //成功买入
        {
            for (int i = 0; i < buyMembers.Count; i++)
            {

                buyMembers[i].TransferToTeam(_data.id, 0, true, Convert.ToInt32(buyMembers[i].PlayerValue / 2 + buyMembers[i].TransactionFee));
                //else //非转会期时延迟交易
                //{
                //    buyMembers[i].TransferToTeamDelay(_data.id, 2, Convert.ToInt32(buyMembers[i].PlayerValue / 2 + buyMembers[i].TransactionFee));
                //}

                //if (buyMembers[i].IsPlayerMember())
                //{
                //    //发邮件通知玩家 并获得交易费
                //}
            }
            _data.notBuyMember = 0;

            if(_data.members.Count > 10)
            {
                UpdateFirstLineup();

                while(_data.members.Count > 10) //交易后人数超过10 把替补解雇
                {
                    GameManager.Instance._game.GetTeamMember(_data.members[_data.members.Count - 1]).Termination();
                }
            }
        }
        else //未成功买入
        {
            if (changeList.Count > 0)
            {
                _data.notBuyMember++;
                if(_data.notBuyMember >= 2 && _data.forceRetireLimit > 0) //强制退役
                {
                    changeList.Sort((x, y) => ((x.OverallAbility - x.OverallAbilityBase).CompareTo(y.OverallAbility - y.OverallAbilityBase)));
                    EMTeamMember newMember = changeList[0].Retire(true);
                    if (null != newMember)
                    {
                        newMember.TransferToTeam(_data.id, 0);
                    }
                    _data.notBuyMember = 0;
                    _data.forceRetireLimit--;
                }
            }
        }
    }

    public int HandTeamMemberOffer(int member)
    {
        int offerValue = 0;
        if (_transferCount > 0)
        {
            //暂时做成随机报价
            offerValue = Convert.ToInt32(GameManager.Instance._game.GetTeamMember(member).PlayerValue * Utility.Random(GameManager.Instance._random, 0.7f, 1.2f));
        }

        return offerValue;
    }

    public void HandDoOffer(EMTeamMember member)
    {
        member.TransferToTeam(_data.id, 0, true, Convert.ToInt32(member.PlayerValue / 2 + member.TransactionFee));
        _transferCount--;
    }

    public void HandEndTransfer()
    {
        if(_transferCount > 0) //转会期结束后 如果买入人数小于卖出人数
        {
            List<int> freeMembers = GameManager.Instance._game._transferManager._transferPool[(int)_data.game * 1000 + GetCurrentLeague().Const.level];
            while (_transferCount > 0 && freeMembers.Count > 0) //尝试从自由市场补充
            {
                EMTeamMember member = GameManager.Instance._game.GetTeamMember(freeMembers[Utility.Random(GameManager.Instance._random, 0, freeMembers.Count)]);
                member.TransferToTeam(_data.id, 0, true, Convert.ToInt32(Convert.ToInt32(member.PlayerValue / 2 + member.TransactionFee)));
                _transferCount--;
            }
            //自由市场无可用人仍不够, 生成新选手加入
            if(_transferCount > 0)
            {
                for (int i = 0; i < _transferCount; i++)
                {
                    EMTeamMember newMember = GameManager.Instance._game._regenManager.CreateTeamMember(_data.game, GetCurrentLeague().Const.division, _data.randomMembers[Utility.Random(GameManager.Instance._random, 0, _data.randomMembers.Length)]);
                    newMember.leagueLevel = GetCurrentLeague().Const.level;
                    newMember.TransferToTeam(_data.id);
                }
            }
        }

        //超员解雇转移到Continue的每日更新里
        //if (_data.members.Count > 10) //超员时解雇
        //{
        //    UpdateFirstLineup(); //更新首发 确保5个最优留队首发 从其余替补中选人离队
        //    while(_data.members.Count > 10)
        //    {
        //        GameManager.Instance._game.GetTeamMember(_data.members[_data.members.Count - 1]).Termination();
        //    }
        //}
    }

    private int _enduranceRecoverCD;
    void ContinuePlayer(DateTime now)
    {
        //恢复队员耐力
        _enduranceRecoverCD--;
        if(_enduranceRecoverCD <= 0)
        {
            _enduranceRecoverCD = LuaManager.Instance.GetBaseEnduranceRecover();
            foreach (var m in _data.members)
            {
                EMTeamMember member = GameManager.Instance._game.GetTeamMember(m);

                #region Room Function 提高耐力的自动恢复效果，每天额外恢复X点
                LuaManager.CfgRoomFuncData roomData = GameManager.Instance._game.GetRoomFuncValue(EMRoomAddType.EnduranceRecoverChanceAdd);
                if (null != roomData)
                {
                    if (Utility.RandomValid(new System.Random(), 0, 1, roomData.chance))
                    {
                        member.AddRoomEndurance+=roomData.value;
                        DebugManager.Log("提高耐力的自动恢复效果，每天额外恢复X点");
                    }
                }
                #endregion

                #region Room Function 低耐力的时候快速恢复,耐力恢复到3之前，每天X%的概率额外恢复1点耐力

                if(member.enduranceCurrent<=3)
                {
                    LuaManager.CfgRoomFuncData roomData2 = GameManager.Instance._game.GetRoomFuncValue(EMRoomAddType.LowEnduranceRecoverChanceAdd);
                    if (null != roomData2)
                    {
                        if (Utility.RandomValid(new System.Random(), 0, 1, roomData2.chance))
                        {
                            member.AddEndurance((int)roomData2.value);
                            DebugManager.Log("低耐力的时候快速恢复,耐力恢复到3之前，每天X%的概率额外恢复1点耐力");
                        }
                    }
                }

                #endregion

                member.AddEndurance(1);
            }
        }

        //维护离队队友列表
        for (int i = teammemberHistory.Count - 1; i >= 0; i--)
        {
            if (null == teammemberHistory[i])
            {
                teammemberHistory.RemoveAt(i);
                return;
            }
            teammemberHistory[i].time++;
            if (teammemberHistory[i].time > 60)
                teammemberHistory.RemoveAt(i);
        }


        //Player Renewal Reminder
        foreach (var m in _data.members)
        {
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(m);

            member.InitCharacterEffect();

            List<int> renewRemindIds = new List<int>();
            if ((member.CurrentContract.EndDate - now).Days == 90)
            {
                renewRemindIds.Add(member._data.id);
            }

            if(renewRemindIds.Count>0)
                GameManager.Instance._game._emailManager.SendContractEndRemind(renewRemindIds);

            renewRemindIds = new List<int>();
            if (null != member.CurrentContract && (member.CurrentContract.EndDate - now).Days == 1 && member.CurrentContract == member.LastContract) //合同到期
            {
                renewRemindIds.Add(member._data.id);
            }
            if (renewRemindIds.Count > 0)
                GameManager.Instance._game._emailManager.SendContractTomorrowOver(renewRemindIds);

            if (now.Day == 1) //月初清空出场情况
                member.AppearanceTimes[now.Month - 1] = 0;
        }

    }

    public void Continue()
    {
        DateTime now = GameManager.Instance._game.CurrentDate;

        if (IsPlayerTeam())
        {
            if (now.Day == 1)
            {
                MatchesCount[now.Month - 1] = 0;
                MatchesWinCount[now.Month - 1] = 0;
            }
            ContinuePlayer(now);
            return;
        }
        
        UpdateFirstLineup();

        bool isTransferDate = GameManager.Instance._game.IsInTransferDate(now.DayOfYear);
        if (!isTransferDate && _data.members.Count > 10) //非转会期时 超员时解雇
        {
            while (_data.members.Count > 10)
            {
                GameManager.Instance._game.GetTeamMember(_data.members[_data.members.Count - 1]).Termination();
            }
        }
    }

 
    public void ContinueEvent()
    {
        if (_teamEventManager == null)
            _teamEventManager = new EMEventManager();

        _teamEventManager.ContinueTeam(this);
    }

    public bool EventBegin(LuaManager.CfgEvent eventData)
    {
        if (eventData.effects.Count > 0 && eventData.effects[0].Count > 0 && Enum.IsDefined(typeof(EMDialogDataType), eventData.effects[0][0].para[0])) //是对话
        {
            List<LuaManager.CfgEvent.Effect> effects = eventData.GetEffect(0);
            foreach (var effect in effects)
            {
                if (effect == null || effect.para.Count <= 0)
                {
                    Utility.LogError("LuaManager.CfgEvent cfg error! ID ==" + eventData.id.ToString());
                    return false;
                }

                if (!Enum.IsDefined(typeof(EMDialogDataType), effect.para[0]))
                {
                    Utility.LogError("LuaManager.CfgEvent cfg error! EMDialogDataType no " + effect.para[0]);
                    return false;
                }

                EMDialogDataType diglogType = (EMDialogDataType)Enum.Parse(typeof(EMDialogDataType), effect.para[0]);

                //写入情绪系统
                EMTeamMember.EventEmotion eventEm = null;

                //if (eventData.id == EMEventID.MemberSalaryLow)
                //{
                //    if (_data.IsHaveDiscontent(EventEmotionType.Salary))
                //        return false;
                //    eventEm = _data.GetDiscontent(EventEmotionType.Salary, 0);
                //}
                //else if (eventData.id == EMEventID.MemberLowAppearance)
                //{
                //    if (_data.IsHaveDiscontent(EventEmotionType.MatchAmount))
                //        return false;
                //    eventEm = _data.GetDiscontent(EventEmotionType.MatchAmount, 0);
                //}
                //else if (eventData.id == EMEventID.MemberDisappointSellPlayer)
                //{
                //    eventEm = _data.GetDiscontent(EventEmotionType.SellPlayer, 0);
                //}

                if (eventEm == null)
                    return false;
                eventEm.dialogType = diglogType;
                GameManager.Instance._game._dialogEventManager.SendEventEmotion(this._data.id, eventEm);
                return true;
            }
        }
        else //邮件
        {
            _teamEventManager.SendEventEmail(eventData);
            return true;
        }
        return false;
    }

    #region 更新首发阵容
    public void UpdateFirstLineup()
    {
        if(_data.members.Count < 5)
        {
            return;
        }

        if(_data.game == EMGameType.MOBA)
        {
            foreach (EMGamePositionMoba s in Enum.GetValues(typeof(EMGamePositionMoba)))
            {
                int index = (int)s;
                EMTeamMember firstTeamMember = GameManager.Instance._game.GetTeamMember(_data.members[index]);

                //找到各个位置，最合适的人，作为首发队员
                EMTeamMember mostTeamMember = firstTeamMember;
                int mostIndex = 0;
                float mostDiff = 0;

                //查看替补选手
                for (int i = 5; i < _data.members.Count; i++)
                {
                    EMTeamMember m = GameManager.Instance._game.GetTeamMember(_data.members[i]);
                    if (null != m && m.MobaPosition == s)
                    {
                        float d = EMDataFunctionTeamMember.GetDifference(m, mostTeamMember);
                        if (d > mostDiff || mostTeamMember.MobaPosition != s)
                        {
                            mostDiff = d;
                            mostIndex = i;
                            mostTeamMember = m;
                        }
                    }
                }

                if(mostTeamMember!= firstTeamMember)
                {
                    _data.members.RemoveAt(mostIndex);
                    _data.members.Insert(index, mostTeamMember._data.id);

                    _data.members.RemoveAt(index+1);
                    _data.members.Add(firstTeamMember._data.id);
                }
            }
        }
        else if(_data.game == EMGameType.FPS)
        {
            foreach (EMGamePositionFPS s in Enum.GetValues(typeof(EMGamePositionFPS)))
            {
                int index = (int)s;
                EMTeamMember firstTeamMember = GameManager.Instance._game.GetTeamMember(_data.members[index]);

                //找到各个位置，最合适的人，作为首发队员
                EMTeamMember mostTeamMember = firstTeamMember;
                int mostIndex = 0;
                float mostDiff = 0;

                //查看替补选手
                for (int i = 5; i < _data.members.Count; i++)
                {
                    EMTeamMember m = GameManager.Instance._game.GetTeamMember(_data.members[i]);
                    if (null != m && m.FpsPositon[0] == s)
                    {
                        float d = EMDataFunctionTeamMember.GetDifference(m, mostTeamMember);
                        if (d > mostDiff || mostTeamMember.FpsPositon[0]!=s)
                        {
                            mostDiff = d;
                            mostIndex = i;
                            mostTeamMember = m;
                        }
                    }
                }

                if (mostTeamMember != firstTeamMember)
                {
                    _data.members.RemoveAt(mostIndex);
                    _data.members.Insert(index, mostTeamMember._data.id);

                    _data.members.RemoveAt(index + 1);
                    _data.members.Add(firstTeamMember._data.id);
                }
            }
        }
    }
    #endregion

    //记录离队选手
    public void RecordTerminationTeamMember(int id)
    {
        teammemberHistory.Add(new TeamMemberHistory(id, 0));
    }
}
