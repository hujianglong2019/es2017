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
    public Dictionary<string, string> _stringsDic_CareerMod;

    public void InitCareerMod(string path)
    {
        _stringsDic_CareerMod = new Dictionary<string, string>();
        InitPot(path, ref _stringsDic_CareerMod);
    }

    public void Init()
    {
        string potString = Application.streamingAssetsPath + "/Languages/PO/strings.pot";
        _stringsDic = new Dictionary<string, string>();
        InitPot(potString, ref _stringsDic);
        return;

        //Load Key
        string pathString = Application.streamingAssetsPath + "/Languages/strings.lua";
        if (File.Exists(pathString))
        {
            (new FileInfo(pathString)).IsReadOnly = false;
            FileStream stream = File.Open(pathString, FileMode.Open);
            using (StreamReader reader = new StreamReader(stream))
            {
                string text = reader.ReadToEnd();
                LuaManager.Instance.DoString(text);
            }
        }

        _stringsDic = new Dictionary<string, string>();
        string path = "STRINGS";
        LuaInterface.LuaTable strings = LuaManager.Instance.GetTable(path);
        GetLuaTableContentKey(strings, path, ref _stringsDic);
        strings.Dispose();
    }

    public void InitPot(string potString, ref Dictionary<string, string> dic)
    {
        if (File.Exists(potString))
        {
            (new FileInfo(potString)).IsReadOnly = false;
            FileStream stream = File.Open(potString, FileMode.Open);
            using (StreamReader reader = new StreamReader(stream))
            {
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine().Trim();
                    if (line.StartsWith("#. "))
                    {
                        string key = line.Substring(3).Trim();

                        string msgctxt = reader.ReadLine().Trim();
                        string msgidLine = reader.ReadLine().Trim();
                        while (!msgidLine.StartsWith("msgid"))
                            msgidLine = reader.ReadLine().Trim();

                        string msgid = "";
                        string msgstrLine = "";
                        string msgstr = "";

                        if (msgidLine.StartsWith("msgid \"\""))
                        {
                            while (true)
                            {
                                msgstrLine = reader.ReadLine();
                                msgstrLine = msgstrLine.Replace("\\\"", "\"");
                                if (msgstrLine.StartsWith("msgstr"))
                                    break;
                                //remove first and end "
                                msgid += msgstrLine.Substring(1, msgstrLine.Length - 2);

                            }
                        }
                        //只有一行
                        else if (msgidLine.StartsWith("msgid"))
                        {
                            msgid = msgidLine.Substring(5).Trim();
                            msgid = msgid.Substring(1, msgid.Length - 2);

                            msgstrLine = reader.ReadLine();
                            while (!msgstrLine.StartsWith("msgstr"))
                                msgstrLine = reader.ReadLine().Trim();
                        }

                        //多行情况，去掉后面每一行的“”
                        //msgstr ""
                        //"<sprite=\"cirle2\" name=\"cirle2\" color=\"#F0CE65\"> Top three teams of "
                        //"each Super League will be invited"
                        if (msgstrLine.StartsWith("msgstr \"\""))
                        {
                            while (true)
                            {
                                msgstrLine = reader.ReadLine();
                                if (msgstrLine == null)
                                {
                                    break;
                                }

                                msgstrLine = msgstrLine.Replace("\\\"", "\"");
                                if (msgstrLine == "")
                                    break;
                                //remove first and end "
                                msgstr += msgstrLine.Substring(1, msgstrLine.Length - 2);
                            }
                        }
                        //只有一行
                        else if (msgstrLine.StartsWith("msgstr"))
                        {
                            msgstr = msgstrLine.Substring(6).Trim();
                            msgstr = msgstr.Substring(1, msgstr.Length - 2);
                        }

                        if (!dic.ContainsKey(key))
                            dic.Add(key, msgid.Replace("\\n", "\n"));
                    }
                }
            }
        }
    }


    public static void GetLuaTableContentKey(LuaInterface.LuaTable table,string path, ref Dictionary<string, string> strings)
    {
        foreach (var key in table.ToDictTable())
        {
            string p = path + "." + key.Key.ToString();
            if (key.Value is LuaInterface.LuaTable)
            {
                GetLuaTableContentKey(key.Value as LuaInterface.LuaTable, p, ref strings);
            }
            else
            {
                string value = key.Value.ToString();
                //value = value.Replace("\n", "\\n");
                //value = value.Replace("\"", "\\\"");
                strings.Add(p, value);
            }
        }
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
                //value = value.Replace("\n", "\\n");
                //value = value.Replace("\"", "\\\"");
                strings.Add(pathKey, value);
            }
        }
    }

    public void LoadLanuage(string language)
    {
        //Load defaule Value
        string poString = Application.streamingAssetsPath + "/Languages/PO/" + language + ".po";

        FileInfo modFile = null;
        if (SteamManager.Initialized)
        {
            modFile = SteamManager.Instance.ModManager.ModLoader.GetLanguageFile(language +".po");
        }
        else if (WeGameManager.Initialized)
        {
            modFile = WeGameManager.Instance.ModManager.ModLoader.GetLanguageFile(language + ".po");
        }

        if(modFile!=null && File.Exists(modFile.FullName))
        {
            poString = modFile.FullName;
        }

        if (File.Exists(poString))
        {
            (new FileInfo(poString)).IsReadOnly = false;
            FileStream stream = File.Open(poString, FileMode.Open);
            using (StreamReader reader = new StreamReader(stream))
            {
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine().Trim();
                    if (line.StartsWith("#. "))
                    {
                        string key = line.Substring(3).Trim();

                        string msgctxt = reader.ReadLine().Trim();
                        string msgidLine = reader.ReadLine().Trim();
                        while(!msgidLine.StartsWith("msgid"))
                            msgidLine = reader.ReadLine().Trim();

                        string msgid = "";
                        string msgstrLine = "";
                        string msgstr = "";

                        if(msgidLine.StartsWith("msgid \"\""))
                        {
                            while (true)
                            {
                                msgstrLine = reader.ReadLine();
                                msgstrLine = msgstrLine.Replace("\\\"", "\"");
                                if (msgstrLine.StartsWith("msgstr"))
                                    break;
                                //remove first and end "
                                msgid += msgstrLine.Substring(1, msgstrLine.Length - 2);

                            }
                        }
                        //只有一行
                        else if (msgidLine.StartsWith("msgid"))
                        {
                            msgid = msgidLine.Substring(5).Trim();
                            msgid = msgid.Substring(1, msgid.Length - 2);

                            msgstrLine = reader.ReadLine();
                            while (!msgstrLine.StartsWith("msgstr"))
                                msgstrLine = reader.ReadLine().Trim();
                        }

                        //多行情况，去掉后面每一行的“”
                        //msgstr ""
                        //"<sprite=\"cirle2\" name=\"cirle2\" color=\"#F0CE65\"> Top three teams of "
                        //"each Super League will be invited"
                        if (msgstrLine.StartsWith("msgstr \"\""))
                        {
                            while(true)
                            {
                                msgstrLine = reader.ReadLine();
                                if(msgstrLine==null)
                                {
                                    break;
                                }

                                msgstrLine = msgstrLine.Replace("\\\"", "\"");
                                if (msgstrLine == "")
                                    break;
                                //remove first and end "
                                msgstr += msgstrLine.Substring(1, msgstrLine.Length - 2);
                            }
                        }
                        //只有一行
                        else if (msgstrLine.StartsWith("msgstr"))
                        {
                            msgstr = msgstrLine.Substring(6).Trim();
                            msgstr = msgstr.Substring(1, msgstr.Length - 2);
                        }

                        if (_stringsDic.ContainsKey(key))
                            _stringsDic[key] = msgstr == "" ? msgid.Replace("\\n", "\n") : msgstr.Replace("\\n", "\n");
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
        if (_stringsDic_CareerMod != null && _stringsDic_CareerMod.ContainsKey(key))
            return _stringsDic_CareerMod[key];

        if (_stringsDic != null && _stringsDic.ContainsKey(key))
        {
            return _stringsDic[key];
        }

        return key;
    }
}
