using UnityEngine;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

public static class Utility
{
    public static int Random(System.Random random, int aMin, int aMax)
    {
        int r;

        if (aMax - aMin == 0)
            r = aMin;

        else r = aMin + random.Next() % (aMax - aMin);

        return r;
    }

    public static float Random(System.Random random, float aMin, float aMax)
    {
        float r;

        if (aMax - aMin == 0)
            r = aMin;

        else r = aMin + ((float)random.NextDouble()) * (aMax - aMin);

        return r;
    }

    public static bool RandomValid(System.Random random, int aMin, int aMax, int chance)
    {
        return Random(random, aMin, aMax) <= chance;
    }

    public static bool RandomValid(System.Random random, float aMin, float aMax, float chance)
    {
        return Random(random, aMin, aMax) <= chance;
    }

    public static string GetMoneyStr()
    {
        return "";
    }

    /// <summary>
    /// 带货币符不做数字处理
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static string GetMoneyWithSymbolNoFormat(long value)
    {
        string First = "$";
        string Last = "";
        switch (GameConst.CurrencyType())
        {
            case CurrencyType.CNY:
                value = Convert.ToInt64(value * 6.95582m);
                First = "";
                Last = " CNY";
                break;

            case CurrencyType.EUR:
                value = Convert.ToInt64(value * 0.957034m);
                First = "€";
                Last = "";
                break;

            case CurrencyType.GBP:
                value = Convert.ToInt64(value * 0.817157m);
                First = "£";
                Last = "";
                break;

            default:
                break;
        }

        return First + value.ToString("N0") + Last;
    }

    public static long GetMoneyInDollars(long value)
    {
        switch(GameConst.CurrencyType())
        {
            case CurrencyType.USD:
                return value;
            case CurrencyType.CNY:
                return Convert.ToInt64(value / 6.95582m);
            case CurrencyType.EUR:
                return Convert.ToInt64(value / 0.957034m);
            case CurrencyType.GBP:
                return Convert.ToInt64(value / 0.817157m);
        }

        return value;
    }

    /// <summary>
    /// 带货币符并做数字处理
    /// </summary>
    /// <param name="value"></param>
    /// <param name="type"></param>
    /// <param name="withSign"></param>
    /// <returns></returns>
    public static string GetMoneyWithSymbol(long value,CurrencyType type, bool withSign = true,bool bFormatNumber = false)
    {
        string First = "$";
        string Last = "";
        switch (type)
        {
            case CurrencyType.CNY:
                value = Convert.ToInt64(value * 6.95582m);
                First = "";
                Last = " CNY";
                break;

            case CurrencyType.EUR:
                value = Convert.ToInt64(value * 0.957034m);
                First = "€";
                Last = "";
                break;

            case CurrencyType.GBP:
                value = Convert.ToInt64(value * 0.817157m);
                First = "£";
                Last = "";
                break;

            default:
                break;
        }

        if (value < 0)
        {
            First = "-" + First;
            value = -value;
        }
        else if(value > 0 && withSign)
        {
            First = "+" + First;
        }

        if(bFormatNumber)
            return First + FormatNumber(value) + Last;
        else return First + GetMoneyWithoutSymbol(value) + Last;
    }

    private static string FormatNumber(long num)
    {
        // Ensure number has max 3 significant digits (no rounding up can happen)
        long i = (long)Math.Pow(10, (int)Math.Max(0, Math.Log10(num) - 2));
        num = num / i * i;

        if (num >= 1000000000)
            return (num / 1000000000D).ToString("0.##") + "B";
        if (num >= 1000000)
            return (num / 1000000D).ToString("0.##") + "M";
        if (num >= 1000)
            return (num / 1000D).ToString("0.##") + "K";

        return num.ToString("#,0");
    }

    public static Color ShowFansColor(int index)
    {
        Color color = new Color();
        color = new Color32(166, 175, 191, 255);
        if (index<2)
            return color = new Color32(253,110,110,255);
        else if (2<=index && index<4)
            return color = new Color32(240, 206, 101,255);
            
        return color;
    }

