using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

//[CreateAssetMenu(fileName = "ModGoodsManager.asset", menuName = "Config/Create ModGoodsManager")]
public class ModGoodsManager : ScriptableObject
{

#if UNITY_EDITOR
    [ListDrawerSettings(NumberOfItemsPerPage = 30, DraggableItems = false, Expanded = true, IsReadOnly = true)]
    [CfgGoods]
#endif
    public List<CfgCareerGoods> _goods = new List<CfgCareerGoods>();

    public List<CfgCareerGoods> Goods
    {
        get
        {
            return _goods;
        }
    }

    public ModGoodsManager Clone()
    {
        return (ModGoodsManager)this.MemberwiseClone();
    }

    public CfgCareerGoods GetGoods(int id)
    {
        foreach (var goods in _goods)
        {
            if (goods._id == id)
                return goods;
        }

        return null;
    }


    public void Save()
    {
#if UNITY_EDITOR
        _goods = new List<CfgCareerGoods>();
        List<string> dirs = new List<string>();
        ModCfgManager.GetDirs(Application.dataPath + "/Resources/Career/Goods", ref dirs);

        for (int i = 0; i < dirs.Count; i++)
        {
            CfgCareerGoods good = Resources.Load<CfgCareerGoods>(dirs[i]);
            if (good != null)
            {
                _goods.Add(good);
            }
        }
#endif
    }
}