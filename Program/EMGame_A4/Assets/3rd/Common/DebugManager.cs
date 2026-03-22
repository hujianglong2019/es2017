using System;
using UnityEngine;

public static class DebugManager
{
    #region Moba log
    public static string GetTeamColor(int teamSide)
    {
        if (0 == teamSide)
            return "<color=#000080ff>blue</color>";
        else
            return "<color=#800000ff>red</color>";
    }

    public static string GetMobaPlayerPositionStr(MobaPlayerPosition mobaPlayerPosition)
    {
        return Enum.GetName(typeof(MobaPlayerPosition), mobaPlayerPosition);
    }

    public static string GetMobaPlayerPositionShortStr(MobaPlayerPosition mobaPlayerPosition)
    {
        return (Enum.GetName(typeof(MobaPlayerPosition), mobaPlayerPosition)).Substring(0,1);
    }

#if UNITY_EDITOR
    public static Action<object> LogMobaBattle = UnityEngine.Debug.Log;
    public static Action<object> LogMobaTeamAI = UnityEngine.Debug.Log;
#else
    static public void LogMobaBattle(object msg) {}
    static public void LogMobaTeamAI(object msg) {}
#endif

    #endregion

    public static void Log(string msg)
    {
#if UNITY_EDITOR
        UnityEngine.Debug.Log(msg);
#endif
    }

    public static void Debug(string msg)
    {
#if UNITY_EDITOR
        UnityEngine.Debug.Log(msg);
#endif
    }

    public static void DebugError(string msg)
    {
//#if UNITY_EDITOR  
        Utility.LogError(msg);
//#endif
    }

    public static void DebugWarning(string msg)
    {
#if UNITY_EDITOR
        UnityEngine.Debug.LogWarning(msg);
#endif
    }

    public static void RealtimeSinceStartup(string tag="")
    {
        UnityEngine.Debug.Log(tag+Time.realtimeSinceStartup);
    }

}
