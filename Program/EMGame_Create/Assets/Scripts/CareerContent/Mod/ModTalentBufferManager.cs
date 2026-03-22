using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

[CreateAssetMenu(fileName = "ModTalentBufferManager.asset", menuName = "Config/Create ModTalentBufferManager")]
public class ModTalentBufferManager : ScriptableObject
{
#if UNITY_EDITOR
    [PropertyOrder(20)]
    [SerializeField]
    [DisableContextMenu(true, false)]
    [ListDrawerSettings(DraggableItems = true, ShowPaging = false, ShowItemCount = false, Expanded = true)]
#endif
    public List<CfgCareerTalentBuffer> _values = new List<CfgCareerTalentBuffer>();

    public List<CfgCareerTalentBuffer> Values
    {
        get
        {
            return _values;
        }
    }

    public ModTalentBufferManager Clone()
    {
        return (ModTalentBufferManager)this.MemberwiseClone();
    }

    #region Singleton
    private static ModTalentBufferManager _instance;
    public static ModTalentBufferManager Instance
    {
        get
        {
            if (_instance == null)
                _instance = new ModTalentBufferManager();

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

    public static void LoadAssetBundle(ModTalentBufferManager source)
    {
        _instance = source.Clone();
    }
}