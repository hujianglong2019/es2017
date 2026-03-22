using UnityEngine;
using UnityEngine.UI;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using XL.Game.Language;

public class MobaLogData
{
    public enum LogType
    {
        Kill,
        Tower,

        Teamfight,
        Gank,
        ProtectTower,
        PushLane,

        Glod,
        Exp,
        Backbase,
        Attack,
        Escape,
        StartMatch,
        Count
    }

    public enum DetailLevel
    {
        LogDefault,
        LogDetail,
        LogDebug,
        Count
    }

    public string time;
    public string location;
    public LogType logType;
    public DetailLevel logLevel;

    public int side;
    public List<MobaCoreActor> p1 = new List<MobaCoreActor>();
    public List<MobaCoreActor> p2 = new List<MobaCoreActor>();
    public object data;
    public List<string> parameter = new List<string>();
    public string _str = "";
    public bool _bOutput = false;

    public static string timeFormat = "<#c6c6c6><size=16>_time</size></color>";
    public static string blueFormat = "<#22a9ff><i>_name</i></color>";
    public static string orgFormat = "<#ff4b2d><i>_name</i></color>";

    public static string normalFormat = "<#c6c6c6>_normal</color>";
    public static string eventFormat = "<#ffcf39>_event</color>";

    public static MobaLogger _mobaLogger;

    public override string ToString()
    {
        if(_bOutput==false)
        {
            switch (logType)
            {
                case LogType.StartMatch:
                    _str = ToStartMatchString();
                    break;
                case LogType.Kill:
                    _str = ToKillString();
                    break;
                case LogType.Tower:
                    _str = ToDestoryTowerString();
                    break;
                case LogType.Glod:
                    _str = ToGetGoldString();
                    break;
                case LogType.Backbase:
                    _str = ToGetBackbaseString();
                    break;
                case LogType.Attack:
                    _str = ToGetAttackString();
                    break;
                case LogType.Teamfight:
                    _str = ToGetTeamFightString();
                    break;
                default:
                    break;
            }

            _bOutput = true;
        }
      

        #region filter player

        bool isPlayerType = false;
        bool isPlayerIn = false;

        foreach(var p in p1)
        {
            if(p is MobaCorePlayer)
            {
                isPlayerType = true;
                MobaCorePlayer player = (p as MobaCorePlayer);
                int index = (int)player._playerPosition + player._side * 5;
                if (_mobaLogger._playerIndexFilter.Contains(index))
                {
                    isPlayerIn = true;
                }
            }
        }

        foreach (var p in p2)
        {
            if (p is MobaCorePlayer)
            {
                isPlayerType = true;
                MobaCorePlayer player = (p as MobaCorePlayer);
                int index = (int)player._playerPosition + player._side * 5;
                if (_mobaLogger._playerIndexFilter.Contains(index))
                {
                    isPlayerIn = true;
                }
            }
        }

        if(isPlayerType && !isPlayerIn)
        {
            return "";
        }

        #endregion

        #region filter log type

        if (!_mobaLogger._logTypeFilter.Contains(logType))
            return "";

        #endregion

        return _str;
    }

