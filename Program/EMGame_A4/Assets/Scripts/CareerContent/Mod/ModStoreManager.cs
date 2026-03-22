using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

//[CreateAssetMenu(fileName = "ModStoreManager.asset", menuName = "Config/Create ModStoreManager")]
public class ModStoreManager : ScriptableObject
{
#if UNITY_EDITOR
    [ListDrawerSettings(NumberOfItemsPerPage = 30, DraggableItems = false, Expanded = true, IsReadOnly = true)]
    [CfgStore]
#endif
    public List<CfgCareerStore> _stores = new List<CfgCareerStore>();

    public List<CfgCareerStore> Stores
    {
        get
        {
            return _stores;
        }
    }

    public ModStoreManager Clone()
    {
        return (ModStoreManager)this.MemberwiseClone();
    }

    public CfgCareerStore GetStore(string name)
    {
        foreach (var store in _stores)
        {
            if(store._name == name)
            {
                return store;
            }
        }

        return null;
    }


    public void Save()
    {
#if UNITY_EDITOR
        _stores = new List<CfgCareerStore>();
        List<string> dirs = new List<string>();
        ModCfgManager.GetDirs(Application.dataPath + "/Resources/Career/Stores", ref dirs);

        for (int i = 0; i < dirs.Count; i++)
        {
            CfgCareerStore good = Resources.Load<CfgCareerStore>(dirs[i]);
            if (good != null)
            {
                _stores.Add(good);
            }
        }
#endif
    }
}