using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

//[CreateAssetMenu(fileName = "ModSceneManager.asset", menuName = "Config/Create ModSceneManager")]
public class ModSceneManager : ScriptableObject
{
    [HideInInspector]
    public UInt32 _currentID;

    [HideInInspector]
    public List<CfgCareerScenePosition> _scenePositions;

#if UNITY_EDITOR
    [CfgScene]
#endif
    public List<CfgCareerScene> _scenes;

    public ModSceneManager Clone()
    {
        return (ModSceneManager)this.MemberwiseClone();
    }

    public UInt32 GetID()
    {
        return ++_currentID;
    }

    public CfgCareerScene GetScene(uint id)
    {
        foreach (var item in _scenes)
        {
            if (item.ID == id)
                return item;
        }

        return null;
    }

    public List<CfgCareerScene> GetChildScene(uint sceneID)
    {
        List<CfgCareerScene> childScene = new List<CfgCareerScene>();
        foreach (var item in _scenes)
        {
            if (item._parentSceneID == sceneID)
                childScene.Add(item);
        }
        return childScene;
    }

    //#region Singleton
    //private static ModRoleManager _instance;
    //public static ModRoleManager Instance
    //{
    //    get
    //    {
    //        if (_instance == null)
    //            _instance = new ModRoleManager();

    //        return _instance;
    //    }
    //}
    //public static bool Exist
    //{
    //    get
    //    {
    //        return _instance != null;
    //    }
    //}
    //#endregion

    //public static void LoadAssetBundle(AssetBundle ab)
    //{
    //    _instance = ab.LoadAsset<ModRoleManager>("ModSceneManager").Clone();
    //    _instance.ResetDic();
    //}
}