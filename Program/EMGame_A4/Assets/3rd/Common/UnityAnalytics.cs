using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Analytics;

//自定义事件。不能包含前缀 “unity.” —这是保留的关键字。
public enum AnalyticsType
{
    UserGameType,
    Platform,
    GameBehavior,
    Story1_Behavior,
}

public class UnityAnalytics
{

    //在自定义事件被触发时发送到 Unity Analytics 的附加参数。paramName 关键字不能包含前缀 “unity.” — 这是保留的关键字。
    public static void AnalyticsReport(AnalyticsType type, string paramName, object paramValue)
    {
#if UNITY_ANALYTICS
        Analytics.CustomEvent(type.ToString(), new Dictionary<string, object> { { paramName, paramValue } });
#endif
    }

    public static void AnalyticsReport(string type, string paramName, object paramValue)
    {
#if UNITY_ANALYTICS
        Analytics.CustomEvent(type, new Dictionary<string, object> { { paramName, paramValue } });
#endif
    }

    public static void AnalyticsReport(AnalyticsType type, string[] paramName, object[] paramValue)
    {
#if UNITY_ANALYTICS
        if (paramName.Length != paramValue.Length)
        {
            Utility.LogError("Analytics params error !!!");
            return;
        }

        Dictionary<string, object> dic = new Dictionary<string, object>();
        for (int i = 0; i < paramName.Length; i++)
        {
            dic.Add(paramName[i], paramValue[i]);
        }

        Analytics.CustomEvent(type.ToString(), dic);
#endif
    }
}
