using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XLua;
using System.IO;


public class LanguageManager
{
    #region Singleton
    private static LanguageManager _instance;
    public static LanguageManager Instance
    {
        get
        {
            if (_instance == null)
                _instance = new LanguageManager();

            return _instance;
        }
    }
    public static bool Exist
    {
        get
        {
            return _instance != null;
        }
    }
    #endregion

    protected Dictionary<string, string> _stringsDic;

    public void Init()
    {
        LuaEnv luaEnv = new LuaEnv();

        //Load Key
        string pathString = Application.streamingAssetsPath + "/Languages/strings.lua";
        if (File.Exists(pathString))
        {
            (new FileInfo(pathString)).IsReadOnly = false;
            FileStream stream = File.Open(pathString, FileMode.Open);
            using (StreamReader reader = new StreamReader(stream))
            {

                string text = reader.ReadToEnd();
                luaEnv.DoString(System.Text.Encoding.UTF8.GetBytes(text));
            }
        }

        _stringsDic = new Dictionary<string, string>();
        string path = "STRINGS";
        LuaTable strings = luaEnv.Global.GetInPath<LuaTable>(path);
        GetLuaTableContentKey(luaEnv, strings, path, ref _stringsDic);
        luaEnv.Dispose();
    }


    public static void GetLuaTableContentKey(LuaEnv luaEnv, LuaTable table, string path, ref Dictionary<string, string> strings)
    {
        foreach (var key in table.GetKeys<string>())
        {
            string pathKey = path + "." + key;
            LuaTable t = luaEnv.Global.GetInPath<LuaTable>(pathKey);
            if (t != null)
            {
                GetLuaTableContentKey(luaEnv, t, pathKey, ref strings);
            }
            else
            {
                string value = luaEnv.Global.GetInPath<string>(pathKey);
                value = value.Replace("\n", "\\n");
                value = value.Replace("\"", "\\\"");
                strings.Add(pathKey, value);
            }
        }
    }

    public void LoadLanuage(string language)
    {
        //Load Value
        string poString = Application.streamingAssetsPath + "/Languages/PO/" + language + ".po";
        if (File.Exists(poString))
        {
            (new FileInfo(poString)).IsReadOnly = false;
            FileStream stream = File.Open(poString, FileMode.Open);
            using (StreamReader reader = new StreamReader(stream))
            {
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine().Trim();
                    if (line.StartsWith("msgctxt"))
                    {
                        string msgidLine = reader.ReadLine().Trim();
                        string msgstrLine = reader.ReadLine().Trim();

                        string msgkey = line.Substring(line.IndexOf("msgctxt") + 7).Replace("\"", "").Trim();
                        string msgstr = msgstrLine.Substring(msgstrLine.IndexOf("msgstr") + 6).Replace("\"", "").Trim();

                        if (_stringsDic.ContainsKey(msgkey))
                            _stringsDic[msgkey] = msgstr;
                    }
                }
            }
        }
        else
        {
            Init();
        }

    }

    public string GetText(string key)
    {
        if (_stringsDic != null && _stringsDic.ContainsKey(key))
            return _stringsDic[key];
        return key;
    }
}
