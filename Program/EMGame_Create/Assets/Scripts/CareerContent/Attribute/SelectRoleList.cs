#if UNITY_EDITOR
using System;
using UnityEngine;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using System.Collections.Generic;
using Sirenix.OdinInspector;


public class SelectRoleList : ScriptableObject
{
    [PropertyOrder(20)]
    [SerializeField]
    [DisableContextMenu(true, false)]
    [ListDrawerSettings(HideAddButton = true, DraggableItems = true, ShowPaging = false, ShowItemCount = false, Expanded = true,IsReadOnly = true)]
    [SelectRoleItem]
    [LabelText("人物数据")]
    private List<CfgCareerRole> _values = new List<CfgCareerRole>();

    public List<CfgCareerRole> Values
    {
        get { return this._values; }
    }
}

#endif