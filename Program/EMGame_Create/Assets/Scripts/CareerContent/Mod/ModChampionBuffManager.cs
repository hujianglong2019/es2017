using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

//[CreateAssetMenu(fileName = "ModChampionBuffManager.asset", menuName = "Config/Create ModChampionBuffManager")]
public class ModChampionBuffManager : ScriptableObject
{

//#if UNITY_EDITOR
//    [PropertyOrder(20)]
//    [SerializeField]
//    [DisableContextMenu(true, false)]
//    [CfgChampionBuff]
//#endif
//    public List<CfgChampionBuff> _ChampionBuffs = new List<CfgChampionBuff>();

//    public List<CfgChampionBuff> ChampionBuffs
//    {
//        get
//        {
//            return _ChampionBuffs;
//        }
//    }

//    public ModChampionBuffManager Clone()
//    {
//        return (ModChampionBuffManager)this.MemberwiseClone();
//    }

//    #region Singleton
//    private static ModChampionBuffManager _instance;
//    public static ModChampionBuffManager Instance
//    {
//        get
//        {
//            if (_instance == null)
//                _instance = new ModChampionBuffManager();

//            return _instance;
//        }
//    }
//    public static bool Exist
//    {
//        get
//        {
//            return _instance != null;
//        }
//    }
//    #endregion

//    private Dictionary<UInt32, CfgChampionBuff> _allChampionBuff;

//    public void ResetDic()
//    {
//        _allChampionBuff = new Dictionary<uint, CfgChampionBuff>();
//        foreach (var item in ChampionBuffs)
//        {
//            _allChampionBuff.Add(item.ID, item);
//        }
//    }

//    public CfgChampionBuff GetChampionBuff(UInt32 id)
//    {
//        CfgChampionBuff result;
//        _allChampionBuff.TryGetValue(id, out result);
//        return result;
//    }

//    public static void LoadAssetBundle(ModChampionBuffManager source)
//    {
//        _instance = source.Clone();
//        _instance.ResetDic();
//    }
}