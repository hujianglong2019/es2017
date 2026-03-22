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

public class SelectTeamOpponentList : ScriptableObject
{
#if UNITY_EDITOR
    [PropertyOrder(20)]
    [LabelText("选手列表")]
    [SerializeField]
    [DisableContextMenu(true, false)]
    [ListDrawerSettings(HideAddButton = true, DraggableItems = true, ShowPaging = false, ShowItemCount = false, Expanded = true,IsReadOnly = true)]
    [SelectTeamOpponentItem]
#endif
    public List<CfgCareerTeamOpponent> _values = new List<CfgCareerTeamOpponent>();

    public List<CfgCareerTeamOpponent> Values
    {
        get { return this._values; }
    }
}

#endif