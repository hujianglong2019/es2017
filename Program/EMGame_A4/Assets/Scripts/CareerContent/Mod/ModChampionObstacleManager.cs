using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

//[CreateAssetMenu(fileName = "ModChampionObstacleManager.asset", menuName = "Config/Create ModChampionObstacleManager")]
public class ModChampionObstacleManager : ScriptableObject
{
#if UNITY_EDITOR
    [ListDrawerSettings(NumberOfItemsPerPage = 30, DraggableItems = false, Expanded = true, IsReadOnly = true)]
#endif
    public List<CfgChampionObstacle> _ChampionObstacles = new List<CfgChampionObstacle>();

    public List<CfgChampionObstacle> ChampionObstacles
    {
        get
        {
            return _ChampionObstacles;
        }
    }

    public ModChampionObstacleManager Clone()
    {
        return (ModChampionObstacleManager)this.MemberwiseClone();
    }

    #region Singleton
    private static ModChampionObstacleManager _instance;
    public static ModChampionObstacleManager Instance
    {
        get
        {
            if (_instance == null)
                _instance = new ModChampionObstacleManager();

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

    //private Dictionary<UInt32, CfgChampionObstacle> _allChampionObstacle;

    public void ResetDic()
    {
        _instance = this;
        //_allChampionObstacle = new Dictionary<uint, CfgChampionObstacle>();
        //foreach (var item in ChampionObstacles)
        //{
        //    _allChampionObstacle.Add(item.ID, item);
        //}
    }

    //public CfgChampionObstacle GetChampionObstacle(UInt32 id)
    //{
    //    CfgChampionObstacle result;
    //    _allChampionObstacle.TryGetValue(id, out result);
    //    return result;
    //}

    public static void LoadAssetBundle(ModChampionObstacleManager source)
    {
        _instance = source.Clone();
        //_instance.ResetDic();
    }

    public void Save()
    {
#if UNITY_EDITOR
        _ChampionObstacles = new List<CfgChampionObstacle>();

        List<string> dirs = new List<string>();
        ModCfgManager.GetDirs(Application.dataPath + "/Resources/Career/Champion/Obstacle", ref dirs);

        for (int i = 0; i < dirs.Count; i++)
        {
            CfgChampionObstacle cfg = Resources.Load<CfgChampionObstacle>(dirs[i]);
            if (cfg != null)
            {
                _ChampionObstacles.Add(cfg);
            }
        }
#endif
    }
}
