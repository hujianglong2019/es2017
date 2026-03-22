using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using XLua;

public class ImportConfig
{
    //[MenuItem("Game/Import/Import Champion", priority = 1)]
    //static void ImportChampion()
    //{
    //    string path = EditorUtility.OpenFilePanel("选择英雄lua配置表", "", "txt");

    //    string content = "";

    //    (new FileInfo(path)).IsReadOnly = false;

    //    FileStream stream = new FileStream(path, FileMode.Open);
    //    using (StreamReader reader = new StreamReader(stream))
    //    {
    //        content = reader.ReadToEnd();
    //        reader.Close();
    //        reader.Dispose();
    //    }

    //    stream.Dispose();

    //    LuaEnv luaEnv = new LuaEnv();
    //    luaEnv.DoString(content);
    //    LuaTable heroes = luaEnv.Global.GetInPath<LuaTable>("CfgChampions");

    //    ModChampionManager modChampionManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModChampionManager>("Assets/Assets/Config/ModChampionManager.asset");
    //    modChampionManager._Champions = new List<CfgChampionNew>();

    //    for (int i = 1; i <= heroes.Length; i++)
    //    {
    //        modChampionManager._currentID = (uint)i;

    //        LuaTable luaTable = heroes.Get<int, LuaTable>(i);
    //        CfgChampionNew cfg = new CfgChampionNew();
    //        cfg.ID = (uint)i;
    //        cfg._name = luaTable.GetInPath<string>("nameCN");
    //        cfg._initHP = luaTable.GetInPath<int>("initHP");
    //        cfg._addHPLevel = luaTable.GetInPath<int>("addHPLevel");
    //        cfg._initATK = luaTable.GetInPath<int>("initATK");
    //        cfg._addATKLevel = luaTable.GetInPath<int>("addATKLevel");
    //        cfg._keyLevels = luaTable.GetInPath<int[]>("keyLevels");
    //        cfg._keyLevelsBufferID = luaTable.GetInPath<List<uint>>("keyLevelsBufferID");
    //        cfg._defenseAbility = luaTable.GetInPath<int>("defenseAbility");
    //        cfg._offenseAbility = luaTable.GetInPath<int>("offenseAbility");
    //        cfg._playDiffculty = luaTable.GetInPath<int>("playDiffculty");
    //        cfg._role = luaTable.GetInPath<EMCharacter[]>("role");
    //        cfg._roleAbility = luaTable.GetInPath<int[]>("roleAbility");
    //        cfg._strongTerm = luaTable.GetInPath<StrongPeriod[]>("strongTerm");
    //        cfg._goldNeed = luaTable.GetInPath<EquipmentRes>("goldNeed");
    //        cfg._partnerChampions = luaTable.GetInPath<List<uint>>("partnerChampions");
    //        cfg._partnerChampionsBufferID = luaTable.GetInPath<List<uint>>("partnerChampionsBufferID");
    //        cfg._restraintChampions = luaTable.GetInPath<List<uint>>("restraintChampions");
    //        cfg._restraintChampionsBufferID = luaTable.GetInPath<List<uint>>("restraintChampionsBufferID");

    //        modChampionManager._Champions.Add(cfg);
    //    }

    //    luaEnv.Dispose();

    //    UnityEditor.EditorUtility.SetDirty(modChampionManager);

    //    AssetDatabase.Refresh();

    //    Debug.Log("Import Champion Complete.");

    //    EditorUtility.DisplayDialog("Success", "Import Champion Complete.", "Ok");
    //}
}