    /// <summary>
    /// 不带货币符
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static string GetMoneyWithoutSymbol(long value)
    {
        return value.ToString("N0");
    }

    public static string FormatDateTime(DateTime inDate)
    {
        return GameConst.CurrentTimeFormat(inDate);
    }

    public static string FormatDateTime2(DateTime inDate)
    {
        return GameConst.CurrentTimeFormat2(inDate);
    }

    public static DateTime FromUnixTime(uint inUnixTime)
    {
        DateTime result = new DateTime(1970, 1, 1);
        result = result.AddSeconds(inUnixTime);
        return result;
    }


    /// <summary>
    /// 深拷贝
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="source"></param>
    /// <returns></returns>
    public static T Clone<T>(T source) //Warning 该方法效率未测试
    {
        if (!typeof(T).IsSerializable)
        {
            throw new ArgumentException("The type must be serializable.", "source");
        }

        // Don't serialize a null object, simply return the default for that object
        if (System.Object.ReferenceEquals(source, null))
        {
            return default(T);
        }

        IFormatter formatter = new BinaryFormatter();
        Stream stream = new MemoryStream();
        using (stream)
        {
            formatter.Serialize(stream, source);
            stream.Seek(0, SeekOrigin.Begin);
            return (T)formatter.Deserialize(stream);
        }
    }

    public static bool ContainBinary(int number, int pos)
    {
        return ((number & (1 << pos)) != 0);
    }

    public static void LogError(string log)
    {
        //throw new System.Exception(log);
        EMLogManager.Instance.Log(log + "\n" + Environment.StackTrace);
    }

    public static int GetMinPowerOf2(int num, out int power)
    {
        int result = 1;
        power = 0;

        while (result < num)
        {
            result *= 2;
            power++;
        }

        return result;
    }

    public static float GetRating(int kill, int death, int assist)
    {
        return (kill + assist) / (float)(death + 1);
    }

    public static void SetActive(GameObject inGameObject, bool inIsActive)
    {
        if (inGameObject == null)
            return;

        if (inGameObject.activeSelf != inIsActive)
        {
            inGameObject.SetActive(inIsActive);
        }
    }

    public static void SetParent(Transform child, Transform parent)
    {
        child.SetParent(parent);
        child.localPosition = Vector3.zero;
        child.localScale = Vector3.one;
    }

    public static void Shuffle<T>(System.Random rand, ref List<T> list)
    {
        List<T> newList = new List<T>();//儲存結果的集合
        foreach (T item in list)
        {
            newList.Insert(rand.Next(0, newList.Count), item);
        }
        newList.Remove(list[0]);//移除list[0]的值
        newList.Insert(rand.Next(0, newList.Count), list[0]);//再重新隨機插入第一筆

        list = newList;

    }

    /// <summary>
    /// 当前日期为当前年份周数
    /// </summary>
    /// <param name="Date">当前时间</param>
    /// <returns>周数</returns>
    public static int GetWeekOrderOfDate(DateTime Date, bool lastWeekAsFirst = false)
    {
        //当天所在的年份
        int year = Date.Year;
        //当年的第一天
        DateTime firstDay = new DateTime(year, 1, 1);
        //当年的第一天是星期几
        int firstOfWeek = Convert.ToInt32(firstDay.DayOfWeek);
        if (firstDay.DayOfWeek == DayOfWeek.Sunday) firstOfWeek = 7;
        //当年第一周的天数
        int firstWeekDayNum = 8 - firstOfWeek;


        //传入日期在当年的天数与第一周天数的差
        int otherFirstDays = Date.DayOfYear - firstWeekDayNum;
        if(!lastWeekAsFirst)
        {
            if (otherFirstDays > 0)
            {
                int weekNumOfOtherDays;
                if (otherFirstDays % 7 == 0)
                {
                    weekNumOfOtherDays = otherFirstDays / 7;
                }
                else
                {
                    weekNumOfOtherDays = otherFirstDays / 7 + 1;
                }

                return weekNumOfOtherDays + 1;
            }
            //传入日期在第一周内
            else
            {
                return 1;
            }
        }

        //当年最后一天
        DateTime lastDay = new DateTime(year + 1, 1, 1).AddDays(-1);
        int otherLastDays = (DateTime.IsLeapYear(year) ? 366 : 365) - Convert.ToInt32(lastDay.DayOfWeek);

        //传入日期不在第一周内
        if (otherFirstDays > 0 && otherLastDays >= Date.DayOfYear)
        {
            int weekNumOfOtherDays;
            if (otherFirstDays % 7 == 0)
            {
                weekNumOfOtherDays = otherFirstDays / 7;
            }
            else
            {
                weekNumOfOtherDays = otherFirstDays / 7 + 1;
            }

            return weekNumOfOtherDays + 1;
        }
        //传入日期在第一周内
        else
        {
            return 1;
        }
    }

