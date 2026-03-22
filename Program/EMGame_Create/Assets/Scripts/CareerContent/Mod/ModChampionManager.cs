using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

//[CreateAssetMenu(fileName = "ModChampionManager.asset", menuName = "Config/Create ModChampionManager")]
public class ModChampionManager : ScriptableObject
{
    [HideInInspector]
    public UInt32 _currentID;

#if UNITY_EDITOR
    [PropertyOrder(20)]
    [SerializeField]
    [DisableContextMenu(true, false)]
    [ListDrawerSettings(NumberOfItemsPerPage = 30,DraggableItems = false, Expanded = true, IsReadOnly = true)]
    [CfgChampionAttribute]
    [InfoBox("英雄的ID从1递增，英雄数量不能低于游戏本体的30个")]
#endif
    public List<CfgChampionNew> _Champions = new List<CfgChampionNew>();

    public List<CfgChampionNew> Champions
    {
        get
        {
            return _Champions;
        }
    }

    public ModChampionManager Clone()
    {
        return (ModChampionManager)this.MemberwiseClone();
    }

    public UInt32 GetID()
    {
        return ++_currentID;
    }

    #region Singleton
    private static ModChampionManager _instance;
    public static ModChampionManager Instance
    {
        get
        {
            if (_instance == null)
                _instance = new ModChampionManager();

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

    private Dictionary<UInt32, CfgChampionNew> _allChampion;

    public void ResetDic()
    {
        _allChampion = new Dictionary<uint, CfgChampionNew>();
        foreach (var item in Champions)
        {
            if (_allChampion.ContainsKey(item.ID))
            {
                Debug.LogError("英雄ID重复："+ item.ID.ToString() + item._name);
            }
            else
            {
                _allChampion.Add(item.ID, item);
            }
        }
    }

    public CfgChampionNew GetChampion(UInt32 id)
    {
        CfgChampionNew result;
        _allChampion.TryGetValue(id, out result);
        return result;
    }

    /// <summary>
    /// 指定定位的所有英雄
    /// </summary>
    /// <param name="character"></param>
    /// <returns></returns>
    public List<uint> GetHeroByCharacter(EMCharacter character)
    {
        List<uint> result = new List<uint>();

        foreach (var item in Champions)
        {
            foreach (var role in item._role)
            {
                if (role._role == character)
                {
                    result.Add(item.ID);
                    break;
                }
            }
        }

        return result;
    }

    public static void LoadAssetBundle(ModChampionManager manager)
    {
        _instance = manager.Clone();
        _instance.ResetDic();
    }

    public void Save()
    {
#if UNITY_EDITOR
        _Champions = new List<CfgChampionNew>();
        List<string> dirs = new List<string>();
        ModCfgManager.GetDirs(Application.dataPath + "/Resources/Career/Champion/ChampionData", ref dirs);

        for (int i = 0; i < dirs.Count; i++)
        {
            CfgChampionNew c = Resources.Load<CfgChampionNew>(dirs[i]);
            if (c != null)
            {
                _Champions.Add(c);
            }
        }

        _Champions.Sort((x,y)=>x.ID.CompareTo(y.ID));
        ResetDic();
#endif
    }
}