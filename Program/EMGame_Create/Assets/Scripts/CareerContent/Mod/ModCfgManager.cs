using System;
using System.IO;
using System.Collections.Generic;

public class ModCfgManager
{
#if UNITY_EDITOR
    private static ModRoleManager _modRoleManager;
    private static ModNPCManager _modNPCManager;
    private static ModTeamManager _modTeamManager;
    private static ModTeamOpponentManager _modTeamOpponentManager;
     
    private static ModTalentManager _modTalentManager;
    private static ModTalentSkillEffectManager _modTalentSkillEffectManager;

    private static ModChampionManager _modChampionManager;
    //private static ModChampionBuffManager _modChampionBuffManager;
    private static ModSceneManager _modSceneManager;
    //private static ModDialogManager _modDialogManager;
    private static ModGoodsManager _modGoodsManager;
    private static ModStoreManager _modStoreManger;

    public static CfgCareerRole GetCfgRole(UInt32 id)
    {
        if(null == _modRoleManager)
            _modRoleManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModRoleManager>("Assets/Resources/Config/ModRoleManager.asset");
        foreach (var item in _modRoleManager._roles)
        {
            if (item.ID == id)
                return item;
        }

        //Debug.LogError("Can't find item " + id);
        return null;
    }

    public static CfgCareerNPC GetCfgNPC(UInt32 id)
    {
        if (null == _modNPCManager)
            _modNPCManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModNPCManager>("Assets/Resources/Config/ModNPCManager.asset");
        foreach (var item in _modNPCManager.NPCs)
        {
            if (item.ID == id)
                return item;
        }

        //Debug.LogError("Can't find item " + id);
        return null;
    }

    public static CfgCareerTeam GetCfgTeam(UInt32 id)
    {
        if (null == _modTeamManager)
            _modTeamManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModTeamManager>("Assets/Resources/Config/ModTeamManager.asset");
        foreach (var item in _modTeamManager.Values)
        {
            if (item.ID == id)
                return item;
        }

        //Debug.LogError("Can't find item " + id);
        return null;
    }

    public static CfgCareerTeamOpponent GetCfgTeamOpponent(UInt32 id)
    {
        if (null == _modTeamOpponentManager)
            _modTeamOpponentManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModTeamOpponentManager>("Assets/Resources/Config/ModTeamOpponentManager.asset");
        foreach (var item in _modTeamOpponentManager.Values)
        {
            if (item._roleDataID == id)
                return item;
        }
        return null;
    }

    public static CfgCareerTalent GetCfgTalent(UInt32 id)
    {
        if (null == _modTalentManager)
            _modTalentManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModTalentManager>("Assets/Resources/Config/ModTalentManager.asset");
        foreach (var item in _modTalentManager.Values)
        {
            if (item.ID == id)
                return item;
        }

        //Debug.LogError("Can't find item " + id);
        return null;
    }

    public static CfgCareerTalentSkillEffect GetCfgTalentSkillEffect(UInt32 id)
    {
        if (null == _modTalentSkillEffectManager)
            _modTalentSkillEffectManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModTalentSkillEffectManager>("Assets/Resources/Config/ModTalentSkillEffectManager.asset");
        foreach (var item in _modTalentSkillEffectManager.Values)
        {
            if (item.ID == id)
                return item;
        }
        return null;
    }

    public static CfgChampionNew GetCfgChampion(UInt32 id)
    {
        if (null == _modChampionManager)
            _modChampionManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModChampionManager>("Assets/Resources/Config/ModChampionManager.asset");
        foreach (var item in _modChampionManager._Champions)
        {
            if (item.ID == id)
                return item;
        }

        //Debug.LogError("Can't find item " + id);
        return null;
    }

    public static CfgCareerGoods GetCfgGoods(int id)
    {
        if(null == _modGoodsManager)
            _modGoodsManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModGoodsManager>("Assets/Resources/Config/ModGoodsManager.asset");

        return _modGoodsManager.GetGoods(id);
    }

    public static CfgCareerStore GetCfgStore(string name)
    {
        if (null == _modStoreManger)
            _modStoreManger = UnityEditor.AssetDatabase.LoadAssetAtPath<ModStoreManager>("Assets/Resources/Config/ModStoreManager.asset");

        return _modStoreManger.GetStore(name);
    }

    //public static CfgChampionBuff GetCfgChampionBuff(UInt32 id)
    //{
    //    if (null == _modChampionBuffManager)
    //        _modChampionBuffManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModChampionBuffManager>("Assets/Resources/Config/ModChampionBuffManager.asset");
    //    foreach (var item in _modChampionBuffManager._ChampionBuffs)
    //    {
    //        if (item.ID == id)
    //            return item;
    //    }

    //    //Debug.LogError("Can't find item " + id);
    //    return null;
    //}

    public static CfgCareerScene GetCfgScene(UInt32 id)
    {
        if (null == _modSceneManager)
            _modSceneManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModSceneManager>("Assets/Resources/Config/ModSceneManager.asset");
        foreach (var item in _modSceneManager._scenes)
        {
            if (item.ID == id)
                return item;
        }

        //Debug.LogError("Can't find item " + id);
        return null;
    }

    //public static CfgCareerDialog GetCfgDialog(UInt32 id)
    //{
    //    if (null == _modDialogManager)
    //        _modDialogManager = UnityEditor.AssetDatabase.LoadAssetAtPath<ModDialogManager>("Assets/Resources/Config/ModDialogManager.asset");
    //    foreach (var item in _modDialogManager.Dialogs)
    //    {
    //        if (item.ID == id)
    //            return item;
    //    }

    //    //Debug.LogError("Can't find item " + id);
    //    return null;
    //}


    //参数1 为要查找的总路径， 参数2 保存路径
    public static void GetDirs(string dirPath, ref List<string> dirs)
    {
        foreach (string path in Directory.GetFiles(dirPath))
        {
            //获取所有文件夹中包含后缀为 .prefab 的路径
            if (System.IO.Path.GetExtension(path) == ".asset")
            {
                dirs.Add(path.Substring(path.IndexOf("Resources") + 10).Replace(".asset", "").Replace(Path.DirectorySeparatorChar, '/'));
            }
        }

        if (Directory.GetDirectories(dirPath).Length > 0)  //遍历所有文件夹
        {
            foreach (string path in Directory.GetDirectories(dirPath))
            {
                GetDirs(path, ref dirs);
            }
        }
    }

    public static void GetFiles(string dirPath, ref List<string> dirs)
    {
        foreach (string path in Directory.GetFiles(dirPath))
        {
            //获取所有文件夹中包含后缀为 .prefab 的路径
            if (System.IO.Path.GetExtension(path) == ".asset")
            {
                dirs.Add(path.Substring(path.IndexOf("Resources") + 10).Replace(".asset", "").Replace(Path.DirectorySeparatorChar, '/'));
            }
        }
    }


    //遍历所有文件夹
    public static void GetDirectories(string dirPath, ref List<string> dirs)
    {
        dirs.Add(dirPath);

        if (Directory.GetDirectories(dirPath).Length > 0)
        {
            foreach (string path in Directory.GetDirectories(dirPath))
            {
                GetDirectories(path, ref dirs);
            }
        }
    }

#endif
}