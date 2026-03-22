using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
#endif


[CreateAssetMenu(fileName = "Store.asset", menuName = "Config/Create Store")]
[Serializable]
public class CfgCareerStore : ScriptableObject
{
    [Serializable]
    public class GoodItem
    {
#if UNITY_EDITOR
        [LabelText("物品")]
#endif
        public CfgCareerGoods _good;

#if UNITY_EDITOR
        [LabelText("数量")]
#endif
        public int _maxCount;
    }

#if UNITY_EDITOR
    [SelectLocalization]
    [LabelText("名字 商店名称不能相同")]
#endif
    public string _name;

#if UNITY_EDITOR
    [LabelText("刷新日，0星期日")]
#endif
    public int _refreshDay;

#if UNITY_EDITOR
    [LabelText("物品")]
#endif
    public List<GoodItem> _goods;

    public CfgCareerStore Clone()
    {
        return (CfgCareerStore)this.MemberwiseClone();
    }
}

