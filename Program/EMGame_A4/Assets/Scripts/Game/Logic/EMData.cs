using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;
using LuaInterface;
using UnityEngine;

[Serializable]
public class EMData
{
    public void LoadCfg(LuaTable cfg)
    {
        FieldInfo[] fields = this.GetType().GetFields();

        for (int i = 0; i < fields.Length; i++)
        {
            FieldInfo field = fields[i];

            object obj = cfg[field.Name];

            if (obj == null)
                continue;

            if (!(obj is LuaTable))
            {
                if (field.FieldType == typeof(System.Int32) && obj is Double)
                {
                    obj = Convert.ToInt32(obj);
                }
                else if (field.FieldType == typeof(float) && obj is Double)
                {
                    obj = float.Parse(obj.ToString());
                }
                else if (field.FieldType.IsEnum)
                {
                    try
                    {
                        obj = Enum.Parse(field.FieldType, obj.ToString());
                    }
                    catch (Exception ex)
                    {
                        Utility.LogError("LoadCfg Error" + cfg.name + ex.Message);
                    }
                }

                field.SetValue(this, obj);
            }
            else if (obj is LuaTable)
            {
                LuaTable table = obj as LuaTable;

                object[] array = table.ToArray();

                if (array.Length == 0)
                    continue;

                if (field.FieldType == typeof(int[]) && array[0] is double)
                {
                    double[] doubleArray = Array.ConvertAll<object, double>(array, s => Convert.ToDouble(s));
                    int[] intArray = Array.ConvertAll<double, int>(doubleArray, s => Convert.ToInt32(s));
                    field.SetValue(this, intArray);
                }
                else if (field.FieldType == typeof(string[]))
                {
                    String[] stringArray = Array.ConvertAll<object, string>(array, s => Convert.ToString(s));
                    field.SetValue(this, stringArray);
                }
                else if (field.FieldType == typeof(float[]))
                {
                    float[] floatArray = Array.ConvertAll<object, float>(array, s => float.Parse(s.ToString()));
                    field.SetValue(this, floatArray);
                }
                else if(field.FieldType == typeof(object[]))
                {
                    field.SetValue(this, array);
                }
            }
        }

        InitData();
    }

    public virtual void InitData()
    {

    }
}

