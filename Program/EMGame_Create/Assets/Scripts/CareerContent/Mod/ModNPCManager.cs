using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

//[CreateAssetMenu(fileName = "ModNPCManager.asset", menuName = "Config/Create ModNPCManager")]
public class ModNPCManager : ScriptableObject
{
    [HideInInspector]
    public UInt32 _currentID;

#if UNITY_EDITOR
    [PropertyOrder(20)]
    [SerializeField]
    [DisableContextMenu(true, false)]
    [ListDrawerSettings(DraggableItems = true, ShowPaging = false, ShowItemCount = false, Expanded = true,IsReadOnly = true)]
    [CfgNPCAttribute]
#endif
    public List<CfgCareerNPC> _NPCs = new List<CfgCareerNPC>();

    public List<CfgCareerNPC> NPCs
    {
        get
        {
            return _NPCs;
        }
    }

    public ModNPCManager Clone()
    {
        return (ModNPCManager)this.MemberwiseClone();
    }

    public UInt32 GetID()
    {
        return ++_currentID;
    }

    #region Singleton
    private static ModNPCManager _instance;
    public static ModNPCManager Instance
    {
        get
        {
            if (_instance == null)
                _instance = new ModNPCManager();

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

    private Dictionary<UInt32, CfgCareerNPC> _allNpc;

    public void ResetDic()
    {
        _allNpc = new Dictionary<uint, CfgCareerNPC>();
        foreach (var item in NPCs)
        {
            if (_allNpc.ContainsKey(item.ID))
                Debug.LogError("NPC ID 重复:"+ item.ID.ToString());
            else _allNpc.Add(item.ID, item);
        }
    }

    public CfgCareerNPC GetNpc(UInt32 id)
    {
        CfgCareerNPC result;
        _allNpc.TryGetValue(id, out result);
        return result;
    }

    //public static void LoadAssetBundle(AssetBundle ab)
    //{
    //    _instance = ab.LoadAsset<ModNPCManager>("ModNPCManager").Clone();
    //    _instance.ResetDic();
    //}

    public void Save()
    {
#if UNITY_EDITOR
        _NPCs = new List<CfgCareerNPC>();
        List<string> dirs = new List<string>();
        ModCfgManager.GetDirs(Application.dataPath + "/Resources/Career/Npcs", ref dirs);

        for (int i = 0; i < dirs.Count; i++)
        {
            CfgCareerNPC npc = Resources.Load<CfgCareerNPC>(dirs[i]);
            if (npc != null)
            {
                _NPCs.Add(npc);
            }
        }
        ResetDic();
#endif
    }
}