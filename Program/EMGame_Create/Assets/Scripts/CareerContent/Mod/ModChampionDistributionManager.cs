using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

//[CreateAssetMenu(fileName = "ModChampionDistributionManager.asset", menuName = "Config/Create ModChampionDistributionManager")]
public class ModChampionDistributionManager : ScriptableObject
{
#if UNITY_EDITOR
    [ListDrawerSettings(NumberOfItemsPerPage = 30, DraggableItems = false, Expanded = true, IsReadOnly = true)]
#endif
    public List<CfgChampionDistribution> _ChampionDistributions = new List<CfgChampionDistribution>();

    public List<CfgChampionDistribution> ChampionDistributions
    {
        get
        {
            return _ChampionDistributions;
        }
    }

    public ModChampionDistributionManager Clone()
    {
        return (ModChampionDistributionManager)this.MemberwiseClone();
    }

    #region Singleton
    private static ModChampionDistributionManager _instance;
    public static ModChampionDistributionManager Instance
    {
        get
        {
            if (_instance == null)
                _instance = new ModChampionDistributionManager();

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

    //private Dictionary<UInt32, CfgChampionDistribution> _allChampionDistribution;

    //public void ResetDic()
    //{
    //    _allChampionDistribution = new Dictionary<uint, CfgChampionDistribution>();
    //    foreach (var item in ChampionDistributions)
    //    {
    //        _allChampionDistribution.Add(item.ID, item);
    //    }
    //}

    //public CfgChampionDistribution GetChampionDistribution(UInt32 id)
    //{
    //    CfgChampionDistribution result;
    //    _allChampionDistribution.TryGetValue(id, out result);
    //    return result;
    //}

    public List<CfgChampionDistribution> GetAvaliableDis(EMGameMobaWarChessState state)
    {
        List<CfgChampionDistribution> result = new List<CfgChampionDistribution>();
        foreach (var item in ChampionDistributions)
        {
            if(item._state == state)
            {
                result.Add(item);
            }
        }

        return result;
    }

    public static void LoadAssetBundle(ModChampionDistributionManager source)
    {
        _instance = source.Clone();
        //_instance.ResetDic();
    }

    public void Save()
    {
#if UNITY_EDITOR
        _ChampionDistributions = new List<CfgChampionDistribution>();

        List<string> dirs = new List<string>();
        ModCfgManager.GetDirs(Application.dataPath + "/Resources/Career/Champion/Distribution", ref dirs);

        for (int i = 0; i < dirs.Count; i++)
        {
            CfgChampionDistribution cfg = Resources.Load<CfgChampionDistribution>(dirs[i]);
            if (cfg != null)
            {
                _ChampionDistributions.Add(cfg);
            }
        }
#endif
    }
}