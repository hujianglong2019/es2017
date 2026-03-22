using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime;

public static class LoadCSV
{ 
    public static List<T> LoadCSVData<T>(string filename)
    {
        TextAsset csvAsset = Resources.Load(filename) as TextAsset;
        if (csvAsset == null)
            return null;

        string csvData = csvAsset.ToString();
        string[] lines = csvData.Split('\n');
        if (lines.Length == 0)
            return null;

        string[] filedNames = lines[0].Split(',');
        if (filedNames.Length == 0)
            return null;

        int filedsCount = filedNames.Length;
        FieldInfo[] fieldInfo = new FieldInfo[filedsCount];
        for(int i=0;i<filedsCount;i++)
        {
            fieldInfo[i] = typeof(T).GetField(filedNames[i]);
        }

        List<T> results = new List<T>();

        for(int i = 1; i < lines.Length;i++)
        {
            string[] valueLines = lines[i].Split(',');
            if (valueLines.Length != filedsCount)
                continue;

            T t = (default(T) == null) ? Activator.CreateInstance<T>() : default(T);

            for (int j = 0; j < valueLines.Length; j++)
            {
                valueLines[j] = valueLines[j].Trim();
                object Value = null;
                if (string.IsNullOrEmpty(valueLines[j]) || fieldInfo[j] == null)
                {
                    continue;
                }
                if (fieldInfo[j].FieldType.IsEnum)
                {
                    try
                    {
                        Value = Enum.Parse(fieldInfo[j].FieldType, valueLines[j]);
                    }
                    catch (Exception ex)
                    {
                        Debug.Log("Eroo!!!!!!!!!!" + filename + ex.Message);
                        Debug.Log(fieldInfo[j].Name);
                        Debug.LogError(valueLines[j]);
                    }


                }
                else
                {
                    try
                    {
                        Value = Convert.ChangeType(valueLines[j], fieldInfo[j].FieldType);
                    }
                    catch (Exception ex)
                    {
                        Debug.Log("Eroo!!!!!!!!!!" + filename + ex.Message);
                        Debug.Log(fieldInfo[j].Name);
                        Debug.LogError(valueLines[j]);
                    }
                }
                fieldInfo[j].SetValue(t, Value);
            }
            results.Add(t);
        }

        return results;
    }
}
