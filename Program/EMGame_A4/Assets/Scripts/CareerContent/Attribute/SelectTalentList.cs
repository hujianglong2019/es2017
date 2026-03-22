#if UNITY_EDITOR
using System;
using UnityEngine;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using System.Collections.Generic;
using Sirenix.OdinInspector;
 
public class SelectTalentList : ScriptableObject
{
    [PropertyOrder(20)]
    [SerializeField]
    [DisableContextMenu(true, false)]
    [ListDrawerSettings(DraggableItems = true, ShowPaging = false, ShowItemCount = false, Expanded = true, IsReadOnly = true)]
    [SelectTalentItem]
    [LabelText("选手天赋")]
    private List<CfgCareerTalent> _values = new List<CfgCareerTalent>();

    public List<CfgCareerTalent> Values
    {
        get { return this._values; }
    }
}
 
#endif