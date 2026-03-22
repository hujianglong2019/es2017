#if UNITY_EDITOR
using System;
using UnityEngine;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using System.Collections.Generic;
using Sirenix.OdinInspector;

 
public class SelectNPCList : ScriptableObject
{
    [PropertyOrder(20)]
    [SerializeField]
    [DisableContextMenu(true, false)]
    [ListDrawerSettings(DraggableItems = true, ShowPaging = false, ShowItemCount = false, Expanded = true, IsReadOnly = true)]
    [SelectNPCItem]
    [LabelText("NPC")]
    private List<CfgCareerNPC> _values = new List<CfgCareerNPC>();

    public List<CfgCareerNPC> Values
    {
        get { return this._values; }
    }
}

#endif