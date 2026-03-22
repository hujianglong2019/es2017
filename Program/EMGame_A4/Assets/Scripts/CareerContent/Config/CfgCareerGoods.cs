using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
#endif

public enum EMCareerGoodsType
{
    Food,
    Tools,
}

public enum EMCareerGoodsUseType
{
    Immediately,
    ChoosePlayer,
    CannotUse,
}

public enum EMCareerGoodsCostType
{
    Money,
    Fans,
}

[CreateAssetMenu(fileName = "Goods.asset", menuName = "Config/Create Goods")]
[Serializable]
public class CfgCareerGoods : ScriptableObject
{
#if UNITY_EDITOR
    [LabelText("ID 不可重复")]
#endif
    public int _id;

#if UNITY_EDITOR
    [LabelText("商品名称")]
    [SelectLocalization]
#endif
    public string _name;

#if UNITY_EDITOR
    [LabelText("商品消耗")]
#endif
    public EMCareerGoodsCostType _costType;

#if UNITY_EDITOR
    [LabelText("商品消耗量")]
    [ListDrawerSettings(IsReadOnly = true)]
#endif
    public int _cost = 100;


#if UNITY_EDITOR
    [LabelText("商品描述")]
    [SelectLocalization]
#endif
    public string _description;

#if UNITY_EDITOR
    [LabelText("商品类型(食物.工具)")]
#endif
    public EMCareerGoodsType _type;

#if UNITY_EDITOR
    [LabelText("商品图标")]
#endif
    public Sprite _icon;

#if UNITY_EDITOR
    [LabelText("商品购买自动使用")]
#endif
    public bool _useImmediately;

#if UNITY_EDITOR
    [LabelText("商品只能使用一次")]
#endif
    public bool _useOnce;

#if UNITY_EDITOR
    [LabelText("商品使用方式")]
    [InfoBox("Immediately:立即使用  ChoosePlayer:选择队员使用 CannotUse:无法直接使用")]
#endif
    public EMCareerGoodsUseType _useType;

#if UNITY_EDITOR
    [LabelText("商品使用后效果")]
#endif
    public List<CfgCareerAction> _effect;

    public CfgCareerGoods Clone()
    {
        return (CfgCareerGoods)this.MemberwiseClone();
    }
}