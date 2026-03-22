using System.Collections.Generic;
using UnityEngine;
using System;

#if UNITY_EDITOR
using Sirenix.OdinInspector;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using UnityEditor;
#endif


[Serializable]
public class CfgTeam
{
#if UNITY_EDITOR
    [Title("1.Team Info")]
    [ReadOnly]
#endif
    public UInt32 ID;

#if UNITY_EDITOR
    [SelectLocalization]
#endif
    public string _name;

#if UNITY_EDITOR
    [SelectLocalization]
#endif
    public string _description;


    public string _found;


#if UNITY_EDITOR
    [PreviewField(128, Sirenix.OdinInspector.ObjectFieldAlignment.Left)]
    //[ValidateInput("HasIconSprite", "1.Item must have a icon sprite.\n2.Sprite setting: pixelsPerUnit must 32 \n3.Sprite size: width=height=32", InfoMessageType.Error)]
    [Tooltip("Item icon show in the game ui,like inventory bag,item info.")]
#endif
    public Sprite _logo;


#if UNITY_EDITOR
    [Title("2.Team Component")]
    [SerializeField]
    [DisableContextMenu(true, false)]
    [ListDrawerSettings(DraggableItems = true, ShowPaging = false, ShowItemCount = false, Expanded = true, AlwaysAddDefaultValue = true)]
    [SelectTeamMember]
#endif
    public List<UInt32> members;

    private bool HasIconSprite(Sprite icon)
    {
        if (icon == null) return false;

        if (icon.pixelsPerUnit != 32)
        {
            return false;
        }

        if (icon.rect.width != 32)
        {
            return false;
        }

        return true;
    }

}

