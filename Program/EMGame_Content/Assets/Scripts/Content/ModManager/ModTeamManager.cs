using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

[CreateAssetMenu(fileName = "ModTeamManager.asset", menuName = "Config/Create ModTeamManager")]
public class ModTeamManager : ScriptableObject
{
    [HideInInspector]
    public UInt32 _currentID;

#if UNITY_EDITOR
    [PropertyOrder(20)]
    [SerializeField]
    [DisableContextMenu(true, false)]
    [ListDrawerSettings(DraggableItems = true, ShowPaging = false, ShowItemCount = false, Expanded = true, AlwaysAddDefaultValue = true, OnElementRemove = "OnElementRemove")]
    [CfgTeam]
#endif
    public List<CfgTeam> _teams = new List<CfgTeam>();

    public List<CfgTeam> Teams
    {
        get { return this._teams; }
    }

    public UInt32 GetID()
    {
        return ++_currentID;
    }

    void OnElementRemove(int index)
    {
#if UNITY_EDITOR
#endif
    }

    #region Used In Game

    #region Singleton
    private static ModTeamManager _instance;
    public static ModTeamManager Instance
    {
        get
        {
            if (_instance == null)
                _instance = new ModTeamManager();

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

    private Dictionary<UInt32, CfgTeam> _allTeams;

    public void ResetDic()
    {
        _allTeams = new Dictionary<uint, CfgTeam>();
        foreach (var item in Teams)
        {
            _allTeams.Add(item.ID, item);
        }
    }

    public CfgTeam GetTeam(UInt32 id)
    {
        CfgTeam result;
        _allTeams.TryGetValue(id, out result);
        return result;
    }

    public static void LoadAssetBundle(AssetBundle ab)
    {
        _instance = ab.LoadAsset<ModTeamManager>("ModTeamManager");
        _instance.ResetDic();
    }

    #endregion
}