    string ToKillString()
    {
        StringBuilder stringBuilder = StringBuilderPool.GetPooled();
        MobaCorePlayer killerPlayer = p1[0] as MobaCorePlayer;
        MobaCorePlayer DeadPlayer =  p2[0] as MobaCorePlayer;

        string killerFormat = blueFormat;
        string killedFormat = orgFormat;
        if (killerPlayer._side == 1)
        {
            killerFormat = orgFormat;
            killedFormat = blueFormat;
        }

        string killerName = killerFormat.Replace("_name", killerPlayer.GetPlayerNameWithPosition());
        string killedName = killedFormat.Replace("_name", DeadPlayer.GetPlayerNameWithPosition());
        string killWord   = eventFormat.Replace("_event",Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.KILLED"));
        string assistWord = eventFormat.Replace("_event", Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.ASSISTBY"));

        stringBuilder.AppendFormat("{0} {1} {2} {3}", new object[] {
            timeFormat.Replace("_time", time),
            killerName ,
            killWord,
            killedName
        });

        for (int i = 1; i < p1.Count; i++)
        {
            if(i==1)
            {
                stringBuilder.AppendFormat(" {0} ", new object[] { assistWord});
            }
            
            if(i == p1.Count - 1)
                stringBuilder.AppendFormat("{0}", killerFormat.Replace("_name",  (p1[i] as MobaCorePlayer).GetPlayerNameWithPosition()));
            else stringBuilder.AppendFormat("{0}{1}", killerFormat.Replace("_name", (p1[i] as MobaCorePlayer).GetPlayerNameWithPosition()),",");
        }

        stringBuilder.Append("\n");

        /*
       拿到了第一滴血 First Blood，
       完成了一次双杀 Double Kill，
       完成了一次三连杀 Trible Kill ，
       完成了一次四连杀 Quadra Kill，
       完成了一次五连杀 Penta Kill ，
       ace团灭，
       */

        string multiKilledWord = "";
        if (killerPlayer._multiKilledList.Count == 1)
        {
            bool fristBleed = true;
            foreach (var t in MobaGame.Instance.GetTeams())
            {
                if (t._statistics._kills > 0)
                {
                    fristBleed = false;
                    break;
                }

            }
            if (fristBleed)
                multiKilledWord = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.FIRSTBLOODDES");
        }
        else if (killerPlayer._multiKilledList.Count == 2)
        {
            multiKilledWord = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.DOUBLEKILLDES");
        }
        else if (killerPlayer._multiKilledList.Count == 3)
        {
            multiKilledWord = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.TRIBLEKILLDES");
        }
        else if (killerPlayer._multiKilledList.Count == 4)
        {
            multiKilledWord = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.QUADRAKILLDES");
        }
        else if (killerPlayer._multiKilledList.Count == 5)
        {
            multiKilledWord = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.PENTAKILLDES");
        }

        if(multiKilledWord!="")
        {
            stringBuilder.AppendFormat("{0} {1}\n", new object[] {
            killerName ,
            eventFormat.Replace("_event",multiKilledWord)
            });
        }

        /*
           3个 大杀特杀 
           4个 主宰比赛 
           5个 暴走
           6个 无人能挡
           7个 接近神了
           8个 超神

           Killing Spree正在大杀特杀 ，  （is  on ）
           rampage 接近暴走了，
           Unstoppable 已经无人能挡了，
           dominating 已经主宰比赛，
           Godlike 已经接近神了，
           Legendary 已经超神了，
         */

        string killedWord = "";
        if (killerPlayer._killedList.Count == 3)
        {
            killedWord = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.KILLINGSPREEDES");
        }
        else if (killerPlayer._killedList.Count == 4)
        {
            killedWord = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.RAMPAGEDES");
        }
        else if (killerPlayer._killedList.Count == 5)
        {
            killedWord = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.UNSTOPPABLEDES");
        }
        else if (killerPlayer._killedList.Count == 6)
        {
            killedWord = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.DOMINATINGDES");
        }
        else if (killerPlayer._killedList.Count == 7)
        {
            killedWord = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.GODLIKEDES");
        }
        else if (killerPlayer._killedList.Count >= 8)
        {
            killedWord = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.LEGENDARYDES");
        }

        if (killedWord != "")
        {
            stringBuilder.AppendFormat("{0} {1}\n", new object[] {
            killerName ,
            eventFormat.Replace("_event",killedWord)
            });
        }

        string text = stringBuilder.ToString();
        StringBuilderPool.Discard(stringBuilder);

        if (GameManager.Instance._gameMode == GameMode.Career)
            text = text.Replace("\n", " ") + "\n";

        return text;
    }

    string ToDestoryTowerString()
    {
        StringBuilder stringBuilder = StringBuilderPool.GetPooled();
        stringBuilder.Append(timeFormat.Replace("_time", time));

        for (int i = 0; i < p1.Count; i++)
        {
            MobaCorePlayer killerPlayer = p1[i] as MobaCorePlayer;

            string nameFormat = blueFormat;
            if (killerPlayer._side == 1)
            {
                nameFormat = orgFormat;
            }

            stringBuilder.Append(nameFormat.Replace("_name", killerPlayer.GetPlayerName()));
 
            if (i == p1.Count - 2)
            {
                stringBuilder.AppendFormat(" {0} ", new object[] {
                    eventFormat.Replace("_event", Language.Instance.GetText("STRINGS.WORD.AND"))
                });
            }
            else if (i != p1.Count - 1)
            {
                stringBuilder.Append(eventFormat.Replace("_event", " , "));
            }
               
        }

        string towername = "";
        MobaCoreTowerType towerType = (p2[0] as MobaCoreTower)._towType;
        switch (towerType)
        {
            case MobaCoreTowerType.OuterTowerTop:
                towername = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.TOPLANEOUTERTOWER");
                break;

            case MobaCoreTowerType.OuterTowerMid:
                towername = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.MIDDLELANEOUTERTOWER");
                break;

            case MobaCoreTowerType.OuterTowerBot:
                towername = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.BOTTOMLANEOUTERTOWER");
                break;

            case MobaCoreTowerType.InnerTowerTop:
                towername = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.TOPLANEINNERTOWER");
                break;

            case MobaCoreTowerType.InnerTowerMid:
                towername = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.middlelaneinnertower");
                break;

            case MobaCoreTowerType.InnerTowerBot:
                towername = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.bottomlaneinnertower");
                break;


            case MobaCoreTowerType.InhibTowerTop:
                towername = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.toplaneinhibitortower");
                break;

            case MobaCoreTowerType.InhibTowerMid:
                towername = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.middlelaneinhibitortower");
                break;

            case MobaCoreTowerType.InhibTowerBot:
                towername = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.bottomlaneinhibitortower");
                break;

            case MobaCoreTowerType.Nexus:
                towername = Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.nexus");
                break;

            default:
                break;
        }

        stringBuilder.AppendFormat(" {0} {1}\n", new object[] {
            eventFormat.Replace("_event", Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.DESTROYED")),
            eventFormat.Replace("_event", towername)
        });
 
        string text = stringBuilder.ToString();
        StringBuilderPool.Discard(stringBuilder);
        return text;
    }

    string ToStartMatchString()
    {
        StringBuilder stringBuilder = StringBuilderPool.GetPooled();
        stringBuilder.Append(timeFormat.Replace("_time", time));

        stringBuilder.AppendFormat(" {0}\n", new object[] {
            eventFormat.Replace("_event", Language.Instance.GetText("STRINGS.UI.CAREERUI.BATTLE.STARTMATCH")),
        });

        string text = stringBuilder.ToString();
        StringBuilderPool.Discard(stringBuilder);
        return text;
    }
    string ToGetGoldString()
    {
        StringBuilder stringBuilder = StringBuilderPool.GetPooled();
        stringBuilder.Append(timeFormat.Replace("_time", time));

        MobaCorePlayer goldPlayer =p1[0] as MobaCorePlayer;
        string nameFormat = blueFormat;
        if (goldPlayer._side == 1)
        {
            nameFormat = orgFormat;
        }

        stringBuilder.AppendFormat("{0} {1} {2} {3} ({4})\n", new object[] {
                timeFormat.Replace("_time", time),
                nameFormat.Replace("_name", goldPlayer.GetPlayerNameWithPosition()),
                Language.Instance.GetText("word.getgold"),
                parameter[0],
                Language.Instance.GetText(parameter[1])
        });

        string text = stringBuilder.ToString();
        StringBuilderPool.Discard(stringBuilder);
        Debug.Log(text);
        return text;
    }

    string ToGetBackbaseString()
    {
        StringBuilder stringBuilder = StringBuilderPool.GetPooled();

        MobaCorePlayer goldPlayer =  p1[0] as MobaCorePlayer;
        string nameFormat = blueFormat;
        if (goldPlayer._side == 1)
        {
            nameFormat = orgFormat;
        }

        stringBuilder.AppendFormat("{0} {1} {2} {3} {4}/{5}\n", new object[] {
                timeFormat.Replace("_time", time),
                nameFormat.Replace("_name", goldPlayer.GetPlayerNameWithPosition()),
                Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.BACKBASE"),
                Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.HP"),
                parameter[0],
                parameter[1]
        });

        string text = stringBuilder.ToString();
        StringBuilderPool.Discard(stringBuilder);
        return text;
    }

    string ToGetAttackString()
    {
        StringBuilder stringBuilder = StringBuilderPool.GetPooled();
        MobaCorePlayer killerPlayer = p1[0] as MobaCorePlayer;
        MobaCorePlayer DeadPlayer = p2[0] as MobaCorePlayer;

        string killerFormat = blueFormat;
        string killedFormat = orgFormat;
        if (killerPlayer._side == 1)
        {
            killerFormat = orgFormat;
            killedFormat = blueFormat;
        }


        string killerName = killerFormat.Replace("_name", killerPlayer.GetPlayerNameWithPosition());
        string killedName = killedFormat.Replace("_name", DeadPlayer.GetPlayerNameWithPosition());
        string killWord = eventFormat.Replace("_event", Language.Instance.GetText("word.attack"));
     
        stringBuilder.AppendFormat("{0} {1} {2} {3}\n final atk: {4} base atk: {5} random atk: {6} \n {7} \n {8} \n {9}\n", new object[] {
            timeFormat.Replace("_time", time),
            killerName ,
            killWord,
            killedName,
            parameter[0],
            parameter[1],
            parameter[2],
            parameter[3],
            parameter[4],
            parameter[5],
        });

        string text = stringBuilder.ToString();
        StringBuilderPool.Discard(stringBuilder);
        return text;
    }

    string ToGetTeamFightString()
    {
        StringBuilder stringBuilder = StringBuilderPool.GetPooled();
        MobaCoreGame.TeamFightEvent teamFightEvent = this.data as MobaCoreGame.TeamFightEvent;

        MobaCorePlayer t1Player = teamFightEvent.players1[0];
        MobaCorePlayer t2Player = teamFightEvent.players2[0];

        string t1Format = blueFormat;
        string t2Format = orgFormat;
        if (t1Player._side == 1)
        {
            t1Format = orgFormat;
            t2Format = blueFormat;
        }

        stringBuilder.AppendFormat("{0} {1} \n", new object[] {
                timeFormat.Replace("_time", MobaGame.GetTimeString(teamFightEvent.timeTick, 0)),
                Language.Instance.GetText("爆发团战"),
        });

        string text = stringBuilder.ToString();
        StringBuilderPool.Discard(stringBuilder);
        return text;
    }
}

public class MobaLogger
{
    public List<MobaLogData> _logData;

    public List<int> _playerIndexFilter ;
    public MobaLogData.DetailLevel _detailLevel;
    public List<MobaLogData.LogType> _logTypeFilter;

    public MobaLogger()
    {
        _logData = new List<MobaLogData>();
        MobaLogData._mobaLogger = this;
        ResetFilter();
    }

    public void ResetFilter()
    {
        _playerIndexFilter = new List<int>();
        _logTypeFilter = new List<MobaLogData.LogType>();
        _detailLevel = MobaLogData.DetailLevel.LogDefault;
        for (int i = 0; i < 10; i++)
        {
            _playerIndexFilter.Add(i);
        }

        _logTypeFilter.Add(MobaLogData.LogType.Kill);
        _logTypeFilter.Add(MobaLogData.LogType.Tower);
        _logTypeFilter.Add(MobaLogData.LogType.StartMatch);
        /*_logTypeFilter.Add(MobaLogData.LogType.Teamfight);
        _logTypeFilter.Add(MobaLogData.LogType.Backbase);
        _logTypeFilter.Add(MobaLogData.LogType.Glod);
        _logTypeFilter.Add(MobaLogData.LogType.Attack);*/
    }

    public void SaveLog()
    {

    }

    public override string ToString()
    {
        StringBuilder stringBuilder = StringBuilderPool.GetPooled();
        for(int i=0;i< _logData.Count;i++)
        {
            stringBuilder.Append(_logData[i].ToString());
        }
        string text = stringBuilder.ToString();
        StringBuilderPool.Discard(stringBuilder);
        return text;
    }
}
