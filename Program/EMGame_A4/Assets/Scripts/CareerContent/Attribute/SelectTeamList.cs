#if UNITY_EDITOR
using System;
using UnityEngine;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using System.IO;

public class SelectTeamList : ScriptableObject
{
#if UNITY_EDITOR
    [PropertyOrder(20)]
    [LabelText("战队列表")]
    [SerializeField]
    [DisableContextMenu(true, false)]
    [ListDrawerSettings(HideAddButton = true, DraggableItems = true, ShowPaging = false, ShowItemCount = false, Expanded = true, IsReadOnly = true)]
    [SelectTeamItem]
#endif
    public List<CfgCareerTeam> _values = new List<CfgCareerTeam>();

    public List<CfgCareerTeam> Values
    {
        get { return this._values; }
    }
}

#endif