    public static void SetLayer(GameObject go, int layer)
    {
        go.layer = layer;
        for (int i = 0; i < go.transform.childCount; i++)
        {
            SetLayer(go.transform.GetChild(i).gameObject, layer);
        }
    }

    public static void SetSorting(GameObject go, int sort)
    {
        SpriteRenderer[] sp = go.GetComponentsInChildren<SpriteRenderer>();
        for (int i = 0; i < sp.Length; i++)
        {
            sp[i].sortingOrder = sort;
        }
    }

    /// <summary>
    /// 获取矩形网格某一点周围的格子
    /// </summary>
    /// <param name="position">点的位置</param>
    /// <param name="range">周围距离</param>
    /// <returns></returns>
    public static List<Position2Int> GetAroundPositionInSquare(Position2Int position, int range)
    {
        List<Position2Int> result = new List<Position2Int>();

        for (int i = 1; i <= range; i++)
        {
            //Up
            for (int j = position.x - i; j <= position.x + i; j++)
            {
                result.Add(new Position2Int(j, position.y + i));
            }
            //Right
            for (int j = position.y + i - 1; j < position.y - i; j--)
            {
                result.Add(new Position2Int(position.x + i, j));
            }
            //Down
            for (int j = position.x + i; j >= position.x - i; j--)
            {
                result.Add(new Position2Int(j, position.y - i));
            }
            //Left
            for (int j = position.y - i + 1; j < position.y + i; j++)
            {
                result.Add(new Position2Int(position.x - i, j));
            }
        }

        return result;
    }

