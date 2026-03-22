using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class ModDataFileInfo : ModFileInfo
{
    public enum DatabaseType
    {
        CreateTeam,
        Champion,
        League,
        Career,
        None
    }

    private DatabaseType _databaseType = DatabaseType.None;
    public DatabaseType mDatabaseType
    {
        get
        {
            string fileNameWithNoExtension = base.FileInfo.NameWithoutExtension().ToLower();
            switch (fileNameWithNoExtension)
            {
                case "createteamdata":
                    _databaseType = DatabaseType.CreateTeam;
                    break;
                case "championdata":
                    _databaseType = DatabaseType.Champion;
                    break;
                case "leaguedata":
                    _databaseType = DatabaseType.League;
                    break;
            }
            return _databaseType;
        }
    }

    public static readonly string[] Tags = new string[]
    {
           "CreateTeam",
           "Champions",
           "Leagues&Teams&Players",
           "Career"
    };

    public static readonly string[] TagsLocalisation = new string[]
    {
            "STRINGS.UI.MOD.TAG.CREATETEAM",
            "STRINGS.UI.MOD.TAG.CHAMPIONS",
            "STRINGS.UI.MOD.TAG.LEAGUES_TEAMS_PLAYERS",
            "STRINGS.UI.MOD.TAG.CAREER"
    };

    public static bool IsDataFile(FileInfo inFileInfo)
    {
        string text = inFileInfo.Name.ToLowerInvariant();
        if (text == "createteamdata" || text == "championdata" || text == "leaguedata")
            return true;
        return false;
    }

    public override string GetModFileTag()
    {
        switch (this.mDatabaseType)
        {
            case DatabaseType.CreateTeam:
                return Tags[0];
            case DatabaseType.Champion:
                return Tags[1];
            case DatabaseType.League:
                return Tags[2];
            default:
                return null;
        }
    }
}
 
