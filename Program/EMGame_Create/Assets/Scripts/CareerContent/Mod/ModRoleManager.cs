using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

//[CreateAssetMenu(fileName = "ModRoleManager.asset", menuName = "Config/Create ModRoleManager")]
public class ModRoleManager : ScriptableObject
{

    #region Singleton
    private static ModRoleManager _instance;
    public static ModRoleManager Instance
    {
        get
        {
            if (_instance == null)
                _instance = new ModRoleManager();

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

    [HideInInspector]
    public UInt32 _currentID;

#if UNITY_EDITOR
    [PropertyOrder(20)]
    [SerializeField]
    [DisableContextMenu(true, false)]
    [ListDrawerSettings(DraggableItems = true, ShowPaging = false, ShowItemCount = false, Expanded = true, IsReadOnly = true)]
    [CfgRoleAttribute]
#endif
    public List<CfgCareerRole> _roles = new List<CfgCareerRole>();

    public List<CfgCareerRole> Roles
    {
        get
        {
            return _roles;
        }
    }

    public ModRoleManager Clone()
    {
        return (ModRoleManager)this.MemberwiseClone();
    }

    public UInt32 GetID()
    {
        return ++_currentID;
    }

  
    private Dictionary<UInt32, CfgCareerRole> _allNpc;

    public void ResetDic()
    {
        _allNpc = new Dictionary<uint, CfgCareerRole>();
        foreach (var item in Roles)
        {
            if (_allNpc.ContainsKey(item.ID))
                Debug.LogError("Role ID 重复:" + item.ID.ToString());
            else _allNpc.Add(item.ID, item);
        }
    }

    public CfgCareerRole GetRole(UInt32 id)
    {
        CfgCareerRole result;
        _allNpc.TryGetValue(id, out result);
        return result;
    }

    public void Save()
    {
#if UNITY_EDITOR
        _roles = new List<CfgCareerRole>();
        List<string> dirs = new List<string>();
        ModCfgManager.GetDirs(Application.dataPath + "/Resources/Career/Roles", ref dirs);

        for (int i = 0; i < dirs.Count; i++)
        {
            CfgCareerRole role = Resources.Load<CfgCareerRole>(dirs[i]);
            if (role != null)
            {
                _roles.Add(role);
            }
        }
        ResetDic();
#endif
    }
}