    /// <summary>
    /// 获取矩形网格内连点连线路径经过的格子
    /// </summary>
    /// <param name="from"></param>
    /// <param name="to"></param>
    /// <returns></returns>
    public static List<Position2Int> GetPathPositionInSquare(Position2Int from, Position2Int to)
    {
        List<Position2Int> result = new List<Position2Int>();

        int x1 = to.x, x0 = from.x, y1 = to.y, y0 = from.y;

        bool steep = Mathf.Abs(y1 - y0) > Mathf.Abs(x1 - x0);
        if (steep)
        {
            x1 = to.y;
            y1 = to.x;
            x0 = from.y;
            y0 = from.x;
        }

        if (x0 > x1)
        {
            x0 = to.x;
            x1 = from.x;
            y0 = to.y;
            y1 = from.y;
        }
        int deltax = x1 - x0;
        int deltay = Mathf.Abs(y1 - y0);
        int error = deltax / 2;
        int ystep = 0;
        int y = y0;
        if (y0 < y1)
            ystep = 1;
        else
            ystep = -1;
        for(int x = x0; x <= x1; x ++)
        {
            if(steep)
            {
                result.Add(new Position2Int(y, x));
            }
            else
            {
                result.Add(new Position2Int(x, y));
            }

            error -= deltay;
            if(error < 0)
            {
                y += ystep;
                error += deltax;
            }
        }

        //if (from.x == to.x)
        //{
        //    if (from.y < to.y)
        //    {
        //        for (int i = from.y + 1; i < to.y; i++)
        //        {
        //            result.Add(new Position2Int(from.x, i));
        //        }
        //    }
        //    else
        //    {
        //        for (int i = from.y - 1; i > to.y; i--)
        //        {
        //            result.Add(new Position2Int(from.x, i));
        //        }
        //    }
        //}
        //else if (from.y == to.y)
        //{
        //    if (from.x < to.x)
        //    {
        //        for (int i = from.x + 1; i < to.x; i++)
        //        {
        //            result.Add(new Position2Int(i, from.y));
        //        }
        //    }
        //    else
        //    {
        //        for (int i = from.x - 1; i > to.x; i--)
        //        {
        //            result.Add(new Position2Int(i, from.y));
        //        }
        //    }
        //}
        //else
        //{
        //    float a = (from.y - to.y) / (float)(from.x - to.x);
        //    float b = from.y - from.x * a;

        //    if (from.x < to.x)
        //    {
        //        for (float i = from.x ; i < to.x; i += 0.5f)
        //        {
        //            int yMax = Mathf.CeilToInt(a * (i + 0.5f) + b);
        //            int yMin = Mathf.CeilToInt(a * i + b);

        //            if(yMax < yMin)
        //            {
        //                int temp = yMax;
        //                yMax = yMin;
        //                yMin = temp;
        //            }

        //            for (int j = yMin; j <= yMax; j++)
        //            {
        //                result.Add(new Position2Int(Mathf.CeilToInt(i), j));
        //            }
        //        }
        //    }
        //    else
        //    {
        //        for (float i = from.x; i > to.x; i -= 0.5f)
        //        {
        //            int yMax = (int)(a * (i - 0.5f) + b - 0.5f);
        //            int yMin = (int)(a * i + b - 0.5f);

        //            if (yMax < yMin)
        //            {
        //                int temp = yMax;
        //                yMax = yMin;
        //                yMin = temp;
        //            }

        //            for (int j = yMin; j <= yMax; j++)
        //            {
        //                result.Add(new Position2Int(Mathf.FloorToInt(i), j));
        //            }
        //        }
        //    }
        //}

        for (int i = 0; i < result.Count; i++)
        {
            for (int j = result.Count - 1; j > i; j--)
            {
                if(result[j] == result[i])
                {
                    result.RemoveAt(j);
                }
            }
        }

        result.Remove(from);
        result.Remove(to);

        return result;
    }

    /// <summary>         
    /// 取得所有匹配项
    /// </summary>         
    /// <param name="source">原内容</param>         
    /// <returns>返回匹配列表的下标(start, end)</returns>         
    public static List<Position2Int> GetColorIndexGroup(string source, ref string[] colorContentGroup, ref string[] colorGroup)
    {
        // 定义正则表达式用来匹配  
        Regex reg = new Regex("\\<color.*?\\>.*?\\</color\\>", RegexOptions.IgnoreCase);

        //将匹配到的项替换为空
        //var newSource = reg.Replace(source, "");

        // 搜索匹配的字符串             
        MatchCollection matches = reg.Matches(source);

        int i = 0;
        //存放下标
        List<Position2Int> colorIndexGroup = new List<Position2Int>();
        //存放匹配到的内容
        colorContentGroup = new string[matches.Count];
        //存放匹配到的Color
        colorGroup = new string[matches.Count];

        // 取得匹配项列表             
        foreach (Match match in matches)
        {
            colorGroup[i] = match.Value.Substring(0, match.Value.IndexOf(">") + 1);
            colorContentGroup[i] = match.Value.Substring(match.Value.IndexOf(">") + 1, match.Value.LastIndexOf("<") - 1 - match.Value.IndexOf(">"));
            i++;
            colorIndexGroup.Add(new Position2Int(match.Index, match.Index + match.Value.Length));
        }
        return colorIndexGroup;
    }
}