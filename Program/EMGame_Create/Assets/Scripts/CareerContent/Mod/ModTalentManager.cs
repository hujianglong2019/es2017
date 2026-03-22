using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

//[CreateAssetMenu(fileName = "ModTalentManager.asset", menuName = "Config/Create ModTalentManager")]
public class ModTalentManager : ScriptableObject
{
    [HideInInspector]
    public UInt32 _currentID;

#if UNITY_EDITOR
    [PropertyOrder(20)]
    [SerializeField]
    [DisableContextMenu(true, false)]
    [ListDrawerSettings(HideAddButton = true, NumberOfItemsPerPage = 30,DraggableItems = false, ShowPaging = true, ShowItemCount = true, Expanded = true, IsReadOnly = true)]
    [CfgTalent]
#endif
    public List<CfgCareerTalent> _values = new List<CfgCareerTalent>();

    public List<CfgCareerTalent> Values
    {
        get
        {
            return _values;
        }
    }

    public ModTalentManager Clone()
    {
        return (ModTalentManager)this.MemberwiseClone();
    }

    public UInt32 GetID()
    {
        return ++_currentID;
    }

    #region Singleton
    private static ModTalentManager _instance;
    public static ModTalentManager Instance
    {
        get
        {
            if (_instance == null)
                _instance = new ModTalentManager();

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

    private Dictionary<UInt32, CfgCareerTalent> _allTalents;

    public void ResetDic()
    {
        _instance = this;

        _allTalents = new Dictionary<uint, CfgCareerTalent>();
        foreach (var item in Values)
        {
            if (_allTalents.ContainsKey(item.ID))
                Debug.LogError("天赋Talent ID 重复:" + item.ID.ToString());
            else  _allTalents.Add(item.ID, item);
        }
    }

    public CfgCareerTalent GetTalent(UInt32 id)
    {
        CfgCareerTalent result;
        _allTalents.TryGetValue(id, out result);
        return result;
    }

    public static void LoadAssetBundle(ModTalentManager source)
    {
        _instance = source.Clone();
        _instance.ResetDic();
    }

    public void Save()
    {
#if UNITY_EDITOR
        _values = new List<CfgCareerTalent>();
        List<string> dirs = new List<string>();
        ModCfgManager.GetDirs(Application.dataPath + "/Resources/Career/Talent", ref dirs);

        for (int i = 0; i < dirs.Count; i++)
        {
            CfgCareerTalent talent = Resources.Load<CfgCareerTalent>(dirs[i]);
            if (talent != null)
            {
                _values.Add(talent);
            }
        }

        ResetDic();
#endif
    }

}