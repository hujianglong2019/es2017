#if UNITY_EDITOR
using System;
using UnityEngine;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using System.Collections.Generic;
using Sirenix.OdinInspector;
 
public class SelectTalentSkillEffectList : ScriptableObject
{
    [PropertyOrder(20)]
    [SerializeField]
    [DisableContextMenu(true, false)]
    [ListDrawerSettings(DraggableItems = true, ShowPaging = false, ShowItemCount = false, Expanded = true, IsReadOnly = true)]
    [SelectTalentItem]
    [LabelText("英雄技巧合成效果")]
    private List<CfgCareerTalentSkillEffect> _values = new List<CfgCareerTalentSkillEffect>();

    public List<CfgCareerTalentSkillEffect> Values
    {
        get { return this._values; }
    }
}
 
#endif