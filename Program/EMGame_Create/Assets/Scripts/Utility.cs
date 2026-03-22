using UnityEngine;
using System;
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

    public static void SetActive(GameObject inGameObject, bool inIsActive)
    {
        if (inGameObject == null)
            return;

        if (inGameObject.activeSelf != inIsActive)
        {
            inGameObject.SetActive(inIsActive);
        }
    }

    public static void SetParent(Transform target, Transform parent)
    {
        target.SetParent(parent);
        target.localScale = Vector3.one;
        target.localPosition = Vector3.zero;
    }

    public static void SetSpriteColor(GameObject target, Color color)
    {
        SpriteRenderer[] sprites = target.GetComponentsInChildren<SpriteRenderer>();
        foreach (var item in sprites)
        {
            item.color = color;
        }
    }
}